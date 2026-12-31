using System;
using System.Collections.Generic;
using System.Drawing;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private const int PyramidRecoveryRepresentativeLimit = 12;
        private const int PyramidRecoveryQueryLimit = 1296;

        private sealed class PyramidMicroStatistics
        {
            public long ScoredQueries;
            public long RecoveryQueries;
            public int RecoveryRepresentatives;
            public double BaselineBestScore = -1;
            public double RecoveredBestScore = -1;
        }

        private List<PyramidPose> PyramidTimedMicroRefine(List<PyramidPose> candidates, PyramidStage stage,
            cModelFinderSearchParameters parameters, ModelFinderTimingRecorder timings)
        {
            if (candidates.Count == 0) return candidates;
            if (stage.Level != 0) throw new InvalidOperationException("추가 미세 정밀화는 원본 해상도에서 수행해야 합니다.");
            stage.Diagnostics = new ModelFinderCandidateDiagnostics("추가 미세 정밀화", stage.Level);
            stage.DiagnosticStages.Add(stage.Diagnostics);
            stage.LastOperationUsedGpu = false;
            using (ModelFinderTimingScope measured = timings.Measure("검색 추가 미세 정밀화",
                TimingText("레벨=0; 입력 후보={0}; 출력 후보=미완료; 대표 후보 복구 최대={1}개/{2}회; 미세 위치 간격=0.125/0.0625; GPU 실패 시 원래 입력부터 CPU 재시도",
                    candidates.Count, PyramidRecoveryRepresentativeLimit, PyramidRecoveryQueryLimit)))
            {
                double radius = 0;
                Feature[] features = mModel.FinalFeatures != null && mModel.FinalFeatures.Length >= 8
                    ? mModel.FinalFeatures : mModel.Levels[0];
                for (int i = 0; i < features.Length; i++)
                {
                    if ((i & 63) == 0) stage.Budget();
                    radius = Math.Max(radius, Math.Sqrt(features[i].X * features[i].X + features[i].Y * features[i].Y));
                }
                var statistics = new PyramidMicroStatistics();
                List<PyramidPose> refined;
                if (!(parameters.UseGpu && stage.GpuRefinement != null
                    && stage.GpuRefinement.Prepare(stage.Gray, stage.Level)
                    && TryPyramidMicroRefineGpu(candidates, stage, parameters, radius, statistics, out refined)))
                {
                    // 실패한 GPU 시도의 좌표와 진단은 반영하지 않고 입력 후보 전체를 다시 채점합니다.
                    statistics = new PyramidMicroStatistics();
                    refined = PyramidMicroRefineCpu(candidates, stage, parameters, radius, statistics);
                }
                int improved = 0;
                for (int i = 0; i < refined.Count; i++)
                {
                    PyramidPose before = candidates[i], after = refined[i];
                    if (before.X != after.X || before.Y != after.Y || before.Angle != after.Angle || before.Scale != after.Scale) improved++;
                }
                measured.Details = TimingText("레벨=0; 입력 후보={0}; 출력 후보={1}; 미세 위치 간격=0.125/0.0625; 자세 개선 후보={2}; 전체 채점 수={3}; 채점={4}; "
                    + "복구 대표={5}/{6}; 복구 채점={7}/{8}; 복구 특징 끝점 이동=4/1픽셀; 복구 중심 간격=1/0.5픽셀; 각도+위치·배율+위치 결합; "
                    + "최고 점수(최종 특징 기준 재채점/복구 후/미세 조정 후)={9}/{10}/{11}; 후보 순서·개수 유지; 추가 중복 제거·점수 탈락 없음",
                    candidates.Count, refined.Count, improved, statistics.ScoredQueries, stage.LastOperationUsedGpu ? "GPU" : "CPU",
                    statistics.RecoveryRepresentatives, PyramidRecoveryRepresentativeLimit, statistics.RecoveryQueries, PyramidRecoveryQueryLimit,
                    PyramidMicroScoreText(statistics.BaselineBestScore), PyramidMicroScoreText(statistics.RecoveredBestScore), PyramidMicroScoreText(PyramidMicroBestScore(refined)));
                return refined;
            }
        }

        private List<PyramidPose> PyramidMicroRefineCpu(List<PyramidPose> candidates, PyramidStage stage,
            cModelFinderSearchParameters parameters, double radius, PyramidMicroStatistics statistics)
        {
            PyramidPose[] best = candidates.ToArray();
            // 이전 단계와 장치가 달라졌을 때도 같은 계산으로 시작 점수와 이동 점수를 비교합니다.
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                PyramidPose pose = best[i];
                // 탐색 특징으로 계산한 옛 점수는 최종 특징의 비교 기준으로 사용하지 않습니다.
                pose.Score = -1;
                best[i] = pose;
                PyramidTransform transform = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                if (PyramidRejectBoundary(stage, pose.X, pose.Y, pose.Angle, pose.Scale, transform)) continue;
                pose.Score = PyramidScore(stage.Gradients, null, transform.Features, transform.Features.Length,
                    pose.X - stage.Left, pose.Y - stage.Top, 0);
                statistics.ScoredQueries++;
                best[i] = pose;
            }
            Func<int, PyramidPose, PyramidTransform, bool> evaluate = (index, pose, transform) =>
            {
                stage.Budget();
                if (PyramidRejectBoundary(stage, pose.X, pose.Y, pose.Angle, pose.Scale, transform)) return true;
                double score = PyramidScore(stage.Gradients, null, transform.Features, transform.Features.Length,
                    pose.X - stage.Left, pose.Y - stage.Top, Math.Max(0, best[index].Score));
                statistics.ScoredQueries++;
                if (score > best[index].Score) { pose.Score = score; best[index] = pose; }
                return true;
            };
            statistics.BaselineBestScore = PyramidMicroBestScore(best);
            int[] representatives = PyramidRecoveryRepresentatives(best, stage);
            statistics.RecoveryRepresentatives = representatives.Length;
            long beforeRecovery = statistics.ScoredQueries;
            int remainingQueries = PyramidRecoveryQueryLimit;
            for (int pass = 0; pass < 2; pass++)
                for (int phase = 0; phase < 2; phase++)
                    PyramidRecoveryPhase(best, representatives, stage, parameters, radius,
                        pass == 0 ? 1 : 0.5, pass == 0 ? 4 : 1, phase, evaluate, ref remainingQueries);
            statistics.RecoveryQueries = statistics.ScoredQueries - beforeRecovery;
            statistics.RecoveredBestScore = PyramidMicroBestScore(best);
            for (int pass = 0; pass < 2; pass++)
            {
                double positionStep = pass == 0 ? 0.125 : 0.0625;
                double divisor = pass == 0 ? 2 : 4;
                for (int phase = 0; phase < 4; phase++)
                    PyramidMicroPhase(best, stage, parameters, radius, positionStep,
                        stage.FinalAngleStep / divisor, stage.FinalScaleStep / divisor, phase, evaluate);
            }
            stage.Budget();
            stage.LastOperationUsedGpu = false;
            return new List<PyramidPose>(best);
        }

        private bool TryPyramidMicroRefineGpu(List<PyramidPose> candidates, PyramidStage stage,
            cModelFinderSearchParameters parameters, double radius, PyramidMicroStatistics statistics,
            out List<PyramidPose> refined)
        {
            refined = null;
            PyramidStage attempt = PyramidGpuAttemptStage(stage, "추가 미세 정밀화");
            PyramidPose[] best = candidates.ToArray();
            var baselineScores = new double[best.Length];
            var baselineValid = new bool[best.Length];
            var baseline = new PyramidGpuQueryBatch(attempt, null, baselineScores);
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                PyramidPose pose = best[i];
                pose.Score = -1;
                best[i] = pose;
                PyramidTransform transform = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                if (PyramidRejectBoundary(attempt, pose.X, pose.Y, pose.Angle, pose.Scale, transform)) continue;
                baselineValid[i] = true;
                if (!baseline.Add(i, pose, transform.Features)) return false;
            }
            if (!baseline.Flush()) return false;
            for (int i = 0; i < best.Length; i++)
                if (baselineValid[i]) best[i].Score = baselineScores[i];

            var batch = new PyramidGpuQueryBatch(attempt, best, null);
            Func<int, PyramidPose, PyramidTransform, bool> evaluate = (index, pose, transform) =>
                PyramidAddGpuQuery(attempt, batch, index, pose, transform, 0);
            statistics.BaselineBestScore = PyramidMicroBestScore(best);
            int[] representatives = PyramidRecoveryRepresentatives(best, attempt);
            statistics.RecoveryRepresentatives = representatives.Length;
            int remainingQueries = PyramidRecoveryQueryLimit;
            for (int pass = 0; pass < 2; pass++)
            {
                for (int phase = 0; phase < 2; phase++)
                {
                    if (!PyramidRecoveryPhase(best, representatives, attempt, parameters, radius,
                        pass == 0 ? 1 : 0.5, pass == 0 ? 4 : 1, phase, evaluate, ref remainingQueries)) return false;
                    // 다음 묶음은 CPU와 같이 바로 앞 묶음의 최선 자세에서 시작합니다.
                    if (!batch.Flush()) return false;
                }
            }
            statistics.RecoveryQueries = batch.CompletedQueries;
            statistics.RecoveredBestScore = PyramidMicroBestScore(best);
            for (int pass = 0; pass < 2; pass++)
            {
                double positionStep = pass == 0 ? 0.125 : 0.0625;
                double divisor = pass == 0 ? 2 : 4;
                for (int phase = 0; phase < 4; phase++)
                {
                    if (!PyramidMicroPhase(best, attempt, parameters, radius, positionStep,
                        stage.FinalAngleStep / divisor, stage.FinalScaleStep / divisor, phase, evaluate)) return false;
                    if (!batch.Flush()) return false;
                }
            }
            stage.Budget();
            statistics.ScoredQueries = baseline.CompletedQueries + batch.CompletedQueries;
            refined = new List<PyramidPose>(best);
            // 두 단계가 모두 성공한 후에만 임시 진단과 후보를 검색 결과로 넘깁니다.
            PyramidCommitGpuDiagnostics(stage, attempt, statistics.ScoredQueries > 0);
            return true;
        }

        private static double PyramidMicroBestScore(IEnumerable<PyramidPose> poses)
        {
            double best = -1;
            foreach (PyramidPose pose in poses)
                if (Finite(pose.Score) && pose.Score > best) best = pose.Score;
            return best;
        }

        private static string PyramidMicroScoreText(double score)
        {
            return score < 0 ? "없음" : TimingText("{0:0.######}%", score * 100);
        }

        private static int[] PyramidRecoveryRepresentatives(PyramidPose[] poses, PyramidStage stage)
        {
            var ordered = new List<int>(poses.Length);
            for (int i = 0; i < poses.Length; i++)
                if (Finite(poses[i].Score) && poses[i].Score >= 0) ordered.Add(i);
            ordered.Sort((left, right) =>
            {
                int comparison = poses[right].Score.CompareTo(poses[left].Score);
                return comparison != 0 ? comparison : left.CompareTo(right);
            });
            var selected = new List<int>(PyramidRecoveryRepresentativeLimit);
            var selectedBounds = new List<PointF[]>(PyramidRecoveryRepresentativeLimit);
            foreach (int index in ordered)
            {
                stage.Budget();
                PyramidPose pose = poses[index];
                PyramidTransform transform = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                PointF[] bounds = GetFeatureCorners(pose, transform);
                bool represented = false;
                foreach (PointF[] previous in selectedBounds)
                    if (IntersectionOverUnion(previous, bounds) >= 0.35) { represented = true; break; }
                if (represented) continue;
                selected.Add(index);
                selectedBounds.Add(bounds);
                if (selected.Count == PyramidRecoveryRepresentativeLimit) break;
            }
            // 대표 선정에서 빠진 후보도 삭제하지 않고 기존 자세와 뒤의 미세 조정을 유지합니다.
            return selected.ToArray();
        }

        private static bool PyramidRecoveryPhase(PyramidPose[] best, int[] representatives, PyramidStage stage,
            cModelFinderSearchParameters parameters, double radius, double positionStep, double featureDisplacement,
            int phase, Func<int, PyramidPose, PyramidTransform, bool> evaluate, ref int remainingQueries)
        {
            foreach (int index in representatives)
            {
                stage.Budget();
                // 한 묶음의 기준 자세는 고정하여 CPU 즉시 채점과 GPU 배치 채점의 열거를 맞춥니다.
                PyramidPose basis = best[index];
                double angleStep = radius > 0 && basis.Scale > 0
                    ? 2 * Math.Asin(Math.Min(1, featureDisplacement / (2 * radius * basis.Scale))) * 180 / Math.PI : 0;
                double scaleStep = radius > 0 ? featureDisplacement / radius : 0;
                for (int variant = -1; variant <= 1; variant++)
                {
                    double angle = phase == 0 ? Clamp(basis.Angle + variant * angleStep, parameters.MinAngle, parameters.MaxAngle) : basis.Angle;
                    double scale = phase == 1 ? Clamp(basis.Scale + variant * scaleStep, parameters.MinScale, parameters.MaxScale) : basis.Scale;
                    if (variant != 0 && Math.Abs(angle - basis.Angle) < 1e-12 && Math.Abs(scale - basis.Scale) < 1e-12) continue;
                    PyramidTransform transform = stage.Transforms.Get(0, angle, scale);
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (variant == 0 && dx == 0 && dy == 0) continue;
                        if (remainingQueries <= 0) return true;
                        remainingQueries--;
                        var pose = new PyramidPose { X = basis.X + dx * positionStep, Y = basis.Y + dy * positionStep,
                            Angle = angle, Scale = scale };
                        if (!evaluate(index, pose, transform)) return false;
                    }
                }
            }
            return true;
        }

        private static bool PyramidMicroPhase(PyramidPose[] best, PyramidStage stage,
            cModelFinderSearchParameters parameters, double radius, double positionStep,
            double angleLimit, double scaleLimit, int phase,
            Func<int, PyramidPose, PyramidTransform, bool> evaluate)
        {
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                // 배치가 중간에 완료되어도 해당 후보의 기준 자세는 이번 순서 동안 바꾸지 않습니다.
                PyramidPose basis = best[i];
                if (phase == 0 || phase == 3)
                {
                    PyramidTransform transform = stage.Transforms.Get(0, basis.Angle, basis.Scale);
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        var pose = new PyramidPose { X = basis.X + dx * positionStep, Y = basis.Y + dy * positionStep,
                            Angle = basis.Angle, Scale = basis.Scale };
                        if (!evaluate(i, pose, transform)) return false;
                    }
                }
                else if (phase == 1)
                {
                    double angleStep = angleLimit;
                    if (radius > 0 && basis.Scale > 0)
                    {
                        // 회전으로 가장 먼 특징이 이동하는 현의 길이가 위치 간격을 넘지 않게 합니다.
                        double turn = 2 * Math.Asin(Math.Min(1, positionStep / (2 * radius * basis.Scale))) * 180 / Math.PI;
                        angleStep = Math.Min(angleStep, turn);
                    }
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        double angle = Clamp(basis.Angle + sign * angleStep, parameters.MinAngle, parameters.MaxAngle);
                        if (Math.Abs(angle - basis.Angle) < 1e-12) continue;
                        PyramidTransform transform = stage.Transforms.Get(0, angle, basis.Scale);
                        var pose = new PyramidPose { X = basis.X, Y = basis.Y, Angle = angle, Scale = basis.Scale };
                        if (!evaluate(i, pose, transform)) return false;
                    }
                }
                else
                {
                    double scaleStep = radius > 0 ? Math.Min(scaleLimit, positionStep / radius) : scaleLimit;
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        double scale = Clamp(basis.Scale + sign * scaleStep, parameters.MinScale, parameters.MaxScale);
                        if (Math.Abs(scale - basis.Scale) < 1e-12) continue;
                        PyramidTransform transform = stage.Transforms.Get(0, basis.Angle, scale);
                        var pose = new PyramidPose { X = basis.X, Y = basis.Y, Angle = basis.Angle, Scale = scale };
                        if (!evaluate(i, pose, transform)) return false;
                    }
                }
            }
            return true;
        }
    }
}
