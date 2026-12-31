using System;
using System.Collections.Generic;
using OpenCvSharp;
using CvSize = OpenCvSharp.Size;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private sealed class CoarseModelFeature
        {
            public Feature Value;
            public int PixelX, PixelY;
            public double Quality;
        }

        /// <summary>
        /// 원본 해상도에서 채택한 특징으로 축소 단계의 후보 검색용 특징을 만듭니다.
        /// 윤곽 길이 필터를 다시 적용하거나 새로운 배경 윤곽을 추가하지 않습니다.
        /// 반환 위치는 검색에 사용하는 원본 모델 좌표로 유지합니다.
        /// </summary>
        private static Feature[] BuildCoarseModelFeatures(Mat gray, Mat excludedMask, Feature[] fineFeatures,
            double factor, double centerX, double centerY, double sx, double sy, int maxCount)
        {
            if (gray == null || gray.Empty() || gray.Width < 5 || gray.Height < 5
                || fineFeatures == null || fineFeatures.Length < 8 || maxCount < 8)
                return new Feature[0];

            using (Mat blurred = new Mat())
            using (Mat gx = new Mat())
            using (Mat gy = new Mat())
            using (Mat excluded = new Mat())
            using (Mat support = Cv2.GetStructuringElement(MorphShapes.Rect, new CvSize(5, 5)))
            {
                PrepareModelGradients(gray, blurred, gx, gy);
                // 입력 마스크에는 현재 축소 단계의 필터 범위가 이미 반영되어 있습니다.
                // 여기서는 3x3 가우시안과 3x3 소벨 연산에 필요한 범위만 추가합니다.
                byte[] excludedPixels = null;
                if (excludedMask != null)
                {
                    Cv2.Dilate(excludedMask, excluded, support);
                    excludedPixels = ReadBytes(excluded);
                }
                float[] gradientX = ReadFloats(gx), gradientY = ReadFloats(gy);
                var byPixel = new Dictionary<int, CoarseModelFeature>();

                foreach (Feature fine in fineFeatures)
                {
                    double projectedX = (fine.X / sx + centerX) / factor;
                    double projectedY = (fine.Y / sy + centerY) / factor;
                    int nearestX = (int)Math.Round(projectedX), nearestY = (int)Math.Round(projectedY);
                    CoarseModelFeature best = null;
                    int bestPixel = -1;
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int x = nearestX + dx, y = nearestY + dy;
                        if (x < 2 || y < 2 || x >= gray.Width - 2 || y >= gray.Height - 2) continue;
                        double distanceX = x - projectedX, distanceY = y - projectedY;
                        if (Math.Abs(distanceX) > 1 || Math.Abs(distanceY) > 1) continue;
                        int pixel = y * gray.Width + x;
                        if (excludedPixels != null && excludedPixels[pixel] != 0) continue;

                        double rawX = gradientX[pixel], rawY = gradientY[pixel];
                        double signal = Math.Sqrt(rawX * rawX + rawY * rawY);
                        // 검색 기울기는 최소 20으로 정규화합니다. 원본 에지가 강해도
                        // 축소 화소의 신호가 약하면 방향 점수를 신뢰할 수 없습니다.
                        if (signal < 20) continue;
                        double vx = rawX / sx, vy = rawY / sy;
                        double magnitude = Math.Sqrt(vx * vx + vy * vy);
                        if (magnitude <= 1e-6) continue;
                        vx /= magnitude; vy /= magnitude;
                        double agreement = vx * fine.Gx + vy * fine.Gy;
                        // 가까이 있더라도 방향이 반대이거나 관계없는 에지로 학습 특징을 대체하지 않습니다.
                        if (agreement < 0.65) continue;
                        double quality = Math.Min(255, signal) * agreement
                            / (1 + 0.5 * (distanceX * distanceX + distanceY * distanceY));
                        if (best != null && quality <= best.Quality) continue;
                        bestPixel = pixel;
                        best = new CoarseModelFeature
                        {
                            PixelX = x, PixelY = y, Quality = quality,
                            Value = new Feature
                            {
                                X = (x * factor - centerX) * sx,
                                Y = (y * factor - centerY) * sy,
                                Gx = vx, Gy = vy
                            }
                        };
                    }
                    if (best == null) continue;
                    CoarseModelFeature previous;
                    if (!byPixel.TryGetValue(bestPixel, out previous) || best.Quality > previous.Quality)
                        byPixel[bestPixel] = best;
                }

                if (byPixel.Count < 8) return new Feature[0];
                var candidates = new List<CoarseModelFeature>(byPixel.Values);
                // 사전의 순회 순서에 따라 모델 결과가 달라지지 않도록 정렬합니다.
                candidates.Sort((a, b) =>
                {
                    int row = a.PixelY.CompareTo(b.PixelY);
                    return row != 0 ? row : a.PixelX.CompareTo(b.PixelX);
                });
                int minX = gray.Width, minY = gray.Height, maxX = 0, maxY = 0;
                foreach (CoarseModelFeature feature in candidates)
                {
                    minX = Math.Min(minX, feature.PixelX); maxX = Math.Max(maxX, feature.PixelX);
                    minY = Math.Min(minY, feature.PixelY); maxY = Math.Max(maxY, feature.PixelY);
                }
                // 특징 8개가 작은 흐림 영역에 몰리면 더 작은 축소 단계를 사용하지 않습니다.
                // 길고 좁은 형상은 유지하며 최종 판단은 높은 해상도의 점수로 수행합니다.
                if (Math.Max(maxX - minX, maxY - minY) < 4) return new Feature[0];

                int count = Math.Min(maxCount, candidates.Count);
                var features = new Feature[count];
                if (count == candidates.Count)
                {
                    for (int i = 0; i < count; i++) features[i] = candidates[i].Value;
                    return features;
                }

                // 처음 만나는 화소나 하나의 강한 에지에 특징이 몰리지 않도록
                // 채택된 형상 전체에 제한된 개수의 특징을 고르게 배치합니다.
                var used = new bool[candidates.Count];
                var nearestDistance = new double[candidates.Count];
                int selected = 0;
                for (int i = 0; i < candidates.Count; i++)
                {
                    nearestDistance[i] = double.PositiveInfinity;
                    if (candidates[i].Quality > candidates[selected].Quality) selected = i;
                }
                for (int sample = 0; sample < count; sample++)
                {
                    CoarseModelFeature current = candidates[selected];
                    features[sample] = current.Value;
                    used[selected] = true;
                    int next = -1;
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        if (used[i]) continue;
                        double dx = candidates[i].PixelX - current.PixelX;
                        double dy = candidates[i].PixelY - current.PixelY;
                        nearestDistance[i] = Math.Min(nearestDistance[i], dx * dx + dy * dy);
                        if (next < 0 || nearestDistance[i] > nearestDistance[next]
                            || (nearestDistance[i] == nearestDistance[next] && candidates[i].Quality > candidates[next].Quality))
                            next = i;
                    }
                    if (next >= 0) selected = next;
                }
                return features;
            }
        }
    }
}
