using System;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private struct CoarseAxisSample
        {
            public int Pixel;
            public double MinusSquared;
            public double CenterSquared;
            public double PlusSquared;
        }

        /// <summary>
        /// 최초 축소 영상의 정수 위치 검색에서 좌표 계산 버퍼와 제안 특징 합계를 재사용합니다.
        /// 세부 단계의 소수 위치 채점은 기존 점수 함수를 그대로 사용합니다.
        /// </summary>
        private sealed class CoarseScoringWorkspace
        {
            private const long MaximumCoordinateBytes = 8L * 1024 * 1024;
            // 정수 하나와 실수 세 개에 구조체 정렬 여유까지 포함한 상한입니다.
            private const int AxisSampleBytes = 32;
            private CoarseAxisSample[] mXCoordinates;
            private CoarseAxisSample[] mYCoordinates;
            private int[] mXGenerations, mYGenerations;
            private int mCoordinateGeneration;
            private PyramidFeature[] mFeatures;
            private float[] mGradientX, mGradientY;
            private int mWidth, mHeight, mOffsetX, mOffsetY;
            private bool mUsePreparedCoordinates, mUseLazyCoordinates;

            public void Prepare(PyramidTile tile, PyramidFeature[] features,
                int minX, int maxX, int minY, int maxY, Action budget)
            {
                GradientMap map = tile.Map;
                mFeatures = features;
                mGradientX = map.X; mGradientY = map.Y;
                mWidth = map.Width; mHeight = map.Height;
                mOffsetX = tile.Bounds.X; mOffsetY = tile.Bounds.Y;
                mUsePreparedCoordinates = false; mUseLazyCoordinates = false;
                if (minX > maxX || minY > maxY) return;

                // 전체 축 길이로 한 번 확보하면 각도·배율마다 검색 범위가 달라져도 배열을 다시 만들지 않습니다.
                // 버퍼 상한을 넘거나 전체 영상 좌표가 아니면 같은 수식을 직접 계산하는 경로를 사용합니다.
                long xCount = (long)features.Length * mWidth;
                long yCount = (long)features.Length * mHeight;
                if (mOffsetX != 0 || mOffsetY != 0 || minX < 0 || minY < 0 || maxX >= mWidth || maxY >= mHeight
                    || xCount <= 0 || yCount <= 0 || (xCount + yCount) > MaximumCoordinateBytes / AxisSampleBytes) return;
                if (mXCoordinates == null || mXCoordinates.Length != (int)xCount) mXCoordinates = new CoarseAxisSample[(int)xCount];
                if (mYCoordinates == null || mYCoordinates.Length != (int)yCount) mYCoordinates = new CoarseAxisSample[(int)yCount];

                for (int featureIndex = 0; featureIndex < features.Length; featureIndex++)
                {
                    budget();
                    PyramidFeature feature = features[featureIndex];
                    int xStart = featureIndex * mWidth, yStart = featureIndex * mHeight;
                    for (int x = minX; x <= maxX; x++)
                    {
                        if ((x & 1023) == 0) budget();
                        mXCoordinates[xStart + x] = PrepareAxisSample(x, feature.X);
                    }
                    for (int y = minY; y <= maxY; y++)
                    {
                        if ((y & 1023) == 0) budget();
                        mYCoordinates[yStart + y] = PrepareAxisSample(y, feature.Y);
                    }
                }
                mUsePreparedCoordinates = true;
            }

            public void PrepareLazy(PyramidTile tile, PyramidFeature[] features,
                int minX, int maxX, int minY, int maxY)
            {
                GradientMap map = tile.Map;
                mFeatures = features;
                mGradientX = map.X; mGradientY = map.Y;
                mWidth = map.Width; mHeight = map.Height;
                mOffsetX = tile.Bounds.X; mOffsetY = tile.Bounds.Y;
                mUsePreparedCoordinates = false; mUseLazyCoordinates = false;
                if (minX > maxX || minY > maxY) return;

                // GPU에서 통과한 위치만 기존 반올림 수식으로 준비합니다. 세대 배열까지 메모리 상한에 포함합니다.
                long xCount = (long)features.Length * mWidth;
                long yCount = (long)features.Length * mHeight;
                if (mOffsetX != 0 || mOffsetY != 0 || minX < 0 || minY < 0 || maxX >= mWidth || maxY >= mHeight
                    || xCount <= 0 || yCount <= 0 || (xCount + yCount) > MaximumCoordinateBytes / (AxisSampleBytes + sizeof(int))) return;
                if (mXCoordinates == null || mXCoordinates.Length != (int)xCount)
                    mXCoordinates = new CoarseAxisSample[(int)xCount];
                if (mYCoordinates == null || mYCoordinates.Length != (int)yCount)
                    mYCoordinates = new CoarseAxisSample[(int)yCount];
                if (mXGenerations == null || mXGenerations.Length != (int)xCount) mXGenerations = new int[(int)xCount];
                if (mYGenerations == null || mYGenerations.Length != (int)yCount) mYGenerations = new int[(int)yCount];
                if (mCoordinateGeneration == int.MaxValue)
                {
                    Array.Clear(mXGenerations, 0, mXGenerations.Length);
                    Array.Clear(mYGenerations, 0, mYGenerations.Length);
                    mCoordinateGeneration = 1;
                }
                else mCoordinateGeneration++;
                mUsePreparedCoordinates = true; mUseLazyCoordinates = true;
            }

            public bool TryScore(int centerX, int centerY, int proposalCount, double proposalCutoff, double fullCutoff,
                double retainedCutoff, out double score, out CandidateRejection rejection)
            {
                score = -1;
                rejection = CandidateRejection.CoarseScore;
                int count = mFeatures.Length;
                if (count == 0 || proposalCount < 1 || proposalCount > count) return false;
                double sum = 0;
                double proposalThreshold = proposalCutoff * proposalCount;
                double fullThreshold = fullCutoff * count;
                bool hasRetainedCutoff = retainedCutoff >= 0;
                double retainedThreshold = retainedCutoff * count;
                for (int i = 0; i < count; i++)
                {
                    PyramidFeature feature = mFeatures[i];
                    if (mUseLazyCoordinates)
                    {
                        int xIndex = i * mWidth + centerX, yIndex = i * mHeight + centerY;
                        if (mXGenerations[xIndex] != mCoordinateGeneration)
                        {
                            mXCoordinates[xIndex] = PrepareAxisSample(centerX, feature.X);
                            mXGenerations[xIndex] = mCoordinateGeneration;
                        }
                        if (mYGenerations[yIndex] != mCoordinateGeneration)
                        {
                            mYCoordinates[yIndex] = PrepareAxisSample(centerY, feature.Y);
                            mYGenerations[yIndex] = mCoordinateGeneration;
                        }
                    }
                    CoarseAxisSample xSample = mUsePreparedCoordinates
                        ? mXCoordinates[i * mWidth + centerX] : PrepareAxisSample(centerX, feature.X);
                    CoarseAxisSample ySample = mUsePreparedCoordinates
                        ? mYCoordinates[i * mHeight + centerY] : PrepareAxisSample(centerY, feature.Y);
                    double best = 0;
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        int mapY = ySample.Pixel + dy - mOffsetY;
                        if (mapY < 0 || mapY >= mHeight) continue;
                        double ySquared = dy < 0 ? ySample.MinusSquared : dy == 0 ? ySample.CenterSquared : ySample.PlusSquared;
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int mapX = xSample.Pixel + dx - mOffsetX;
                            if (mapX < 0 || mapX >= mWidth) continue;
                            double xSquared = dx < 0 ? xSample.MinusSquared : dx == 0 ? xSample.CenterSquared : xSample.PlusSquared;
                            double distanceWeight = Math.Max(0, 1 - 0.15 * (xSquared + ySquared));
                            int index = mapY * mWidth + mapX;
                            double value = (feature.Gx * mGradientX[index] + feature.Gy * mGradientY[index]) * distanceWeight;
                            if (value > best) best = value;
                        }
                    }
                    sum += best;
                    if (i < proposalCount && proposalCutoff > 0)
                    {
                        // 제안 모델의 조기 종료와 통과 기준을 기존 계산 순서대로 유지합니다.
                        if (sum + (proposalCount - i - 1) * 1.000001 < proposalThreshold)
                        { rejection = CandidateRejection.ProposalScore; return false; }
                        if (i == proposalCount - 1 && Math.Max(0, Math.Min(1, sum / proposalCount)) < proposalCutoff)
                        { rejection = CandidateRejection.ProposalScore; return false; }
                    }
                    // 제안 구간의 원시 합계를 그대로 이어 사용합니다. 첫 구간에서도 전체 모델의 기존
                    // 조기 종료 조건을 적용하여, 예전 전체 재채점에서 탈락하던 후보를 통과시키지 않습니다.
                    int remaining = count - i - 1;
                    double possibleSum = sum + remaining * 1.000001;
                    if (possibleSum < fullThreshold) return false;
                    // 남은 모든 특징이 최대 점수를 받아도 저장된 최하위 후보에 도달하지 못하면 중단합니다.
                    // 마지막 특징까지 계산한 경우에는 아래의 실제 정규화 점수를 비교하여 경계 반올림을 유지합니다.
                    if (hasRetainedCutoff && remaining > 0 && possibleSum < retainedThreshold)
                    {
                        rejection = CandidateRejection.CandidateScoreBound;
                        return false;
                    }
                }
                score = Math.Max(0, Math.Min(1, sum / count));
                if (score < fullCutoff) return false;
                if (hasRetainedCutoff && score <= retainedCutoff)
                {
                    rejection = CandidateRejection.CandidateScoreBound;
                    return false;
                }
                return true;
            }

            private static CoarseAxisSample PrepareAxisSample(int center, double offset)
            {
                // 좌표 이동 뒤의 실수 덧셈과 짝수 쪽 반올림을 그대로 수행합니다.
                // 특징 오프셋만 반올림한 뒤 정수 중심을 더하면 .5 경계에서 결과가 달라질 수 있습니다.
                double position = center + offset;
                int pixel = (int)Math.Round(position);
                double minus = pixel - 1 - position;
                double zero = pixel - position;
                double plus = pixel + 1 - position;
                return new CoarseAxisSample
                {
                    Pixel = pixel,
                    MinusSquared = minus * minus,
                    CenterSquared = zero * zero,
                    PlusSquared = plus * plus
                };
            }
        }
    }
}
