using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using OpenCvSharp;

namespace Drv.OpenCv
{
    /// <summary>지정한 캘리퍼의 엣지를 모아 원본 좌표의 직선을 계산합니다. Cognex에 의존하지 않습니다.</summary>
    public sealed partial class cLineFinder : IDisposable
    {
        public cLineFinderRunResult Run(Bitmap image, cLineFinderParameters parameter)
        {
            // 영상 버전이 없는 외부 호출은 매번 새 픽셀을 읽습니다.
            return Run(image, parameter, null);
        }

        /// <summary>동일 영상의 픽셀이 변경되면 imageVersion도 변경해야 합니다.</summary>
        public cLineFinderRunResult Run(Bitmap image, cLineFinderParameters parameter, long? imageVersion)
        {
            lock (mCacheLock) return RunLocked(image, parameter, imageVersion);
        }

        private cLineFinderRunResult RunLocked(Bitmap image, cLineFinderParameters parameter, long? imageVersion)
        {
            var result = new cLineFinderRunResult();
            var timings = new List<cLineFinderStageTiming>();
            var total = Stopwatch.StartNew();
            try
            {
                Validate(image, parameter);
                PrepareImageCache(image, imageVersion);
                double lineAngle = Math.Atan2(parameter.EndY - parameter.StartY, parameter.EndX - parameter.StartX);
                double searchAngle = lineAngle + parameter.SearchAngle * Math.PI / 180;
                double dx = Math.Cos(searchAngle), dy = Math.Sin(searchAngle);
                // 검색 화살표와 투영 폭을 분리하여 화면에 표시한 평행사변형을 그대로 읽습니다.
                double wx = Math.Cos(lineAngle), wy = Math.Sin(lineAngle);
                var stage = Stopwatch.StartNew();
                List<CaliperRegion> regions = CreateCaliperRegions(image.Size, parameter, dx, dy, wx, wy);
                timings.Add(new cLineFinderStageTiming
                {
                    Stage = "캘리퍼 영역 준비", ElapsedMilliseconds = stage.Elapsed.TotalMilliseconds,
                    Details = string.Format(CultureInfo.InvariantCulture,
                        "기준선시작=({0:0.###},{1:0.###}); 기준선끝=({2:0.###},{3:0.###}); 기준선각도={4:0.###}; 검색상대각도={5:0.###}; 검색절대각도={6:0.###}; 투영방향=기준선; 검색길이={7:0.###}; 투영폭={8:0.###}; 임계값={9:0.###}; 필터반폭={10}; 엣지모드={11}; 극성0={12}; 극성1={13}",
                        parameter.StartX, parameter.StartY, parameter.EndX, parameter.EndY,
                        lineAngle * 180 / Math.PI, parameter.SearchAngle, searchAngle * 180 / Math.PI,
                        parameter.SearchLength, parameter.ProjectionLength, parameter.ContrastThreshold,
                        parameter.FilterHalfSize, parameter.PairMode ? "Pair" : "SingleEdge",
                        parameter.Edge0Polarity, parameter.Edge1Polarity)
                });
                var preparation = new ImagePreparation();
                long prepareTicks, detectTicks;
                int workersUsed;
                result.Points = new cLineFinderPoint[parameter.CaliperCount];
                for (int i = 0; i < result.Points.Length; i++)
                    result.Points[i] = new cLineFinderPoint { CaliperIndex = i, Message = "캘리퍼가 영상 밖에 있습니다." };
                DetectCalipers(image, parameter, imageVersion, regions, dx, dy, wx, wy,
                    result, preparation, out prepareTicks, out detectTicks, out workersUsed);
                timings.Add(new cLineFinderStageTiming
                {
                    Stage = "영상 준비", ElapsedMilliseconds = Milliseconds(prepareTicks),
                    Details = string.Format("영상={0}x{1}; 형식={2}; 영역={3}; 신규픽셀={4}; 재사용픽셀={5}; 캐시적중={6}; 보관바이트={7}; 버전={8}",
                        image.Width, image.Height, image.PixelFormat, regions.Count, preparation.NewPixels,
                        preparation.ReusedPixels, preparation.CacheHits, mCachedBytes, imageVersion.HasValue ? imageVersion.Value.ToString() : "캐시 없음")
                });
                timings.Add(new cLineFinderStageTiming { Stage = "영상 준비/잠금 및 해제", ElapsedMilliseconds = Milliseconds(preparation.LockTicks), Details = "포함구간=영상 준비" });
                timings.Add(new cLineFinderStageTiming { Stage = "영상 준비/회색 변환 및 복사", ElapsedMilliseconds = Milliseconds(preparation.ConvertTicks), Details = "포함구간=영상 준비" });
                int axisAligned = 0;
                foreach (cLineFinderPoint point in result.Points)
                    if (point.Diagnostics != null && point.Diagnostics.AxisAlignedProjection) axisAligned++;
                timings.Add(new cLineFinderStageTiming
                {
                    Stage = "캘리퍼 투영 및 엣지 검출", ElapsedMilliseconds = Milliseconds(detectTicks),
                    Details = string.Format(CultureInfo.InvariantCulture,
                        "작업자={0}; 축정렬직접투영={1}; 경과시간 기준; 병렬 캘리퍼 개별 시간은 중복 합산하지 않음", workersUsed, axisAligned)
                });
                stage.Restart();
                FitLine(parameter, result);
                AddTiming(timings, "이상점 제외 및 직선 계산", stage);
            }
            catch (Exception error)
            {
                ClearImageCacheCore();
                result.Success = false;
                result.Message = error is AggregateException aggregate ? aggregate.Flatten().InnerExceptions[0].Message : error.Message;
            }
            finally
            {
                if (!imageVersion.HasValue) ClearImageCacheCore();
                result.ElapsedMilliseconds = total.Elapsed.TotalMilliseconds;
                result.Timings = timings.ToArray();
            }
            return result;
        }

        private static void AddTiming(List<cLineFinderStageTiming> timings, string name, Stopwatch watch)
        {
            timings.Add(new cLineFinderStageTiming { Stage = name, ElapsedMilliseconds = watch.Elapsed.TotalMilliseconds });
        }

        private static bool Finite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }

        private static void Validate(Bitmap image, cLineFinderParameters p)
        {
            if (image == null) throw new ArgumentNullException(nameof(image), "검출할 영상이 없습니다.");
            if (p == null) throw new ArgumentNullException(nameof(p));
            if (!Finite(p.OutlierMinDistance) || p.OutlierMinDistance < 0.01 || p.OutlierMinDistance > 10000)
                throw new ArgumentException("이상점 최소 거리는 0.01~10000픽셀로 지정하세요.");
            if (!Finite(p.StartX) || !Finite(p.StartY) || !Finite(p.EndX) || !Finite(p.EndY)
                || !Finite(p.SearchAngle) || !Finite(p.SearchLength) || !Finite(p.ProjectionLength)
                || !Finite(p.ContrastThreshold))
                throw new ArgumentException("선 검출 설정에 유효하지 않은 숫자가 있습니다.");
            double x = p.EndX - p.StartX, y = p.EndY - p.StartY;
            if (!Finite(x * x + y * y) || x * x + y * y < 1e-8)
                throw new ArgumentException("기준선의 시작점과 끝점을 서로 다르게 지정하세요.");
            if (Math.Abs(Math.Sin(p.SearchAngle * Math.PI / 180)) < 0.001)
                throw new ArgumentException("검색 방향이 기준선과 평행합니다. 검색 각도를 조정하세요.");
            if (p.CaliperCount < 2 || p.CaliperCount > 1000 || p.IgnoreCount < 0 || p.IgnoreCount > p.CaliperCount - 2)
                throw new ArgumentException("캘리퍼는 2~1000개이며 제외 후 최소 2개가 남아야 합니다.");
            if (p.FilterHalfSize < 1 || p.FilterHalfSize > 20 || p.SearchLength < 2 * p.FilterHalfSize + 2
                || p.ProjectionLength <= 0 || p.ContrastThreshold <= 0 || p.ContrastThreshold > 255)
                throw new ArgumentException("검색 길이, 캘리퍼 폭, 필터 크기 또는 임계값을 확인하세요.");
            if (!Enum.IsDefined(typeof(eLineFinderPolarity), p.Edge0Polarity)
                || !Enum.IsDefined(typeof(eLineFinderPolarity), p.Edge1Polarity))
                throw new ArgumentException("지원하지 않는 엣지 극성입니다.");
            double samples = (Math.Ceiling(p.SearchLength) + 1) * Math.Ceiling(p.ProjectionLength);
            // 보간 함수의 크기 제한을 넘거나 과도한 투영이 필요한 설정은 명시적으로 알립니다.
            if (p.SearchLength >= 32765 || p.ProjectionLength >= 32765
                || samples > 16777216 || samples * p.CaliperCount > 134217728)
                throw new ArgumentException("캘리퍼 처리 범위가 너무 큽니다. 검색 길이, 폭 또는 개수를 줄이세요.");
        }

    }
}
