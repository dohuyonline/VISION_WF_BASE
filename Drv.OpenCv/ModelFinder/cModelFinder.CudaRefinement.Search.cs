using System;
using System.Collections.Generic;
using System.Drawing;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private sealed class PyramidGpuQueryBatch
        {
            private const int MaximumQueries = 4096;
            private readonly PyramidStage mStage;
            private readonly PyramidPose[] mBest;
            private readonly double[] mFinalScores;
            private readonly List<PyramidFeature[]> mFeatures = new List<PyramidFeature[]>(MaximumQueries);
            private readonly List<double> mCenters = new List<double>(MaximumQueries * 2);
            private readonly List<PyramidPose> mPoses = new List<PyramidPose>(MaximumQueries);
            private readonly List<int> mIndices = new List<int>(MaximumQueries);
            public long CompletedQueries { get; private set; }

            public PyramidGpuQueryBatch(PyramidStage stage, PyramidPose[] best, double[] finalScores)
            {
                mStage = stage; mBest = best; mFinalScores = finalScores;
            }

            public bool Add(int candidateIndex, PyramidPose pose, PyramidFeature[] features)
            {
                mFeatures.Add(features);
                mCenters.Add((pose.X - mStage.Left) / mStage.Factor);
                mCenters.Add((pose.Y - mStage.Top) / mStage.Factor);
                mPoses.Add(pose); mIndices.Add(candidateIndex);
                return mFeatures.Count < MaximumQueries || Flush();
            }

            public bool Flush()
            {
                if (mFeatures.Count == 0) return true;
                mStage.Budget();
                double[] scores;
                if (!mStage.GpuRefinement.Score(mFeatures.ToArray(), mCenters.ToArray(), out scores)) return false;
                // 후보 내부에서는 기존 평가 순서와 엄격한 비교를 유지하여 같은 점수의 첫 위치를 보존합니다.
                for (int i = 0; i < mFeatures.Count; i++)
                {
                    if ((i & 63) == 0) mStage.Budget();
                    int index = mIndices[i];
                    if (mBest != null)
                    {
                        if (scores[i] <= mBest[index].Score) continue;
                        PyramidPose pose = mPoses[i];
                        pose.Score = scores[i]; mBest[index] = pose;
                    }
                    else mFinalScores[index] = scores[i];
                }
                CompletedQueries += mFeatures.Count;
                mFeatures.Clear(); mCenters.Clear(); mPoses.Clear(); mIndices.Clear();
                return true;
            }
        }

        private static PyramidStage PyramidGpuAttemptStage(PyramidStage stage, string name)
        {
            // 실패한 GPU 단계의 진단이 CPU 재실행 결과에 섞이지 않도록 별도로 보관합니다.
            return new PyramidStage
            {
                Level = stage.Level, Left = stage.Left, Top = stage.Top, Factor = stage.Factor,
                Geometry = stage.Geometry, Transforms = stage.Transforms, Gradients = stage.Gradients,
                Gray = stage.Gray, GpuRefinement = stage.GpuRefinement, Budget = stage.Budget,
                Result = stage.Result, DiagnosticStages = stage.DiagnosticStages,
                Diagnostics = new ModelFinderCandidateDiagnostics(name, stage.Level)
            };
        }

        private static void PyramidCommitGpuDiagnostics(PyramidStage stage, PyramidStage attempt, bool usedGpu)
        {
            int index = stage.DiagnosticStages.IndexOf(stage.Diagnostics);
            if (index >= 0) stage.DiagnosticStages[index] = attempt.Diagnostics;
            else stage.DiagnosticStages.Add(attempt.Diagnostics);
            stage.Diagnostics = attempt.Diagnostics;
            stage.LastOperationUsedGpu = usedGpu;
        }

        private static bool PyramidAddGpuQuery(PyramidStage stage, PyramidGpuQueryBatch batch,
            int candidateIndex, PyramidPose pose, PyramidTransform transform, double tolerance)
        {
            stage.Budget();
            if (PyramidRejectBoundary(stage, pose.X, pose.Y, pose.Angle, pose.Scale, transform, tolerance)) return true;
            return batch.Add(candidateIndex, pose, transform.Features);
        }

        private bool TryPyramidRefineGpu(List<PyramidPose> candidates, PyramidStage stage,
            cModelFinderSearchParameters p, double angleStep, double scaleStep, double positionStep,
            bool finalPass, out List<PyramidPose> refined)
        {
            refined = null;
            PyramidStage attempt = PyramidGpuAttemptStage(stage, finalPass ? "원본 세부 정밀화" : "후보 정밀화");
            double fitTolerance = finalPass ? 0 : Math.Max(0.5, stage.Factor / 2);
            PyramidPose[] best = candidates.ToArray();
            for (int i = 0; i < best.Length; i++) best[i].Score = -1;
            var batch = new PyramidGpuQueryBatch(attempt, best, null);

            // 위치 25개는 각 입력 후보의 원래 위치를 기준으로 한 번에 평가합니다.
            for (int i = 0; i < candidates.Count; i++)
            {
                PyramidPose start = candidates[i];
                PyramidTransform transform = stage.Transforms.Get(stage.Level, start.Angle, start.Scale);
                for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                {
                    var pose = new PyramidPose { X = start.X + dx * positionStep, Y = start.Y + dy * positionStep,
                        Angle = start.Angle, Scale = start.Scale };
                    if (!PyramidAddGpuQuery(attempt, batch, i, pose, transform, fitTolerance)) return false;
                }
            }
            if (!batch.Flush()) return false;
            for (int i = 0; i < best.Length; i++)
                if (best[i].Score < 0)
                {
                    PyramidPose start = candidates[i];
                    attempt.Diagnostics.Reject(CandidateRejection.RefinementScore, start.X, start.Y, start.Angle, start.Scale);
                }

            // 각도 두 값은 위치 단계가 끝난 기준 각도에서 계산합니다. 배치 중 갱신된 각도로 다시 이동하지 않습니다.
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                PyramidPose basis = best[i];
                if (basis.Score < 0) continue;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    double angle = Clamp(basis.Angle + sign * angleStep, p.MinAngle, p.MaxAngle);
                    if (Math.Abs(angle - basis.Angle) < 1e-12) continue;
                    PyramidTransform transform = stage.Transforms.Get(stage.Level, angle, basis.Scale);
                    var pose = new PyramidPose { X = basis.X, Y = basis.Y, Angle = angle, Scale = basis.Scale };
                    if (!PyramidAddGpuQuery(attempt, batch, i, pose, transform, fitTolerance)) return false;
                }
            }
            if (!batch.Flush()) return false;

            // 배율은 각도 단계의 결과를 사용하고, 두 값 모두 같은 기준 배율에서 계산합니다.
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                PyramidPose basis = best[i];
                if (basis.Score < 0) continue;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    double scale = Clamp(basis.Scale + sign * scaleStep, p.MinScale, p.MaxScale);
                    if (Math.Abs(scale - basis.Scale) < 1e-12) continue;
                    PyramidTransform transform = stage.Transforms.Get(stage.Level, basis.Angle, scale);
                    var pose = new PyramidPose { X = basis.X, Y = basis.Y, Angle = basis.Angle, Scale = scale };
                    if (!PyramidAddGpuQuery(attempt, batch, i, pose, transform, fitTolerance)) return false;
                }
            }
            if (!batch.Flush()) return false;

            // 마지막 주변 위치 여덟 개도 이 단계 시작 위치를 고정하여 CPU 평가 순서를 따릅니다.
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                PyramidPose basis = best[i];
                if (basis.Score < 0) continue;
                PyramidTransform transform = stage.Transforms.Get(stage.Level, basis.Angle, basis.Scale);
                for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (dx == 0 && dy == 0) continue;
                    var pose = new PyramidPose { X = basis.X + dx * positionStep * 0.5,
                        Y = basis.Y + dy * positionStep * 0.5, Angle = basis.Angle, Scale = basis.Scale };
                    if (!PyramidAddGpuQuery(attempt, batch, i, pose, transform, fitTolerance)) return false;
                }
            }
            if (!batch.Flush()) return false;

            double shortSide = Math.Min(mModel.Parameters.TrainRegion.Width, mModel.Parameters.TrainRegion.Height);
            var pool = new PyramidCandidatePool(PyramidCandidateCapacity(p, false, finalPass),
                Math.Max(0.75, shortSide * p.MinScale * 0.08), Math.Max(1e-10, angleStep * 0.49),
                Math.Max(1e-10, scaleStep * 0.49), attempt.Diagnostics);
            // 모든 GPU 호출이 성공한 뒤에만 입력 후보 순서대로 보관함을 구성합니다.
            for (int i = 0; i < best.Length; i++)
            {
                stage.Budget();
                PyramidPose pose = best[i];
                if (pose.Score < 0) continue;
                if (pose.Score >= p.MinScore * 0.45) pool.Add(pose);
                else attempt.Diagnostics.Reject(CandidateRejection.RefinementScore, pose.X, pose.Y, pose.Angle, pose.Scale, pose.Score);
            }
            refined = pool.Ordered();
            stage.Budget();
            PyramidCommitGpuDiagnostics(stage, attempt, batch.CompletedQueries > 0);
            return true;
        }

        private bool TryPyramidCollectGpu(List<PyramidPose> candidates, PyramidStage stage,
            cModelFinderSearchParameters p, out sModelFinderResult[] matches)
        {
            matches = null;
            if (stage.Level != 0) throw new InvalidOperationException("최종 모델 점수는 원본 해상도에서 계산해야 합니다.");
            PyramidStage attempt = PyramidGpuAttemptStage(stage, "최종 판정");
            var scores = new double[candidates.Count];
            var valid = new bool[candidates.Count];
            var batch = new PyramidGpuQueryBatch(attempt, null, scores);
            for (int i = 0; i < candidates.Count; i++)
            {
                stage.Budget();
                PyramidPose pose = candidates[i];
                PyramidTransform transform = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                if (PyramidRejectBoundary(attempt, pose.X, pose.Y, pose.Angle, pose.Scale, transform)) continue;
                valid[i] = true;
                if (!batch.Add(i, pose, transform.Features)) return false;
            }
            if (!batch.Flush()) return false;

            var qualified = new List<PyramidPose>();
            var featureBounds = new List<PointF[]>();
            for (int i = 0; i < candidates.Count; i++)
            {
                stage.Budget();
                if (!valid[i]) continue;
                PyramidPose pose = candidates[i];
                double score = scores[i];
                if (score < p.MinScore)
                {
                    attempt.Diagnostics.Reject(CandidateRejection.FinalScore, pose.X, pose.Y, pose.Angle, pose.Scale, score);
                    continue;
                }
                PyramidTransform transform = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                PointF[] bounds = GetFeatureCorners(pose, transform);
                bool duplicate = false;
                for (int previous = 0; previous < featureBounds.Count; previous++)
                    if (IntersectionOverUnion(featureBounds[previous], bounds) > p.MaxOverlap) { duplicate = true; break; }
                if (duplicate)
                {
                    attempt.Diagnostics.Reject(CandidateRejection.Overlap, pose.X, pose.Y, pose.Angle, pose.Scale, score);
                    continue;
                }
                pose.Score = score; qualified.Add(pose); featureBounds.Add(bounds);
            }

            int returnCount = p.FindAllMatches ? qualified.Count : Math.Min(p.MaxCount, qualified.Count);
            var results = new List<sModelFinderResult>(returnCount);
            for (int i = 0; i < qualified.Count; i++)
            {
                stage.Budget();
                PyramidPose pose = qualified[i];
                if (i >= returnCount)
                {
                    attempt.Diagnostics.Reject(CandidateRejection.ResultLimit, pose.X, pose.Y, pose.Angle, pose.Scale, pose.Score);
                    continue;
                }
                results.Add(ToResult(new Candidate { X = pose.X, Y = pose.Y, Angle = pose.Angle, Scale = pose.Scale, Score = pose.Score }));
            }
            matches = results.ToArray();
            stage.Budget();
            stage.Result.QualifiedMatchCount = qualified.Count;
            stage.Result.ResultLimitReached = returnCount < qualified.Count;
            PyramidCommitGpuDiagnostics(stage, attempt, batch.CompletedQueries > 0);
            return true;
        }

        private static string PyramidGpuExecutionScope(cModelFinderRunResult result)
        {
            if (result.GpuCoarseUsed && result.GpuRefinementUsed) return "초기 후보+정밀화 GPU; 경계·중복 제거·결과 변환 CPU";
            if (result.GpuRefinementUsed) return "초기 후보 CPU; 정밀화 GPU; 경계·중복 제거·결과 변환 CPU";
            if (result.GpuCoarseUsed) return "초기 후보 GPU; 정밀화 CPU";
            return "CPU";
        }
    }
}
