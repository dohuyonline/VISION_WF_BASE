using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using CvSize = OpenCvSharp.Size;

namespace Drv.OpenCv
{
    /// <summary>
    /// 얇은 윤곽의 기울기와 단계별 축소 영상을 이용하는 모델 검색기입니다.
    /// 입력 비트맵은 호출 중에만 빌려 쓰며 학습 데이터와 반환 미리보기는 별도 복사본입니다.
    /// 한 인스턴스의 학습·검색·저장 작업은 순차적으로 처리합니다.
    /// </summary>
    public sealed partial class cModelFinder : IDisposable
    {
        private readonly object mSync = new object();
        private TrainedModel mModel;
        private bool mDisposed;

        private sealed class Feature
        {
            public double X, Y, Gx, Gy;
        }

        private sealed class GradientMap
        {
            public int Width, Height;
            public float[] X, Y;
        }

        private sealed class GradientWorkspace : IDisposable
        {
            public readonly Mat Blurred, Gx, Gy;

            public GradientWorkspace()
            {
                try
                {
                    Blurred = new Mat();
                    Gx = new Mat();
                    Gy = new Mat();
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            public void Dispose()
            {
                Gy?.Dispose();
                Gx?.Dispose();
                Blurred?.Dispose();
            }
        }

        private sealed class TrainedModel : IDisposable
        {
            public cModelFinderTrainParameters Parameters;
            public Bitmap Source, Mask, Preview;
            public readonly List<Feature[]> Levels = new List<Feature[]>();
            // 탐색 피라미드는 기존 특징을 유지하고, 원본 픽셀 대응 특징은 마지막 정밀화·채점에서만 사용합니다.
            public Feature[] FinalFeatures = new Feature[0];
            public PointF[][] Contours = new PointF[0][];
            public PointF[][] RemovedContours = new PointF[0][];
            public double OriginX, OriginY;
            public double? TrainingReferenceScore;
            public string TrainingReferenceDetails = string.Empty;
            // 마스크 내용은 학습할 때만 집계하고 검색에서는 저장된 수치만 읽습니다.
            public bool HasExclusionMask;
            public long SourceMaskExcludedPixels, TrainingMaskExcludedPixels;
            public long TrainingExpandedMaskExcludedPixels, TrainingMaskPixels;
            public void Dispose()
            {
                Source?.Dispose();
                Mask?.Dispose();
                Preview?.Dispose();
            }
        }

        private sealed class Candidate
        {
            public double X, Y, Angle, Scale, Score;
        }

        private sealed class SearchExpiredException : Exception { }

        public bool IsTrained()
        {
            lock (mSync) return !mDisposed && mModel != null;
        }

        public Bitmap GetTrainedImage()
        {
            lock (mSync) return mModel == null || mDisposed ? null : (Bitmap)mModel.Preview.Clone();
        }

        public PointF GetTrainedOrigin()
        {
            lock (mSync)
            {
                if (mModel == null || mDisposed) return PointF.Empty;
                cModelFinderRegion r = mModel.Parameters.TrainRegion;
                return new PointF((float)(mModel.OriginX * mModel.Preview.Width / r.Width + (mModel.Preview.Width - 1) / 2.0),
                    (float)(mModel.OriginY * mModel.Preview.Height / r.Height + (mModel.Preview.Height - 1) / 2.0));
            }
        }

        /// <summary>실제 매칭에 쓰는 특징을 정규화한 미리보기의 픽셀 좌표로 반환합니다.</summary>
        public PointF[] GetTrainedFeatures()
        {
            lock (mSync)
            {
                if (mDisposed || mModel == null) return new PointF[0];
                return mModel.Levels[0].Select(f => PreviewPoint(f.X, f.Y)).ToArray();
            }
        }

        /// <summary>채택한 개별 윤곽을 정규화한 미리보기의 픽셀 좌표로 반환합니다.</summary>
        public PointF[][] GetTrainedContours()
        {
            lock (mSync)
            {
                if (mDisposed || mModel == null) return new PointF[0][];
                return mModel.Contours.Select(path => path.Select(p => PreviewPoint(p.X, p.Y)).ToArray()).ToArray();
            }
        }

        /// <summary>윤곽 정리에서 제외한 경로를 학습 미리보기 좌표로 반환합니다. 검색에는 사용하지 않습니다.</summary>
        public PointF[][] GetRemovedTrainingContours()
        {
            lock (mSync)
            {
                if (mDisposed || mModel == null) return new PointF[0][];
                return mModel.RemovedContours.Select(path => path.Select(p => PreviewPoint(p.X, p.Y)).ToArray()).ToArray();
            }
        }

        private PointF PreviewPoint(double x, double y)
        {
            cModelFinderRegion region = mModel.Parameters.TrainRegion;
            return new PointF((float)(x * mModel.Preview.Width / region.Width + (mModel.Preview.Width - 1) / 2.0),
                (float)(y * mModel.Preview.Height / region.Height + (mModel.Preview.Height - 1) / 2.0));
        }

        /// <summary>마스크의 흰색 픽셀은 제외하고 검은색 픽셀은 사용합니다. null이면 제외 영역이 없습니다.</summary>
        public bool Train(Bitmap image, cModelFinderTrainParameters parameters, Bitmap exclusionMask, out string message)
        {
            Stopwatch trainWatch = Stopwatch.StartNew();
            var timings = new ModelFinderTimingRecorder();
            long lockStarted = Stopwatch.GetTimestamp();
            lock (mSync)
            {
                timings.AddSince("학습 잠금 대기", lockStarted, string.Empty);
                TrainedModel replacement = null;
                string outcome = "실패";
                ModelFinderTimingScope preparation = timings.Measure("학습 입력 준비·영역 보정", "완료 전");
                try
                {
                    ThrowIfDisposed();
                    if (image == null) throw new ArgumentException("학습 이미지가 없습니다.");
                    if (parameters == null) throw new ArgumentException("학습 설정이 없습니다.");
                    ValidateTraining(parameters);
                    ValidateRegion(parameters.TrainRegion);
                    if (!Finite(parameters.OriginX) || !Finite(parameters.OriginY))
                        throw new ArgumentException("모델 원점이 올바르지 않습니다.");
                    if (exclusionMask != null && exclusionMask.Size != image.Size)
                        throw new ArgumentException("마스크와 원본 이미지 크기가 다릅니다.");
                    cModelFinderRegion region = CloneRegion(parameters.TrainRegion);
                    foreach (PointF corner in Corners(region.CenterX, region.CenterY, region.Width, region.Height, region.Angle))
                        if (corner.X < -0.501 || corner.Y < -0.501 || corner.X > image.Width - 0.499 || corner.Y > image.Height - 0.499)
                            throw new ArgumentException("학습 영역 전체가 이미지 안에 있어야 합니다.");
                    int width = Math.Max(1, (int)Math.Round(region.Width));
                    int height = Math.Max(1, (int)Math.Round(region.Height));
                    if (width < 8 || height < 8) throw new ArgumentException("학습 영역은 최소 8 x 8 픽셀이어야 합니다.");
                    replacement = new TrainedModel
                    {
                        Parameters = new cModelFinderTrainParameters { TrainRegion = region, OriginX = parameters.OriginX, OriginY = parameters.OriginY,
                            EdgeThreshold = parameters.EdgeThreshold, MinContourLength = parameters.MinContourLength,
                            FeatureSpacing = parameters.FeatureSpacing, ContourCleanup = parameters.ContourCleanup },
                        Source = (Bitmap)image.Clone(),
                        HasExclusionMask = exclusionMask != null
                    };
                    if (exclusionMask != null) replacement.Mask = (Bitmap)exclusionMask.Clone();
                    double radians = region.Angle * Math.PI / 180.0;
                    double cos = Math.Cos(radians), sin = Math.Sin(radians);
                    double originDx = parameters.OriginX - region.CenterX, originDy = parameters.OriginY - region.CenterY;
                    replacement.OriginX = cos * originDx + sin * originDy;
                    replacement.OriginY = -sin * originDx + cos * originDy;
                    using (Mat source = ToGray(image))
                    using (Mat sourceMask = exclusionMask == null ? new Mat(image.Height, image.Width, MatType.CV_8UC1, Scalar.Black) : ToGray(exclusionMask))
                    using (Mat transform = new Mat(2, 3, MatType.CV_64FC1))
                    using (Mat patch = new Mat())
                    using (Mat maskPatch = new Mat())
                    {
                        // 0이 아닌 회색조 값이 실제 제외 영역입니다. 빈 마스크 객체와 구별하기 위해 학습 때 한 번만 셉니다.
                        replacement.SourceMaskExcludedPixels = exclusionMask == null ? 0 : Cv2.CountNonZero(sourceMask);
                        double sx = region.Width / width, sy = region.Height / height;
                        double cx = (width - 1) / 2.0, cy = (height - 1) / 2.0;
                        Rect alignedCrop;
                        string samplingDetails;
                        if (TryGetAlignedTrainingCrop(region, width, height, source.Width, source.Height, out alignedCrop))
                        {
                            // 픽셀 중심이 정확히 일치할 때만 원본 화소를 그대로 복사합니다.
                            // 영상과 마스크는 같은 ROI를 사용하며 학습 영역과 원점은 변경하지 않습니다.
                            using (Mat sourceRoi = new Mat(source, alignedCrop)) sourceRoi.CopyTo(patch);
                            using (Mat maskRoi = new Mat(sourceMask, alignedCrop)) maskRoi.CopyTo(maskPatch);
                            samplingDetails = TimingText("원본 ROI 직접 복사(보간 없음); ROI=({0},{1},{2},{3})",
                                alignedCrop.X, alignedCrop.Y, alignedCrop.Width, alignedCrop.Height);
                        }
                        else
                        {
                            // 소수 위치·배율·회전은 기존 역방향 변환을 유지하며 정수 위치로 맞추지 않습니다.
                            transform.Set(0, 0, cos * sx); transform.Set(0, 1, -sin * sy);
                            transform.Set(1, 0, sin * sx); transform.Set(1, 1, cos * sy);
                            transform.Set(0, 2, region.CenterX - cos * sx * cx + sin * sy * cy);
                            transform.Set(1, 2, region.CenterY - sin * sx * cx - cos * sy * cy);
                            Cv2.WarpAffine(source, patch, transform, new CvSize(width, height), InterpolationFlags.Linear | InterpolationFlags.WarpInverseMap, BorderTypes.Replicate);
                            Cv2.WarpAffine(sourceMask, maskPatch, transform, new CvSize(width, height), InterpolationFlags.Nearest | InterpolationFlags.WarpInverseMap, BorderTypes.Constant, Scalar.White);
                            samplingDetails = "WarpAffine 보간(영상 Linear, 마스크 Nearest)";
                        }
                        replacement.TrainingMaskExcludedPixels = Cv2.CountNonZero(maskPatch);
                        replacement.TrainingMaskPixels = (long)maskPatch.Width * maskPatch.Height;
                        replacement.Preview = BitmapConverter.ToBitmap(patch);
                        Mat current = patch.Clone(), currentMask = maskPatch.Clone();
                        Feature[] fineFeatures = null;
                        preparation.Details = TimingText("입력={0}x{1}; 학습 영상={2}x{3}; 레벨=0; 축소=1/1; 마스크={4}; 픽셀 추출={5}; 배율=({6:R},{7:R}); 각도={8:R}",
                            image.Width, image.Height, width, height, exclusionMask == null ? "없음" : "사용",
                            samplingDetails, sx, sy, region.Angle);
                        preparation.Dispose(); preparation = null;
                        try
                        {
                            for (int level = 0; level <= 7; level++)
                            {
                                Feature[] features;
                                using (ModelFinderTimingScope featureTiming = timings.Measure(level == 0 ? "학습 원본 윤곽·특징 생성" : "학습 축소 특징 생성",
                                    TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}; 특징 생성 완료 전", level, Math.Pow(2, level), current.Width, current.Height)))
                                {
                                    if (level == 0)
                                    {
                                        TrainingLevel extracted = ExtractFeatures(current, currentMask, 1, cx, cy, sx, sy,
                                            256, replacement.Parameters, null, width, height);
                                        // 원본 특징을 탐색용으로 보존하여 픽셀 대응이 축소 모델과 후보 선택을 바꾸지 않게 합니다.
                                        features = extracted.Features;
                                        fineFeatures = features;
                                        // 정리 전 전체 특징으로 먼저 보정한 뒤 제외된 점만 빼서, 남긴 점의 보정 위치도 유지합니다.
                                        Feature[] anchored = AnchorTrainingFeaturesToSource(source, exclusionMask == null ? null : sourceMask,
                                            extracted.AllFeatures, replacement.Parameters, timings);
                                        replacement.FinalFeatures = extracted.KeptFeatureIndexes.Select(index => anchored[index]).ToArray();
                                        replacement.Contours = extracted.Contours;
                                        replacement.RemovedContours = extracted.RemovedContours;
                                        replacement.TrainingExpandedMaskExcludedPixels = extracted.ExpandedMaskExcludedPixels;
                                        timings.AddMilliseconds("학습 윤곽 정리", extracted.CleanupElapsedMilliseconds,
                                            "포함구간=학습 원본 윤곽·특징 생성; " + extracted.CleanupDetails);
                                        timings.AddMilliseconds("학습 마스크 내용", 0,
                                            "진단 정보(처리시간 아님); " + DescribeTrainedMask(replacement));
                                    }
                                    else
                                    {
                                        // 학습에서 채택한 원본 특징만 투영합니다. 단계마다 윤곽을 다시 선택하지 않습니다.
                                        features = BuildCoarseModelFeatures(current, currentMask, fineFeatures,
                                            Math.Pow(2, level), cx, cy, sx, sy, 96);
                                    }
                                    featureTiming.Details = TimingText("레벨={0}; 축소=1/{1:0.####}; 영상={2}x{3}; 입력 특징={4}; 출력 특징={5}",
                                        level, Math.Pow(2, level), current.Width, current.Height, level == 0 ? 0 : fineFeatures.Length, features.Length);
                                }
                                if (features.Length < 8)
                                {
                                    if (level == 0) throw new ArgumentException("유효한 윤곽 특징이 8개 미만입니다. 모델 영역/마스크를 확인하거나 에지 임계값, 최소 윤곽 길이, 특징 간격을 낮추십시오.");
                                    break;
                                }
                                replacement.Levels.Add(features);
                                if (Math.Min(current.Width, current.Height) < 16 || level == 7) break;
                                Mat next = new Mat(), nextMask = new Mat();
                                try
                                {
                                    using (ModelFinderTimingScope pyramidTiming = timings.Measure("학습 영상·마스크 피라미드",
                                        TimingText("레벨={0}; 축소=1/{1:0.####}; 입력={2}x{3}; 축소 완료 전", level + 1, Math.Pow(2, level + 1), current.Width, current.Height)))
                                    {
                                        Cv2.PyrDown(current, next);
                                        // PyrDown의 5x5 필터에 들어가는 제외 픽셀을 다음 단계로 전파합니다.
                                        using (Mat support = Cv2.GetStructuringElement(MorphShapes.Rect, new CvSize(5, 5)))
                                            Cv2.Dilate(currentMask, nextMask, support);
                                        using (Mat dilated = nextMask.Clone())
                                        using (Mat decimation = new Mat(2, 3, MatType.CV_64FC1, Scalar.All(0)))
                                        {
                                            // 홀수 크기에서도 영상 PyrDown의 (2*x, 2*y) 위상을 유지합니다.
                                            decimation.Set(0, 0, 2.0);
                                            decimation.Set(1, 1, 2.0);
                                            Cv2.WarpAffine(dilated, nextMask, decimation, next.Size(),
                                                InterpolationFlags.Nearest | InterpolationFlags.WarpInverseMap,
                                                BorderTypes.Constant, Scalar.White);
                                        }
                                        pyramidTiming.Details = TimingText("레벨={0}; 축소=1/{1:0.####}; 입력={2}x{3}; 출력={4}x{5}",
                                            level + 1, Math.Pow(2, level + 1), current.Width, current.Height, next.Width, next.Height);
                                    }
                                }
                                catch { next.Dispose(); nextMask.Dispose(); throw; }
                                current.Dispose(); currentMask.Dispose(); current = next; currentMask = nextMask;
                            }
                        }
                        finally { current.Dispose(); currentMask.Dispose(); }
                    }
                    CaptureTrainingReference(replacement, timings);
                    using (ModelFinderTimingScope commitTiming = timings.Measure("학습 모델 교체", TimingText("생성 레벨 수={0}", replacement.Levels.Count)))
                    {
                        TrainedModel previous = mModel;
                        mModel = replacement; replacement = null;
                        previous?.Dispose();
                    }
                    outcome = "성공";
                    message = "Succeed";
                    return true;
                }
                catch (Exception error)
                {
                    replacement?.Dispose();
                    message = error.Message;
                    outcome = "실패: " + error.Message;
                    return false;
                }
                finally
                {
                    preparation?.Dispose();
                    trainWatch.Stop();
                    mLastTrainingTimings = timings.Finish("학습 전체", trainWatch.Elapsed.TotalMilliseconds, "상태=" + outcome);
                }
            }
        }

        public cModelFinderRunResult Detect(Bitmap image, cModelFinderSearchParameters parameters, CancellationToken cancellationToken = default(CancellationToken))
        {
            return DetectPyramid(image, parameters, cancellationToken);
        }

        private sModelFinderResult ToResult(Candidate candidate)
        {
            cModelFinderRegion region = mModel.Parameters.TrainRegion;
            double radians = (region.Angle + candidate.Angle) * Math.PI / 180.0;
            double cos = Math.Cos(radians), sin = Math.Sin(radians);
            // 결과 특징 표시는 최종 점수 계산에 사용한 원본 픽셀 대응 특징과 일치시킵니다.
            Feature[] features = mModel.FinalFeatures != null && mModel.FinalFeatures.Length >= 8
                ? mModel.FinalFeatures : mModel.Levels[0];
            var points = new PointF[features.Length];
            for (int i = 0; i < features.Length; i++)
                points[i] = new PointF((float)(candidate.X + candidate.Scale * (cos * features[i].X - sin * features[i].Y)),
                    (float)(candidate.Y + candidate.Scale * (sin * features[i].X + cos * features[i].Y)));
            PointF[][] contours = mModel.Contours.Select(path => path.Select(point => new PointF(
                (float)(candidate.X + candidate.Scale * (cos * point.X - sin * point.Y)),
                (float)(candidate.Y + candidate.Scale * (sin * point.X + cos * point.Y)))).ToArray()).ToArray();
            return new sModelFinderResult
            {
                X = candidate.X + candidate.Scale * (cos * mModel.OriginX - sin * mModel.OriginY),
                Y = candidate.Y + candidate.Scale * (sin * mModel.OriginX + cos * mModel.OriginY),
                Angle = candidate.Angle, Scale = candidate.Scale, Score = candidate.Score,
                Corners = Corners(candidate.X, candidate.Y, region.Width * candidate.Scale, region.Height * candidate.Scale, region.Angle + candidate.Angle),
                Features = points,
                Contours = contours
            };
        }

        private static GradientMap CreateGradientMap(Mat gray)
        {
            using (var workspace = new GradientWorkspace())
                return CreateGradientMap(gray, workspace);
        }

        private static GradientMap CreateGradientMap(Mat gray, GradientWorkspace workspace)
        {
            // 같은 단계의 필터 버퍼만 재사용하고, 캐시에 보관할 결과 배열은 매번 독립적으로 만듭니다.
            Mat blurred = workspace.Blurred, gx = workspace.Gx, gy = workspace.Gy;
            PrepareModelGradients(gray, blurred, gx, gy);
            float[] x = ReadFloats(gx), y = ReadFloats(gy);
            for (int i = 0; i < x.Length; i++)
            {
                double strength = Math.Sqrt(x[i] * x[i] + y[i] * y[i]);
                double denominator = Math.Max(20, strength);
                x[i] = (float)(x[i] / denominator); y[i] = (float)(y[i] / denominator);
            }
            return new GradientMap { Width = gray.Width, Height = gray.Height, X = x, Y = y };
        }

        private static bool TryGetAlignedTrainingCrop(cModelFinderRegion region, int width, int height,
            int sourceWidth, int sourceHeight, out Rect crop)
        {
            crop = new Rect();
            if (region.Angle % 360.0 != 0.0 || region.Width / width != 1.0 || region.Height / height != 1.0)
                return false;
            double left = region.CenterX - (width - 1) / 2.0;
            double top = region.CenterY - (height - 1) / 2.0;
            // 허용 오차로 소수 좌표를 반올림하지 않습니다. 완전히 같은 픽셀 격자만 선택합니다.
            if (left != Math.Truncate(left) || top != Math.Truncate(top)
                || left < 0 || top < 0 || left + width > sourceWidth || top + height > sourceHeight)
                return false;
            crop = new Rect((int)left, (int)top, width, height);
            return true;
        }

        private static void PrepareModelGradients(Mat gray, Mat blurred, Mat gx, Mat gy)
        {
            // 학습·축소 모델·검색 모두 기존 기본 연산값과 경계 모드를 동일하게 사용합니다.
            Cv2.GaussianBlur(gray, blurred, new CvSize(3, 3), 0, 0, BorderTypes.Default);
            Cv2.Sobel(blurred, gx, MatType.CV_32FC1, 1, 0, 3, 1, 0, BorderTypes.Default);
            Cv2.Sobel(blurred, gy, MatType.CV_32FC1, 0, 1, 3, 1, 0, BorderTypes.Default);
        }

        private static Mat ToGray(Bitmap bitmap)
        {
            Mat gray = new Mat();
            try
            {
                using (Mat source = BitmapConverter.ToMat(bitmap))
                {
                    if (source.Channels() == 1) source.CopyTo(gray);
                    else Cv2.CvtColor(source, gray, source.Channels() == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);
                    if (gray.Type() != MatType.CV_8UC1) throw new ArgumentException("8비트 회색 또는 24/32비트 컬러 이미지를 사용하십시오.");
                }
                return gray;
            }
            catch { gray.Dispose(); throw; }
        }

        /// <summary>
        /// 검색 영역의 픽셀만 읽어 독립된 회색 영상을 만듭니다.
        /// 반환 영상은 비트맵 잠금이 해제된 뒤에도 사용할 수 있습니다.
        /// </summary>
        private static Mat ToGray(Bitmap bitmap, Rect roi)
        {
            if (bitmap == null) throw new ArgumentNullException(nameof(bitmap));
            if (roi.X < 0 || roi.Y < 0 || roi.Width <= 0 || roi.Height <= 0
                || (long)roi.X + roi.Width > bitmap.Width || (long)roi.Y + roi.Height > bitmap.Height)
                throw new ArgumentException("검색 영역이 이미지 범위를 벗어났습니다.", nameof(roi));

            PixelFormat format = bitmap.PixelFormat;
            int channels;
            if (format == PixelFormat.Format8bppIndexed) channels = 1;
            else if (format == PixelFormat.Format24bppRgb) channels = 3;
            else if (format == PixelFormat.Format32bppRgb || format == PixelFormat.Format32bppArgb) channels = 4;
            else
            {
                // 특수 형식도 전체 영상을 변환하지 않고 필요한 영역만 기존 변환기로 전달합니다.
                using (Bitmap crop = bitmap.Clone(new System.Drawing.Rectangle(roi.X, roi.Y, roi.Width, roi.Height), format))
                    return ToGray(crop);
            }

            Color[] palette = channels == 1 ? bitmap.Palette.Entries : null;
            bool identityPalette = palette != null && palette.Length >= 256;
            for (int i = 0; identityPalette && i < 256; i++)
                identityPalette = palette[i].R == i && palette[i].G == i && palette[i].B == i;
            if (channels == 1 && !identityPalette)
            {
                // 색상 또는 비표준 회색 팔레트는 학습 때와 동일한 변환 규칙을 적용합니다.
                using (Bitmap crop = bitmap.Clone(new System.Drawing.Rectangle(roi.X, roi.Y, roi.Width, roi.Height), format))
                    return ToGray(crop);
            }

            Mat gray = new Mat(roi.Height, roi.Width, MatType.CV_8UC1);
            try
            {
                BitmapData data = null;
                try
                {
                    data = bitmap.LockBits(new System.Drawing.Rectangle(roi.X, roi.Y, roi.Width, roi.Height),
                        ImageLockMode.ReadOnly, format);
                    if (data.Stride == 0) throw new ArgumentException("이미지 행 간격이 올바르지 않습니다.", nameof(bitmap));

                    if (channels == 1 && identityPalette && data.Stride < 0)
                    {
                        // 역방향 회색 비트맵은 중간 영상 없이 최종 회색 영상에 행별로 복사합니다.
                        CopyBitmapRegionRows(data, gray, roi.Width);
                    }
                    else
                    {
                        Mat source = null;
                        try
                        {
                            MatType type = channels == 1 ? MatType.CV_8UC1 : channels == 3 ? MatType.CV_8UC3 : MatType.CV_8UC4;
                            if (data.Stride > 0)
                            {
                                // 일반 영상은 잠긴 영역을 복사 없이 읽고 회색 출력만 별도로 소유합니다.
                                source = Mat.FromPixelData(roi.Height, roi.Width, type, data.Scan0, data.Stride);
                            }
                            else
                            {
                                // OpenCV의 양수 행 간격에 맞춰 역방향 비트맵만 작은 행 버퍼로 옮깁니다.
                                source = new Mat(roi.Height, roi.Width, type);
                                CopyBitmapRegionRows(data, source, checked(roi.Width * channels));
                            }

                            if (channels == 1) source.CopyTo(gray);
                            else Cv2.CvtColor(source, gray, channels == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);
                        }
                        finally { source?.Dispose(); }
                    }
                }
                finally { if (data != null) bitmap.UnlockBits(data); }
                return gray;
            }
            catch { gray.Dispose(); throw; }
        }

        private static void CopyBitmapRegionRows(BitmapData data, Mat target, int rowBytes)
        {
            byte[] row = new byte[rowBytes];
            for (int y = 0; y < target.Height; y++)
            {
                // Scan0부터 실제 부호가 있는 행 간격을 적용해 위아래 방향을 유지합니다.
                IntPtr sourceRow = new IntPtr(data.Scan0.ToInt64() + (long)y * data.Stride);
                Marshal.Copy(sourceRow, row, 0, rowBytes);
                Marshal.Copy(row, 0, target.Ptr(y), rowBytes);
            }
        }

        private static float[] ReadFloats(Mat mat)
        {
            var data = new float[checked(mat.Width * mat.Height)];
            if (data.Length == 0) return data;
            if (mat.IsContinuous())
                Marshal.Copy(mat.Ptr(0), data, 0, data.Length);
            else
                for (int y = 0; y < mat.Height; y++) Marshal.Copy(mat.Ptr(y), data, y * mat.Width, mat.Width);
            return data;
        }

        private static byte[] ReadBytes(Mat mat)
        {
            var data = new byte[checked(mat.Width * mat.Height)];
            for (int y = 0; y < mat.Height; y++) Marshal.Copy(mat.Ptr(y), data, y * mat.Width, mat.Width);
            return data;
        }

        private static PointF[] Corners(double x, double y, double width, double height, double angle)
        {
            double rad = angle * Math.PI / 180.0, cos = Math.Cos(rad), sin = Math.Sin(rad);
            double[] dx = { -width / 2, width / 2, width / 2, -width / 2 };
            double[] dy = { -height / 2, -height / 2, height / 2, height / 2 };
            var points = new PointF[4];
            for (int i = 0; i < 4; i++) points[i] = new PointF((float)(x + cos * dx[i] - sin * dy[i]), (float)(y + sin * dx[i] + cos * dy[i]));
            return points;
        }

        private static bool Contains(cModelFinderRegion r, PointF point)
        {
            double rad = r.Angle * Math.PI / 180.0, dx = point.X - r.CenterX, dy = point.Y - r.CenterY;
            return Math.Abs(Math.Cos(rad) * dx + Math.Sin(rad) * dy) <= r.Width / 2 + 0.001
                && Math.Abs(-Math.Sin(rad) * dx + Math.Cos(rad) * dy) <= r.Height / 2 + 0.001;
        }

        private static double IntersectionOverUnion(PointF[] first, PointF[] second)
        {
            var polygon = new List<PointF>(first);
            for (int edge = 0; edge < 4 && polygon.Count > 0; edge++)
            {
                PointF a = second[edge], b = second[(edge + 1) % 4];
                var output = new List<PointF>();
                PointF previous = polygon[polygon.Count - 1];
                double previousSide = Cross(a, b, previous);
                foreach (PointF current in polygon)
                {
                    double currentSide = Cross(a, b, current);
                    if ((currentSide >= 0) != (previousSide >= 0))
                    {
                        double t = previousSide / (previousSide - currentSide);
                        output.Add(new PointF((float)(previous.X + t * (current.X - previous.X)), (float)(previous.Y + t * (current.Y - previous.Y))));
                    }
                    if (currentSide >= 0) output.Add(current);
                    previous = current; previousSide = currentSide;
                }
                polygon = output;
            }
            double intersection = Area(polygon);
            double union = Area(first) + Area(second) - intersection;
            return union <= 0 ? 0 : Math.Max(0, Math.Min(1, intersection / union));
        }

        private static double Cross(PointF a, PointF b, PointF p) { return (b.X - a.X) * (p.Y - a.Y) - (b.Y - a.Y) * (p.X - a.X); }
        private static double Area(IList<PointF> points)
        {
            double area = 0;
            for (int i = 0; i < points.Count; i++) { PointF a = points[i], b = points[(i + 1) % points.Count]; area += (double)a.X * b.Y - (double)a.Y * b.X; }
            return Math.Abs(area) / 2;
        }

        private static double[] Samples(double min, double max, double step, double nominal)
        {
            var values = new List<double>();
            int count = (int)Math.Floor((max - min) / step + 1e-9);
            for (int i = 0; i <= count; i++) values.Add(Math.Min(max, min + i * step));
            if (values.Count == 0 || max - values[values.Count - 1] > 1e-8) values.Add(max);
            if (nominal >= min && nominal <= max && !values.Any(v => Math.Abs(v - nominal) < 1e-8)) values.Add(nominal);
            return values.OrderBy(v => Math.Abs(v - nominal)).ToArray();
        }

        private static void ValidateSearch(cModelFinderSearchParameters p)
        {
            if (p == null) throw new ArgumentException("검색 설정이 없습니다.");
            double[] values = { p.MinAngle, p.MaxAngle, p.AngleStep, p.MinScale, p.MaxScale, p.ScaleStep, p.MinScore, p.MaxOverlap };
            if (values.Any(v => !Finite(v)) || p.MinAngle > p.MaxAngle || p.AngleStep <= 0 || p.MaxAngle - p.MinAngle > 360
                || p.MinScale <= 0 || p.MinScale > p.MaxScale || p.ScaleStep <= 0 || p.MinScore < 0 || p.MinScore > 1
                || p.MaxOverlap < 0 || p.MaxOverlap >= 1 || p.MaxCount < 1 || p.MaxCount > 10000 || p.TimeoutMs < 0)
                throw new ArgumentException("각도, 배율, 점수 또는 검색 개수 설정이 올바르지 않습니다.");
            double angleCount = Math.Ceiling((p.MaxAngle - p.MinAngle) / p.AngleStep) + 2;
            double scaleCount = Math.Ceiling((p.MaxScale - p.MinScale) / p.ScaleStep) + 2;
            if (angleCount * scaleCount > 10000) throw new ArgumentException("각도/배율 후보가 너무 많습니다. 검색 범위를 줄이거나 간격을 늘리십시오.");
        }

        private static void ValidateRegion(cModelFinderRegion r)
        {
            if (r == null || !Finite(r.CenterX) || !Finite(r.CenterY) || !Finite(r.Width) || !Finite(r.Height) || !Finite(r.Angle)
                || r.Width <= 0 || r.Height <= 0 || r.Width > 100000 || r.Height > 100000)
                throw new ArgumentException("영역 설정이 올바르지 않습니다.");
        }

        private static bool Finite(double value) { return !double.IsNaN(value) && !double.IsInfinity(value); }
        private static cModelFinderRegion CloneRegion(cModelFinderRegion r)
        {
            return r == null ? null : new cModelFinderRegion { CenterX = r.CenterX, CenterY = r.CenterY, Width = r.Width, Height = r.Height, Angle = r.Angle };
        }
        private static cModelFinderSearchParameters CopySearch(cModelFinderSearchParameters p)
        {
            return new cModelFinderSearchParameters { SearchRegion = CloneRegion(p.SearchRegion), MinAngle = p.MinAngle, MaxAngle = p.MaxAngle,
                AngleStep = p.AngleStep, MinScale = p.MinScale, MaxScale = p.MaxScale, ScaleStep = p.ScaleStep, MinScore = p.MinScore,
                MaxOverlap = p.MaxOverlap, MaxCount = p.MaxCount, FindAllMatches = p.FindAllMatches, UseGpu = p.UseGpu,
                CompareCpuGpuScores = p.CompareCpuGpuScores, TimeoutMs = p.TimeoutMs };
        }
        private static void CheckBudget(Stopwatch watch, int timeout, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (timeout > 0 && watch.ElapsedMilliseconds >= timeout) throw new SearchExpiredException();
        }
        private void ThrowIfDisposed() { if (mDisposed) throw new ObjectDisposedException(nameof(cModelFinder)); }
        public void Dispose()
        {
            lock (mSync)
            {
                if (mDisposed) return;
                mDisposed = true; mModel?.Dispose(); mModel = null;
                mCudaCoarseBackend?.Dispose(); mCudaCoarseBackend = null;
                mCudaRefinementBackend?.Dispose(); mCudaRefinementBackend = null;
            }
        }
    }
}
