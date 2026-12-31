using System;
using System.Collections.Generic;

namespace Drv.OpenCv
{
    public sealed partial class cLineFinder
    {
        private static void FitLine(cLineFinderParameters p, cLineFinderRunResult result)
        {
            var found = new List<cLineFinderPoint>();
            foreach (cLineFinderPoint point in result.Points)
            {
                point.Used = false;
                if (point.Found) found.Add(point);
            }
            int missing = p.CaliperCount - found.Count;
            int deduction = p.DecrementIgnoreCountForMissing ? Math.Min(p.IgnoreCount, missing) : 0;
            int maxIgnore = Math.Min(Math.Max(0, found.Count - 2), Math.Max(0, p.IgnoreCount - deduction));
            var diagnostics = new cLineFinderFitDiagnostics
            {
                RequestedIgnoreCount = p.IgnoreCount, MissingCaliperCount = missing,
                MissingDeductionCount = deduction, AllowedIgnoreCount = maxIgnore,
                DecrementIgnoreCountForMissing = p.DecrementIgnoreCountForMissing,
                AdaptiveIgnoreCount = true,
                OutlierMinDistance = p.OutlierMinDistance,
                Method = maxIgnore == 0 ? "직교 최소제곱" : "다수점 기준 자동 이상점 제외"
            };
            result.FitDiagnostics = diagnostics;
            if (found.Count < 2)
            {
                result.Message = "직선 계산에 필요한 엣지가 2개 미만입니다.";
                return;
            }
            var used = new List<cLineFinderPoint>(found);
            double cx, cy, dx, dy;
            if (maxIgnore > 0)
            {
                if (!TrySelectAdaptivePoints(p, found, maxIgnore, diagnostics, out used))
                {
                    result.Message = "제외 후 남은 검출점으로 직선을 계산할 수 없습니다.";
                    return;
                }
            }
            if (!LeastSquares(used, out cx, out cy, out dx, out dy))
            {
                result.Message = "검출점이 겹치거나 분산이 없어 직선을 계산할 수 없습니다.";
                return;
            }
            double expectedX = p.EndX - p.StartX, expectedY = p.EndY - p.StartY;
            if (dx * expectedX + dy * expectedY < 0) { dx = -dx; dy = -dy; }
            double length = Math.Sqrt(expectedX * expectedX + expectedY * expectedY);
            // 기존 선분과 같이 예상 중심을 검출 직선에 투영하고 예상 길이를 유지합니다.
            double along = ((p.StartX + p.EndX) / 2 - cx) * dx + ((p.StartY + p.EndY) / 2 - cy) * dy;
            double centerX = cx + along * dx, centerY = cy + along * dy;
            result.StartX = centerX - dx * length / 2;
            result.StartY = centerY - dy * length / 2;
            result.EndX = centerX + dx * length / 2;
            result.EndY = centerY + dy * length / 2;
            result.Angle = Math.Atan2(dy, dx) * 180 / Math.PI;
            double squared = 0;
            foreach (cLineFinderPoint point in result.Points)
            {
                if (!point.Found) continue;
                point.Residual = Math.Abs((point.X - cx) * dy - (point.Y - cy) * dx);
            }
            foreach (cLineFinderPoint point in used)
            {
                point.Used = true;
                squared += point.Residual * point.Residual;
            }
            foreach (cLineFinderPoint point in found)
                if (!point.Used) point.Message = "다수점 기준 직선의 이상점 판정 거리를 넘어 제외되었습니다.";
            diagnostics.IgnoredPointCount = found.Count - used.Count;
            result.RmsError = Math.Sqrt(squared / used.Count);
            result.Success = true;
            result.Message = "검출 완료";
        }

        private struct FitModel
        {
            internal double X, Y, Dx, Dy;
        }

        private struct RankedPoint : IComparable<RankedPoint>
        {
            internal cLineFinderPoint Point;
            internal double Error;

            public int CompareTo(RankedPoint other)
            {
                int comparison = Error.CompareTo(other.Error);
                return comparison != 0 ? comparison : Point.CaliperIndex.CompareTo(other.Point.CaliperIndex);
            }
        }

        private static bool TrySelectAdaptivePoints(cLineFinderParameters p, List<cLineFinderPoint> points,
            int maxIgnore, cLineFinderFitDiagnostics diagnostics, out List<cLineFinderPoint> selected)
        {
            selected = null;
            List<cLineFinderPoint> seedPoints;
            // 개수로 고른 부분집합은 초기 직선 추정에만 사용합니다. 여기서 빠진 정상점은 다시 포함합니다.
            int seedCount = Math.Max(points.Count - maxIgnore, points.Count / 2 + 1);
            if (!TrySelectRobustPoints(p, points, seedCount, out seedPoints)) return false;
            double cx, cy, dx, dy;
            if (!LeastSquares(seedPoints, out cx, out cy, out dx, out dy)) return false;
            var model = new FitModel { X = cx, Y = cy, Dx = dx, Dy = dy };
            double threshold = GetOutlierDistanceThreshold(points, p.OutlierMinDistance, ref model);
            if (!Finite(threshold)) return false;

            var ranked = new RankedPoint[points.Count];
            for (int pass = 0; pass < 3; pass++)
            {
                RankFitPoints(points, model, ranked);
                int candidateCount = 0;
                foreach (RankedPoint point in ranked)
                    if (point.Error > threshold) candidateCount++;
                int ignoreCount = Math.Min(maxIgnore, candidateCount);
                List<cLineFinderPoint> next = CollectRankedPoints(ranked, points.Count - ignoreCount);
                if (!LeastSquares(next, out cx, out cy, out dx, out dy)) break;

                bool same = selected != null && selected.Count == next.Count;
                if (same)
                    for (int i = 0; i < next.Count; i++)
                        if (selected[i].CaliperIndex != next[i].CaliperIndex) { same = false; break; }
                selected = next;
                diagnostics.OutlierDistanceThreshold = threshold;
                diagnostics.OutlierCandidateCount = candidateCount;
                if (same || candidateCount == 0) break;
                model = new FitModel { X = cx, Y = cy, Dx = dx, Dy = dy };
                // 제외할 때마다 허용 거리를 줄이지 않아 정상적인 흔들림까지 연쇄적으로 제거하지 않습니다.
            }
            return selected != null;
        }

        private static double GetOutlierDistanceThreshold(List<cLineFinderPoint> points, double minDistance, ref FitModel model)
        {
            var residuals = new double[points.Count];
            for (int i = 0; i < points.Count; i++)
                residuals[i] = (points[i].X - model.X) * model.Dy - (points[i].Y - model.Y) * model.Dx;
            Array.Sort(residuals);
            double center = MedianOfSorted(residuals);
            for (int i = 0; i < residuals.Length; i++) residuals[i] = Math.Abs(residuals[i] - center);
            Array.Sort(residuals);
            // 중앙값 절대편차로 일반적인 흔들림을 추정합니다. 큰 이상점 몇 개가 허용 거리를 키우지 않게 합니다.
            double sigma = 1.4826 * MedianOfSorted(residuals);
            // 설정한 최소 거리와 일반적인 흔들림의 3.5배 중 큰 값을 허용 거리로 사용합니다.
            double threshold = Math.Max(minDistance, 3.5 * sigma);
            model.X += center * model.Dy;
            model.Y -= center * model.Dx;
            return threshold;
        }

        private static double MedianOfSorted(double[] values)
        {
            int middle = values.Length / 2;
            return values.Length % 2 == 0 ? (values[middle - 1] + values[middle]) / 2 : values[middle];
        }

        private static bool TrySelectRobustPoints(cLineFinderParameters p, List<cLineFinderPoint> points,
            int keepCount, out List<cLineFinderPoint> selected)
        {
            double expectedX = p.EndX - p.StartX, expectedY = p.EndY - p.StartY;
            double length = Math.Sqrt(expectedX * expectedX + expectedY * expectedY);
            expectedX /= length;
            expectedY /= length;
            var best = new FitModel { X = p.StartX, Y = p.StartY, Dx = expectedX, Dy = expectedY };
            double bestScore = double.PositiveInfinity, bestAlignment = -1;
            var errors = new double[points.Count];
            // 제외 설정이 커도 작은 점 무리만으로 초기 직선을 정하지 않도록 과반수 이상의 지지를 비교합니다.
            int supportCount = Math.Max(keepCount, points.Count / 2 + 1);
            ConsiderFitModel(points, supportCount, errors, best, expectedX, expectedY,
                ref best, ref bestScore, ref bestAlignment);
            double cx, cy, dx, dy;
            if (LeastSquares(points, out cx, out cy, out dx, out dy))
                ConsiderFitModel(points, supportCount, errors, new FitModel { X = cx, Y = cy, Dx = dx, Dy = dy },
                    expectedX, expectedY, ref best, ref bestScore, ref bestAlignment);

            // 최대 16개 기준점의 쌍만 평가하여 캘리퍼가 많아져도 후보 수는 120개로 제한합니다.
            int anchors = Math.Min(16, points.Count);
            for (int a = 0; a < anchors - 1; a++)
            {
                cLineFinderPoint first = points[a * (points.Count - 1) / (anchors - 1)];
                for (int b = a + 1; b < anchors; b++)
                {
                    cLineFinderPoint second = points[b * (points.Count - 1) / (anchors - 1)];
                    double vx = second.X - first.X, vy = second.Y - first.Y;
                    double span = Math.Sqrt(vx * vx + vy * vy);
                    if (!Finite(span) || span < 1e-8) continue;
                    var candidate = new FitModel { X = first.X, Y = first.Y, Dx = vx / span, Dy = vy / span };
                    ConsiderFitModel(points, supportCount, errors, candidate, expectedX, expectedY,
                        ref best, ref bestScore, ref bestAlignment);
                }
            }
            selected = null;
            if (!Finite(bestScore)) return false;
            var ranked = new RankedPoint[points.Count];
            List<cLineFinderPoint> current = SelectClosestPoints(points, keepCount, best, ranked);
            // 선택된 점으로 다시 계산하고 가까운 점을 재선택합니다. 반복 수를 제한해 실행 시간을 예측 가능하게 합니다.
            for (int pass = 0; pass < 3; pass++)
            {
                if (!LeastSquares(current, out cx, out cy, out dx, out dy)) break;
                selected = current;
                var refined = new FitModel { X = cx, Y = cy, Dx = dx, Dy = dy };
                List<cLineFinderPoint> next = SelectClosestPoints(points, keepCount, refined, ranked);
                bool same = true;
                for (int i = 0; i < keepCount; i++)
                    if (next[i].CaliperIndex != current[i].CaliperIndex) { same = false; break; }
                if (same) break;
                current = next;
            }
            return selected != null;
        }

        private static void ConsiderFitModel(List<cLineFinderPoint> points, int supportCount, double[] errors,
            FitModel candidate, double expectedX, double expectedY,
            ref FitModel best, ref double bestScore, ref double bestAlignment)
        {
            for (int i = 0; i < points.Count; i++)
            {
                double residual = (points[i].X - candidate.X) * candidate.Dy - (points[i].Y - candidate.Y) * candidate.Dx;
                errors[i] = residual * residual;
                if (!Finite(errors[i])) return;
            }
            SelectFitError(errors, supportCount - 1);
            double score = 0;
            for (int i = 0; i < supportCount; i++) score += errors[i];
            double alignment = Math.Abs(candidate.Dx * expectedX + candidate.Dy * expectedY);
            if (score < bestScore || (score == bestScore && alignment > bestAlignment))
            {
                best = candidate;
                bestScore = score;
                bestAlignment = alignment;
            }
        }

        private static void SelectFitError(double[] values, int rank)
        {
            // 전체 정렬 대신 필요한 순위까지만 분할합니다. 앞쪽 rank+1개가 가장 가까운 점들의 오차입니다.
            int left = 0, right = values.Length - 1;
            while (left < right)
            {
                double pivot = values[left + (right - left) / 2];
                int i = left, j = right;
                while (i <= j)
                {
                    while (i <= right && values[i] < pivot) i++;
                    while (j >= left && values[j] > pivot) j--;
                    if (i <= j)
                    {
                        double swap = values[i]; values[i] = values[j]; values[j] = swap;
                        i++; j--;
                    }
                }
                if (rank <= j) right = j;
                else if (rank >= i) left = i;
                else break;
            }
        }

        private static List<cLineFinderPoint> SelectClosestPoints(List<cLineFinderPoint> points, int count,
            FitModel model, RankedPoint[] ranked)
        {
            RankFitPoints(points, model, ranked);
            return CollectRankedPoints(ranked, count);
        }

        private static void RankFitPoints(List<cLineFinderPoint> points, FitModel model, RankedPoint[] ranked)
        {
            for (int i = 0; i < points.Count; i++)
                ranked[i] = new RankedPoint
                {
                    Point = points[i],
                    Error = Math.Abs((points[i].X - model.X) * model.Dy - (points[i].Y - model.Y) * model.Dx)
                };
            Array.Sort(ranked);
        }

        private static List<cLineFinderPoint> CollectRankedPoints(RankedPoint[] ranked, int count)
        {
            var selected = new List<cLineFinderPoint>(count);
            for (int i = 0; i < count; i++) selected.Add(ranked[i].Point);
            selected.Sort((a, b) => a.CaliperIndex.CompareTo(b.CaliperIndex));
            return selected;
        }

        private static bool LeastSquares(List<cLineFinderPoint> points, out double cx, out double cy,
            out double dx, out double dy)
        {
            cx = cy = dx = dy = 0;
            if (points.Count < 2) return false;
            foreach (cLineFinderPoint point in points) { cx += point.X; cy += point.Y; }
            cx /= points.Count; cy /= points.Count;
            double xx = 0, xy = 0, yy = 0;
            foreach (cLineFinderPoint point in points)
            {
                double x = point.X - cx, y = point.Y - cy;
                xx += x * x; xy += x * y; yy += y * y;
            }
            double spread = Math.Sqrt((xx - yy) * (xx - yy) + 4 * xy * xy);
            if (!Finite(spread) || xx + yy < 1e-8 || spread < (xx + yy) * 1e-12) return false;
            // 수직선도 계산할 수 있도록 Y=aX+b 대신 직교 최소제곱을 사용합니다.
            double angle = 0.5 * Math.Atan2(2 * xy, xx - yy);
            dx = Math.Cos(angle); dy = Math.Sin(angle);
            return true;
        }
    }
}
