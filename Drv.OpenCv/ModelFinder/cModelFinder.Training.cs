using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using OpenCvSharp;
using CvSize = OpenCvSharp.Size;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private const int MaximumContourPaths = 256;
        private const int MaximumContourVertices = 8192;
        private static readonly int[] NeighborX = { 1, 1, 0, -1, -1, -1, 0, 1 };
        private static readonly int[] NeighborY = { 0, 1, 1, 1, 0, -1, -1, -1 };

        private sealed class TrainingLevel
        {
            public Feature[] Features = new Feature[0];
            public Feature[] AllFeatures = new Feature[0];
            public int[] KeptFeatureIndexes = new int[0];
            public PointF[][] Contours = new PointF[0][];
            public PointF[][] RemovedContours = new PointF[0][];
            public string CleanupDetails = string.Empty;
            public double CleanupElapsedMilliseconds;
            public long ExpandedMaskExcludedPixels;
            public byte[] AcceptedEdges;
        }

        private sealed class EdgePath
        {
            public int[] Pixels;
            public double[] Distance;
            public double Length { get { return Distance[Distance.Length - 1]; } }
        }

        private sealed class SelectedFeature
        {
            public Feature Value;
            public int PathIndex;
        }

        private static void ValidateTraining(cModelFinderTrainParameters parameters)
        {
            if (!Finite(parameters.EdgeThreshold) || parameters.EdgeThreshold < 1 || parameters.EdgeThreshold > 1442)
                throw new ArgumentException("에지 임계값은 1 ~ 1442 범위여야 합니다.");
            if (!Finite(parameters.MinContourLength) || parameters.MinContourLength < 0 || parameters.MinContourLength > 100000)
                throw new ArgumentException("최소 윤곽 길이는 0 ~ 100000 픽셀 범위여야 합니다.");
            if (!Finite(parameters.FeatureSpacing) || parameters.FeatureSpacing < 1 || parameters.FeatureSpacing > 1000)
                throw new ArgumentException("특징 간격은 1 ~ 1000 픽셀 범위여야 합니다.");
            if (parameters.ContourCleanup != eModelFinderContourCleanup.Off
                && parameters.ContourCleanup != eModelFinderContourCleanup.Gentle
                && parameters.ContourCleanup != eModelFinderContourCleanup.Strong)
                throw new ArgumentException("윤곽 정리는 끄기, 약하게, 강하게 중 하나여야 합니다.");
        }

        private static TrainingLevel ExtractFeatures(Mat gray, Mat mask, double factor, double centerX, double centerY,
            double sx, double sy, int limit, cModelFinderTrainParameters parameters, byte[] acceptedFineEdges, int fineWidth, int fineHeight)
        {
            using (Mat blurred = new Mat())
            using (Mat gx = new Mat())
            using (Mat gy = new Mat())
            using (Mat edges = new Mat())
            using (Mat excluded = new Mat())
            using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new CvSize(5, 5)))
            {
                PrepareModelGradients(gray, blurred, gx, gy);
                // 마스크를 검게 칠한 뒤 검출하면 가짜 경계가 생기므로 원본에서 먼저 에지를 검출합니다.
                Cv2.Canny(blurred, edges, parameters.EdgeThreshold * 0.4, parameters.EdgeThreshold, 3, true);
                Cv2.Dilate(mask, excluded, kernel);
                float[] gradientX = ReadFloats(gx), gradientY = ReadFloats(gy);
                byte[] edgePixels = ReadBytes(edges), excludedPixels = ReadBytes(excluded);
                byte[] gate = acceptedFineEdges == null ? null : ProjectAcceptedEdges(acceptedFineEdges, fineWidth, fineHeight, gray.Width, gray.Height, factor);
                long expandedMaskExcludedPixels = 0;
                for (int row = 0; row < gray.Height; row++)
                for (int col = 0; col < gray.Width; col++)
                {
                    int index = row * gray.Width + col;
                    // 기존 학습 필터 순회에서 누적하며 검색 시 마스크를 다시 읽지 않습니다.
                    if (excludedPixels[index] != 0) expandedMaskExcludedPixels++;
                    if (row < 2 || col < 2 || row >= gray.Height - 2 || col >= gray.Width - 2
                        || excludedPixels[index] != 0 || (gate != null && gate[index] == 0)) edgePixels[index] = 0;
                }

                // 연속된 가지를 각각 추적합니다. 마스크로 끊긴 부분이나 분기 사이를 임의로 연결하지 않습니다.
                List<EdgePath> paths = TracePaths(edgePixels, gray.Width, gray.Height, factor * sx, factor * sy, parameters.MinContourLength);
                List<SelectedFeature> selected = SampleFeatures(paths, gradientX, gradientY, gray.Width, factor, centerX, centerY,
                    sx, sy, parameters.FeatureSpacing, limit);
                // 기존 전체 윤곽에서 먼저 표본을 뽑고 제거할 연결 윤곽의 표본만 제외합니다.
                // 남은 특징의 위치·순서·간격은 보존하며 빈자리를 새 특징으로 채우지 않습니다.
                Feature[] allFeatures = selected.Select(item => item.Value).ToArray();
                ContourCleanupSelection cleanup = CleanupTrainingContours(edgePixels, gradientX, gradientY,
                    gray.Width, gray.Height, factor * sx, factor * sy, paths, selected, parameters);
                selected = cleanup.Selected;
                var retainedPathIndexes = new HashSet<int>(selected.Select(item => item.PathIndex));
                EdgePath[] retainedPaths = paths.Where((path, index) => retainedPathIndexes.Contains(index)).ToArray();
                var accepted = new byte[edgePixels.Length];
                foreach (EdgePath path in retainedPaths)
                    foreach (int pixel in path.Pixels) accepted[pixel] = 255;
                return new TrainingLevel
                {
                    Features = cleanup.KeptFeatureIndexes.Length == allFeatures.Length
                        ? allFeatures : selected.Select(item => item.Value).ToArray(),
                    AllFeatures = allFeatures,
                    KeptFeatureIndexes = cleanup.KeptFeatureIndexes,
                    AcceptedEdges = accepted,
                    ExpandedMaskExcludedPixels = expandedMaskExcludedPixels,
                    Contours = factor == 1 ? BuildDisplayContours(retainedPaths, gray.Width, factor, centerX, centerY, sx, sy) : new PointF[0][],
                    RemovedContours = factor == 1 ? BuildDisplayContours(cleanup.RemovedPaths, gray.Width, factor, centerX, centerY, sx, sy) : new PointF[0][],
                    CleanupDetails = cleanup.Details,
                    CleanupElapsedMilliseconds = cleanup.ElapsedMilliseconds
                };
            }
        }

        private static byte[] ProjectAcceptedEdges(byte[] accepted, int fineWidth, int fineHeight, int width, int height, double factor)
        {
            var gate = new byte[checked(width * height)];
            for (int y = 0; y < fineHeight; y++)
            for (int x = 0; x < fineWidth; x++)
            {
                if (accepted[y * fineWidth + x] == 0) continue;
                int projectedX = (int)Math.Round(x / factor), projectedY = (int)Math.Round(y / factor);
                // 축소 시 에지 위치가 이동할 수 있으므로 한 픽셀 이웃까지 허용합니다.
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int col = projectedX + dx, row = projectedY + dy;
                    if (col >= 0 && row >= 0 && col < width && row < height) gate[row * width + col] = 255;
                }
            }
            return gate;
        }

        private static Feature[] AnchorTrainingFeaturesToSource(Mat source, Mat sourceMask, Feature[] features,
            cModelFinderTrainParameters parameters, ModelFinderTimingRecorder timings)
        {
            const double maximumMovement = 0.75;
            const double minimumAgreement = 0.995;
            int count = features == null ? 0 : features.Length;
            using (ModelFinderTimingScope timing = timings.Measure("학습 특징 원본 픽셀 대응",
                TimingText("전체 특징={0}; 반영 완료 전; 최대 허용 이동={1}px; 방향 일치 하한={2}",
                    count, maximumMovement, minimumAgreement)))
            {
                if (count < 8)
                {
                    timing.Details = TimingText("전체 특징={0}; 앵커 반영=0; 원래 특징 유지={0}; 최소 8개 미충족; 최대 이동=0px; 방향 일치 하한={1}",
                        count, minimumAgreement);
                    return features;
                }
                try
                {
                    // 새 윤곽이나 배경 특징을 추가하지 않고, 이미 선택된 각 특징의 위치와 방향만 대응시킵니다.
                    // 원본 객체는 수정하지 않아 조건 미충족이나 오류 시 기존 학습 결과를 그대로 유지합니다.
                    var anchored = (Feature[])features.Clone();
                    var applied = new bool[count];
                    var movements = new double[count];
                    var gradientTiming = new ModelFinderGradientTiming();
                    cModelFinderRegion region = parameters.TrainRegion;
                    double radians = region.Angle * Math.PI / 180.0;
                    double cosine = Math.Cos(radians), sine = Math.Sin(radians);
                    using (var gradients = new PyramidGradientSource(source, false, () => { }, gradientTiming))
                    {
                        for (int i = 0; i < count; i++)
                        {
                            Feature feature;
                            double movement;
                            if (!TryAnchorTrainingFeature(gradients, sourceMask, features[i], region, cosine, sine,
                                maximumMovement, minimumAgreement, out feature, out movement)) continue;
                            anchored[i] = feature;
                            movements[i] = movement;
                            applied[i] = true;
                        }
                    }

                    // 전체 제안을 함께 비교해야 같은 방향으로 옮겨진 이웃 특징의 간격을 불필요하게 막지 않습니다.
                    // 충돌한 이동은 되돌리고, 되돌린 위치와 다른 이동 사이의 충돌도 없어질 때까지 처리합니다.
                    double spacingSquared = parameters.FeatureSpacing * parameters.FeatureSpacing;
                    int restored = 0;
                    bool repeat;
                    do
                    {
                        repeat = false;
                        for (int i = 0; i < count; i++)
                        for (int j = i + 1; j < count; j++)
                        {
                            if ((!applied[i] && !applied[j]) || SquaredDistance(anchored[i].X, anchored[i].Y,
                                anchored[j].X, anchored[j].Y) >= spacingSquared) continue;
                            if (applied[i])
                            {
                                anchored[i] = features[i]; applied[i] = false; restored++; repeat = true;
                            }
                            if (applied[j])
                            {
                                anchored[j] = features[j]; applied[j] = false; restored++; repeat = true;
                            }
                        }
                    } while (repeat);

                    int appliedCount = 0;
                    double greatestMovement = 0;
                    for (int i = 0; i < count; i++)
                        if (applied[i]) { appliedCount++; greatestMovement = Math.Max(greatestMovement, movements[i]); }
                    timing.Details = TimingText("전체 특징={0}; 앵커 반영={1}; 원래 특징 유지={2}; 간격 충돌 복원={3}; 최대 이동={4:0.######}px; 최대 허용 이동={5}px; 방향 일치 하한={6}; 원본 필터 타일={7}; 특징 수·영역·원점·윤곽 경로 유지",
                        count, appliedCount, count - appliedCount, restored, greatestMovement,
                        maximumMovement, minimumAgreement, gradientTiming.BuildCount);
                    return anchored;
                }
                catch (Exception error)
                {
                    timing.Details = TimingText("전체 특징={0}; 앵커 반영=0; 원래 특징 유지={0}; 최대 이동=0px; 방향 일치 하한={1}; 원본 대응 처리 실패로 기존 특징 유지: {2}",
                        count, minimumAgreement, error.Message);
                    return features;
                }
            }
        }

        private static bool TryAnchorTrainingFeature(PyramidGradientSource gradients, Mat sourceMask, Feature original,
            cModelFinderRegion region, double cosine, double sine, double maximumMovement, double minimumAgreement,
            out Feature anchored, out double movement)
        {
            anchored = null; movement = 0;
            double projectedX = region.CenterX + cosine * original.X - sine * original.Y;
            double projectedY = region.CenterY + sine * original.X + cosine * original.Y;
            double expectedX = cosine * original.Gx - sine * original.Gy;
            double expectedY = sine * original.Gx + cosine * original.Gy;
            double expectedMagnitude = Math.Sqrt(expectedX * expectedX + expectedY * expectedY);
            if (!Finite(projectedX) || !Finite(projectedY) || !Finite(expectedMagnitude) || expectedMagnitude <= 1e-6) return false;
            expectedX /= expectedMagnitude; expectedY /= expectedMagnitude;
            int nearestX = (int)Math.Round(projectedX), nearestY = (int)Math.Round(projectedY);
            PyramidTile tile = gradients.GetSampleTile(nearestX, nearestY);
            double maximumDistanceSquared = maximumMovement * maximumMovement;
            double bestDistanceSquared = double.PositiveInfinity, bestAgreement = minimumAgreement;
            for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int x = nearestX + dx, y = nearestY + dy;
                // 3x3 가우시안·소벨의 5x5 지지 영역을 원본 영상과 마스크에서 확보합니다.
                if (x < 2 || y < 2 || x >= gradients.Width - 2 || y >= gradients.Height - 2) continue;
                double distanceSquared = SquaredDistance(x, y, projectedX, projectedY);
                if (distanceSquared > maximumDistanceSquared || distanceSquared > bestDistanceSquared) continue;
                double fromCenterX = x - region.CenterX, fromCenterY = y - region.CenterY;
                double localX = cosine * fromCenterX + sine * fromCenterY;
                double localY = -sine * fromCenterX + cosine * fromCenterY;
                if (Math.Abs(localX) > region.Width / 2.0 || Math.Abs(localY) > region.Height / 2.0) continue;
                if (!SourceFeatureMaskAllows(sourceMask, x, y)) continue;
                int mapX = x - tile.Bounds.X, mapY = y - tile.Bounds.Y;
                if (mapX < 0 || mapY < 0 || mapX >= tile.Map.Width || mapY >= tile.Map.Height) continue;
                int pixel = mapY * tile.Map.Width + mapX;
                double gx = tile.Map.X[pixel], gy = tile.Map.Y[pixel];
                double magnitude = Math.Sqrt(gx * gx + gy * gy);
                // 검색에서 신호가 약해 감쇠되는 픽셀은 새 학습 방향으로 올려 쓰지 않습니다.
                if (!Finite(magnitude) || magnitude < 0.999) continue;
                gx /= magnitude; gy /= magnitude;
                double agreement = expectedX * gx + expectedY * gy;
                if (agreement < minimumAgreement || (distanceSquared == bestDistanceSquared && agreement <= bestAgreement)) continue;
                anchored = new Feature
                {
                    X = localX, Y = localY,
                    Gx = cosine * gx + sine * gy,
                    Gy = -sine * gx + cosine * gy
                };
                bestDistanceSquared = distanceSquared; bestAgreement = agreement;
            }
            if (anchored == null) return false;
            movement = Math.Sqrt(bestDistanceSquared);
            return true;
        }

        private static bool SourceFeatureMaskAllows(Mat mask, int x, int y)
        {
            if (mask == null) return true;
            for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if (mask.At<byte>(y + dy, x + dx) != 0) return false;
            return true;
        }

        private static List<EdgePath> TracePaths(byte[] edges, int width, int height, double sx, double sy, double minimumLength)
        {
            var adjacency = new byte[edges.Length];
            var degree = new byte[edges.Length];
            var visited = new byte[edges.Length];
            for (int y = 1; y < height - 1; y++)
            for (int x = 1; x < width - 1; x++)
            {
                int index = y * width + x;
                if (edges[index] == 0) continue;
                for (int direction = 0; direction < 8; direction++)
                {
                    int dx = NeighborX[direction], dy = NeighborY[direction];
                    int neighbor = (y + dy) * width + x + dx;
                    if (edges[neighbor] == 0) continue;
                    // 한 픽셀 계단이나 직각 모서리를 대각선으로 건너뛰는 연결을 제외합니다.
                    if (dx != 0 && dy != 0 && (edges[y * width + x + dx] != 0 || edges[(y + dy) * width + x] != 0)) continue;
                    adjacency[index] |= (byte)(1 << direction);
                    degree[index]++;
                }
            }

            var paths = new List<EdgePath>();
            for (int pass = 0; pass < 2; pass++)
            for (int pixel = 0; pixel < edges.Length; pixel++)
            {
                if (degree[pixel] == 0 || (pass == 0 && degree[pixel] == 2)) continue;
                for (int direction = 0; direction < 8; direction++)
                {
                    int bit = 1 << direction;
                    if ((adjacency[pixel] & bit) == 0 || (visited[pixel] & bit) != 0) continue;
                    EdgePath path = TracePath(pixel, direction, adjacency, degree, visited, width, sx, sy);
                    if (path.Pixels.Length < 2 || path.Length < minimumLength) continue;
                    if (paths.Count < MaximumContourPaths) paths.Add(path);
                    else
                    {
                        int shortest = 0;
                        for (int i = 1; i < paths.Count; i++) if (paths[i].Length < paths[shortest].Length) shortest = i;
                        if (path.Length > paths[shortest].Length) paths[shortest] = path;
                    }
                }
            }
            return paths.OrderByDescending(path => path.Length).ThenBy(path => path.Pixels[0]).ToList();
        }

        private static EdgePath TracePath(int start, int initialDirection, byte[] adjacency, byte[] degree, byte[] visited,
            int width, double sx, double sy)
        {
            var pixels = new List<int> { start };
            var distance = new List<double> { 0 };
            int current = start, direction = initialDirection;
            while (true)
            {
                int next = current + NeighborY[direction] * width + NeighborX[direction];
                visited[current] |= (byte)(1 << direction);
                visited[next] |= (byte)(1 << ((direction + 4) % 8));
                double dx = NeighborX[direction] * sx, dy = NeighborY[direction] * sy;
                pixels.Add(next);
                distance.Add(distance[distance.Count - 1] + Math.Sqrt(dx * dx + dy * dy));
                if (next == start || degree[next] != 2) break;
                int nextDirection = -1;
                for (int candidate = 0; candidate < 8; candidate++)
                    if ((adjacency[next] & (1 << candidate)) != 0 && (visited[next] & (1 << candidate)) == 0)
                    { nextDirection = candidate; break; }
                if (nextDirection < 0) break;
                current = next; direction = nextDirection;
            }
            return new EdgePath { Pixels = pixels.ToArray(), Distance = distance.ToArray() };
        }

        private static List<SelectedFeature> SampleFeatures(List<EdgePath> paths, float[] gx, float[] gy, int width,
            double factor, double centerX, double centerY, double sx, double sy, double minimumSpacing, int limit)
        {
            var selected = new List<SelectedFeature>();
            double totalLength = paths.Sum(path => path.Length);
            double interval = Math.Max(minimumSpacing, totalLength / limit);
            double minimumDistanceSquared = minimumSpacing * minimumSpacing;
            for (int pathIndex = 0; pathIndex < paths.Count; pathIndex++)
            {
                EdgePath path = paths[pathIndex];
                int count = Math.Max(1, (int)Math.Floor(path.Length / interval));
                int cursor = 0;
                for (int sample = 0; sample < count; sample++)
                {
                    double target = (sample + 0.5) * path.Length / count;
                    while (cursor + 1 < path.Distance.Length && path.Distance[cursor + 1] < target) cursor++;
                    int nearest = cursor;
                    if (cursor + 1 < path.Distance.Length && target - path.Distance[cursor] > path.Distance[cursor + 1] - target) nearest++;
                    int pixel = path.Pixels[nearest];
                    double vx = gx[pixel] / sx, vy = gy[pixel] / sy;
                    double magnitude = Math.Sqrt(vx * vx + vy * vy);
                    if (magnitude <= 1e-6) continue;
                    var feature = new Feature { X = (pixel % width * factor - centerX) * sx, Y = (pixel / width * factor - centerY) * sy,
                        Gx = vx / magnitude, Gy = vy / magnitude };
                    if (selected.Any(item => SquaredDistance(item.Value.X, item.Value.Y, feature.X, feature.Y) < minimumDistanceSquared)) continue;
                    selected.Add(new SelectedFeature { Value = feature, PathIndex = pathIndex });
                }
            }
            if (selected.Count <= limit) return selected;
            // 설정한 최소 간격을 유지하면서 전체 윤곽에 고르게 분포한 일부 특징을 남깁니다.
            var bounded = new List<SelectedFeature>(limit);
            for (int i = 0; i < limit; i++) bounded.Add(selected[(int)((long)i * selected.Count / limit)]);
            return bounded;
        }

        private static PointF[][] BuildDisplayContours(EdgePath[] paths, int width, double factor, double centerX, double centerY, double sx, double sy)
        {
            var simplified = new List<PointF[]>();
            foreach (EdgePath path in paths)
            {
                PointF[] points = path.Pixels.Select(pixel => new PointF((float)((pixel % width * factor - centerX) * sx),
                    (float)((pixel / width * factor - centerY) * sy))).ToArray();
                simplified.Add(SimplifyContinuousPath(points, 0.35));
            }
            int baseCount = simplified.Sum(path => Math.Min(3, path.Length));
            int remainder = Math.Max(0, MaximumContourVertices - baseCount);
            int additionalCount = simplified.Sum(path => Math.Max(0, path.Length - 3));
            var result = new List<PointF[]>();
            foreach (PointF[] path in simplified)
            {
                int quota = Math.Min(3, path.Length);
                if (additionalCount > 0) quota += (int)((long)remainder * Math.Max(0, path.Length - 3) / additionalCount);
                quota = Math.Min(path.Length, quota);
                if (quota >= path.Length) result.Add(path);
                else
                {
                    var bounded = new PointF[quota];
                    for (int i = 0; i < quota; i++) bounded[i] = path[(int)((long)i * (path.Length - 1) / (quota - 1))];
                    result.Add(bounded);
                }
            }
            return result.ToArray();
        }

        private static PointF[] SimplifyContinuousPath(PointF[] points, double tolerance)
        {
            if (points.Length <= 2) return points;
            var keep = new bool[points.Length];
            keep[0] = true; keep[points.Length - 1] = true;
            var segments = new Stack<Tuple<int, int>>();
            segments.Push(Tuple.Create(0, points.Length - 1));
            double toleranceSquared = tolerance * tolerance;
            while (segments.Count > 0)
            {
                Tuple<int, int> segment = segments.Pop();
                int first = segment.Item1, last = segment.Item2, farthest = -1;
                double maximum = toleranceSquared;
                PointF a = points[first], b = points[last];
                double dx = b.X - a.X, dy = b.Y - a.Y, lengthSquared = dx * dx + dy * dy;
                for (int i = first + 1; i < last; i++)
                {
                    double t = lengthSquared == 0 ? 0 : Math.Max(0, Math.Min(1, ((points[i].X - a.X) * dx + (points[i].Y - a.Y) * dy) / lengthSquared));
                    double distance = SquaredDistance(points[i].X, points[i].Y, a.X + t * dx, a.Y + t * dy);
                    if (distance > maximum) { maximum = distance; farthest = i; }
                }
                if (farthest >= 0)
                {
                    keep[farthest] = true;
                    segments.Push(Tuple.Create(first, farthest));
                    segments.Push(Tuple.Create(farthest, last));
                }
            }
            return points.Where((point, index) => keep[index]).ToArray();
        }

        private static double SquaredDistance(double x1, double y1, double x2, double y2)
        {
            double dx = x1 - x2, dy = y1 - y2;
            return dx * dx + dy * dy;
        }
    }
}
