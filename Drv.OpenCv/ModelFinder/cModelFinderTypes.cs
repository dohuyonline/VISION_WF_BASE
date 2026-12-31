using System;
using System.ComponentModel;
using System.Drawing;

namespace Drv.OpenCv
{
    [Serializable]
    public class cModelFinderRegion
    {
        public double CenterX;
        public double CenterY;
        public double Width;
        public double Height;
        /// <summary>영상 좌표계의 시계 방향 각도입니다. 단위는 도입니다.</summary>
        public double Angle;
    }

    /// <summary>학습할 때 작은 독립 윤곽을 제외하는 강도입니다. 기존 레시피는 미사용을 유지합니다.</summary>
    public enum eModelFinderContourCleanup
    {
        Off = 0,
        Gentle = 1,
        Strong = 2
    }

    [Serializable]
    public class cModelFinderTrainParameters
    {
        public cModelFinderRegion TrainRegion;
        public double OriginX;
        public double OriginY;
        /// <summary>Canny 상한 임계값입니다. 하한은 이 값의 40%를 사용합니다.</summary>
        public double EdgeThreshold = 80.0;
        /// <summary>원본 영상 픽셀 단위의 최소 연결 윤곽 길이입니다. 0이면 길이로 제외하지 않습니다.</summary>
        public double MinContourLength = 30.0;
        /// <summary>원본 영상 픽셀 단위의 매칭 특징 간 최소 거리입니다.</summary>
        public double FeatureSpacing = 4.0;
        /// <summary>남기는 특징점의 위치를 유지하면서 작은 독립 윤곽만 제외합니다.</summary>
        [DefaultValue(eModelFinderContourCleanup.Off)]
        public eModelFinderContourCleanup ContourCleanup = eModelFinderContourCleanup.Off;
    }

    [Serializable]
    public class cModelFinderSearchParameters
    {
        /// <summary>null이면 입력 영상 전체를 검색합니다.</summary>
        public cModelFinderRegion SearchRegion;
        public double MinAngle = -2;
        public double MaxAngle = 2;
        public double AngleStep = 1;
        public double MinScale = 0.8;
        public double MaxScale = 1.2;
        public double ScaleStep = 0.05;
        public double MinScore = 0.9;
        public double MaxOverlap = 0.3;
        public int MaxCount = 1;
        /// <summary>확인된 합격 결과를 개수 제한 없이 반환합니다. 내부 후보 상한은 진단으로 별도 알립니다.</summary>
        public bool FindAllMatches;
        /// <summary>초기 후보 채점과 정밀화에 GPU를 요청합니다. 사용할 수 없는 단계는 사유를 기록하고 CPU로 처리합니다.</summary>
        public bool UseGpu;
        /// <summary>GPU가 반환한 최고 결과를 같은 자세에서 CPU로 한 번 더 채점해 비교 로그를 남깁니다. 기본값은 미사용입니다.</summary>
        [DefaultValue(false)]
        public bool CompareCpuGpuScores;
        /// <summary>0이면 검색 중간 지점에서 확인하는 시간 제한을 사용하지 않습니다.</summary>
        public int TimeoutMs = 500;
    }

    public class cModelFinderRunResult
    {
        public sModelFinderResult[] Matches = new sModelFinderResult[0];
        public bool TimedOut;
        public bool Cancelled;
        /// <summary>최종 점수와 중복 판정을 통과한 수입니다. 후보 상한에 걸리면 전체 영상의 총개수를 뜻하지 않습니다.</summary>
        public int QualifiedMatchCount;
        public bool ResultLimitReached;
        public bool CandidateLimitReached;
        /// <summary>이번 검색에서 GPU 사용을 요청했는지 나타냅니다.</summary>
        public bool GpuRequested;
        /// <summary>초기 후보 채점 또는 정밀화의 GPU 처리가 실제로 한 번 이상 완료됐는지 나타냅니다.</summary>
        public bool GpuUsed;
        /// <summary>초기 후보의 GPU 배치 채점이 실제로 한 번 이상 완료됐는지 나타냅니다.</summary>
        public bool GpuCoarseUsed { get; internal set; }
        /// <summary>정밀화의 GPU 처리가 실제로 한 번 이상 완료됐는지 나타냅니다.</summary>
        public bool GpuRefinementUsed { get; internal set; }
        public string GpuDeviceName = string.Empty;
        /// <summary>GPU 요청을 CPU 처리로 전환한 사유입니다. 일부 배치를 GPU로 처리한 뒤 실패한 경우에도 기록합니다.</summary>
        public string GpuFallbackReason = string.Empty;
        /// <summary>정밀화를 CPU로 처리한 사유입니다. 구 버전 라이브러리의 미지원 안내도 포함합니다.</summary>
        public string GpuRefinementFallbackReason { get; internal set; } = string.Empty;
        public string Message;
        public double ElapsedMilliseconds;
        public cModelFinderStageTiming[] Timings = new cModelFinderStageTiming[0];
    }

    public class cModelFinderStageTiming
    {
        public string Stage;
        public double ElapsedMilliseconds;
        public string Details;
    }

    public struct sModelFinderResult
    {
        public double X;
        public double Y;
        /// <summary>학습 영상 대비 시계 방향 회전 변화량입니다.</summary>
        public double Angle;
        public double Scale;
        /// <summary>기울기 방향 일치도의 평균입니다. 0~1 범위이며 Cognex 점수와는 계산식이 다릅니다.</summary>
        public double Score;
        /// <summary>모델의 좌상·우상·우하·좌하 꼭짓점을 영상 좌표로 반환합니다.</summary>
        public PointF[] Corners;
        public PointF[] Features;
        /// <summary>화면 표시용으로 채택한 개별 윤곽 경로입니다. 좌표는 원본 영상 기준입니다.</summary>
        public PointF[][] Contours;
    }
}
