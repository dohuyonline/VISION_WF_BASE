using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private cModelFinderStageTiming[] mLastTrainingTimings = new cModelFinderStageTiming[0];

        /// <summary>마지막 학습 시도의 단계별 시간 복사본입니다. 실패한 학습 기록도 포함합니다.</summary>
        public cModelFinderStageTiming[] LastTrainingTimings
        {
            get
            {
                lock (mSync)
                    return mLastTrainingTimings.Select(item => new cModelFinderStageTiming
                    { Stage = item.Stage, ElapsedMilliseconds = item.ElapsedMilliseconds, Details = item.Details }).ToArray();
            }
        }

        private sealed class ModelFinderTimingRecorder
        {
            private const int MaximumEntries = 96;
            private readonly List<cModelFinderStageTiming> mEntries = new List<cModelFinderStageTiming>();

            public ModelFinderTimingScope Measure(string stage, string details)
            {
                return new ModelFinderTimingScope(this, stage, details);
            }

            public void AddSince(string stage, long started, string details)
            {
                AddMilliseconds(stage, TimingMilliseconds(Stopwatch.GetTimestamp() - started), details);
            }

            public void AddMilliseconds(string stage, double elapsed, string details)
            {
                // 전체 시간 한 항목은 항상 남길 수 있도록 공간을 예약합니다.
                if (mEntries.Count >= MaximumEntries - 1) return;
                mEntries.Add(new cModelFinderStageTiming { Stage = stage, ElapsedMilliseconds = SafeTimingMilliseconds(elapsed), Details = details ?? string.Empty });
            }

            public cModelFinderStageTiming[] Finish(string stage, double elapsed, string details)
            {
                mEntries.Add(new cModelFinderStageTiming { Stage = stage, ElapsedMilliseconds = SafeTimingMilliseconds(elapsed), Details = details ?? string.Empty });
                return mEntries.ToArray();
            }

            public void AddSummary(string stage, string details)
            {
                // 세부 항목이 한도에 도달해도 비교 요약과 전체 시간은 남깁니다.
                // 호출은 전체 시간 확정 직전에 하며 요약 자체를 처리 시간으로 중복 합산하지 않습니다.
                if (mEntries.Count >= MaximumEntries - 1) mEntries.RemoveAt(mEntries.Count - 1);
                mEntries.Add(new cModelFinderStageTiming { Stage = stage, ElapsedMilliseconds = 0, Details = details ?? string.Empty });
            }
        }

        private sealed class ModelFinderTimingScope : IDisposable
        {
            private readonly ModelFinderTimingRecorder mRecorder;
            private readonly string mStage;
            private readonly long mStarted;
            private bool mDisposed;
            public string Details;

            public ModelFinderTimingScope(ModelFinderTimingRecorder recorder, string stage, string details)
            {
                mRecorder = recorder; mStage = stage; Details = details; mStarted = Stopwatch.GetTimestamp();
            }

            public void Dispose()
            {
                if (mDisposed) return;
                mDisposed = true; mRecorder.AddSince(mStage, mStarted, Details);
            }
        }

        private sealed class ModelFinderGradientTiming
        {
            public long BuildTicks, BuildAttempts, BuildCount, BuiltPixels, CacheHits;
            public long CacheEvictions;
            public long PeakCachePixels;
            public int PeakCacheTiles;
            public int GridTileSize;
            public long CachePixelBudget;
            public long DenseWindowSelections;
            public long SparseTileSelections;
            public long ReusedWindowSelections;
            // 비용 비교로 타일을 선택한 대상만 누적하며 전체 창은 병합 후 크기를 사용합니다.
            public long SparseEstimatedPixels;
            public long WindowEstimatedPixels;
            // 큰 창의 크기 상한을 넘어 비용 비교 없이 타일을 선택한 횟수입니다.
            public long ForcedSparseTileSelections;
            // 비용 비교로 타일을 선택한 대상의 캐시 미보유 예상 생성 픽셀과 예상 재사용 타일 수입니다.
            public long SparseEstimatedBuildPixels;
            public long SparseEstimatedReusedTiles;
            public long BatchPlanningTicks, BatchBuildAttempts, BatchBuildCount, BatchTileCount, BatchSavedPixels;

            public void RecordBuild(long started, bool completed, int width, int height)
            {
                BuildTicks += Math.Max(0, Stopwatch.GetTimestamp() - started);
                BuildAttempts++;
                if (completed) { BuildCount++; BuiltPixels += (long)width * height; }
            }

            public void Append(ModelFinderTimingRecorder recorder, int level, double factor, int width, int height, string parentStages)
            {
                recorder.AddMilliseconds("포함 하위 시간: 기울기 생성", TimingMilliseconds(BuildTicks + BatchPlanningTicks), TimingText(
                    "상위 단계에 이미 포함됨(합산 제외); 포함 범위={0}; 레벨={1}; 축소=1/{2:0.####}; 영상={3}x{4}; 생성 시도={5}; 생성 완료={6}; 생성 픽셀 합계={7}; 캐시 재사용={8}; 캐시 퇴출 수={9}; 최대 보관 픽셀={10}; 최대 보관 타일={11}; 격자 타일 크기={12}; 보관 픽셀 상한={13}; 전체 창 선택={14}; 특징 타일 선택={15}; 보관 창 재사용={16}; 타일 예상 픽셀 누계={17}; 전체 창 예상 픽셀 누계={18}; 크기 상한 강제 타일 선택={19}; 캐시 미보유 예상 생성 픽셀 누계={20}; 예상 재사용 타일 수 누계={21}; 예상치 기준=비용 비교로 타일 선택한 대상만 누적, 전체 창은 병합 후 크기(실제 생성량 아님)",
                    parentStages, level, factor, width, height, BuildAttempts, BuildCount, BuiltPixels, CacheHits,
                    CacheEvictions, PeakCachePixels, PeakCacheTiles, GridTileSize, CachePixelBudget,
                    DenseWindowSelections, SparseTileSelections, ReusedWindowSelections, SparseEstimatedPixels, WindowEstimatedPixels,
                    ForcedSparseTileSelections, SparseEstimatedBuildPixels, SparseEstimatedReusedTiles)
                    + TimingText("; 묶음 생성 시도={0}; 묶음 생성 완료={1}; 묶음 타일 수={2}; 개별 생성 대비 절감 픽셀={3}; 영역 묶기 ms={4:0.000}; 필터·배열 생성 ms={5:0.000}; 생성 횟수와 픽셀은 묶은 필터 입력 기준",
                        BatchBuildAttempts, BatchBuildCount, BatchTileCount, BatchSavedPixels,
                        TimingMilliseconds(BatchPlanningTicks), TimingMilliseconds(BuildTicks)));
            }
        }

        private static string TimingText(string format, params object[] values)
        {
            return string.Format(CultureInfo.InvariantCulture, format, values);
        }

        private static double TimingMilliseconds(long ticks)
        {
            return SafeTimingMilliseconds(Math.Max(0, ticks) * (1000.0 / Stopwatch.Frequency));
        }

        private static double SafeTimingMilliseconds(double value)
        {
            return double.IsNaN(value) || double.IsInfinity(value) || value < 0 ? 0 : value;
        }
    }
}
