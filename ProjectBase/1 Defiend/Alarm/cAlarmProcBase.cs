
using System;
using System.Collections.Generic;
using System.Linq;
using VisionBase;
using ProjectCommon;

namespace Alarm
{
    public class cAlarmProcBase
    {
        #region < Defined Events >

        public virtual event LogWriteEventHandler AlarmLogOccuredEvent = null;

        public virtual event LogWriteEventHandler AlarmLogReleasedEvent = null;

        public virtual event AlarmEventHandler AlarmOccuredEvent = null;

        public virtual event AlarmEventHandler AlarmReleasedEvent = null;

        public virtual event BeforAlarmEventHandler BeforAlarmReleasedEvent = null;

        #endregion

        #region < Fields >
        protected readonly List<cAlarmInfo> mAlarmDatasList = new List<cAlarmInfo>();
        //private readonly object mAlarmListLocker = new object();
        #endregion

        #region < Properties >

        protected List<cAlarmInfo> AlarmDatasList
        {
            get
            {
                lock (mAlarmDatasList)
                {
                    return mAlarmDatasList;
                }
            }
        }
        #endregion 

        #region < Constructors >

        #endregion

        #region < Methods >

        public void SetAutoReleaseAlarm(params int[] pNumArray)
        {
            foreach (int id in pNumArray)
            {
                cAlarmInfo alarm = AlarmDatasList.FirstOrDefault(p => p.Number == id);
                if (alarm != null) alarm.ReleaseFromConfirmation = false;
            }

        }

        /// <summary>
        /// 알람 확인 (리셋)
        /// </summary>
        public virtual void SetConfirm()
        {
            foreach (cAlarmInfo alarm in AlarmDatasList)
            {
                alarm.IsCofirmation = true;
                if (alarm.ReleaseFromConfirmation)
                {
                    SetLocalAlarmRelease(alarm.Number, out cAlarmInfo releasedAlarm);

                    if(releasedAlarm != null)
                    {

                    }
                }
            }
        }

        /// <summary>
        /// 발생된 알람을 반환한다.
        /// </summary>
        /// <param name="pLevel">검색할 알람 레벨</param>
        /// <returns></returns>
        public cAlarmInfo[] GetOccurredLocalAlarm(eAlarmLevel pLevel)
        {
            return AlarmDatasList.Where(p => (p.Level >= pLevel && p.IsOccurred)).ToArray();
        }

        /// <summary>
        /// 발생된 모든 알람을 반환한다.
        /// </summary>
        /// <returns></returns>
        public cAlarmInfo[] GetOccurredLocalAlarm()
        {
            return AlarmDatasList.Where(p => p.IsOccurred).ToArray();
        }

        /// <summary>
        /// 현재 1개라도 알람이 발생되어 있으면 true를 반환한다.
        /// </summary>
        /// <returns></returns>
        public bool IsLocalAlarm()
        {
            cAlarmInfo alarm = AlarmDatasList.FirstOrDefault(p => p.IsOccurred);
            return (alarm != null);
        }

        public bool IsLocalAlarm(eAlarmLevel pLevel)
        {
            cAlarmInfo alarm = AlarmDatasList.FirstOrDefault(p => p.Level >= pLevel && p.IsOccurred);
            return (alarm != null);
        }

        /// <summary>
        /// 알람 발생
        /// </summary>
        /// <param name="pAlarmNumber">알람이 발생된 번호</param>
        /// <param name="pTag"></param>
        public virtual void SetLocalAlarmOccur(int pAlarmNumber,out cAlarmInfo pOccuredAlarm, string pTag = "")
        {
            pOccuredAlarm = null;
            cAlarmInfo alarm = AlarmDatasList.FirstOrDefault(p => p.Number == pAlarmNumber);

            if (AlarmDatasList.Count == 0) return;
            if (alarm == null)
            {
                alarm = new cAlarmInfo(pAlarmNumber, eAlarmLevel.High, eAlarmType.Machine, "Unknown Alarm", "", true);
               if(AlarmDatasList.Any(p => p.Number == pAlarmNumber) == false) mAlarmDatasList.Add(alarm);

            }

            if (alarm != null && alarm.Enable)
            {
                if (alarm.IsOccurred == false)
                {
                    alarm.RaiseTime = DateTime.Now;
                    alarm.IsOccurred = true;
                    alarm.IsCofirmation = false;
                    alarm.Tag = pTag;

                    pOccuredAlarm = alarm;
                    string alarmText = string.Format("Occurred\t{0:0000}\t{1}\t{2}\t{3}\t{4}", alarm.Number, alarm.Level.ToString(), alarm.Type.ToString(), alarm.Text, pTag);

                    AlarmOccuredEvent?.Invoke((eAlarm)alarm.Number, alarm.Tag, alarmText );
                    if (AlarmLogOccuredEvent != null)
                    {
                        AlarmLogOccuredEvent(alarm, alarmText);
                    }
                }
            }
        }

        /// <summary>
        /// 알람 해지
        /// </summary>
        /// <param name="pAlarmNumber">알람을 해지할 번호</param>
        public virtual void SetLocalAlarmRelease(int pAlarmNumber,out cAlarmInfo pReleasedAlarm)
        {
            pReleasedAlarm = null;

            if (BeforAlarmReleasedEvent?.Invoke(pAlarmNumber) == false) return;

            cAlarmInfo alarm = AlarmDatasList.FirstOrDefault(p => p.Number == pAlarmNumber);

            if (alarm != null && alarm.Enable)
            {
                if (alarm.IsOccurred == true)
                {
                    alarm.IsOccurred = false;

                    string alarmText = string.Format("Released\t{0:0000}\t{1}\t{2}\t{3}", alarm.Number, alarm.Level.ToString(), alarm.Type.ToString(), alarm.Text);

                    AlarmReleasedEvent?.Invoke((eAlarm)alarm.Number, alarm.Tag, alarmText);

                    if (AlarmLogReleasedEvent != null)
                    {
                        AlarmLogReleasedEvent(alarm, alarmText);
                    }
                    alarm.RaiseTime = DateTime.Now;
                    pReleasedAlarm = alarm;
                }
            }
        }
        #endregion
    }
}
