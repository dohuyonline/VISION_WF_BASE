using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private sealed class ContourCleanupSelection
        {
            public List<SelectedFeature> Selected;
            public int[] KeptFeatureIndexes;
            public EdgePath[] RemovedPaths = new EdgePath[0];
            public string Details = string.Empty;
            public double ElapsedMilliseconds;
        }

        private sealed class CleanupComponent
        {
            public int PixelCount, WeakPixelCount;
            public int MinX = int.MaxValue, MinY = int.MaxValue;
            public int MaxX = int.MinValue, MaxY = int.MinValue;
            public double Length, LongSpan;
        }

        private static ContourCleanupSelection CleanupTrainingContours(byte[] edges, float[] gx, float[] gy,
            int width, int height, double scaleX, double scaleY, List<EdgePath> paths,
            List<SelectedFeature> selected, cModelFinderTrainParameters parameters)
        {
            var watch = Stopwatch.StartNew();
            var result = new ContourCleanupSelection
            {
                Selected = selected,
                KeptFeatureIndexes = Enumerable.Range(0, selected.Count).ToArray()
            };
            string mode = parameters.ContourCleanup == eModelFinderContourCleanup.Strong ? "강하게" : "약하게";
            try
            {
                if (parameters.ContourCleanup == eModelFinderContourCleanup.Off)
                {
                    result.Details = TimingText("설정=끄기; 전체 특징={0}; 유지={0}; 제거=0; 기존 학습 유지", selected.Count);
                    return result;
                }
                if (selected.Count < 8)
                {
                    result.Details = TimingText("설정={0}; 전체 특징={1}; 유지={1}; 제거=0; 기존 특징이 8개 미만이므로 정리 생략",
                        mode, selected.Count);
                    return result;
                }

                bool strong = parameters.ContourCleanup == eModelFinderContourCleanup.Strong;
                double lengthLimit = Math.Max(strong ? 64 : 32, parameters.MinContourLength * (strong ? 3 : 2));
                double spanLimit = Math.Max(strong ? 24 : 12, parameters.MinContourLength * (strong ? 1.5 : 0.75));
                double gradientLimit = parameters.EdgeThreshold * (strong ? 2 : 1.5);
                double relativeLength = strong ? 0.10 : 0.05;
                double relativeSpan = strong ? 0.15 : 0.10;
                int[] labels;
                List<CleanupComponent> components = LabelCleanupComponents(edges, gx, gy, width, height,
                    scaleX, scaleY, gradientLimit, out labels);

                // 이미 채택한 특징이 있는 연결 윤곽끼리 비교합니다. 특징 없는 미세 잡티가 기준을 바꾸지 않습니다.
                var used = new HashSet<int>();
                foreach (SelectedFeature feature in selected)
                    used.Add(labels[paths[feature.PathIndex].Pixels[0]] - 1);
                double longest = used.Max(index => components[index].Length);
                double widest = used.Max(index => components[index].LongSpan);
                var removed = new HashSet<int>();
                foreach (int index in used)
                {
                    CleanupComponent component = components[index];
                    // 길이·긴 변·상대 크기·대비가 모두 작을 때만 제거합니다.
                    // 연결된 큰 형상의 짧은 가지는 독립적으로 판정하지 않습니다.
                    if (component.Length < lengthLimit && component.LongSpan < spanLimit
                        && component.Length < longest * relativeLength && component.LongSpan < widest * relativeSpan
                        && component.WeakPixelCount >= Math.Ceiling(component.PixelCount * 0.90))
                        removed.Add(index);
                }

                var keptIndexes = new List<int>(selected.Count);
                var removedPathIndexes = new HashSet<int>();
                for (int i = 0; i < selected.Count; i++)
                {
                    int pathIndex = selected[i].PathIndex;
                    if (removed.Contains(labels[paths[pathIndex].Pixels[0]] - 1)) removedPathIndexes.Add(pathIndex);
                    else keptIndexes.Add(i);
                }
                string limits = TimingText("길이<{0:0.###}px 및 최대 길이의 {1:0.#}%; 긴 변<{2:0.###}px 및 최대 긴 변의 {3:0.#}%; 화소 90% 이상 강도<{4:0.###}; 원본 좌표 단위; 특징 재배분 없음",
                    lengthLimit, relativeLength * 100, spanLimit, relativeSpan * 100, gradientLimit);
                if (keptIndexes.Count < 8)
                {
                    result.Details = TimingText("설정={0}; 특징 있는 연결 윤곽={1}; 전체 특징={2}; 유지={2}; 제거=0; 정리 취소: 예상 유지 특징={3}개로 최소 8개 미충족; {4}",
                        mode, used.Count, selected.Count, keptIndexes.Count, limits);
                    return result;
                }

                result.Selected = keptIndexes.Select(index => selected[index]).ToList();
                result.KeptFeatureIndexes = keptIndexes.ToArray();
                result.RemovedPaths = paths.Where((path, index) => removedPathIndexes.Contains(index)).ToArray();
                result.Details = TimingText("설정={0}; 특징 있는 연결 윤곽={1}; 유지 윤곽={2}; 제거 윤곽={3}; 전체 특징={4}; 유지={5}; 제거={6}; {7}",
                    mode, used.Count, used.Count - removed.Count, removed.Count, selected.Count,
                    keptIndexes.Count, selected.Count - keptIndexes.Count, limits);
                return result;
            }
            catch (Exception error)
            {
                // 선택 배열은 성공 직전까지 원본을 유지하며 오류가 나도 학습 결과를 잃지 않습니다.
                result.Selected = selected;
                result.KeptFeatureIndexes = Enumerable.Range(0, selected.Count).ToArray();
                result.RemovedPaths = new EdgePath[0];
                result.Details = TimingText("설정={0}; 전체 특징={1}; 유지={1}; 제거=0; 정리 취소: {2}",
                    mode, selected.Count, error.Message.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' '));
                return result;
            }
            finally
            {
                watch.Stop();
                result.ElapsedMilliseconds = watch.Elapsed.TotalMilliseconds;
            }
        }

        private static List<CleanupComponent> LabelCleanupComponents(byte[] edges, float[] gx, float[] gy,
            int width, int height, double scaleX, double scaleY, double gradientLimit, out int[] labels)
        {
            labels = new int[edges.Length];
            var components = new List<CleanupComponent>();
            var pending = new Queue<int>();
            double horizontal = Math.Abs(scaleX), vertical = Math.Abs(scaleY);
            double diagonal = Math.Sqrt(scaleX * scaleX + scaleY * scaleY);
            for (int start = 0; start < edges.Length; start++)
            {
                if (edges[start] == 0 || labels[start] != 0) continue;
                int label = components.Count + 1;
                var component = new CleanupComponent();
                labels[start] = label;
                pending.Enqueue(start);
                while (pending.Count > 0)
                {
                    int pixel = pending.Dequeue();
                    int x = pixel % width, y = pixel / width;
                    component.PixelCount++;
                    component.MinX = Math.Min(component.MinX, x); component.MaxX = Math.Max(component.MaxX, x);
                    component.MinY = Math.Min(component.MinY, y); component.MaxY = Math.Max(component.MaxY, y);
                    double magnitude = Math.Sqrt((double)gx[pixel] * gx[pixel] + (double)gy[pixel] * gy[pixel]);
                    if (magnitude < gradientLimit) component.WeakPixelCount++;
                    for (int direction = 0; direction < NeighborX.Length; direction++)
                    {
                        int dx = NeighborX[direction], dy = NeighborY[direction];
                        int nx = x + dx, ny = y + dy;
                        if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;
                        int neighbor = ny * width + nx;
                        if (edges[neighbor] == 0) continue;
                        // 분기나 대각 접점도 같은 연결 윤곽으로 묶어 작은 일부만 잘못 지우지 않습니다.
                        if (labels[neighbor] == 0) { labels[neighbor] = label; pending.Enqueue(neighbor); }
                        if (neighbor <= pixel) continue;
                        // 각 연결 길이는 한 번만 더하고 계단의 중복 대각선은 기존 경로 추적과 같이 제외합니다.
                        if (dx != 0 && dy != 0)
                        {
                            if (edges[y * width + nx] != 0 || edges[ny * width + x] != 0) continue;
                            component.Length += diagonal;
                        }
                        else component.Length += dx != 0 ? horizontal : vertical;
                    }
                }
                component.LongSpan = Math.Max((component.MaxX - component.MinX + 1) * horizontal,
                    (component.MaxY - component.MinY + 1) * vertical);
                components.Add(component);
            }
            return components;
        }
    }
}
