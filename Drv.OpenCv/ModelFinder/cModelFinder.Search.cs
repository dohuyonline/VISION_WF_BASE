using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private const int PyramidProposalFeatureCount = 24;
        private const int PyramidPoseCacheLimit = 512;
        private const long PyramidGradientPixelBudget = 4L * 1024 * 1024;
        // 원본의 두 정밀화와 최종 채점이 같은 타일을 재사용하도록 보관량만 늘립니다.
        // 두 방향의 float 배열 기준 최대 64MiB이며 필요한 타일만 요청 시 생성합니다.
        private const long PyramidOriginalGradientPixelBudget = 8L * 1024 * 1024;
        private const long PyramidMaximumWindowPixels = 1024L * 1024;
        // 큰 모델도 흩어진 특징점 주변만 계산하여 같은 메모리 안에 더 많은 영역을 보관합니다.
        private const int PyramidGridTileSize = 32;
        // 작은 타일의 필터 호출 비용까지 여유분으로 반영하여 면적만 조금 줄어드는 전환을 피합니다.
        private const int PyramidTileDispatchPixelAllowance = 1024;
        // 3x3 가우시안과 3x3 소벨 필터의 주변 픽셀에 여유 한 픽셀을 더 확보합니다.
        private const int PyramidGradientPadding = 3;

        private struct PyramidFeature
        {
            public double X, Y, Gx, Gy;
        }

        private struct PyramidFeatureMotion
        {
            private readonly double mMinAngleCos, mMinAngleSin, mMaxAngleCos, mMaxAngleSin;
            private readonly double mMinScaleRatio, mMaxScaleRatio, mPositionMargin;

            public PyramidFeatureMotion(double minAngleDelta, double maxAngleDelta,
                double minScaleRatio, double maxScaleRatio, double positionMargin)
            {
                double minRadians = minAngleDelta * Math.PI / 180.0;
                double maxRadians = maxAngleDelta * Math.PI / 180.0;
                mMinAngleCos = Math.Cos(minRadians);
                mMinAngleSin = Math.Sin(minRadians);
                mMaxAngleCos = Math.Cos(maxRadians);
                mMaxAngleSin = Math.Sin(maxRadians);
                mMinScaleRatio = Math.Min(minScaleRatio, maxScaleRatio);
                mMaxScaleRatio = Math.Max(minScaleRatio, maxScaleRatio);
                mPositionMargin = Math.Max(0, positionMargin);
            }

            public void GetBounds(PyramidFeature feature, out double minX, out double minY,
                out double maxX, out double maxY)
            {
                // 연속 각도 구간이 아니라 현재 정밀화에서 평가하는 상대각도 0·하한·상한 세 위치의 범위입니다.
                double lowerX = mMinAngleCos * feature.X - mMinAngleSin * feature.Y;
                double lowerY = mMinAngleSin * feature.X + mMinAngleCos * feature.Y;
                double upperX = mMaxAngleCos * feature.X - mMaxAngleSin * feature.Y;
                double upperY = mMaxAngleSin * feature.X + mMaxAngleCos * feature.Y;
                double minRotatedX = Math.Min(feature.X, Math.Min(lowerX, upperX));
                double minRotatedY = Math.Min(feature.Y, Math.Min(lowerY, upperY));
                double maxRotatedX = Math.Max(feature.X, Math.Max(lowerX, upperX));
                double maxRotatedY = Math.Max(feature.Y, Math.Max(lowerY, upperY));
                // 양수 배율의 양끝을 적용하고, 픽셀 반올림 여유는 호출자에서 별도로 더합니다.
                minX = Math.Min(minRotatedX * mMinScaleRatio, minRotatedX * mMaxScaleRatio) - mPositionMargin;
                minY = Math.Min(minRotatedY * mMinScaleRatio, minRotatedY * mMaxScaleRatio) - mPositionMargin;
                maxX = Math.Max(maxRotatedX * mMinScaleRatio, maxRotatedX * mMaxScaleRatio) + mPositionMargin;
                maxY = Math.Max(maxRotatedY * mMinScaleRatio, maxRotatedY * mMaxScaleRatio) + mPositionMargin;
            }
        }

        private struct PyramidPose
        {
            public double X, Y, Angle, Scale, Score;
        }

        private struct PyramidPoseKey : IEquatable<PyramidPoseKey>
        {
            public int Level;
            public double Angle, Scale;
            public bool Equals(PyramidPoseKey other) { return Level == other.Level && Angle.Equals(other.Angle) && Scale.Equals(other.Scale); }
            public override bool Equals(object other) { return other is PyramidPoseKey && Equals((PyramidPoseKey)other); }
            public override int GetHashCode()
            {
                unchecked { return (Level * 397 ^ Angle.GetHashCode()) * 397 ^ Scale.GetHashCode(); }
            }
        }

        private sealed class PyramidTransform
        {
            public PyramidFeature[] Features;
            // 모델 사각형의 기준 벡터는 축소 영상이 아닌 원본 영상 픽셀 단위입니다.
            public double Ux, Uy, Vx, Vy;
            public double ExtentX, ExtentY;
            // 경계 판정은 학습 사각형의 배경 여백을 제외한 원본 특징 좌표를 사용합니다.
            public double MinFeatureX, MaxFeatureX, MinFeatureY, MaxFeatureY;
            public PointF[] FeatureCorners;
            public PyramidBoundaryPoint[] BoundaryFeatures;
            // 동일 검색의 회전 영역 좌표로 투영한 범위는 자세마다 한 번만 계산합니다.
            public PyramidGeometry FeatureBoundsGeometry;
            public double MinSearchFeatureX, MaxSearchFeatureX, MinSearchFeatureY, MaxSearchFeatureY;
        }

        private sealed class PyramidTransformCache
        {
            private readonly Feature[][] mLevels;
            private readonly int[][] mOrders;
            private readonly cModelFinderRegion mRegion;
            private readonly Dictionary<PyramidPoseKey, PyramidTransform> mCache = new Dictionary<PyramidPoseKey, PyramidTransform>();
            private readonly Queue<PyramidPoseKey> mOrder = new Queue<PyramidPoseKey>();

            public PyramidTransformCache(TrainedModel model, bool useFinalFeatures = false)
            {
                mLevels = model.Levels.ToArray();
                // 후보 탐색의 특징과 경계는 그대로 두고 마지막 채점에서만 원본 픽셀 보정을 사용합니다.
                if (useFinalFeatures && mLevels.Length > 0 && model.FinalFeatures != null && model.FinalFeatures.Length >= 8)
                    mLevels[0] = model.FinalFeatures;
                mOrders = new int[mLevels.Length][];
                mRegion = model.Parameters.TrainRegion;
            }

            public PyramidTransform Get(int level, double angle, double scale)
            {
                var key = new PyramidPoseKey { Level = level, Angle = angle, Scale = scale };
                PyramidTransform cached;
                if (mCache.TryGetValue(key, out cached)) return cached;
                Feature[] source = mLevels[level];
                if (mOrders[level] == null) mOrders[level] = PyramidFeatureOrder(source);
                double factor = Math.Pow(2, level);
                double radians = (mRegion.Angle + angle) * Math.PI / 180.0;
                double cos = Math.Cos(radians), sin = Math.Sin(radians);
                var features = new PyramidFeature[source.Length];
                for (int i = 0; i < source.Length; i++)
                {
                    Feature feature = source[mOrders[level][i]];
                    features[i] = new PyramidFeature
                    {
                        X = (cos * feature.X - sin * feature.Y) * scale / factor,
                        Y = (sin * feature.X + cos * feature.Y) * scale / factor,
                        Gx = cos * feature.Gx - sin * feature.Gy,
                        Gy = sin * feature.Gx + cos * feature.Gy
                    };
                }
                cached = new PyramidTransform
                {
                    Features = features,
                    Ux = cos * mRegion.Width * scale / 2,
                    Uy = sin * mRegion.Width * scale / 2,
                    Vx = -sin * mRegion.Height * scale / 2,
                    Vy = cos * mRegion.Height * scale / 2
                };
                cached.ExtentX = Math.Abs(cached.Ux) + Math.Abs(cached.Vx);
                cached.ExtentY = Math.Abs(cached.Uy) + Math.Abs(cached.Vy);
                PopulateFeatureBounds(cached, mLevels[0], cos, sin, scale);
                while (mCache.Count >= PyramidPoseCacheLimit) mCache.Remove(mOrder.Dequeue());
                mCache.Add(key, cached); mOrder.Enqueue(key);
                return cached;
            }
        }

        private sealed class PyramidGeometry
        {
            public int ImageWidth, ImageHeight;
            public double SearchX, SearchY, SearchHalfWidth, SearchHalfHeight, SearchCos, SearchSin;

            public bool Fits(double x, double y, PyramidTransform transform, double tolerance = 0)
            {
                return GetRejectionReason(x, y, transform, tolerance) == null;
            }

            public string GetRejectionReason(double x, double y, PyramidTransform transform, double tolerance = 0)
            {
                if (!Finite(x) || !Finite(y) || !Finite(transform.MinFeatureX) || !Finite(transform.MaxFeatureX)
                    || !Finite(transform.MinFeatureY) || !Finite(transform.MaxFeatureY)
                    || x + transform.MinFeatureX < -0.501 - tolerance || y + transform.MinFeatureY < -0.501 - tolerance
                    || x + transform.MaxFeatureX > ImageWidth - 0.499 + tolerance || y + transform.MaxFeatureY > ImageHeight - 0.499 + tolerance)
                    return "영상 경계";
                if (!ReferenceEquals(transform.FeatureBoundsGeometry, this))
                {
                    double minX = double.PositiveInfinity, maxX = double.NegativeInfinity;
                    double minY = double.PositiveInfinity, maxY = double.NegativeInfinity;
                    foreach (PyramidBoundaryPoint point in transform.BoundaryFeatures)
                    {
                        double projectedX = SearchCos * point.X + SearchSin * point.Y;
                        double projectedY = -SearchSin * point.X + SearchCos * point.Y;
                        minX = Math.Min(minX, projectedX); maxX = Math.Max(maxX, projectedX);
                        minY = Math.Min(minY, projectedY); maxY = Math.Max(maxY, projectedY);
                    }
                    transform.MinSearchFeatureX = minX; transform.MaxSearchFeatureX = maxX;
                    transform.MinSearchFeatureY = minY; transform.MaxSearchFeatureY = maxY;
                    transform.FeatureBoundsGeometry = this;
                }
                double dx = x - SearchX, dy = y - SearchY;
                double localX = SearchCos * dx + SearchSin * dy;
                double localY = -SearchSin * dx + SearchCos * dy;
                if (!Finite(localX) || !Finite(localY) || !Finite(transform.MinSearchFeatureX) || !Finite(transform.MaxSearchFeatureX)
                    || !Finite(transform.MinSearchFeatureY) || !Finite(transform.MaxSearchFeatureY)
                    || localX + transform.MinSearchFeatureX < -SearchHalfWidth - 0.001 - tolerance
                    || localX + transform.MaxSearchFeatureX > SearchHalfWidth + 0.001 + tolerance
                    || localY + transform.MinSearchFeatureY < -SearchHalfHeight - 0.001 - tolerance
                    || localY + transform.MaxSearchFeatureY > SearchHalfHeight + 0.001 + tolerance)
                    return "검색 영역 경계";
                return null;
            }
        }

        private sealed class PyramidTile
        {
            public Rect Bounds;
            public GradientMap Map;
            public long Use;
            public long GridKey = -1;
            public LinkedListNode<PyramidTile> CacheNode;
        }

        /// <summary>
        /// 최초 축소 단계에서만 전체 기울기 영상을 만듭니다. 세부 단계는 여백을 둔 후보 영역만 처리하고,
        /// 후보가 크면 특징점 주변의 작은 격자 타일을 좌표별로 찾아 재사용합니다.
        /// 격자 타일에는 창 개수 제한을 적용하지 않고 전체 보관 픽셀 수로 메모리를 제한합니다.
        /// </summary>
        private sealed partial class PyramidGradientSource : IDisposable
        {
            private readonly Mat mGray;
            private readonly Action mBudget;
            private readonly ModelFinderGradientTiming mTiming;
            private readonly long mPixelBudget;
            private readonly List<PyramidTile> mWindows = new List<PyramidTile>();
            private readonly Dictionary<long, PyramidTile> mGridTiles = new Dictionary<long, PyramidTile>();
            private readonly LinkedList<PyramidTile> mCacheOrder = new LinkedList<PyramidTile>();
            private readonly HashSet<long> mEstimatedTileKeys = new HashSet<long>();
            private readonly PyramidTile mGlobal;
            private GradientWorkspace mWorkspace;
            private PyramidTile mLast;
            private long mPixels, mUse;
            public int Width { get { return mGray.Width; } }
            public int Height { get { return mGray.Height; } }

            public PyramidGradientSource(Mat gray, bool fullMap, Action budget, ModelFinderGradientTiming timing,
                long pixelBudget = PyramidGradientPixelBudget)
            {
                mGray = gray; mBudget = budget; mTiming = timing;
                mPixelBudget = pixelBudget;
                mTiming.GridTileSize = fullMap ? 0 : PyramidGridTileSize;
                mTiming.CachePixelBudget = fullMap ? 0 : mPixelBudget;
                if (fullMap)
                {
                    budget();
                    long started = Stopwatch.GetTimestamp();
                    bool completed = false;
                    try
                    {
                        mGlobal = new PyramidTile { Bounds = new Rect(0, 0, gray.Width, gray.Height), Map = CreateGradientMap(gray) };
                        completed = true;
                    }
                    finally { mTiming.RecordBuild(started, completed, gray.Width, gray.Height); }
                    budget();
                }
            }

            public PyramidTile PrepareWindow(double centerX, double centerY, double halfWidth, double halfHeight)
            {
                if (mGlobal != null) { mTiming.CacheHits++; return mGlobal; }
                Rect requested = PreparedWindowBounds(centerX, centerY, halfWidth, halfHeight);
                if (requested.Width <= 0 || requested.Height <= 0 || RectanglePixels(requested) > PyramidMaximumWindowPixels) return null;
                return GetWindow(requested, true);
            }

            private Rect PreparedWindowBounds(double centerX, double centerY, double halfWidth, double halfHeight)
            {
                // 가장 가까운 픽셀 반올림과 점수 계산의 3x3 이웃까지 포함한 후 필터 여백을 추가합니다.
                return ClippedRectangle(centerX - halfWidth - 2 - PyramidGradientPadding,
                    centerY - halfHeight - 2 - PyramidGradientPadding,
                    centerX + halfWidth + 3 + PyramidGradientPadding,
                    centerY + halfHeight + 3 + PyramidGradientPadding, Width, Height);
            }

            public PyramidTile PrepareAdaptiveWindow(double centerX, double centerY, double halfWidth, double halfHeight,
                PyramidFeature[] features, PyramidFeatureMotion motion)
            {
                if (mGlobal != null) { mTiming.CacheHits++; return mGlobal; }
                Rect requested = PreparedWindowBounds(centerX, centerY, halfWidth, halfHeight);
                long windowPixels = RectanglePixels(requested);
                if (windowPixels == 0) return null;
                PyramidTile cached = FindWindow(requested);
                if (cached != null)
                {
                    mTiming.ReusedWindowSelections++;
                    return cached;
                }
                if (windowPixels > PyramidMaximumWindowPixels)
                {
                    mTiming.SparseTileSelections++;
                    mTiming.ForcedSparseTileSelections++;
                    return null;
                }

                // 비용 비교와 실제 생성에 같은 병합 결과를 사용하고 추정 중에는 캐시를 변경하지 않습니다.
                Rect bounds = MergedWindowBounds(requested);
                windowPixels = RectanglePixels(bounds);
                // 특징별 실제 탐색 범위의 타일을 한 번씩 세고 기존 격자·큰 창 재사용까지 반영합니다.
                long sparsePixels, buildPixels, reusedTiles;
                if (PreferFeatureTiles(centerX, centerY, features, motion, windowPixels,
                    out sparsePixels, out buildPixels, out reusedTiles))
                {
                    mTiming.SparseTileSelections++;
                    mTiming.SparseEstimatedPixels += sparsePixels;
                    mTiming.WindowEstimatedPixels += windowPixels;
                    mTiming.SparseEstimatedBuildPixels += buildPixels;
                    mTiming.SparseEstimatedReusedTiles += reusedTiles;
                    return null;
                }
                mTiming.DenseWindowSelections++;
                return CreateWindow(bounds);
            }

            private bool PreferFeatureTiles(double centerX, double centerY, PyramidFeature[] features, PyramidFeatureMotion motion,
                long windowPixels, out long sparsePixels, out long buildPixels, out long reusedTiles)
            {
                sparsePixels = 0; buildPixels = 0; reusedTiles = 0;
                // 작은 창에서는 비용 추정 자체를 생략합니다.
                if (windowPixels <= 4L * (PyramidGridTileSize + 8) * (PyramidGridTileSize + 8)
                    || features == null || features.Length == 0) return false;
                mEstimatedTileKeys.Clear();
                int uncachedTiles = 0;
                int padding = PyramidGradientPadding + 1;
                for (int i = 0; i < features.Length; i++)
                {
                    if ((i & 31) == 0) mBudget();
                    double featureMinX, featureMinY, featureMaxX, featureMaxY;
                    motion.GetBounds(features[i], out featureMinX, out featureMinY, out featureMaxX, out featureMaxY);
                    // 가장 가까운 픽셀로 반올림되는 범위를 포함합니다. 이웃·필터 여백은 타일 경계에 따로 확보합니다.
                    int minX = (int)Math.Max(0, Math.Min(Width - 1, Math.Floor(centerX + featureMinX - 0.5)));
                    int minY = (int)Math.Max(0, Math.Min(Height - 1, Math.Floor(centerY + featureMinY - 0.5)));
                    int maxX = (int)Math.Max(0, Math.Min(Width - 1, Math.Ceiling(centerX + featureMaxX + 0.5)));
                    int maxY = (int)Math.Max(0, Math.Min(Height - 1, Math.Ceiling(centerY + featureMaxY + 0.5)));
                    for (int top = minY / PyramidGridTileSize * PyramidGridTileSize; top <= maxY; top += PyramidGridTileSize)
                    for (int left = minX / PyramidGridTileSize * PyramidGridTileSize; left <= maxX; left += PyramidGridTileSize)
                    {
                        long key = ((long)top << 32) | (uint)left;
                        if (!mEstimatedTileKeys.Add(key)) continue;
                        // 추정용 메모리와 반복 횟수를 제한하고 넓게 퍼진 경우에는 기존 창 경로로 돌아갑니다.
                        if (mEstimatedTileKeys.Count > 1024) return false;
                        Rect bounds = ClippedRectangle(left - padding, top - padding,
                            left + PyramidGridTileSize + padding, top + PyramidGridTileSize + padding, Width, Height);
                        long pixels = RectanglePixels(bounds);
                        sparsePixels += pixels;
                        // 실제 요청과 같은 순서로 재사용 가능 여부만 조회하여 사용 순서·적중 통계는 유지합니다.
                        if (mGridTiles.ContainsKey(key) || PeekWindow(bounds) != null) reusedTiles++;
                        else { buildPixels += pixels; uncachedTiles++; }
                        long estimatedCost = buildPixels + (long)uncachedTiles * PyramidTileDispatchPixelAllowance
                            + mEstimatedTileKeys.Count * 64L;
                        if (estimatedCost * 4 >= windowPixels * 3) return false;
                    }
                }
                return mEstimatedTileKeys.Count > 0;
            }

            public PyramidTile GetSampleTile(int x, int y)
            {
                if (mGlobal != null) { mTiming.CacheHits++; return mGlobal; }
                x = Math.Max(0, Math.Min(Width - 1, x)); y = Math.Max(0, Math.Min(Height - 1, y));
                int left = x / PyramidGridTileSize * PyramidGridTileSize;
                int top = y / PyramidGridTileSize * PyramidGridTileSize;
                long key = ((long)top << 32) | (uint)left;
                PyramidTile tile;
                // 특징 순서가 영상 전체에 흩어져 있어도 좌표로 곧바로 기존 타일을 찾습니다.
                if (mGridTiles.TryGetValue(key, out tile)) return ReuseTile(tile);
                int padding = PyramidGradientPadding + 1;
                Rect requested = ClippedRectangle(left - padding, top - padding,
                    left + PyramidGridTileSize + padding, top + PyramidGridTileSize + padding, Width, Height);
                tile = FindWindow(requested);
                if (tile != null) return tile;
                return CreateTile(requested, key);
            }

            private PyramidTile FindWindow(Rect requested)
            {
                PyramidTile tile = PeekWindow(requested);
                return tile == null ? null : ReuseTile(tile);
            }

            private PyramidTile PeekWindow(Rect requested)
            {
                // 추정만 할 때는 캐시의 사용 순서와 재사용 횟수를 변경하지 않습니다.
                if (mLast != null && RectangleContains(mLast.Bounds, requested)) return mLast;
                // 큰 후보 창만 순회하며 수천 개의 작은 격자 타일은 검색하지 않습니다.
                foreach (PyramidTile tile in mWindows)
                    if (RectangleContains(tile.Bounds, requested)) return tile;
                return null;
            }

            private PyramidTile ReuseTile(PyramidTile tile)
            {
                tile.Use = ++mUse;
                // 같은 타일의 이웃 특징을 연속 채점할 때는 사용 순서를 다시 연결하지 않습니다.
                if (!ReferenceEquals(mCacheOrder.Last, tile.CacheNode))
                {
                    mCacheOrder.Remove(tile.CacheNode);
                    mCacheOrder.AddLast(tile.CacheNode);
                }
                mLast = tile;
                mTiming.CacheHits++;
                return tile;
            }

            private PyramidTile GetWindow(Rect requested, bool merge)
            {
                PyramidTile cached = FindWindow(requested);
                if (cached != null) return cached;
                return CreateWindow(merge ? MergedWindowBounds(requested) : requested);
            }

            private Rect MergedWindowBounds(Rect requested)
            {
                Rect bounds = requested;
                long requestedPixels = RectanglePixels(requested);
                // 많이 겹치는 후보 창은 크기 상한 안에서 합쳐서 재사용합니다.
                foreach (PyramidTile tile in mWindows)
                {
                    long overlap = RectangleIntersectionPixels(bounds, tile.Bounds);
                    if (overlap * 2 < Math.Min(RectanglePixels(bounds), RectanglePixels(tile.Bounds))) continue;
                    Rect union = RectangleUnion(bounds, tile.Bounds);
                    long unionPixels = RectanglePixels(union);
                    if (unionPixels <= PyramidMaximumWindowPixels && unionPixels <= requestedPixels * 2) bounds = union;
                }
                return bounds;
            }

            private PyramidTile CreateWindow(Rect bounds)
            {
                for (int i = mWindows.Count - 1; i >= 0; i--)
                    if (RectangleContains(bounds, mWindows[i].Bounds)) RemoveTile(mWindows[i], false);
                // 큰 창의 선형 검색 길이만 제한하며 작은 격자 타일의 재사용을 막지 않습니다.
                if (mWindows.Count >= 64)
                {
                    PyramidTile oldest = mWindows[0];
                    foreach (PyramidTile tile in mWindows) if (tile.Use < oldest.Use) oldest = tile;
                    RemoveTile(oldest, true);
                }
                return CreateTile(bounds, -1);
            }

            private PyramidTile CreateTile(Rect bounds, long gridKey)
            {
                long pixels = RectanglePixels(bounds);
                // 보관량 상한은 유지하되 가장 오래 사용하지 않은 영역만 제거합니다.
                while (mCacheOrder.Count > 0 && mPixels + pixels > mPixelBudget)
                    RemoveTile(mCacheOrder.First.Value, true);
                mBudget();
                GradientMap map;
                long buildStarted = Stopwatch.GetTimestamp();
                bool buildCompleted = false;
                try
                {
                    // 필터 출력용 Mat은 단계 안에서 재사용하고 캐시에 저장할 두 배열만 독립적으로 만듭니다.
                    if (mWorkspace == null) mWorkspace = new GradientWorkspace();
                    using (Mat crop = new Mat(mGray, bounds)) map = CreateGradientMap(crop, mWorkspace);
                    buildCompleted = true;
                }
                finally { mTiming.RecordBuild(buildStarted, buildCompleted, bounds.Width, bounds.Height); }
                mBudget();
                return CachePreparedTile(bounds, gridKey, map);
            }

            private PyramidTile CachePreparedTile(Rect bounds, long gridKey, GradientMap map)
            {
                var created = new PyramidTile { Bounds = bounds, Map = map, Use = ++mUse, GridKey = gridKey };
                created.CacheNode = mCacheOrder.AddLast(created);
                if (gridKey < 0) mWindows.Add(created);
                else mGridTiles.Add(gridKey, created);
                mPixels += RectanglePixels(bounds); mLast = created;
                mTiming.PeakCachePixels = Math.Max(mTiming.PeakCachePixels, mPixels);
                mTiming.PeakCacheTiles = Math.Max(mTiming.PeakCacheTiles, mCacheOrder.Count);
                return created;
            }

            private void RemoveTile(PyramidTile tile, bool eviction)
            {
                if (ReferenceEquals(mLast, tile)) mLast = null;
                if (tile.GridKey < 0) mWindows.Remove(tile);
                else mGridTiles.Remove(tile.GridKey);
                mCacheOrder.Remove(tile.CacheNode); tile.CacheNode = null;
                mPixels -= RectanglePixels(tile.Bounds);
                if (eviction) mTiming.CacheEvictions++;
                tile.Map = null;
            }

            public void Dispose()
            {
                foreach (PyramidTile tile in mCacheOrder) { tile.Map = null; tile.CacheNode = null; }
                mCacheOrder.Clear(); mWindows.Clear(); mGridTiles.Clear(); mLast = null; mPixels = 0;
                mEstimatedTileKeys.Clear();
                mGradientBatchKeys.Clear(); mGradientBatchOrder.Clear(); mGradientBatchGroup.Clear();
                mWorkspace?.Dispose(); mWorkspace = null;
                if (mGlobal != null) mGlobal.Map = null;
            }
        }

        private sealed class PyramidCandidatePool
        {
            private readonly List<PyramidPose> mItems = new List<PyramidPose>();
            private readonly int mLimit;
            private readonly double mDistanceSquared, mAngleTolerance, mScaleTolerance;
            private readonly ModelFinderCandidateDiagnostics mDiagnostics;
            private int mWorst;
            public bool IsFull { get { return mItems.Count >= mLimit; } }
            public double MinimumScore { get { return mItems.Count < mLimit ? 0 : mItems[mWorst].Score; } }

            public PyramidCandidatePool(int limit, double distance, double angleTolerance, double scaleTolerance,
                ModelFinderCandidateDiagnostics diagnostics)
            {
                mLimit = limit; mDistanceSquared = distance * distance;
                mAngleTolerance = angleTolerance; mScaleTolerance = scaleTolerance;
                mDiagnostics = diagnostics;
            }

            public void Add(PyramidPose pose)
            {
                // 보관함이 찼고 최저 점수도 넘지 못하면 어떤 근접 후보나 전역 후보도 교체할 수 없습니다.
                // 같은 후보 선택 결과를 유지하면서 목록 전체를 순회하는 비용을 없앱니다.
                if (IsFull && pose.Score <= mItems[mWorst].Score)
                {
                    Reject(CandidateRejection.CandidateScoreBound, pose);
                    return;
                }
                int groupCount = 0, groupWorst = -1;
                for (int i = 0; i < mItems.Count; i++)
                {
                    PyramidPose other = mItems[i];
                    double dx = other.X - pose.X, dy = other.Y - pose.Y;
                    if (dx * dx + dy * dy > mDistanceSquared) continue;
                    if (AngleDistance(other.Angle, pose.Angle) <= mAngleTolerance && Math.Abs(other.Scale - pose.Scale) <= mScaleTolerance)
                    {
                        if (pose.Score > other.Score)
                        {
                            Reject(CandidateRejection.NearbyCandidate, other);
                            mItems[i] = pose; UpdateWorst();
                        }
                        else Reject(CandidateRejection.NearbyCandidate, pose);
                        return;
                    }
                    groupCount++;
                    if (groupWorst < 0 || other.Score < mItems[groupWorst].Score) groupWorst = i;
                }
                // 같은 중심 부근에서도 서로 다른 자세 후보를 최대 세 개 유지합니다.
                if (groupCount >= 3)
                {
                    if (pose.Score > mItems[groupWorst].Score)
                    {
                        Reject(CandidateRejection.NearbyCandidate, mItems[groupWorst]);
                        mItems[groupWorst] = pose; UpdateWorst();
                    }
                    else Reject(CandidateRejection.NearbyCandidate, pose);
                    return;
                }
                if (mItems.Count < mLimit) { mItems.Add(pose); UpdateWorst(); return; }
                if (pose.Score > mItems[mWorst].Score)
                {
                    Reject(CandidateRejection.CandidateCapacity, mItems[mWorst]);
                    mItems[mWorst] = pose; UpdateWorst();
                }
                else Reject(CandidateRejection.CandidateCapacity, pose);
            }

            private void Reject(CandidateRejection reason, PyramidPose pose)
            {
                mDiagnostics.Reject(reason, pose.X, pose.Y, pose.Angle, pose.Scale, pose.Score);
            }

            private void UpdateWorst()
            {
                mWorst = 0;
                for (int i = 1; i < mItems.Count; i++) if (mItems[i].Score < mItems[mWorst].Score) mWorst = i;
            }
            public List<PyramidPose> Ordered() { return mItems.OrderByDescending(pose => pose.Score).ToList(); }
        }

        private sealed class PyramidStage
        {
            public int Level, Left, Top;
            public double Factor;
            public PyramidGeometry Geometry;
            public PyramidTransformCache Transforms;
            public PyramidGradientSource Gradients;
            public Mat Gray;
            public CudaRefinementRun GpuRefinement;
            public bool LastOperationUsedGpu;
            public double FinalAngleStep, FinalScaleStep;
            public Action Budget;
            public cModelFinderRunResult Result;
            public List<ModelFinderCandidateDiagnostics> DiagnosticStages;
            public ModelFinderCandidateDiagnostics Diagnostics;
        }

        private cModelFinderRunResult DetectPyramid(Bitmap image, cModelFinderSearchParameters parameters, CancellationToken cancellationToken)
        {
            Stopwatch watch = Stopwatch.StartNew();
            var timings = new ModelFinderTimingRecorder();
            long lockStarted = Stopwatch.GetTimestamp();
            var result = new cModelFinderRunResult { GpuRequested = parameters != null && parameters.UseGpu };
            var diagnosticStages = new List<ModelFinderCandidateDiagnostics>();
            var pyramid = new List<Mat>();
            CudaRefinementRun refinementGpu = null;
            Rect? summaryRoi = null;
            int summaryStartLevel = -1, summaryInitialCandidates = -1, summaryFinalCandidates = -1;
            bool compareCpuGpuScores = parameters != null && parameters.CompareCpuGpuScores;
            lock (mSync)
            {
                timings.AddSince("검색 잠금 대기", lockStarted, string.Empty);
                string outcome = "오류";
                ModelFinderTimingScope preparation = timings.Measure("검색 입력 변환·영역 준비", "완료 전");
                try
                {
                    ThrowIfDisposed();
                    if (mModel == null) throw new InvalidOperationException("모델을 먼저 학습하십시오.");
                    if (image == null) throw new ArgumentException("검색 이미지가 없습니다.");
                    ValidateSearch(parameters);
                    cModelFinderSearchParameters p = CopySearch(parameters);
                    Action budget = () => CheckBudget(watch, p.TimeoutMs, cancellationToken);
                    budget();
                    if (p.UseGpu) refinementGpu = new CudaRefinementRun(this, result, timings, budget);
                    cModelFinderRegion region = p.SearchRegion ?? new cModelFinderRegion
                    { CenterX = (image.Width - 1) / 2.0, CenterY = (image.Height - 1) / 2.0, Width = image.Width, Height = image.Height };
                    ValidateRegion(region);
                    PointF[] corners = Corners(region.CenterX, region.CenterY, region.Width, region.Height, region.Angle);
                    Rect roi = ClippedRectangle(corners.Min(point => point.X), corners.Min(point => point.Y),
                        corners.Max(point => point.X) + 1, corners.Max(point => point.Y) + 1, image.Width, image.Height);
                    if (roi.Width <= 0 || roi.Height <= 0) throw new ArgumentException("검색 영역이 이미지와 겹치지 않습니다.");
                    int highest = mModel.Levels.Count - 1;
                    double shortSide = Math.Min(mModel.Parameters.TrainRegion.Width, mModel.Parameters.TrainRegion.Height);
                    while (highest > 0 && (shortSide * p.MinScale / Math.Pow(2, highest) < 8
                        || Math.Ceiling(roi.Width / Math.Pow(2, highest)) < 5 || Math.Ceiling(roi.Height / Math.Pow(2, highest)) < 5)) highest--;
                    summaryRoi = roi; summaryStartLevel = highest;
                    // 검색 영역의 픽셀만 회색조로 변환하고 피라미드 원본으로 직접 소유합니다.
                    pyramid.Add(ToGray(image, roi));
                    preparation.Details = TimingText("입력={0}x{1}; 검색 영역={2}x{3}; 시작 위치=({4},{5}); 레벨=0; 축소=1/1; 검색 시작 레벨={6}; 변환=검색 영역만; 입력 형식={7}",
                        image.Width, image.Height, roi.Width, roi.Height, roi.X, roi.Y, highest, image.PixelFormat);
                    preparation.Details += TimingText("; 합격 점수={0:0.####}; 반환 개수 제한={1}; 경계 기준=학습 특징; 중복 기준=특징 경계상자",
                        p.MinScore, p.FindAllMatches ? "없음" : p.MaxCount.ToString());
                    preparation.Dispose(); preparation = null;
                    for (int level = 1; level <= highest; level++)
                    {
                        budget();
                        using (ModelFinderTimingScope pyramidTiming = timings.Measure("검색 회색조 피라미드",
                            TimingText("레벨={0}; 축소=1/{1:0.####}; 축소 완료 전", level, Math.Pow(2, level))))
                        {
                            Mat smaller = new Mat();
                            try { Cv2.PyrDown(pyramid[level - 1], smaller); }
                            catch { smaller.Dispose(); throw; }
                            pyramid.Add(smaller);
                            pyramidTiming.Details = TimingText("레벨={0}; 축소=1/{1:0.####}; 입력={2}x{3}; 출력={4}x{5}",
                                level, Math.Pow(2, level), pyramid[level - 1].Width, pyramid[level - 1].Height, smaller.Width, smaller.Height);
                        }
                    }
                    budget();
                    double searchAngle = region.Angle * Math.PI / 180.0;
                    var geometry = new PyramidGeometry
                    {
                        ImageWidth = image.Width, ImageHeight = image.Height, SearchX = region.CenterX, SearchY = region.CenterY,
                        SearchHalfWidth = region.Width / 2, SearchHalfHeight = region.Height / 2,
                        SearchCos = Math.Cos(searchAngle), SearchSin = Math.Sin(searchAngle)
                    };
                    var transforms = new PyramidTransformCache(mModel);
                    List<PyramidPose> candidates;
                    sModelFinderResult[] accepted = new sModelFinderResult[0];
                    var coarseStatistics = new ModelFinderGradientTiming();
                    PyramidGradientSource coarse = null;
                    try
                    {
                        using (ModelFinderTimingScope gradientTiming = timings.Measure("검색 초기 기울기 생성",
                            TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}", highest, Math.Pow(2, highest), pyramid[highest].Width, pyramid[highest].Height)))
                            coarse = new PyramidGradientSource(pyramid[highest], true, budget, coarseStatistics);
                        var stage = new PyramidStage { Level = highest, Factor = Math.Pow(2, highest), Left = roi.X, Top = roi.Y,
                            Geometry = geometry, Transforms = transforms, Gradients = coarse, Budget = budget,
                            Gray = pyramid[highest], GpuRefinement = refinementGpu,
                            Result = result, DiagnosticStages = diagnosticStages,
                            Diagnostics = new ModelFinderCandidateDiagnostics("초기 후보", highest) };
                        diagnosticStages.Add(stage.Diagnostics);
                        using (ModelFinderTimingScope searchTiming = timings.Measure("검색 초기 후보 탐색",
                            TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}; 입력=전체 검색 위치; 출력 후보=미완료", highest, stage.Factor, coarse.Width, coarse.Height)))
                        {
                            candidates = PyramidCoarseSearch(stage, p, timings);
                            summaryInitialCandidates = candidates.Count; summaryFinalCandidates = candidates.Count;
                            searchTiming.Details = TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}; 입력=전체 검색 위치; 출력 후보={4}; 제안 특징 상한={5}; 전체 특징={6}",
                                highest, stage.Factor, coarse.Width, coarse.Height, candidates.Count, PyramidProposalFeatureCount, mModel.Levels[highest].Length);
                        }
                        if (highest == 0 && candidates.Count > 0)
                        {
                            candidates = PyramidTimedRefine(candidates, stage, p, p.AngleStep / 2, p.ScaleStep / 2, 0.5, true, timings);
                            summaryFinalCandidates = candidates.Count;
                            accepted = PyramidTimedCollect(candidates, stage, p, timings);
                        }
                    }
                    finally
                    {
                        coarse?.Dispose();
                        coarseStatistics.Append(timings, highest, Math.Pow(2, highest), pyramid[highest].Width, pyramid[highest].Height,
                            highest == 0 ? "초기 기울기·초기 탐색·원본 정밀화·추가 미세 정밀화·최종 판정" : "초기 기울기·초기 탐색");
                    }
                    int pass = 0;
                    for (int level = highest - 1; level >= 0 && candidates.Count > 0; level--)
                    {
                        budget(); pass++;
                        var localStatistics = new ModelFinderGradientTiming();
                        try
                        {
                            using (var local = new PyramidGradientSource(pyramid[level], false, budget, localStatistics,
                                level == 0 ? PyramidOriginalGradientPixelBudget : PyramidGradientPixelBudget))
                            {
                                var stage = new PyramidStage { Level = level, Factor = Math.Pow(2, level), Left = roi.X, Top = roi.Y,
                                    Geometry = geometry, Transforms = transforms, Gradients = local, Budget = budget,
                                    Gray = pyramid[level], GpuRefinement = refinementGpu,
                                    Result = result, DiagnosticStages = diagnosticStages };
                                candidates = PyramidTimedRefine(candidates, stage, p, p.AngleStep / Math.Pow(2, pass),
                                    p.ScaleStep / Math.Pow(2, pass), stage.Factor, false, timings);
                                summaryFinalCandidates = candidates.Count;
                                if (level == 0 && candidates.Count > 0)
                                {
                                    candidates = PyramidTimedRefine(candidates, stage, p, p.AngleStep / Math.Pow(2, pass + 1),
                                        p.ScaleStep / Math.Pow(2, pass + 1), 0.5, true, timings);
                                    summaryFinalCandidates = candidates.Count;
                                    accepted = PyramidTimedCollect(candidates, stage, p, timings);
                                }
                            }
                        }
                        finally
                        {
                            localStatistics.Append(timings, level, Math.Pow(2, level), pyramid[level].Width, pyramid[level].Height,
                                level == 0 ? "후보 정밀화·원본 세부 정밀화·추가 미세 정밀화·최종 판정" : "후보 정밀화");
                        }
                    }
                    budget();
                    result.Matches = accepted;
                    result.Message = accepted.Length == 0 ? "일치하는 모델을 찾지 못했습니다." : "Succeed";
                    outcome = accepted.Length == 0 ? "미검출" : "성공";
                }
                catch (SearchExpiredException) { outcome = "시간 초과"; result.TimedOut = true; result.Message = "모델 검색 제한 시간을 초과했습니다."; }
                catch (OperationCanceledException) { outcome = "취소"; result.Cancelled = true; result.Message = "모델 검색을 취소했습니다."; }
                catch (Exception error) { outcome = "오류: " + error.Message; result.Message = error.Message; }
                finally
                {
                    preparation?.Dispose();
                    refinementGpu?.Dispose();
                    foreach (Mat level in pyramid) level.Dispose();
                    foreach (ModelFinderCandidateDiagnostics diagnostics in diagnosticStages)
                        if (diagnostics.CapacityReached) result.CandidateLimitReached = true;
                    watch.Stop(); result.ElapsedMilliseconds = SafeTimingMilliseconds(watch.Elapsed.TotalMilliseconds);
                    // 좌표 표본의 문자열 조립은 검색 시간에서 제외하며 원인별 개수와 함께 기록합니다.
                    foreach (ModelFinderCandidateDiagnostics diagnostics in diagnosticStages) diagnostics.Append(timings);
                    AppendSearchSummary(timings, image, summaryRoi, summaryStartLevel, summaryInitialCandidates,
                        summaryFinalCandidates, result, compareCpuGpuScores, refinementGpu, result.ElapsedMilliseconds);
                    result.Timings = timings.Finish("검색 전체", result.ElapsedMilliseconds,
                        TimingText("상태={0}; 반환 결과={1}; 생성 피라미드 수={2}; 확인 합격={3}; 반환 개수 제한 발생={4}; 후보 상한 발생={5}; GPU 요청={6}; GPU 사용={7}; GPU 장치={8}; CPU 전환 사유={9}; 실제 처리 범위={10}",
                            outcome, result.Matches.Length, pyramid.Count, result.QualifiedMatchCount, result.ResultLimitReached, result.CandidateLimitReached,
                            result.GpuRequested, result.GpuUsed,
                            string.IsNullOrEmpty(result.GpuDeviceName) ? "없음" : result.GpuDeviceName,
                            string.IsNullOrEmpty(result.GpuFallbackReason) ? "없음" : result.GpuFallbackReason,
                            PyramidGpuExecutionScope(result)));
                }
            }
            return result;
        }

        private List<PyramidPose> PyramidTimedRefine(List<PyramidPose> candidates, PyramidStage stage, cModelFinderSearchParameters parameters,
            double angleStep, double scaleStep, double positionStep, bool finalPass, ModelFinderTimingRecorder timings)
        {
            if (finalPass) { stage.FinalAngleStep = angleStep; stage.FinalScaleStep = scaleStep; }
            int inputCount = candidates.Count;
            stage.Diagnostics = new ModelFinderCandidateDiagnostics(finalPass ? "원본 세부 정밀화" : "후보 정밀화", stage.Level);
            stage.DiagnosticStages.Add(stage.Diagnostics);
            using (ModelFinderTimingScope measured = timings.Measure(finalPass ? "검색 원본 세부 정밀화" : "검색 단계별 후보 정밀화",
                TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}; 입력 후보={4}; 출력 후보=미완료", stage.Level, stage.Factor, stage.Gradients.Width, stage.Gradients.Height, inputCount)))
            {
                List<PyramidPose> refined = PyramidRefineStage(candidates, stage, parameters, angleStep, scaleStep, positionStep, finalPass);
                measured.Details = TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}; 입력 후보={4}; 출력 후보={5}; 위치 간격={6:0.####}; 각도 간격={7:0.####}; 배율 간격={8:0.####}",
                    stage.Level, stage.Factor, stage.Gradients.Width, stage.Gradients.Height, inputCount, refined.Count, positionStep, angleStep, scaleStep);
                measured.Details += "; 채점=" + (stage.LastOperationUsedGpu ? "GPU" : "CPU");
                return refined;
            }
        }

        private sModelFinderResult[] PyramidTimedCollect(List<PyramidPose> candidates, PyramidStage stage, cModelFinderSearchParameters parameters,
            ModelFinderTimingRecorder timings)
        {
            // 이전 단계 점수는 탐색용 특징 기준입니다. 미세 정밀화가 최종 특징으로 기준 자세부터 다시 채점합니다.
            stage.Transforms = new PyramidTransformCache(mModel, true);
            candidates = PyramidTimedMicroRefine(candidates, stage, parameters, timings);
            stage.Diagnostics = new ModelFinderCandidateDiagnostics("최종 판정", stage.Level);
            stage.DiagnosticStages.Add(stage.Diagnostics);
            using (ModelFinderTimingScope measured = timings.Measure("검색 최종 채점·중복 제거·결과 생성",
                TimingText("레벨=0; 축소=1/1; 영상={0}x{1}; 입력 후보={2}; 출력 결과=미완료", stage.Gradients.Width, stage.Gradients.Height, candidates.Count)))
            {
                // 미세 조정으로 점수가 바뀌었으므로 높은 새 점수부터 중복을 판정하며 동점 순서는 보존합니다.
                candidates = candidates.OrderByDescending(candidate => candidate.Score).ToList();
                sModelFinderResult[] matches = PyramidCollectMatches(candidates, stage, parameters);
                AppendReferenceScoreComparison(stage, candidates, matches, timings, parameters.CompareCpuGpuScores);
                measured.Details = TimingText("레벨=0; 축소=1/1; 영상={0}x{1}; 입력 후보={2}; 출력 결과={3}; 합격 점수={4:0.####}; 확인 합격={5}; 반환 개수 제한 발생={6}",
                    stage.Gradients.Width, stage.Gradients.Height, candidates.Count, matches.Length, parameters.MinScore,
                    stage.Result.QualifiedMatchCount, stage.Result.ResultLimitReached);
                measured.Details += "; 채점=" + (stage.LastOperationUsedGpu ? "GPU" : "CPU") + "; 경계·중복 제거·결과 변환=CPU";
                return matches;
            }
        }

        private struct CoarseBoundaryAxis
        {
            public double Image, LocalX, LocalY;
            public bool InsideImage;
        }

        private sealed class PyramidCoarseBoundaryWorkspace
        {
            private const long MaximumAxisElements = 8L * 1024 * 1024 / 32;
            private readonly PyramidStage mStage;
            private CoarseBoundaryAxis[] mX, mY;
            private PyramidTransform mTransform;
            private int mMinX, mMinY;
            private double mTolerance;
            private double mFeatureMinX, mFeatureMaxX, mFeatureMinY, mFeatureMaxY;
            private double mSearchMinX, mSearchMaxX, mSearchMinY, mSearchMaxY;
            private bool mPrepared, mSearchInvalid;

            public PyramidCoarseBoundaryWorkspace(PyramidStage stage) { mStage = stage; }

            public void Prepare(PyramidTransform transform, int minX, int maxX, int minY, int maxY, double tolerance)
            {
                mTransform = transform; mTolerance = tolerance;
                mPrepared = false; mSearchInvalid = true;
                long xCount = (long)maxX - minX + 1, yCount = (long)maxY - minY + 1;
                if (xCount <= 0 || yCount <= 0 || xCount + yCount > MaximumAxisElements
                    || !Finite(mStage.Factor) || !Finite(tolerance)
                    || !Finite(transform.MinFeatureX) || !Finite(transform.MaxFeatureX)
                    || !Finite(transform.MinFeatureY) || !Finite(transform.MaxFeatureY)) return;
            long retainedX = mX == null ? xCount : Math.Max(mX.Length, xCount);
            long retainedY = mY == null ? yCount : Math.Max(mY.Length, yCount);
            if (retainedX + retainedY > MaximumAxisElements)
            {
                mX = new CoarseBoundaryAxis[(int)xCount];
                mY = new CoarseBoundaryAxis[(int)yCount];
            }
            else
            {
                if (mX == null || mX.Length < xCount) mX = new CoarseBoundaryAxis[(int)xCount];
                if (mY == null || mY.Length < yCount) mY = new CoarseBoundaryAxis[(int)yCount];
            }
                mMinX = minX; mMinY = minY;
                PyramidGeometry geometry = mStage.Geometry;
                double imageLower = -0.501 - tolerance;
                double imageUpperX = geometry.ImageWidth - 0.499 + tolerance;
                double imageUpperY = geometry.ImageHeight - 0.499 + tolerance;
                int firstInsideX = -1, firstInsideY = -1;

                // 좌표를 누적 덧셈으로 이동시키지 않고 기존 곱셈·덧셈 순서로 축의 각 값을 계산합니다.
                for (int i = 0; i < (int)xCount; i++)
                {
                    if ((i & 1023) == 0) mStage.Budget();
                    double image = mStage.Left + (minX + i) * mStage.Factor;
                    double delta = image - geometry.SearchX;
                    bool inside = Finite(image) && !(image + transform.MinFeatureX < imageLower
                        || image + transform.MaxFeatureX > imageUpperX);
                    mX[i] = new CoarseBoundaryAxis { Image = image, LocalX = geometry.SearchCos * delta,
                        LocalY = -geometry.SearchSin * delta, InsideImage = inside };
                    if (inside && firstInsideX < 0) firstInsideX = i;
                }
                for (int i = 0; i < (int)yCount; i++)
                {
                    if ((i & 1023) == 0) mStage.Budget();
                    double image = mStage.Top + (minY + i) * mStage.Factor;
                    double delta = image - geometry.SearchY;
                    bool inside = Finite(image) && !(image + transform.MinFeatureY < imageLower
                        || image + transform.MaxFeatureY > imageUpperY);
                    mY[i] = new CoarseBoundaryAxis { Image = image, LocalX = geometry.SearchSin * delta,
                        LocalY = geometry.SearchCos * delta, InsideImage = inside };
                    if (inside && firstInsideY < 0) firstInsideY = i;
                }

                if (firstInsideX >= 0 && firstInsideY >= 0)
                {
                    // 원래 판정 함수를 통해 특징 투영 캐시를 준비하되 탈락 진단은 실제 열거 순서에서만 기록합니다.
                    geometry.GetRejectionReason(mX[firstInsideX].Image, mY[firstInsideY].Image, transform, tolerance);
                    if (!ReferenceEquals(transform.FeatureBoundsGeometry, geometry)) return;
                    mFeatureMinX = transform.MinSearchFeatureX; mFeatureMaxX = transform.MaxSearchFeatureX;
                    mFeatureMinY = transform.MinSearchFeatureY; mFeatureMaxY = transform.MaxSearchFeatureY;
                    mSearchInvalid = !Finite(mFeatureMinX) || !Finite(mFeatureMaxX)
                        || !Finite(mFeatureMinY) || !Finite(mFeatureMaxY);
                }
                mSearchMinX = -geometry.SearchHalfWidth - 0.001 - tolerance;
                mSearchMaxX = geometry.SearchHalfWidth + 0.001 + tolerance;
                mSearchMinY = -geometry.SearchHalfHeight - 0.001 - tolerance;
                mSearchMaxY = geometry.SearchHalfHeight + 0.001 + tolerance;
                mPrepared = true;
            }

            public bool Reject(int x, int y, double imageX, double imageY, double angle, double scale)
            {
                string reason = GetRejectionReason(x, y, imageX, imageY);
                if (reason == null) return false;
                mStage.Diagnostics.Reject(reason == "영상 경계" ? CandidateRejection.ImageBoundary : CandidateRejection.SearchBoundary,
                    imageX, imageY, angle, scale);
                return true;
            }

            private string GetRejectionReason(int x, int y, double imageX, double imageY)
            {
                if (!mPrepared) return mStage.Geometry.GetRejectionReason(imageX, imageY, mTransform, mTolerance);
                CoarseBoundaryAxis axisX = mX[x - mMinX], axisY = mY[y - mMinY];
                if (!axisX.InsideImage || !axisY.InsideImage) return "영상 경계";
                double localX = axisX.LocalX + axisY.LocalX;
                double localY = axisX.LocalY + axisY.LocalY;
                // 특징 오프셋을 비교식 반대편으로 옮기지 않아 기존 경계 부근의 실수 연산 순서를 보존합니다.
                if (!Finite(localX) || !Finite(localY) || mSearchInvalid
                    || localX + mFeatureMinX < mSearchMinX || localX + mFeatureMaxX > mSearchMaxX
                    || localY + mFeatureMinY < mSearchMinY || localY + mFeatureMaxY > mSearchMaxY)
                    return "검색 영역 경계";
                return null;
            }
        }

        private enum CoarseCpuPart
        {
            None, Preparation, Enumeration, GpuReplay, CpuOnly, CpuFallback, ResultOrdering
        }

        private sealed class CoarseCpuTiming : IDisposable
        {
            private readonly ModelFinderTimingRecorder mTimings;
            private readonly long[] mTicks = new long[7];
            private CoarseCpuPart mCurrent;
            private long mStarted;
            private bool mDisposed;
            public long PreparedPoses;
            public long GpuPositions, GpuBoundaryRejected, GpuBatches, GpuRejected;
            public long RecheckScores, RecheckRejected, RecheckPoolCalls;
            public long CpuPositions, CpuBoundaryRejected, CpuScores, CpuRejected, CpuPoolCalls;
            public long FallbackPositions, FallbackBoundaryRejected, FallbackBatches;
            public long FallbackScores, FallbackRejected, FallbackPoolCalls;

            public CoarseCpuTiming(ModelFinderTimingRecorder timings) { mTimings = timings; }

            public void SetPart(CoarseCpuPart part)
            {
                if (mCurrent == part) return;
                // 자세와 배치 경계에서만 시각을 읽습니다. 후보별 채점·진단에는 타이머를 넣지 않습니다.
                long now = Stopwatch.GetTimestamp();
                if (mCurrent != CoarseCpuPart.None) mTicks[(int)mCurrent] += Math.Max(0, now - mStarted);
                mCurrent = part; mStarted = now;
            }

            public void Dispose()
            {
                if (mDisposed) return;
                SetPart(CoarseCpuPart.None); mDisposed = true;
                const string included = "상위 초기 후보 탐색에 이미 포함됨(합산 제외); 초기 CPU 분리 구간끼리 중복 없음; GPU 초기화·전송·배치 호출 시간 제외; ";
                mTimings.AddMilliseconds("포함 하위 시간: 초기 CPU 자세·좌표 준비", TimingMilliseconds(mTicks[(int)CoarseCpuPart.Preparation]),
                    included + TimingText("완료 자세={0}; 포함=후보 보관함·배치 배열 준비, 특징 변환, 검색 범위·좌표 버퍼 준비", PreparedPoses));
                mTimings.AddMilliseconds("포함 하위 시간: 초기 CPU 위치열거·경계", TimingMilliseconds(mTicks[(int)CoarseCpuPart.Enumeration]),
                    included + TimingText("열거 위치={0}; 경계 검사={0}; 경계 탈락 진단={1}; 포함=GPU 배치 위치 수집과 경계 진단; CPU 채점·보관 및 GPU 호출 제외", GpuPositions, GpuBoundaryRejected));
                mTimings.AddMilliseconds("포함 하위 시간: 초기 GPU 결과 CPU 재채점·후보처리", TimingMilliseconds(mTicks[(int)CoarseCpuPart.GpuReplay]),
                    included + TimingText("처리 배치={0}; GPU 탈락 진단={1}; GPU 통과 CPU 채점={2}; CPU 점수 탈락={3}; 보관 요청={4}; 직접 탈락 진단={5}; 포함=상태 판독·CPU 재채점·탈락 진단·보관함 처리; 세부 시간은 분리하지 않음",
                        GpuBatches, GpuRejected, RecheckScores, RecheckRejected, RecheckPoolCalls, GpuRejected + RecheckRejected));
                mTimings.AddMilliseconds("포함 하위 시간: 초기 CPU 전용 탐색", TimingMilliseconds(mTicks[(int)CoarseCpuPart.CpuOnly]),
                    included + TimingText("열거 위치={0}; 경계 탈락={1}; CPU 채점={2}; 점수 탈락={3}; 보관 요청={4}; 직접 탈락 진단={5}; 포함=위치열거·경계·채점·진단·보관함 처리; 후보 순서 유지를 위해 세부 시간은 분리하지 않음",
                        CpuPositions, CpuBoundaryRejected, CpuScores, CpuRejected, CpuPoolCalls, CpuBoundaryRejected + CpuRejected));
                mTimings.AddMilliseconds("포함 하위 시간: 초기 CPU 전환 탐색", TimingMilliseconds(mTicks[(int)CoarseCpuPart.CpuFallback]),
                    included + TimingText("전환 뒤 열거 위치={0}; 경계 탈락={1}; 실패 배치 CPU 처리={2}; CPU 채점={3}; 점수 탈락={4}; 보관 요청={5}; 직접 탈락 진단={6}; 포함=실패 배치 재채점 및 전환 뒤 위치열거·경계·채점·진단·보관함 처리; 실패 배치의 앞선 위치열거 시간은 위치열거·경계 구간에만 포함",
                        FallbackPositions, FallbackBoundaryRejected, FallbackBatches, FallbackScores, FallbackRejected, FallbackPoolCalls,
                        FallbackBoundaryRejected + FallbackRejected));
                mTimings.AddMilliseconds("포함 하위 시간: 초기 CPU 후보 정렬", TimingMilliseconds(mTicks[(int)CoarseCpuPart.ResultOrdering]),
                    included + "포함=초기 탐색 완료 후보의 점수순 정렬; 보관함 추가·교체 시간은 해당 CPU 후보처리 구간에 포함; 보관함 내부 탈락 횟수는 후보 탈락 통계 참조");
            }
        }

        private List<PyramidPose> PyramidCoarseSearch(PyramidStage stage, cModelFinderSearchParameters p, ModelFinderTimingRecorder timings)
        {
            // GPU를 선택하지 않은 검색은 기존 CPU 경로만 사용하며 GPU 실행 객체나 배치 배열을 만들지 않습니다.
            using (var cpuTiming = new CoarseCpuTiming(timings))
                return p.UseGpu ? PyramidCoarseSearchGpu(stage, p, timings, cpuTiming) : PyramidCoarseSearchCpu(stage, p, cpuTiming, false);
        }

        private List<PyramidPose> PyramidCoarseSearchCpu(PyramidStage stage, cModelFinderSearchParameters p,
            CoarseCpuTiming cpuTiming, bool fallback)
        {
            cpuTiming.SetPart(CoarseCpuPart.Preparation);
            double shortSide = Math.Min(mModel.Parameters.TrainRegion.Width, mModel.Parameters.TrainRegion.Height);
            var pool = new PyramidCandidatePool(PyramidCandidateCapacity(p, true, false),
                Math.Max(stage.Factor, shortSide * p.MinScale * 0.1), p.AngleStep * 0.49, p.ScaleStep * 0.49, stage.Diagnostics);
            // 낮은 합격 점수를 선택했을 때 고정 25%/15% 문턱으로 후보를 먼저 버리지 않습니다.
            double completeCutoff = p.MinScore * 0.55;
            double[] angles = PyramidSamples(p.MinAngle, p.MaxAngle, p.AngleStep, 0);
            double[] scales = PyramidSamples(p.MinScale, p.MaxScale, p.ScaleStep, 1);
            double positionUncertainty = stage.Factor / 2;
            var scoring = new CoarseScoringWorkspace();
            foreach (double scale in scales)
            foreach (double angle in angles)
            {
                cpuTiming.SetPart(CoarseCpuPart.Preparation);
                stage.Budget();
                PyramidTransform transformed = stage.Transforms.Get(stage.Level, angle, scale);
                // 학습 사각형의 빈 여백 대신 실제 특징이 검색 영상에 들어오는 중심 범위를 순회합니다.
                // 특징이 한쪽에 치우친 모델은 중심이 검색 영상 밖이어도 특징 전체가 안에 있을 수 있습니다.
                int minX = (int)Math.Ceiling((-0.501 - transformed.MinFeatureX - positionUncertainty) / stage.Factor);
                int minY = (int)Math.Ceiling((-0.501 - transformed.MinFeatureY - positionUncertainty) / stage.Factor);
                int maxX = (int)Math.Floor((Math.Min(stage.Geometry.ImageWidth - stage.Left,
                    stage.Gradients.Width * stage.Factor) - 0.499 - transformed.MaxFeatureX + positionUncertainty) / stage.Factor);
                int maxY = (int)Math.Floor((Math.Min(stage.Geometry.ImageHeight - stage.Top,
                    stage.Gradients.Height * stage.Factor) - 0.499 - transformed.MaxFeatureY + positionUncertainty) / stage.Factor);
                PyramidTile full = stage.Gradients.PrepareWindow(0, 0, 0, 0);
                int proposalCount = Math.Min(PyramidProposalFeatureCount, transformed.Features.Length);
                // 일부 특징의 점수가 낮아도 남은 특징으로 전체 후보 기준에 도달할 수 있으면 계속 채점합니다.
                double proposalCutoff = Math.Max(0, (completeCutoff * transformed.Features.Length
                    - (transformed.Features.Length - proposalCount) * 1.000001) / proposalCount);
                scoring.Prepare(full, transformed.Features, minX, maxX, minY, maxY, stage.Budget);
                cpuTiming.PreparedPoses++;
                cpuTiming.SetPart(fallback ? CoarseCpuPart.CpuFallback : CoarseCpuPart.CpuOnly);
                for (int y = minY; y <= maxY; y++)
                {
                    stage.Budget();
                    double imageY = stage.Top + y * stage.Factor;
                    for (int x = minX; x <= maxX; x++)
                    {
                        if ((x & 63) == 0) stage.Budget();
                        double imageX = stage.Left + x * stage.Factor;
                        if (fallback) cpuTiming.FallbackPositions++; else cpuTiming.CpuPositions++;
                        // 축소 격자 반 칸의 위치 오차는 후보 단계에서 허용하고 최종 합격에서는 경계를 엄격히 적용합니다.
                        if (PyramidRejectBoundary(stage, imageX, imageY, angle, scale, transformed, positionUncertainty))
                        {
                            if (fallback) cpuTiming.FallbackBoundaryRejected++; else cpuTiming.CpuBoundaryRejected++;
                            continue;
                        }
                        // 후보 보관함이 가득 찬 뒤에는 저장 점수를 이길 가능성이 없는 경우에만 채점을 줄입니다.
                        // 설정 점수 미달과 보관 순위 때문에 중단한 경우를 별도 사유로 기록합니다.
                        double retainedCutoff = pool.IsFull ? pool.MinimumScore : double.NegativeInfinity;
                        double score;
                        CandidateRejection rejection;
                        if (fallback) cpuTiming.FallbackScores++; else cpuTiming.CpuScores++;
                        if (!scoring.TryScore(x, y, proposalCount, proposalCutoff, completeCutoff, retainedCutoff, out score, out rejection))
                        {
                            if (fallback) cpuTiming.FallbackRejected++; else cpuTiming.CpuRejected++;
                            stage.Diagnostics.Reject(rejection,
                                imageX, imageY, angle, scale, score >= 0 ? score : double.NaN);
                            continue;
                        }
                        if (fallback) cpuTiming.FallbackPoolCalls++; else cpuTiming.CpuPoolCalls++;
                        pool.Add(new PyramidPose { X = imageX, Y = imageY, Angle = angle, Scale = scale, Score = score });
                    }
                }
            }
            cpuTiming.SetPart(CoarseCpuPart.ResultOrdering);
            try { return pool.Ordered(); }
            finally { cpuTiming.SetPart(CoarseCpuPart.None); }
        }

        private List<PyramidPose> PyramidCoarseSearchGpu(PyramidStage stage, cModelFinderSearchParameters p,
            ModelFinderTimingRecorder timings, CoarseCpuTiming cpuTiming)
        {
            cpuTiming.SetPart(CoarseCpuPart.Preparation);
            PyramidTile full = stage.Gradients.PrepareWindow(0, 0, 0, 0);
            cpuTiming.SetPart(CoarseCpuPart.None);
            using (var gpu = new CudaCoarseRun(this, full.Map, full.Bounds.X, full.Bounds.Y,
                stage.Result, timings, stage.Budget))
            {
                try
                {
                if (!gpu.IsAvailable) return PyramidCoarseSearchCpu(stage, p, cpuTiming, true);

                cpuTiming.SetPart(CoarseCpuPart.Preparation);
                double shortSide = Math.Min(mModel.Parameters.TrainRegion.Width, mModel.Parameters.TrainRegion.Height);
                var pool = new PyramidCandidatePool(PyramidCandidateCapacity(p, true, false),
                    Math.Max(stage.Factor, shortSide * p.MinScale * 0.1), p.AngleStep * 0.49, p.ScaleStep * 0.49, stage.Diagnostics);
                double completeCutoff = p.MinScore * 0.55;
                double[] angles = PyramidSamples(p.MinAngle, p.MaxAngle, p.AngleStep, 0);
                double[] scales = PyramidSamples(p.MinScale, p.MaxScale, p.ScaleStep, 1);
                double positionUncertainty = stage.Factor / 2;
                var scoring = new CoarseScoringWorkspace();
                var boundary = new PyramidCoarseBoundaryWorkspace(stage);
                var positions = new int[CudaCoarseRun.MaximumBatchSize * 2];
                var scores = new double[CudaCoarseRun.MaximumBatchSize];
                var statuses = new int[CudaCoarseRun.MaximumBatchSize];
                bool gpuAvailable = true;

                foreach (double scale in scales)
                foreach (double angle in angles)
                {
                    cpuTiming.SetPart(CoarseCpuPart.Preparation);
                    stage.Budget();
                    PyramidTransform transformed = stage.Transforms.Get(stage.Level, angle, scale);
                    int minX = (int)Math.Ceiling((-0.501 - transformed.MinFeatureX - positionUncertainty) / stage.Factor);
                    int minY = (int)Math.Ceiling((-0.501 - transformed.MinFeatureY - positionUncertainty) / stage.Factor);
                    int maxX = (int)Math.Floor((Math.Min(stage.Geometry.ImageWidth - stage.Left,
                        stage.Gradients.Width * stage.Factor) - 0.499 - transformed.MaxFeatureX + positionUncertainty) / stage.Factor);
                    int maxY = (int)Math.Floor((Math.Min(stage.Geometry.ImageHeight - stage.Top,
                        stage.Gradients.Height * stage.Factor) - 0.499 - transformed.MaxFeatureY + positionUncertainty) / stage.Factor);
                    int proposalCount = Math.Min(PyramidProposalFeatureCount, transformed.Features.Length);
                    double proposalCutoff = Math.Max(0, (completeCutoff * transformed.Features.Length
                        - (transformed.Features.Length - proposalCount) * 1.000001) / proposalCount);
                    // GPU 재채점 좌표는 실제 사용 시 준비하고, GPU 전환 후 다음 자세는 기존 CPU 준비를 사용합니다.
                    if (gpuAvailable) scoring.PrepareLazy(full, transformed.Features, minX, maxX, minY, maxY);
                    else scoring.Prepare(full, transformed.Features, minX, maxX, minY, maxY, stage.Budget);
                    boundary.Prepare(transformed, minX, maxX, minY, maxY, positionUncertainty);
                    cpuTiming.PreparedPoses++;
                    cpuTiming.SetPart(CoarseCpuPart.None);
                    if (gpuAvailable) gpuAvailable = gpu.Prepare(transformed.Features);
                    cpuTiming.SetPart(gpuAvailable ? CoarseCpuPart.Enumeration : CoarseCpuPart.CpuFallback);
                    int positionCount = 0;
                    for (int y = minY; y <= maxY; y++)
                    {
                        stage.Budget();
                        double imageY = stage.Top + y * stage.Factor;
                        for (int x = minX; x <= maxX; x++)
                        {
                            if ((x & 63) == 0) stage.Budget();
                            double imageX = stage.Left + x * stage.Factor;
                            if (gpuAvailable) cpuTiming.GpuPositions++; else cpuTiming.FallbackPositions++;
                            if (boundary.Reject(x, y, imageX, imageY, angle, scale))
                            {
                                if (gpuAvailable) cpuTiming.GpuBoundaryRejected++; else cpuTiming.FallbackBoundaryRejected++;
                                continue;
                            }
                            if (!gpuAvailable)
                            {
                                PyramidScoreCoarseCpuPosition(stage, pool, scoring, x, y, angle, scale,
                                    proposalCount, proposalCutoff, completeCutoff, cpuTiming, false);
                                continue;
                            }

                            // 경계를 통과한 위치만 기존 배율·각도·행·열 순서대로 묶습니다.
                            positions[positionCount * 2] = x;
                            positions[positionCount * 2 + 1] = y;
                            positionCount++;
                            if (positionCount == CudaCoarseRun.MaximumBatchSize)
                            {
                                PyramidFlushCoarseGpuBatch(stage, pool, scoring, gpu, ref gpuAvailable,
                                    positions, positionCount, scores, statuses, angle, scale,
                                    proposalCount, proposalCutoff, completeCutoff, cpuTiming);
                                positionCount = 0;
                                cpuTiming.SetPart(gpuAvailable ? CoarseCpuPart.Enumeration : CoarseCpuPart.CpuFallback);
                            }
                        }
                    }
                    if (positionCount > 0)
                        PyramidFlushCoarseGpuBatch(stage, pool, scoring, gpu, ref gpuAvailable,
                            positions, positionCount, scores, statuses, angle, scale,
                            proposalCount, proposalCutoff, completeCutoff, cpuTiming);
                }
                cpuTiming.SetPart(CoarseCpuPart.ResultOrdering);
                return pool.Ordered();
                }
                finally { cpuTiming.SetPart(CoarseCpuPart.None); }
            }
        }

        private static void PyramidFlushCoarseGpuBatch(PyramidStage stage, PyramidCandidatePool pool,
            CoarseScoringWorkspace scoring, CudaCoarseRun gpu, ref bool gpuAvailable,
            int[] positions, int positionCount, double[] scores, int[] statuses, double angle, double scale,
            int proposalCount, double proposalCutoff, double completeCutoff, CoarseCpuTiming cpuTiming)
        {
            cpuTiming.SetPart(CoarseCpuPart.None);
            stage.Budget();
            // 배치 도중 상승할 수 있는 보관 점수는 CPU 재채점 때 반영합니다.
            // GPU에는 배치 시작의 낮은 문턱만 전달하므로 뒤의 후보를 앞당겨 탈락시키지 않습니다.
            double retainedCutoff = pool.IsFull ? pool.MinimumScore : -1;
            bool scoredOnGpu = gpuAvailable && gpu.Score(positions, positionCount, proposalCount,
                proposalCutoff, completeCutoff, retainedCutoff, scores, statuses);
            if (!scoredOnGpu) gpuAvailable = false;

            cpuTiming.SetPart(scoredOnGpu ? CoarseCpuPart.GpuReplay : CoarseCpuPart.CpuFallback);
            if (scoredOnGpu) cpuTiming.GpuBatches++; else cpuTiming.FallbackBatches++;
            try
            {
                for (int i = 0; i < positionCount; i++)
                {
                    if ((i & 63) == 0) stage.Budget();
                    int x = positions[i * 2], y = positions[i * 2 + 1];
                    if (scoredOnGpu && statuses[i] != 0)
                    {
                        cpuTiming.GpuRejected++;
                        // 상태·점수 배열은 연결 계층에서 배치 전체를 확인한 뒤에만 사용합니다.
                        // 조기 종료의 부분 점수는 완성된 모델 점수로 표시하지 않습니다.
                        CandidateRejection rejection = statuses[i] == 1 ? CandidateRejection.ProposalScore
                            : statuses[i] == 2 ? CandidateRejection.CoarseScore : CandidateRejection.CandidateScoreBound;
                        stage.Diagnostics.Reject(rejection, stage.Left + x * stage.Factor, stage.Top + y * stage.Factor,
                            angle, scale, double.NaN);
                        continue;
                    }
                    // GPU가 실패한 현재 배치 전체와 GPU 통과 후보는 같은 CPU 계산을 적용합니다.
                    // 이후 배치와 자세에서도 GPU를 다시 시도하지 않습니다.
                    PyramidScoreCoarseCpuPosition(stage, pool, scoring, x, y, angle, scale,
                        proposalCount, proposalCutoff, completeCutoff, cpuTiming, scoredOnGpu);
                }
            }
            finally { cpuTiming.SetPart(CoarseCpuPart.None); }
        }

        private static void PyramidScoreCoarseCpuPosition(PyramidStage stage, PyramidCandidatePool pool,
            CoarseScoringWorkspace scoring, int x, int y, double angle, double scale,
            int proposalCount, double proposalCutoff, double completeCutoff, CoarseCpuTiming cpuTiming, bool gpuRecheck)
        {
            double imageX = stage.Left + x * stage.Factor, imageY = stage.Top + y * stage.Factor;
            double retainedCutoff = pool.IsFull ? pool.MinimumScore : double.NegativeInfinity;
            double score;
            CandidateRejection rejection;
            if (gpuRecheck) cpuTiming.RecheckScores++; else cpuTiming.FallbackScores++;
            if (!scoring.TryScore(x, y, proposalCount, proposalCutoff, completeCutoff, retainedCutoff, out score, out rejection))
            {
                if (gpuRecheck) cpuTiming.RecheckRejected++; else cpuTiming.FallbackRejected++;
                stage.Diagnostics.Reject(rejection, imageX, imageY, angle, scale, score >= 0 ? score : double.NaN);
                return;
            }
            if (gpuRecheck) cpuTiming.RecheckPoolCalls++; else cpuTiming.FallbackPoolCalls++;
            pool.Add(new PyramidPose { X = imageX, Y = imageY, Angle = angle, Scale = scale, Score = score });
        }

        private static int PyramidCandidateCapacity(cModelFinderSearchParameters parameters, bool coarse, bool finalPass)
        {
            // 반환 개수와 내부 탐색 후보 수를 분리하고, 적은 반환 수에서도 이웃 물체의 후보를 남깁니다.
            int minimum = coarse ? 96 : finalPass ? 32 : 48;
            if (parameters.FindAllMatches) minimum = coarse ? 512 : finalPass ? 256 : 384;
            long requested = (long)parameters.MaxCount * (coarse ? 12 : finalPass ? 6 : 8);
            return (int)Math.Min(32768, Math.Max(minimum, requested));
        }

        private static bool PyramidRejectBoundary(PyramidStage stage, double x, double y, double angle, double scale,
            PyramidTransform transform, double tolerance = 0)
        {
            string reason = stage.Geometry.GetRejectionReason(x, y, transform, tolerance);
            if (reason == null) return false;
            stage.Diagnostics.Reject(reason == "영상 경계" ? CandidateRejection.ImageBoundary : CandidateRejection.SearchBoundary,
                x, y, angle, scale);
            return true;
        }

        private List<PyramidPose> PyramidRefineStage(List<PyramidPose> candidates, PyramidStage stage, cModelFinderSearchParameters p,
            double angleStep, double scaleStep, double positionStep, bool finalPass)
        {
            stage.LastOperationUsedGpu = false;
            List<PyramidPose> refined;
            if (p.UseGpu && stage.GpuRefinement != null
                && stage.GpuRefinement.Prepare(stage.Gray, stage.Level)
                && TryPyramidRefineGpu(candidates, stage, p, angleStep, scaleStep, positionStep, finalPass, out refined))
                return refined;
            // 실패한 단계의 임시 후보·진단은 버리고 원래 입력 후보를 CPU에서 다시 처리합니다.
            return PyramidRefineStageCpu(candidates, stage, p, angleStep, scaleStep, positionStep, finalPass);
        }

        private List<PyramidPose> PyramidRefineStageCpu(List<PyramidPose> candidates, PyramidStage stage, cModelFinderSearchParameters p,
            double angleStep, double scaleStep, double positionStep, bool finalPass)
        {
            double shortSide = Math.Min(mModel.Parameters.TrainRegion.Width, mModel.Parameters.TrainRegion.Height);
            int capacity = PyramidCandidateCapacity(p, false, finalPass);
            double fitTolerance = finalPass ? 0 : Math.Max(0.5, stage.Factor / 2);
            var pool = new PyramidCandidatePool(capacity, Math.Max(0.75, shortSide * p.MinScale * 0.08),
                Math.Max(1e-10, angleStep * 0.49), Math.Max(1e-10, scaleStep * 0.49), stage.Diagnostics);
            foreach (PyramidPose start in candidates)
            {
                stage.Budget();
                PyramidTile tile = PyramidPrepareCandidate(stage, start, p, angleStep, scaleStep, positionStep);
                PyramidPose best = start;
                best.Score = -1; // 다른 축소 단계의 점수를 재사용하지 않습니다.
                PyramidTransform transform = stage.Transforms.Get(stage.Level, start.Angle, start.Scale);
                for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                    PyramidConsider(stage, tile, transform, start.X + dx * positionStep, start.Y + dy * positionStep, start.Angle, start.Scale, fitTolerance, ref best);
                if (best.Score < 0)
                {
                    stage.Diagnostics.Reject(CandidateRejection.RefinementScore, start.X, start.Y, start.Angle, start.Scale);
                    continue;
                }
                // 위치, 각도, 배율, 주변 위치 순서로 평가 수를 제한하여 정밀화합니다.
                // 범위 끝값과 고정값을 유지하면서 같은 값을 중복 평가하지 않습니다.
                double baseAngle = best.Angle;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    double angle = Clamp(baseAngle + sign * angleStep, p.MinAngle, p.MaxAngle);
                    if (Math.Abs(angle - baseAngle) < 1e-12) continue;
                    transform = stage.Transforms.Get(stage.Level, angle, best.Scale);
                    PyramidConsider(stage, tile, transform, best.X, best.Y, angle, best.Scale, fitTolerance, ref best);
                }
                double baseScale = best.Scale;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    double scale = Clamp(baseScale + sign * scaleStep, p.MinScale, p.MaxScale);
                    if (Math.Abs(scale - baseScale) < 1e-12) continue;
                    transform = stage.Transforms.Get(stage.Level, best.Angle, scale);
                    PyramidConsider(stage, tile, transform, best.X, best.Y, best.Angle, scale, fitTolerance, ref best);
                }
                double baseX = best.X, baseY = best.Y;
                transform = stage.Transforms.Get(stage.Level, best.Angle, best.Scale);
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    PyramidConsider(stage, tile, transform, baseX + dx * positionStep * 0.5, baseY + dy * positionStep * 0.5, best.Angle, best.Scale, fitTolerance, ref best);
                }
                if (best.Score >= p.MinScore * 0.45) pool.Add(best);
                else stage.Diagnostics.Reject(CandidateRejection.RefinementScore, best.X, best.Y, best.Angle, best.Scale, best.Score);
            }
            return pool.Ordered();
        }

        private PyramidTile PyramidPrepareCandidate(PyramidStage stage, PyramidPose pose, cModelFinderSearchParameters p,
            double angleStep, double scaleStep, double positionStep)
        {
            cModelFinderRegion region = mModel.Parameters.TrainRegion;
            double maxScale = Math.Min(p.MaxScale, pose.Scale + scaleStep);
            double radius = Math.Sqrt(region.Width * region.Width + region.Height * region.Height) * maxScale / (2 * stage.Factor);
            double radians = (region.Angle + pose.Angle) * Math.PI / 180.0;
            double halfWidth = (Math.Abs(Math.Cos(radians)) * region.Width + Math.Abs(Math.Sin(radians)) * region.Height) * maxScale / (2 * stage.Factor);
            double halfHeight = (Math.Abs(Math.Sin(radians)) * region.Width + Math.Abs(Math.Cos(radians)) * region.Height) * maxScale / (2 * stage.Factor);
            double rotationMargin = 2 * radius * Math.Sin(Math.Min(Math.PI, Math.Abs(angleStep) * Math.PI / 180.0) / 2);
            double motionMargin = 3 * positionStep / stage.Factor;
            var featureMotion = new PyramidFeatureMotion(
                Clamp(pose.Angle - angleStep, p.MinAngle, p.MaxAngle) - pose.Angle,
                Clamp(pose.Angle + angleStep, p.MinAngle, p.MaxAngle) - pose.Angle,
                Clamp(pose.Scale - scaleStep, p.MinScale, p.MaxScale) / pose.Scale,
                Clamp(pose.Scale + scaleStep, p.MinScale, p.MaxScale) / pose.Scale,
                2.5 * Math.Abs(positionStep) / stage.Factor);
            PyramidTransform transformed = stage.Transforms.Get(stage.Level, pose.Angle, pose.Scale);
            return stage.Gradients.PrepareAdaptiveWindow((pose.X - stage.Left) / stage.Factor, (pose.Y - stage.Top) / stage.Factor,
                Math.Min(radius, halfWidth + rotationMargin) + motionMargin,
                Math.Min(radius, halfHeight + rotationMargin) + motionMargin, transformed.Features, featureMotion);
        }

        private static void PyramidConsider(PyramidStage stage, PyramidTile tile, PyramidTransform transform,
            double x, double y, double angle, double scale, double fitTolerance, ref PyramidPose best)
        {
            stage.Budget();
            if (PyramidRejectBoundary(stage, x, y, angle, scale, transform, fitTolerance)) return;
            double score = PyramidScore(stage.Gradients, tile, transform.Features, transform.Features.Length,
                (x - stage.Left) / stage.Factor, (y - stage.Top) / stage.Factor, Math.Max(0, best.Score));
            if (score > best.Score) best = new PyramidPose { X = x, Y = y, Angle = angle, Scale = scale, Score = score };
        }

        private sModelFinderResult[] PyramidCollectMatches(List<PyramidPose> candidates, PyramidStage stage, cModelFinderSearchParameters p)
        {
            stage.LastOperationUsedGpu = false;
            sModelFinderResult[] matches;
            if (p.UseGpu && stage.GpuRefinement != null
                && stage.GpuRefinement.Prepare(stage.Gray, stage.Level)
                && TryPyramidCollectGpu(candidates, stage, p, out matches))
                return matches;
            return PyramidCollectMatchesCpu(candidates, stage, p);
        }

        private sModelFinderResult[] PyramidCollectMatchesCpu(List<PyramidPose> candidates, PyramidStage stage, cModelFinderSearchParameters p)
        {
            if (stage.Level != 0) throw new InvalidOperationException("최종 모델 점수는 원본 해상도에서 계산해야 합니다.");
            var qualified = new List<PyramidPose>();
            var featureBounds = new List<PointF[]>();
            foreach (PyramidPose pose in candidates)
            {
                stage.Budget();
                PyramidTransform transformed = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                if (PyramidRejectBoundary(stage, pose.X, pose.Y, pose.Angle, pose.Scale, transformed)) continue;
                PyramidTile tile = stage.Gradients.PrepareAdaptiveWindow(pose.X - stage.Left, pose.Y - stage.Top,
                    transformed.ExtentX, transformed.ExtentY, transformed.Features, new PyramidFeatureMotion(0, 0, 1, 1, 0));
                // 최종 후보는 모든 원본 특징으로 끝까지 채점하여 불합격 위치에도 실제 점수를 남깁니다.
                double score = PyramidScore(stage.Gradients, tile, transformed.Features, transformed.Features.Length,
                    pose.X - stage.Left, pose.Y - stage.Top, 0);
                if (score < p.MinScore)
                {
                    stage.Diagnostics.Reject(CandidateRejection.FinalScore, pose.X, pose.Y, pose.Angle, pose.Scale, score);
                    continue;
                }
                // 학습 사각형의 빈 여백이 겹쳤다는 이유로 이웃 물체를 중복 제거하지 않습니다.
                PointF[] bounds = GetFeatureCorners(pose, transformed);
                bool duplicate = false;
                for (int i = 0; i < featureBounds.Count; i++)
                    if (IntersectionOverUnion(featureBounds[i], bounds) > p.MaxOverlap) { duplicate = true; break; }
                if (duplicate)
                {
                    stage.Diagnostics.Reject(CandidateRejection.Overlap, pose.X, pose.Y, pose.Angle, pose.Scale, score);
                    continue;
                }
                qualified.Add(new PyramidPose { X = pose.X, Y = pose.Y, Angle = pose.Angle, Scale = pose.Scale, Score = score });
                featureBounds.Add(bounds);
            }
            // 합격 개수와 반환 개수를 분리합니다. 상한 뒤의 후보도 판정하여 숨겨진 합격 결과를 알립니다.
            stage.Result.QualifiedMatchCount = qualified.Count;
            int returnCount = p.FindAllMatches ? qualified.Count : Math.Min(p.MaxCount, qualified.Count);
            stage.Result.ResultLimitReached = returnCount < qualified.Count;
            var matches = new List<sModelFinderResult>(returnCount);
            for (int i = 0; i < qualified.Count; i++)
            {
                stage.Budget();
                PyramidPose pose = qualified[i];
                if (i >= returnCount)
                {
                    stage.Diagnostics.Reject(CandidateRejection.ResultLimit, pose.X, pose.Y, pose.Angle, pose.Scale, pose.Score);
                    continue;
                }
                matches.Add(ToResult(new Candidate { X = pose.X, Y = pose.Y, Angle = pose.Angle, Scale = pose.Scale, Score = pose.Score }));
            }
            return matches.ToArray();
        }

        private static double PyramidScore(PyramidGradientSource source, PyramidTile prepared, PyramidFeature[] features,
            int count, double centerX, double centerY, double cutoff)
        {
            double sum = 0, threshold = cutoff * count;
            for (int i = 0; i < count; i++)
            {
                PyramidFeature feature = features[i];
                double x = centerX + feature.X, y = centerY + feature.Y;
                int ix = (int)Math.Round(x), iy = (int)Math.Round(y);
                PyramidTile tile = prepared ?? source.GetSampleTile(ix, iy);
                GradientMap map = tile.Map;
                int offsetX = tile.Bounds.X, offsetY = tile.Bounds.Y;
                double best = 0;
                for (int dy = -1; dy <= 1; dy++)
                {
                    int mapY = iy + dy - offsetY;
                    if (mapY < 0 || mapY >= map.Height) continue;
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int mapX = ix + dx - offsetX;
                        if (mapX < 0 || mapX >= map.Width) continue;
                        double ddx = ix + dx - x, ddy = iy + dy - y;
                        double distanceWeight = Math.Max(0, 1 - 0.15 * (ddx * ddx + ddy * ddy));
                        int index = mapY * map.Width + mapX;
                        double value = (feature.Gx * map.X[index] + feature.Gy * map.Y[index]) * distanceWeight;
                        if (value > best) best = value;
                    }
                }
                sum += best;
                // 현재 채점하는 특징 전체의 점수 상한으로 조기 종료하며 실수 반올림 오차에는 작은 여유를 둡니다.
                if (sum + (count - i - 1) * 1.000001 < threshold) return -1;
            }
            return Math.Max(0, Math.Min(1, sum / count));
        }

        private static int[] PyramidFeatureOrder(Feature[] features)
        {
            int count = features.Length;
            var order = new int[count];
            var used = new bool[count];
            var distance = new double[count];
            double minX = features.Min(feature => feature.X), maxX = features.Max(feature => feature.X);
            double minY = features.Min(feature => feature.Y), maxY = features.Max(feature => feature.Y);
            double extent = Math.Max(1, Math.Max(maxX - minX, maxY - minY));
            int selected = 0;
            for (int i = 0; i < count; i++)
            {
                distance[i] = double.MaxValue;
                if (features[i].X < features[selected].X || (features[i].X == features[selected].X && features[i].Y < features[selected].Y)) selected = i;
            }
            for (int step = 0; step < count; step++)
            {
                order[step] = selected; used[selected] = true;
                int next = -1;
                for (int i = 0; i < count; i++)
                {
                    if (used[i]) continue;
                    double dx = (features[i].X - features[selected].X) / extent, dy = (features[i].Y - features[selected].Y) / extent;
                    double orientation = 1 - (features[i].Gx * features[selected].Gx + features[i].Gy * features[selected].Gy);
                    distance[i] = Math.Min(distance[i], dx * dx + dy * dy + 0.25 * Math.Max(0, orientation));
                    if (next < 0 || distance[i] > distance[next]) next = i;
                }
                selected = next;
            }
            return order;
        }

        private static double[] PyramidSamples(double min, double max, double step, double nominal)
        {
            var values = new List<double>();
            int count = (int)Math.Floor((max - min) / step + 1e-9);
            for (int i = 0; i <= count; i++) values.Add(Math.Min(max, min + i * step));
            if (values.Count == 0 || max - values[values.Count - 1] > 1e-8) values.Add(max);
            if (nominal >= min && nominal <= max && !values.Any(value => Math.Abs(value - nominal) < 1e-8)) values.Add(nominal);
            return values.OrderBy(value => Math.Abs(value - nominal)).ToArray();
        }

        private static double AngleDistance(double a, double b)
        {
            double distance = Math.Abs(a - b) % 360;
            return Math.Min(distance, 360 - distance);
        }
        private static double Clamp(double value, double low, double high) { return Math.Max(low, Math.Min(high, value)); }
        private static long RectanglePixels(Rect rect) { return (long)rect.Width * rect.Height; }
        private static bool RectangleContains(Rect outer, Rect inner)
        {
            return outer.X <= inner.X && outer.Y <= inner.Y && outer.Right >= inner.Right && outer.Bottom >= inner.Bottom;
        }
        private static long RectangleIntersectionPixels(Rect a, Rect b)
        {
            return (long)Math.Max(0, Math.Min(a.Right, b.Right) - Math.Max(a.X, b.X)) * Math.Max(0, Math.Min(a.Bottom, b.Bottom) - Math.Max(a.Y, b.Y));
        }
        private static Rect RectangleUnion(Rect a, Rect b)
        {
            int left = Math.Min(a.X, b.X), top = Math.Min(a.Y, b.Y);
            return new Rect(left, top, Math.Max(a.Right, b.Right) - left, Math.Max(a.Bottom, b.Bottom) - top);
        }
        private static Rect ClippedRectangle(double left, double top, double right, double bottom, int width, int height)
        {
            int x1 = (int)Math.Max(0, Math.Min(width, Math.Floor(left)));
            int y1 = (int)Math.Max(0, Math.Min(height, Math.Floor(top)));
            int x2 = (int)Math.Max(0, Math.Min(width, Math.Ceiling(right)));
            int y2 = (int)Math.Max(0, Math.Min(height, Math.Ceiling(bottom)));
            return new Rect(x1, y1, Math.Max(0, x2 - x1), Math.Max(0, y2 - y1));
        }
    }
}
