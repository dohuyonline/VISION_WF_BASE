using System;
using System.Drawing;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private static string DescribeTrainedMask(TrainedModel model)
        {
            if (model == null) return "마스크 정보=학습 모델 없음";
            return TimingText("마스크 객체={0}; 원본 마스크 제외픽셀={1}; 학습 패치 제외값={2}/{3}; 학습 패치 5x5 확장 제외값={4}/{3}; "
                + "집계 기준=회색조 0 이외 값; 패치는 Nearest 변환·영상밖 제외값 포함; 영상 외곽 2px 제외는 별도; 집계 시점=학습만",
                model.HasExclusionMask ? "있음" : "없음", model.SourceMaskExcludedPixels,
                model.TrainingMaskExcludedPixels, model.TrainingMaskPixels, model.TrainingExpandedMaskExcludedPixels);
        }

        private void AppendSearchSummary(ModelFinderTimingRecorder timings, Bitmap image, Rect? roi, int startLevel,
            int initialCandidates, int finalCandidates, cModelFinderRunResult result, bool compareCpuGpuScores,
            CudaRefinementRun refinementGpu, double elapsedMilliseconds)
        {
            try
            {
                // 검색 중 얻은 수치와 학습 때 저장한 마스크 집계만 재사용합니다. 영상·마스크 순회나 해시는 하지 않습니다.
                string inputSize = image == null ? "없음" : TimingText("{0}x{1}", image.Width, image.Height);
                string trainingSize = mModel == null || mModel.Source == null ? "없음"
                    : TimingText("{0}x{1}", mModel.Source.Width, mModel.Source.Height);
                string roiText = roi.HasValue ? TimingText("{0}x{1}@({2},{3})", roi.Value.Width, roi.Value.Height,
                    roi.Value.X, roi.Value.Y) : "미준비";
                string levelText = startLevel < 0 ? "미준비" : TimingText("{0} (1/{1:0.####})", startLevel, System.Math.Pow(2, startLevel));
                string initialText = initialCandidates < 0 ? "미도달" : TimingText("{0}", initialCandidates);
                string finalText = finalCandidates < 0 ? "미도달" : TimingText("{0}", finalCandidates);
                long uploadedPixels = refinementGpu == null ? 0 : refinementGpu.UploadedPixelCount;
                double prepareMilliseconds = refinementGpu == null ? 0 : refinementGpu.UploadMilliseconds;
                double batchMilliseconds = refinementGpu == null ? 0 : refinementGpu.BatchScoreMilliseconds;
                string transferMode = refinementGpu == null ? "요청 없음" : refinementGpu.TransferMode;
                int fineCount = mModel == null || mModel.Levels.Count == 0 ? 0 : mModel.Levels[0].Length;
                int coarseCount = mModel == null || startLevel < 0 || startLevel >= mModel.Levels.Count
                    ? 0 : mModel.Levels[startLevel].Length;
                string details = TimingText("요약 정보(처리시간 아님); 검색 원본={0}; 학습 원본={1}; 검색 ROI={2}; {3}; "
                    + "검색 시작 레벨={4}; 탐색 원본 특징={5}; 시작 레벨 특징={6}; 초기 후보={7}; 최종 판정 입력 후보={8}; "
                    + "GPU 요청={9}; GPU 정밀화 실행={10}; 정밀화 영상 전송 방식={11}; 정밀화 실제 영상 전송={12}px/{13:0.###}MiB (회색조 1byte·필터 여백 포함); "
                    + "GPU 영상 준비={14:0.###}ms; GPU 배치={15:0.###}ms (부분 영상 전송 포함); 엔진 전체={16:0.###}ms; 동일 자세 CPU·GPU 비교 옵션={17}; 시간은 포함 구간이므로 합산 제외",
                    inputSize, trainingSize, roiText, DescribeTrainedMask(mModel), levelText, fineCount, coarseCount,
                    initialText, finalText, result.GpuRequested ? "사용" : "미사용", result.GpuRefinementUsed ? "사용" : "미사용",
                    transferMode, uploadedPixels, uploadedPixels / (1024.0 * 1024.0), prepareMilliseconds,
                    batchMilliseconds, elapsedMilliseconds, compareCpuGpuScores ? "켜기" : "끄기");
                timings.AddSummary("검색 비교 요약", details);
            }
            catch (Exception error)
            {
                // 정리 중 해제된 영상 등으로 진단만 실패해도 기존 검색 결과와 오류 처리를 덮어쓰지 않습니다.
                timings.AddSummary("검색 비교 요약", "요약 정보(처리시간 아님); 요약 생성 실패="
                    + error.Message.Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' '));
            }
        }
    }
}
