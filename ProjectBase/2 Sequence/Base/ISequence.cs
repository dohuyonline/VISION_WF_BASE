using VisionBase;
using ProjectCommon;

namespace Sequence
{
    public interface ISequence
    {
        /// <summary>
        /// 알람 발생 이벤트
        /// </summary>
        event AlarmEventHandler AlarmEvent;

        /// <summary>
        /// 로그 기록 이벤트
        /// </summary>
        event LogWriteEventHandler LogWriteEvent;
        event LogWriteEventHandler StepLogWriteEvent;

        eDryRunMode IsDryRunMode { get; set; }

        eRunMode RunMode { get; }
        /// <summary>
        /// 시퀀스의 구동 상태
        /// </summary>
        eRunState RunState { get; }

        string SequenceName { get; }

        sStepHistory[] StepHistorys { get; }
        int Level { get; }
        ISequence[] SubSeqList { get; }
        /// <summary>
        /// 시퀀스의 정지 상새 (스텝이 대기 중일 경우)
        /// </summary>
        bool IsReady { get; }

        /// <summary>
        /// 쓰레드로 구동되는 런 함수
        /// </summary>
        void RunMethod();

        void Dispose();


        void LoadParameters();

        /// <summary>
        /// 시퀀스 시작
        /// </summary>
        void StartSequence();

        /// <summary>
        /// 시퀀스를 정지 한다.
        /// </summary>
        void RequestStop();

        void ImmediateStop();
        /// <summary>
        /// 시퀀스를 즉시 정지 하고 모두 레디 상태로 변경한다.
        /// </summary>
        void Reset();

        /// <summary>
        /// 타임 아웃 시간을 리셋
        /// </summary>
        void ResetStepTimeChecker();

        /// <summary>
        /// 현재 동작 하고 있는 스텝의 TEXT를 반환
        /// </summary>
        /// <returns></returns>
        string GetNowStepString();

        string GetNowStepLog();
    }
}
