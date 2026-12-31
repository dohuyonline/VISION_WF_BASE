using System;
using System.Collections.Generic;
using Alarm;
using VisionBase;
using ProjectCommon;

namespace Sequence
{


    public class cSequenceBase<eStep>
    {

        private enum eHandShakeStep
        {
            READY,
            START,
            CHECK_END,
            COMPLETE
        }

        private eDryRunMode mIsDryRunMode = eDryRunMode.Not;

        public eDryRunMode IsDryRunMode
        {
            get
            {
                return mIsDryRunMode;
            }
            set
            {
                if (mIsDryRunMode != value)
                {
                    mIsDryRunMode = value;

                    foreach (ISequence seq in SubSeqList) seq.IsDryRunMode = mIsDryRunMode;
                }
            }
        }

        public bool IsOnline { get; set; }
        public eRunMode RunMode {get; protected set;}

        public string SequenceName {get; private set;}

        public int Level {get; private set;}

        public bool IsDisposed { get; protected set;}
        public ISequence[] SubSeqList{get{return mSubSeqList.ToArray();} }
        private List<ISequence> mSubSeqList {get; set;}

        #region # DEFINED EVENTS #

        /// <summary>
        /// 로그 기록 이벤트
        /// </summary>
        public event LogWriteEventHandler LogWriteEvent = null;

        public event LogWriteEventHandler StepLogWriteEvent = null;

        /// <summary>
        /// 알람 발생 이벤트
        /// </summary>
        public event AlarmEventHandler AlarmEvent = null;

        #endregion # DEFINED EVENTS #

        #region # PRIVATE MEMBERS #
        private bool mIsStop = true;
        private eStep mStep;
        private eStep mOldStep;
        private readonly List<sStepHistory> mStepHistory = new List<sStepHistory>();

        private eHandShakeStep mHandShakeStep;
        private eHandShakeStep mPermissionHandShakeStep;
        private DateTime mHandShakeStartTime;
        private DateTime mPermissionHandShakeStartTime;
        #endregion # PROTECTED MEMBERS #

        #region # PROTECTED MEMBERS #
        /// <summary>
        /// 현재 시퀀스에서 알람이 발생 했을 경우 true  
        /// </summary>
        public bool IsAlarm { get; set; }

        /// <summary>
        /// 현재 시퀀스에서 진행된 시간을 체크 하는 변수
        /// 스텝이 변경될 경우 초기화 된다.
        /// </summary>
        protected DateTime mStepTimeChecker = DateTime.Now;

        protected eStep OldStep { get => mOldStep; }
        #endregion # PROTECTED MEMBERS #

        #region # PUBLIC PROPERTIES #

        /// <summary>
        /// true 일경우 안전한 위치에서 정지할 수 있도록 한다.
        /// </summary>
        public bool MustStop { get; protected set; }

        public bool InitializeDone { get; protected set; }

        /// <summary>
        /// true 일경우 RunMethod는 동작 하지 않으며 완전히 정지 된후 True로 변경
        /// </summary>
        public bool IsStopped
        {
            get
            {
                return mIsStop;
            }
            protected set
            {
                mIsStop = value;

                if (mIsStop != value)
                {
                    StepLogWriteEvent?.Invoke(null, string.Format("{0:0000}\t{1}\t{2}\t{3}\t{4}", (DateTime.Now - mStepTimeChecker).TotalMilliseconds,
                    Step.GetType().Name,
                    Convert.ToInt32(Step),
                    Step.ToString(), mIsStop ? "STOP" : "START"));
                }
            }
        }

        /// <summary>
        /// 런 진행 상태
        /// </summary>
        public eRunState RunState
        {
            get
            {
                //     if(RunMode == eRunMode.Always) return eRunState.Runing;
                //else 
                if (IsStopped == true) return eRunState.Stop;
                else
                {
                    if (MustStop == true) return eRunState.Stopping;
                    else return eRunState.Runing;
                }
            }
        }

       
        public bool IsRun
        {
            get
            {
                return (RunState == eRunState.Stop) == false;
            }
        }

        /// <summary>
        /// 현재 시퀀스의 스텝
        /// </summary>
        public virtual eStep Step
        {
            get
            {
                return mStep;
            }
            set
            {
                if (mStep.Equals(value) == false)
                {
                    mOldStep = mStep;

                    string logText = ToStepLog(value);
                    mStepHistory.Add(new sStepHistory(SequenceName, logText));

                    if(mStepHistory.Count > 50) mStepHistory.RemoveAt(0);

                    StepLogWriteEvent?.Invoke(null, logText);
                    mStepTimeChecker = DateTime.Now;
                }
                
                mStep = value;
            }
        }

        public bool IsReady
        {
            get
            {
                return (Convert.ToInt32(Step) == 0);
            }
        }

        public virtual eStep LastStep
        {
            get;
            private set;
        }

        public sStepHistory[] StepHistorys
        {
            get { return mStepHistory.ToArray();} 
        }

        #endregion # PUBLIC PROPERTIES #

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cSequenceBase(string pSequenceName, int pLevel)
        {
            Level = pLevel;
            SequenceName = pSequenceName;
            Reset();
            mSubSeqList = new List<ISequence>();
        }

        #endregion # CONSTRUCTOR & DISTRUCTOR #

        public void Dispose()
        {
            IsDisposed = true;
            foreach (ISequence seq in mSubSeqList) seq.Dispose();
        }
        #region # SEQUENCT CONTROL #

        /// <summary>
        /// 시퀀스를 시작한다
        /// 시퀀스 시작은 READY = 0 상태에서만 가능
        /// </summary>
        public virtual void StartSequence()
        {
            //LoadParameters();

            IsAlarm   = false;                                                                                           
            MustStop  = false;
            IsStopped = false;
            mStepHistory.Clear();
            ResetStepTimeChecker();
            if (IsReady)
            {
                NextStep();
            }
        }

        public virtual void CheckStop()
        {
            if (MustStop)
            {
               // ImmediateStop();
            }
        }


        public virtual void LoadParameters()
        {

        }

        /// <summary>
        /// 시퀀스를 정지 요청
        /// MustStop = True로 변경
        /// </summary>
        public virtual void RequestStop()
        {
            if (RunMode == eRunMode.Always) return;

            if (mSubSeqList != null)
            {
                foreach (ISequence seq in mSubSeqList) seq.RequestStop();
            }
            MustStop = true;
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void ImmediateStop()
        {

            if (mSubSeqList != null) foreach (ISequence seq in mSubSeqList) seq.ImmediateStop();
            IsStopped = true;
            MustStop = false;

            //if (RunMode == eRunMode.Always)
            //{
            //    IsAlarm = false;
            //    Step = (eStep)Convert.ChangeType(Enum.GetValues(typeof(eStep)).GetValue(0), typeof(eStep));
            //    StartSequence();
            //}
        }

        /// <summary>
        /// 시퀀스 스텝을 초기화 한다.
        /// </summary>
        public virtual void Reset()
        {
           
            IsAlarm   = false;
            if (mSubSeqList != null)
            {
                foreach (ISequence seq in mSubSeqList) seq.Reset();
            }

            ImmediateStop();
            Step = (eStep)Convert.ChangeType(Enum.GetValues(typeof(eStep)).GetValue(0), typeof(eStep));

        }
        #endregion # SEQUENCT CONTROL #

        #region # STEP CONTROL METHOD #

        public string GetNowStepString()
        {
            return Step.ToString();
        }

        /// <summary>
        /// 다음 스텝으로 이동 
        /// </summary>
        protected virtual void NextStep()
        {
            InitHandShakeStep();
            if (IsStopped == false)
            {
                var values = Enum.GetValues(typeof(eStep));
                int stepIdx = Convert.ToInt32(Step);

                if (values.Length > stepIdx + 1) stepIdx += 1;

                try
                {
                    Step = (eStep)Convert.ChangeType(values.GetValue(stepIdx), typeof(eStep));
                }
                catch
                {
                    // ignored
                }
            }
        }

        /// <summary>
        /// 특정 지정 스텝으로 이동
        /// </summary>
        /// <param name="pStep">이동할 스텝</param>
        protected virtual void JumpStep(eStep pStep)
        {
            InitHandShakeStep();
            if (IsStopped == false)
            {
                Step = pStep;
            }
        }

        /// <summary>
        /// 스텝 타임 아웃 시간을 리셋한다.
        /// </summary>
        public void ResetStepTimeChecker()
        {
          // System.Diagnostics.Debug.WriteLine($"{SequenceName} timeReset");
            foreach (ISequence seq in SubSeqList) seq.ResetStepTimeChecker();
            mStepTimeChecker = DateTime.Now;
        }

        /// <summary>
        /// 현재 스텝에서 머무른 TotalMilliseconds를 반환
        /// </summary>
        /// <returns></returns>
        public double GetStepStayedTime()
        {
            return (DateTime.Now - mStepTimeChecker).TotalMilliseconds;
        }

        /// <summary>
        /// 현재 스텝 타임아웃을 확인
        /// </summary>
        /// <param name="pTime"></param>
        /// <returns></returns>
        protected bool CheckStepTimeOut(int pTime)
        {
            return GetStepStayedTime() > pTime;
        }

        #endregion # STEP CONTROL METHOD #

        #region # SEQUENCE STEP FUNCTION #

        /// <summary>
        /// 현재 스텝의 딜레이 타임을 확인
        /// </summary>
        /// <param name="pTime"></param>
        /// <returns></returns>
        protected bool Delay(int pTime)
        {
            return CheckStepTimeOut(pTime);
        }

        #endregion # SEQUENCE STEP FUNCTION #

        public void AddSubSequence(ISequence pSeq)
        {
            mSubSeqList.Add(pSeq);
            pSeq.AlarmEvent += delegate(eAlarm pAlarm, string pTag, string pAlarmLog)
            { 
               AlarmEvent?.Invoke(pAlarm, pTag, pAlarmLog);
            };
            pSeq.StepLogWriteEvent += delegate(object pData, string pLog)
            { 
                StepLogWriteEvent?.Invoke(pData,pLog);
            };
        }

        public virtual void RunMethod()
        {
            CheckStop();
            foreach (ISequence seq in SubSeqList) seq.RunMethod();
        }

        protected string ToStepLog(eStep pStep)
        {
            return string.Format("{0}\t{1}\t{2:0000}\t{3}\t{4}",
                      SequenceName,
                      RunState,
                      GetStepStayedTime(),
                      mOldStep.ToString(),
                      pStep.ToString());
        }

        public string GetNowStepLog() 
        {
            return ToStepLog(Step);
        }

        //protected virtual void SetSequenceAlarm(int pAlarmIdx)
        //{
        //    AlarmEvent?.Invoke(eAlarm pAlarm, string.Format("{0}\t{1}", SequenceName,  Step.ToString()));

        //    eAlarmLevel alarmLevel = cAlarmProc.Instance.GetAlarmLevel(pAlarmIdx);

        //    if (alarmLevel == eAlarmLevel.High)
        //    {
        //        IsAlarm = true;
        //        ImmediateStop();
        //        Reset();
        //    }
        //}

        protected virtual void SetSequenceAlarm(eAlarm pAlarm)
        {

            AlarmEvent?.Invoke(pAlarm, string.Format("{0}\t{1}", SequenceName, Step.ToString()),"");
            int idx = Convert.ToInt32(pAlarm);
            eAlarmLevel alarmLevel = cAlarmProc.Instance.GetAlarmLevel(idx);

            if (alarmLevel == eAlarmLevel.High)
            {
                IsAlarm = true;
                ImmediateStop();
                Reset();
            }
        }

        protected void StepLogWrite(string pLog)
        {
            StepLogWriteEvent?.Invoke(null, pLog);
        }
        
        protected void LogWrite(string pLog)
        {
            LogWriteEvent?.Invoke(this, pLog);
        }
        private void InitHandShakeStep()
        {
            mHandShakeStep = eHandShakeStep.READY;
            mPermissionHandShakeStep = eHandShakeStep.READY;
        }

        protected bool RequestHandShake(ref bool pStart, bool pPermission,int pTimeout = 10000)
        {
            if(mHandShakeStep == eHandShakeStep.READY) mHandShakeStep = eHandShakeStep.START;

            switch (mHandShakeStep)
            {
                case eHandShakeStep.READY:
                    break;

                case eHandShakeStep.START:
                    pStart = true;
                    if (pPermission == true)
                    {
                        mHandShakeStartTime = DateTime.Now;
                        mHandShakeStep = eHandShakeStep.CHECK_END;
                    }
                    break;

                case eHandShakeStep.CHECK_END:
                     pStart = false;
                    if (pPermission == false)
                    {
                        mHandShakeStep = eHandShakeStep.COMPLETE;
                    }
                    else if ((DateTime.Now - mHandShakeStartTime).Milliseconds > pTimeout)
                    {
                        InitHandShakeStep();
                    }
                    break;

                case eHandShakeStep.COMPLETE:
                    mHandShakeStep = eHandShakeStep.READY;
                    return true;

            }
            return false;
        }

        
        protected bool PermissionHandShake(bool pStart, ref bool  pPermission,int pTimeout = 10000)
        {
            if(mPermissionHandShakeStep == eHandShakeStep.READY) mPermissionHandShakeStep = eHandShakeStep.START;

            switch (mPermissionHandShakeStep)
            {
                case eHandShakeStep.READY:
                    break;

                case eHandShakeStep.START:
                    if (pStart == true)
                    {
                        pPermission = true;
                        mPermissionHandShakeStartTime = DateTime.Now;
                        mPermissionHandShakeStep = eHandShakeStep.CHECK_END;
                    }
                    break;

                case eHandShakeStep.CHECK_END:
                    if (pStart == false)
                    {
                        pPermission = false;
                        mPermissionHandShakeStep = eHandShakeStep.COMPLETE;
                    }
                    else if ((DateTime.Now - mPermissionHandShakeStartTime).Milliseconds > pTimeout)
                    {
                        InitHandShakeStep();
                    }
                    break;

                case eHandShakeStep.COMPLETE:
                    mPermissionHandShakeStep = eHandShakeStep.READY;
                    return true;
            }
            return false;
        }
    }
}