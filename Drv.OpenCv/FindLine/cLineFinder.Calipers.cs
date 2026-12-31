using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cLineFinder
    {
        private struct Edge
        {
            public double Offset, Contrast;
        }

        private static cLineFinderPoint FindCaliper(Mat gray, Rectangle bounds, System.Drawing.Size imageSize,
            cLineFinderParameters p, int index, double cx, double cy, double dx, double dy,
            double wx, double wy, CaliperWorker worker)
        {
            var diagnostics = new cLineFinderCaliperDiagnostics();
            var point = new cLineFinderPoint { CaliperIndex = index, X = cx, Y = cy, Diagnostics = diagnostics };
            int columns = (int)Math.Ceiling(p.SearchLength) + 1;
            diagnostics.SampleCount = columns;
            int rows = Math.Max(1, (int)Math.Ceiling(p.ProjectionLength));
            worker.Prepare(columns, rows);
            double step = p.SearchLength / (columns - 1);
            double widthStep = p.ProjectionLength / rows;
            double widthStart = -p.ProjectionLength / 2 + widthStep / 2;
            // 폭은 기준선과 평행하게 유지합니다. 검색각만 바뀌면 직사각형이 아닌
            // 평행사변형 영역을 읽어 엣지 양쪽의 밝기가 폭 방향으로 섞이지 않게 합니다.
            double originX = cx - dx * p.SearchLength / 2 + wx * widthStart - bounds.X;
            double originY = cy - dy * p.SearchLength / 2 + wy * widthStart - bounds.Y;
            diagnostics.AxisAlignedProjection = TryProjectAxisAligned(gray, originX, originY,
                dx * step, dy * step, wx * widthStep, wy * widthStep, columns, rows, worker);
            if (!diagnostics.AxisAlignedProjection)
            {
                worker.Transform.Set<double>(0, 0, dx * step);
                worker.Transform.Set<double>(0, 1, wx * widthStep);
                worker.Transform.Set<double>(0, 2, originX);
                worker.Transform.Set<double>(1, 0, dy * step);
                worker.Transform.Set<double>(1, 1, wy * widthStep);
                worker.Transform.Set<double>(1, 2, originY);
                Cv2.WarpAffine(gray, worker.Strip, worker.Transform, new OpenCvSharp.Size(columns, rows),
                    InterpolationFlags.Linear | InterpolationFlags.WarpInverseMap, BorderTypes.Constant, Scalar.All(0));
                Cv2.Reduce(worker.Strip, worker.Projection, ReduceDimension.Row, ReduceTypes.Avg, MatType.CV_64F);
                Marshal.Copy(worker.Projection.Ptr(0), worker.Profile, 0, columns);
            }
            double[] profile = worker.Profile, sum = worker.Sum;
            int[] invalid = worker.Invalid;
            for (int i = 0; i < columns; i++)
            {
                double offset = -p.SearchLength / 2 + i * step;
                double x = cx + dx * offset, y = cy + dy * offset;
                // 영상 추출과 같은 기준선축으로 양 끝 샘플을 검사하여 경계 밖의 검정 픽셀을 제외합니다.
                bool valid = Inside(x + wx * widthStart, y + wy * widthStart, imageSize)
                    && Inside(x - wx * widthStart, y - wy * widthStart, imageSize);
                if (valid) diagnostics.ValidSampleCount++;
                sum[i + 1] = sum[i] + (valid ? profile[i] : 0);
                invalid[i + 1] = invalid[i] + (valid ? 0 : 1);
            }
            int half = p.FilterHalfSize;
            double[] gradient = worker.Gradient;
            for (int i = 0; i < columns; i++) gradient[i] = double.NaN;
            for (int i = half; i < columns - half; i++)
            {
                if (invalid[i + half + 1] != invalid[i - half]) continue;
                gradient[i] = ((sum[i + half + 1] - sum[i + 1]) - (sum[i] - sum[i - half])) / half;
            }
            List<Edge> edges = worker.Edges;
            for (int i = half + 1; i < columns - half - 1; i++)
            {
                if (!Finite(gradient[i - 1]) || !Finite(gradient[i]) || !Finite(gradient[i + 1])) continue;
                double value = Math.Abs(gradient[i]);
                diagnostics.EvaluatedSampleCount++;
                if (double.IsNaN(diagnostics.MaxContrast) || value > diagnostics.MaxContrast)
                    diagnostics.MaxContrast = value;
                double before = Math.Abs(gradient[i - 1]), after = Math.Abs(gradient[i + 1]);
                if (value < p.ContrastThreshold || value < before || value <= after) continue;
                // 국소 최대값의 포물선 보간으로 소수 픽셀 위치를 계산합니다.
                double curvature = before - 2 * value + after;
                double correction = Math.Abs(curvature) < 1e-12 ? 0 : 0.5 * (before - after) / curvature;
                correction = Math.Max(-0.5, Math.Min(0.5, correction));
                var edge = new Edge
                {
                    Offset = -p.SearchLength / 2 + (i + correction) * step,
                    Contrast = gradient[i]
                };
                edges.Add(edge);
                if (Matches(edge, p.Edge0Polarity)) diagnostics.Edge0CandidateCount++;
                if (Matches(edge, p.Edge1Polarity)) diagnostics.Edge1CandidateCount++;
            }
            diagnostics.CandidateCount = edges.Count;

            int firstIndex = -1, secondIndex = -1;
            double bestScore = -1, bestDistance = double.MaxValue;
            if (!p.PairMode)
            {
                for (int i = 0; i < edges.Count; i++)
                {
                    Edge edge = edges[i];
                    if (!Matches(edge, p.Edge0Polarity)) continue;
                    double score = Math.Abs(edge.Contrast), distance = Math.Abs(edge.Offset);
                    if (score > bestScore || (score == bestScore && distance < bestDistance))
                    {
                        firstIndex = i; bestScore = score; bestDistance = distance;
                    }
                }
            }
            else
            {
                // 검색 방향 순서의 두 엣지를 선택합니다. 첫 번째 후보의 최댓값을 재사용합니다.
                int strongestFirstIndex = -1;
                for (int i = 0; i < edges.Count; i++)
                {
                    Edge edge = edges[i];
                    if (strongestFirstIndex >= 0 && Matches(edge, p.Edge1Polarity))
                    {
                        Edge strongestFirst = edges[strongestFirstIndex];
                        double score = Math.Abs(strongestFirst.Contrast) + Math.Abs(edge.Contrast);
                        double distance = Math.Abs((strongestFirst.Offset + edge.Offset) / 2);
                        if (score > bestScore || (score == bestScore && distance < bestDistance))
                        {
                            firstIndex = strongestFirstIndex; secondIndex = i;
                            bestScore = score; bestDistance = distance;
                        }
                    }
                    if (Matches(edge, p.Edge0Polarity) && (strongestFirstIndex < 0
                        || Math.Abs(edge.Contrast) > Math.Abs(edges[strongestFirstIndex].Contrast))) strongestFirstIndex = i;
                }
            }
            if (firstIndex < 0 || (p.PairMode && secondIndex < 0))
            {
                point.Message = GetCaliperFailureMessage(diagnostics, p);
                return point;
            }
            Edge first = edges[firstIndex];
            double location = p.PairMode ? (first.Offset + edges[secondIndex].Offset) / 2 : first.Offset;
            point.Found = true;
            point.X = cx + dx * location;
            point.Y = cy + dy * location;
            point.Contrast = p.PairMode ? bestScore / 2 : bestScore;
            point.Edge0X = cx + dx * first.Offset;
            point.Edge0Y = cy + dy * first.Offset;
            point.HasPair = p.PairMode;
            if (secondIndex >= 0)
            {
                Edge second = edges[secondIndex];
                point.Edge1X = cx + dx * second.Offset;
                point.Edge1Y = cy + dy * second.Offset;
            }
            return point;
        }

        private static string GetCaliperFailureMessage(cLineFinderCaliperDiagnostics diagnostics, cLineFinderParameters p)
        {
            if (diagnostics.ValidSampleCount == 0)
                return "검색 영역이 영상 범위를 벗어나 유효한 투영 샘플이 없습니다.";
            if (diagnostics.EvaluatedSampleCount == 0)
                return "영상 경계 때문에 필터와 엣지 판정에 필요한 연속 샘플이 부족합니다.";
            if (diagnostics.MaxContrast < p.ContrastThreshold)
                return "엣지 대비가 임계값보다 낮습니다.";
            if (diagnostics.CandidateCount == 0)
                return "검색 범위 안에서 엣지의 국소 최대값을 찾지 못했습니다.";
            if (diagnostics.Edge0CandidateCount == 0 || (p.PairMode && diagnostics.Edge1CandidateCount == 0))
                return "지정한 엣지 극성에 맞는 후보가 없습니다.";
            if (p.PairMode && diagnostics.CandidateCount < 2)
                return "엣지 쌍을 구성할 후보가 2개 미만입니다.";
            return p.PairMode ? "검색 방향 순서에 맞는 엣지 쌍을 찾지 못했습니다."
                : "임계값과 극성에 맞는 엣지를 찾지 못했습니다.";
        }

        private static bool Inside(double x, double y, System.Drawing.Size size)
        {
            return x >= 0 && y >= 0 && x <= size.Width - 1 && y <= size.Height - 1;
        }

        private static bool Matches(Edge edge, eLineFinderPolarity polarity)
        {
            return polarity == eLineFinderPolarity.Any
                || (polarity == eLineFinderPolarity.DarkToLight && edge.Contrast > 0)
                || (polarity == eLineFinderPolarity.LightToDark && edge.Contrast < 0);
        }
    }
}
