using System;
using System.Collections.Generic;
using System.Diagnostics;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private static void CaptureTrainingReference(TrainedModel model, ModelFinderTimingRecorder timings)
        {
            long started = Stopwatch.GetTimestamp();
            model.TrainingReferenceScore = null;
            try
            {
                cModelFinderRegion region = model.Parameters.TrainRegion;
                var transforms = new PyramidTransformCache(model, true);
                PyramidTransform transform = transforms.Get(0, 0, 1);
                // 원본 영상의 실제 픽셀을 사용합니다. 학습 패치와 자기 자신을 비교해 100점으로 만들지 않습니다.
                Rect roi = ClippedRectangle(region.CenterX + transform.MinFeatureX - 4,
                    region.CenterY + transform.MinFeatureY - 4,
                    region.CenterX + transform.MaxFeatureX + 5,
                    region.CenterY + transform.MaxFeatureY + 5, model.Source.Width, model.Source.Height);
                if (roi.Width <= 0 || roi.Height <= 0 || transform.Features.Length == 0)
                    throw new InvalidOperationException("학습 원본 기준 점수를 계산할 특징 영역이 없습니다.");
                using (Mat gray = ToGray(model.Source, roi))
                using (var gradients = new PyramidGradientSource(gray, false, () => { },
                    new ModelFinderGradientTiming(), PyramidOriginalGradientPixelBudget))
                {
                    double score = PyramidScore(gradients, null, transform.Features, transform.Features.Length,
                        region.CenterX - roi.X, region.CenterY - roi.Y, 0);
                    if (!Finite(score) || score < 0 || score > 1)
                        throw new InvalidOperationException("학습 원본 기준 점수가 유효하지 않습니다.");
                    model.TrainingReferenceScore = score;
                }
                model.TrainingReferenceDetails = TimingText(
                    "학습 원본 고정 자세; 채점=CPU; 중심=({0:0.######},{1:0.######}); 회전 변화=0; 배율=1; 특징={2}; 기준 점수={3:0.######}%; 특징 기준=최종 채점용; 점수 보정 없음",
                    region.CenterX, region.CenterY, transform.Features.Length, model.TrainingReferenceScore.Value * 100);
            }
            catch (Exception error)
            {
                // 진단을 만들 수 없어도 유효한 학습 모델과 검사 흐름을 유지합니다.
                model.TrainingReferenceDetails = "기준 점수 미산출; 학습 유지; 사유="
                    + error.Message.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
            }
            timings.AddSince("학습 원본 기준 점수 계산", started, model.TrainingReferenceDetails);
        }

        private void AppendReferenceScoreComparison(PyramidStage stage, List<PyramidPose> candidates,
            sModelFinderResult[] matches, ModelFinderTimingRecorder timings, bool compareCpuGpuScores)
        {
            PyramidPose best = new PyramidPose { Score = -1 };
            foreach (PyramidPose candidate in candidates)
                if (Finite(candidate.Score) && candidate.Score > best.Score) best = candidate;
            double returnedBest = -1;
            foreach (sModelFinderResult match in matches)
                if (Finite(match.Score) && match.Score > returnedBest) returnedBest = match.Score;
            string reference = mModel.TrainingReferenceScore.HasValue
                ? TimingText("{0:0.######}%", mModel.TrainingReferenceScore.Value * 100) : "미산출";
            string candidateScore = best.Score >= 0 ? TimingText("{0:0.######}%", best.Score * 100) : "없음";
            string returnedScore = returnedBest >= 0 ? TimingText("{0:0.######}%", returnedBest * 100) : "없음";
            string details = TimingText("학습 원본 고정자세 CPU 기준={0}; 현재 검색 영상 합격판정 전 최고={1}; 반환 최고={2}; 최종 채점={3}; "
                + "현재 영상과 학습 원본의 동일성은 확인하지 않음; 진단용 원점수 비교이며 점수 보정 없음",
                reference, candidateScore, returnedScore, stage.LastOperationUsedGpu ? "GPU" : "CPU");
            if (best.Score >= 0)
                details += TimingText("; 최고 후보 중심=({0:0.######},{1:0.######}); 회전 변화={2:0.######}; 배율={3:0.######}",
                    best.X, best.Y, best.Angle, best.Scale);
            if (mModel.TrainingReferenceScore.HasValue)
                details += TimingText("; 학습 기준 중심=({0:0.######},{1:0.######}); 학습 기준 회전 변화=0; 학습 기준 배율=1; 학습 영역 각도={2:0.######}",
                    mModel.Parameters.TrainRegion.CenterX, mModel.Parameters.TrainRegion.CenterY, mModel.Parameters.TrainRegion.Angle);
            if (!mModel.TrainingReferenceScore.HasValue)
                details += "; 기준 미산출 사유=" + mModel.TrainingReferenceDetails;
            timings.AddMilliseconds("학습 기준·검색 점수 비교", 0, "진단 정보(처리시간 아님); " + details);
            AppendSamePoseScoreComparison(stage, candidates, matches, timings, compareCpuGpuScores);
        }

        private void AppendSamePoseScoreComparison(PyramidStage stage, List<PyramidPose> candidates,
            sModelFinderResult[] matches, ModelFinderTimingRecorder timings, bool enabled)
        {
            const string timingName = "검색 반환 최고 동일 자세 CPU·GPU 비교";
            if (!enabled)
            {
                // 진단을 끈 검색은 CPU 기울기 타일을 추가로 만들거나 다시 채점하지 않습니다.
                timings.AddMilliseconds(timingName, 0, "진단 옵션=미사용; 비교 생략; 추가 CPU 채점=0회");
                return;
            }
            if (!stage.LastOperationUsedGpu || matches.Length == 0)
            {
                timings.AddMilliseconds(timingName, 0, "진단 옵션=사용; 비교 미실시; 사유="
                    + (!stage.LastOperationUsedGpu ? "최종 채점이 CPU이므로 비교할 GPU 점수 없음" : "반환 결과 없음"));
                return;
            }

            long started = Stopwatch.GetTimestamp();
            string details = "동일 자세 비교 미완료";
            try
            {
                stage.Budget();
                if (stage.Level != 0 || stage.Factor != 1)
                    throw new InvalidOperationException("동일 자세 점수 비교는 원본 해상도에서 수행해야 합니다.");
                sModelFinderResult best = matches[0];
                for (int i = 1; i < matches.Length; i++)
                    if (matches[i].Score > best.Score) best = matches[i];

                // 반환 좌표는 사용자 원점입니다. 반환에 사용한 후보를 찾아 원래 모델 중심을 그대로 사용합니다.
                PyramidPose pose;
                if (!TryFindReturnedScorePose(candidates, best, out pose))
                    throw new InvalidOperationException("최고 반환 결과에 대응하는 모델 중심을 찾지 못했습니다.");
                PyramidTransform transform = stage.Transforms.Get(0, pose.Angle, pose.Scale);
                double cpuScore = PyramidScore(stage.Gradients, null, transform.Features, transform.Features.Length,
                    pose.X - stage.Left, pose.Y - stage.Top, 0);
                if (!Finite(cpuScore) || cpuScore < 0 || cpuScore > 1)
                    throw new InvalidOperationException("동일 자세 CPU 점수가 유효하지 않습니다.");
                details = TimingText("진단 옵션=사용; 현재 검색 영상·동일 중심·동일 각도·동일 배율·동일 최종 특징; CPU={0:0.######}%; GPU={1:0.######}%; GPU-CPU={2:0.######}%p; 중심=({3:0.######},{4:0.######}); 회전 변화={5:0.######}; 배율={6:0.######}; 특징={7}; CPU 추가 채점=1회; GPU=실제 반환 점수 재사용; 점수 보정 없음",
                    cpuScore * 100, best.Score * 100, (best.Score - cpuScore) * 100,
                    pose.X, pose.Y, pose.Angle, pose.Scale, transform.Features.Length);
            }
            catch (Exception error) when (!(error is SearchExpiredException) && !(error is OperationCanceledException))
            {
                // 진단만 실패한 경우에는 이미 찾은 검사 결과를 그대로 반환합니다.
                details = "진단 옵션=사용; 동일 자세 비교 미산출; 검색 결과 유지; 사유="
                    + error.Message.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
            }
            finally
            {
                timings.AddSince(timingName, started,
                    "포함구간=검색 최종 채점·중복 제거·결과 생성; 추가 CPU 진단 시간(상위 시간과 합산 제외); " + details);
            }
        }

        private bool TryFindReturnedScorePose(List<PyramidPose> candidates, sModelFinderResult match, out PyramidPose pose)
        {
            double radians = (mModel.Parameters.TrainRegion.Angle + match.Angle) * Math.PI / 180.0;
            double cos = Math.Cos(radians), sin = Math.Sin(radians);
            foreach (PyramidPose candidate in candidates)
            {
                if (candidate.Angle != match.Angle || candidate.Scale != match.Scale) continue;
                double originX = candidate.X + candidate.Scale * (cos * mModel.OriginX - sin * mModel.OriginY);
                double originY = candidate.Y + candidate.Scale * (sin * mModel.OriginX + cos * mModel.OriginY);
                if (originX != match.X || originY != match.Y) continue;
                pose = candidate;
                return true;
            }
            pose = new PyramidPose();
            return false;
        }
    }
}
