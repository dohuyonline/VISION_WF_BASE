using System;

namespace Drv.OpenCv
{
    public enum eLineFinderPolarity { Any, DarkToLight, LightToDark }

    [Serializable]
    public sealed class cLineFinderParameters
    {
        public double StartX, StartY, EndX, EndY;
        // 검색 각도는 기준선에 대한 상대각도이고 길이와 폭은 원본 픽셀 단위입니다.
        public double SearchAngle = 90;
        public double SearchLength = 100;
        // 투영 폭은 검색 방향과 독립적으로 기준선 방향을 따릅니다.
        public double ProjectionLength = 10;
        public int CaliperCount = 5;
        // 이상점으로 판정된 검출점 중에서 제외할 수 있는 최대 개수입니다.
        public int IgnoreCount;
        // true이면 제외 한도에서 미검출 수를 먼저 차감합니다. 정상점을 한도까지 강제로 제외하지는 않습니다.
        public bool DecrementIgnoreCountForMissing;
        // 이상점 판정 허용 거리의 하한이며 원본 영상의 픽셀 단위입니다.
        public double OutlierMinDistance = 2.0;
        public double ContrastThreshold = 5;
        public int FilterHalfSize = 2;
        public bool PairMode;
        public eLineFinderPolarity Edge0Polarity = eLineFinderPolarity.Any;
        public eLineFinderPolarity Edge1Polarity = eLineFinderPolarity.Any;
    }

    public sealed class cLineFinderPoint
    {
        public int CaliperIndex;
        public bool Found, Used;
        public double X, Y, Contrast;
        public double Edge0X, Edge0Y, Edge1X, Edge1Y;
        public bool HasPair;
        public double Residual;
        public string Message = string.Empty;
        // OpenCV의 엣지 판정 진단값이며 레시피 설정에는 저장하지 않습니다.
        public cLineFinderCaliperDiagnostics Diagnostics;
    }

    public sealed class cLineFinderCaliperDiagnostics
    {
        public int SampleCount, ValidSampleCount, EvaluatedSampleCount;
        public int CandidateCount, Edge0CandidateCount, Edge1CandidateCount;
        // 필터와 이웃 비교가 가능한 위치에서 측정한 절대 대비의 최댓값입니다.
        public double MaxContrast = double.NaN;
        public double ElapsedMilliseconds;
        public bool AxisAlignedProjection;
    }

    public sealed class cLineFinderStageTiming
    {
        public string Stage;
        public double ElapsedMilliseconds;
        public string Details = string.Empty;
    }

    public sealed class cLineFinderFitDiagnostics
    {
        public int RequestedIgnoreCount, MissingCaliperCount, MissingDeductionCount;
        public int AllowedIgnoreCount, IgnoredPointCount;
        public bool DecrementIgnoreCountForMissing;
        public bool AdaptiveIgnoreCount;
        public int OutlierCandidateCount = -1;
        public double OutlierMinDistance = double.NaN;
        public double OutlierDistanceThreshold = double.NaN;
        public string Method = string.Empty;
    }

    public sealed class cLineFinderRunResult
    {
        public bool Success;
        public string Message = string.Empty;
        public double StartX, StartY, EndX, EndY, Angle;
        public double RmsError = double.NaN;
        public double ElapsedMilliseconds;
        public cLineFinderPoint[] Points = new cLineFinderPoint[0];
        public cLineFinderFitDiagnostics FitDiagnostics;
        public cLineFinderStageTiming[] Timings = new cLineFinderStageTiming[0];
    }
}
