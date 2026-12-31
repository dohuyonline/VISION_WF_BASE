using System;
using System.Globalization;
using System.Text;

namespace Drv.OpenCv
{
    public sealed partial class cModelFinder
    {
        private enum CandidateRejection
        {
            ImageBoundary,
            SearchBoundary,
            ProposalScore,
            CoarseScore,
            CandidateCapacity,
            NearbyCandidate,
            RefinementScore,
            FinalScore,
            Overlap,
            ResultLimit,
            CandidateScoreBound
        }

        /// <summary>
        /// 후보 탈락 사유를 고정 크기 배열에 집계하고 단계 종료 시에만 로그 문자열을 만듭니다.
        /// 좌표 표본은 모델 중심이며 학습 원점의 좌표와 구분합니다.
        /// </summary>
        private sealed class ModelFinderCandidateDiagnostics
        {
            private const int ReasonCount = 11;
            private const int SamplesPerReason = 4;
            private static readonly string[] ReasonNames =
            {
                "영상 경계", "검색 영역 경계", "제안 점수 미달", "초기 전체 점수 미달",
                "후보 보관 상한", "근접 후보 중복", "정밀화 점수 미달", "최종 점수 미달",
                "결과 겹침", "결과 개수 상한", "보관 후보 점수를 넘을 수 없음"
            };

            private struct CandidateSample
            {
                public long Sequence;
                public double X, Y, Angle, Scale, Score;
            }

            private readonly string mStage;
            private readonly int mLevel;
            private readonly long[] mCounts = new long[ReasonCount];
            private readonly bool[] mHasSamples = new bool[ReasonCount];
            private readonly CandidateSample[] mSamples = new CandidateSample[ReasonCount * SamplesPerReason];
            private bool mAppended;

            public ModelFinderCandidateDiagnostics(string stage, int level)
            {
                mStage = stage ?? string.Empty;
                mLevel = level;
            }

            public bool CapacityReached
            {
                get
                {
                    return RejectedCount(CandidateRejection.CandidateCapacity) > 0
                        || RejectedCount(CandidateRejection.CandidateScoreBound) > 0;
                }
            }

            public long RejectedCount(CandidateRejection reason)
            {
                int index = (int)reason;
                return index >= 0 && index < ReasonCount ? mCounts[index] : 0;
            }

            public void Reject(CandidateRejection reason, double x, double y, double angle, double scale, double score = double.NaN)
            {
                int index = (int)reason;
                if (index < 0 || index >= ReasonCount) return;
                long sequence = ++mCounts[index];
                if (double.IsNaN(x) || double.IsInfinity(x) || double.IsNaN(y) || double.IsInfinity(y)) return;

                int offset = index * SamplesPerReason;
                if (!mHasSamples[index])
                {
                    var first = new CandidateSample { Sequence = sequence, X = x, Y = y, Angle = angle, Scale = scale, Score = score };
                    for (int i = 0; i < SamplesPerReason; i++) mSamples[offset + i] = first;
                    mHasSamples[index] = true;
                    return;
                }

                // 앞에서 탈락한 좌표만 남기지 않도록 네 방향 끝의 표본을 유지합니다.
                // 비교와 구조체 대입만 사용하므로 후보 수가 많아도 추가 객체나 문자열을 만들지 않습니다.
                CandidateSample left = mSamples[offset], right = mSamples[offset + 1];
                CandidateSample top = mSamples[offset + 2], bottom = mSamples[offset + 3];
                bool replaceLeft = x < left.X || (x == left.X && y < left.Y);
                bool replaceRight = x > right.X || (x == right.X && y > right.Y);
                bool replaceTop = y < top.Y || (y == top.Y && x > top.X);
                bool replaceBottom = y > bottom.Y || (y == bottom.Y && x < bottom.X);
                if (!replaceLeft && !replaceRight && !replaceTop && !replaceBottom) return;

                var sample = new CandidateSample { Sequence = sequence, X = x, Y = y, Angle = angle, Scale = scale, Score = score };
                if (replaceLeft) mSamples[offset] = sample;
                if (replaceRight) mSamples[offset + 1] = sample;
                if (replaceTop) mSamples[offset + 2] = sample;
                if (replaceBottom) mSamples[offset + 3] = sample;
            }

            public void Append(ModelFinderTimingRecorder recorder)
            {
                if (mAppended || recorder == null) return;
                mAppended = true;
                long total = 0;
                for (int i = 0; i < ReasonCount; i++) total += mCounts[i];

                var summary = new StringBuilder(384);
                summary.Append(TimingText("단계={0}; 레벨={1}; 탈락 총={2}; 집계=탈락 처리 횟수; 진단 통계(처리시간 아님)", mStage, mLevel, total));
                for (int i = 0; i < ReasonCount; i++)
                    summary.Append("; ").Append(ReasonNames[i]).Append('=').Append(mCounts[i].ToString(CultureInfo.InvariantCulture));
                recorder.AddMilliseconds("후보 탈락 통계", 0, summary.ToString());

                var samples = new StringBuilder(1024);
                int count = 0;
                for (int reason = 0; reason < ReasonCount; reason++)
                {
                    if (!mHasSamples[reason]) continue;
                    int offset = reason * SamplesPerReason;
                    for (int i = 0; i < SamplesPerReason; i++)
                    {
                        CandidateSample sample = mSamples[offset + i];
                        bool duplicate = false;
                        for (int previous = 0; previous < i; previous++)
                            if (mSamples[offset + previous].Sequence == sample.Sequence) { duplicate = true; break; }
                        if (duplicate) continue;
                        if (count > 0) samples.Append(" | ");
                        string score = double.IsNaN(sample.Score) ? "전체 점수 미산출"
                            : double.IsInfinity(sample.Score) ? "비정상" : sample.Score.ToString("0.######", CultureInfo.InvariantCulture);
                        samples.Append(TimingText("사유={0}, 중심X={1:0.###}, 중심Y={2:0.###}, 각도={3:0.####}, 배율={4:0.######}, 점수={5}",
                            ReasonNames[reason], sample.X, sample.Y, sample.Angle, sample.Scale, score));
                        count++;
                    }
                }
                if (count == 0) return;
                recorder.AddMilliseconds("후보 탈락 좌표 표본", 0, TimingText(
                    "단계={0}; 레벨={1}; 표본 {2} / 탈락 총 {3}; 전체 탈락 좌표 아님; 좌표=모델 중심(원점 아님); 진단 표본(처리시간 아님); {4}",
                    mStage, mLevel, count, total, samples.ToString()));
            }
        }
    }
}
