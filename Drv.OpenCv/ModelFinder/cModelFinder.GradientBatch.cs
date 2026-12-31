using System;
using System.Collections.Generic;
using System.Diagnostics;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private sealed partial class PyramidGradientSource
        {
            private const int MaximumBatchCandidateTiles = 1024;
            private const int MaximumTilesPerGradientBatch = 8;
            private const int MinimumTilesPerGradientBatch = 3;
            private readonly HashSet<long> mGradientBatchKeys = new HashSet<long>();
            private readonly List<long> mGradientBatchOrder = new List<long>();
            private readonly List<long> mGradientBatchGroup = new List<long>(MaximumTilesPerGradientBatch);

            // 채점할 수 있는 특징 주변의 연속된 타일만 미리 묶습니다. 점수와 후보 순서는 바꾸지 않습니다.
            private void PrepareFeatureTileBatches(double centerX, double centerY,
                PyramidFeature[] features, PyramidFeatureMotion motion)
            {
                if (features == null || features.Length == 0 || mGlobal != null) return;
                long availablePixels = Math.Min(mPixelBudget - mPixels, mPixelBudget / 4);
                if (availablePixels < MinimumTilesPerGradientBatch * (PyramidGridTileSize + 8L) * (PyramidGridTileSize + 8L)) return;

                long started = Stopwatch.GetTimestamp(), previousBuildTicks = mTiming.BuildTicks;
                mGradientBatchKeys.Clear(); mGradientBatchOrder.Clear();
                try
                {
                    int visitedTiles = 0;
                    for (int i = 0; i < features.Length; i++)
                    {
                        if ((i & 31) == 0) mBudget();
                        double minFeatureX, minFeatureY, maxFeatureX, maxFeatureY;
                        motion.GetBounds(features[i], out minFeatureX, out minFeatureY, out maxFeatureX, out maxFeatureY);
                        int minX = (int)Math.Max(0, Math.Min(Width - 1, Math.Floor(centerX + minFeatureX - 0.5)));
                        int minY = (int)Math.Max(0, Math.Min(Height - 1, Math.Floor(centerY + minFeatureY - 0.5)));
                        int maxX = (int)Math.Max(0, Math.Min(Width - 1, Math.Ceiling(centerX + maxFeatureX + 0.5)));
                        int maxY = (int)Math.Max(0, Math.Min(Height - 1, Math.Ceiling(centerY + maxFeatureY + 0.5)));
                        for (int top = minY / PyramidGridTileSize * PyramidGridTileSize; top <= maxY; top += PyramidGridTileSize)
                        for (int left = minX / PyramidGridTileSize * PyramidGridTileSize; left <= maxX; left += PyramidGridTileSize)
                        {
                            // 넓은 특징 이동 범위와 이미 보관된 영역에서도 준비 작업량을 제한합니다.
                            if (++visitedTiles > MaximumBatchCandidateTiles * 8) return;
                            if ((visitedTiles & 255) == 0) mBudget();
                            if (mGradientBatchOrder.Count >= MaximumBatchCandidateTiles) return;
                            long key = GradientGridKey(left, top);
                            if (mGradientBatchKeys.Contains(key) || mGridTiles.ContainsKey(key)) continue;
                            Rect bounds = GradientGridBounds(key);
                            // 영상 경계의 반사 처리는 기존 개별 타일 경로에서 수행합니다.
                            if (bounds.X == 0 || bounds.Y == 0 || bounds.Right == Width || bounds.Bottom == Height
                                || PeekWindow(bounds) != null) continue;
                            mGradientBatchKeys.Add(key); mGradientBatchOrder.Add(key);
                        }
                    }
                    mGradientBatchOrder.Sort();
                    foreach (long key in mGradientBatchOrder)
                    {
                        if (!mGradientBatchKeys.Contains(key)) continue;
                        mBudget();
                        int horizontal = CountGradientRun(key, true);
                        int vertical = CountGradientRun(key, false);
                        int count = Math.Max(horizontal, vertical);
                        if (count < MinimumTilesPerGradientBatch) continue;
                        bool alongX = horizontal >= vertical;
                        int left = (int)(uint)key, top = (int)(key >> 32);
                        mGradientBatchGroup.Clear();
                        Rect merged = GradientGridBounds(key);
                        long storedPixels = 0;
                        for (int i = 0; i < count; i++)
                        {
                            long next = GradientGridKey(left + (alongX ? i * PyramidGridTileSize : 0),
                                top + (alongX ? 0 : i * PyramidGridTileSize));
                            Rect bounds = GradientGridBounds(next);
                            mGradientBatchGroup.Add(next);
                            merged = RectangleUnion(merged, bounds);
                            storedPixels += RectanglePixels(bounds);
                        }
                        // 선계산 때문에 기존 캐시가 퇴출되거나 보관량 상한을 넘지 않도록 제한합니다.
                        if (storedPixels > availablePixels || mPixels + storedPixels > mPixelBudget) continue;
                        CreateGradientTileBatch(merged, storedPixels);
                        availablePixels -= storedPixels;
                        foreach (long completedKey in mGradientBatchGroup) mGradientBatchKeys.Remove(completedKey);
                        if (availablePixels < MinimumTilesPerGradientBatch * (PyramidGridTileSize + 8L) * (PyramidGridTileSize + 8L)) break;
                    }
                }
                finally
                {
                    // 필터·배열 생성 시간은 기존 생성 시간에 들어가므로 영역 묶기 시간과 중복하지 않습니다.
                    long elapsed = Stopwatch.GetTimestamp() - started;
                    mTiming.BatchPlanningTicks += Math.Max(0, elapsed - (mTiming.BuildTicks - previousBuildTicks));
                    mGradientBatchKeys.Clear(); mGradientBatchOrder.Clear(); mGradientBatchGroup.Clear();
                }
            }

            private static long GradientGridKey(int left, int top)
            {
                return ((long)top << 32) | (uint)left;
            }

            private Rect GradientGridBounds(long key)
            {
                int left = (int)(uint)key, top = (int)(key >> 32);
                int padding = PyramidGradientPadding + 1;
                return ClippedRectangle(left - padding, top - padding,
                    left + PyramidGridTileSize + padding, top + PyramidGridTileSize + padding, Width, Height);
            }

            private int CountGradientRun(long first, bool horizontal)
            {
                int left = (int)(uint)first, top = (int)(first >> 32), count = 0;
                while (count < MaximumTilesPerGradientBatch)
                {
                    long key = GradientGridKey(left + (horizontal ? count * PyramidGridTileSize : 0),
                        top + (horizontal ? 0 : count * PyramidGridTileSize));
                    if (!mGradientBatchKeys.Contains(key)) break;
                    count++;
                }
                return count;
            }

            private void CreateGradientTileBatch(Rect merged, long storedPixels)
            {
                mBudget();
                int count = mGradientBatchGroup.Count;
                var maps = new GradientMap[count];
                long started = Stopwatch.GetTimestamp();
                bool completed = false;
                try
                {
                    if (mWorkspace == null) mWorkspace = new GradientWorkspace();
                    GradientMap combined;
                    using (Mat crop = new Mat(mGray, merged)) combined = CreateGradientMap(crop, mWorkspace);
                    for (int i = 0; i < count; i++)
                    {
                        mBudget();
                        Rect bounds = GradientGridBounds(mGradientBatchGroup[i]);
                        var map = new GradientMap
                        {
                            Width = bounds.Width, Height = bounds.Height,
                            X = new float[checked(bounds.Width * bounds.Height)],
                            Y = new float[checked(bounds.Width * bounds.Height)]
                        };
                        int offsetX = bounds.X - merged.X, offsetY = bounds.Y - merged.Y;
                        for (int row = 0; row < bounds.Height; row++)
                        {
                            int sourceOffset = (row + offsetY) * combined.Width + offsetX;
                            int destinationOffset = row * bounds.Width;
                            Array.Copy(combined.X, sourceOffset, map.X, destinationOffset, bounds.Width);
                            Array.Copy(combined.Y, sourceOffset, map.Y, destinationOffset, bounds.Width);
                        }
                        maps[i] = map;
                    }
                    completed = true;
                }
                finally
                {
                    mTiming.RecordBuild(started, completed, merged.Width, merged.Height);
                    mTiming.BatchBuildAttempts++;
                    if (completed)
                    {
                        mTiming.BatchBuildCount++; mTiming.BatchTileCount += count;
                        mTiming.BatchSavedPixels += storedPixels - RectanglePixels(merged);
                    }
                }
                // 각 타일의 기존 경계와 배열 배치를 유지하여 채점 함수와 캐시 조회를 그대로 사용합니다.
                for (int i = 0; i < count; i++)
                    CachePreparedTile(GradientGridBounds(mGradientBatchGroup[i]), mGradientBatchGroup[i], maps[i]);
            }
        }
    }
}
