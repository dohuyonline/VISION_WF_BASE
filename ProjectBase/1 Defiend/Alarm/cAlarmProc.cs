using System;
using System.Linq;
using DBProc.SysConfig;
using Drv.Util;
using VisionBase;

namespace Alarm
{
    public class cAlarmProc : cAlarmProcBase
    {
        #region < Singleton >
        private static readonly cAlarmProc mInstance = new cAlarmProc();
        public static cAlarmProc Instance { get { return mInstance; } }
        #endregion

       ///// <summary>
       // /// 알람 발생 이벤트
       // /// </summary>
       // public override event LogWriteEventHandler AlarmOccuredEvent = null;

       // /// <summary>
       // /// 알람 해지 이벤트
       // /// </summary>
       // public override event LogWriteEventHandler AlarmReleasedEvent = null; 

        #region < Methods >

        public cDBAlarmProc.cData[] Datas {get; private set;}

        public void LoadDBAlarmData()
        {
            Datas =  cDBAlarmProc.Instance.GetRows();
            bool needReLoad = false;

            foreach(eAlarm alarm in Enum.GetValues(typeof(eAlarm)))
            {
                int id = Convert.ToInt32(alarm);

                cDBAlarmProc.cData data = Datas.FirstOrDefault(p => p.AlarmNumber == id.ToString());

                if (data == null)
                {
                    needReLoad = true;

                    cDBAlarmProc.cData newData = new cDBAlarmProc.cData()
                    {
                        AlarmNumber = cEnumConvertor.ToInt(alarm).ToString(),
                        AlarmLevel  = "High",
                        Enable      = "true",
                        Kind        = "Machine",
                        Text        = alarm.ToString(),
                        Discription = "",
                    };
                    cDBAlarmProc.Instance.InsertRow(newData);
                }
                else
                {
                    if(data.Text != alarm.ToString())
                    {
                        needReLoad = true;
                        data.Text = alarm.ToString();
                        cDBAlarmProc.Instance.UpdateRows(data, $"AlarmNumber = '{id}'");
                    }
                }
            }

            if(needReLoad)
            {
                Datas =  cDBAlarmProc.Instance.GetRows();
            }
            return;
        }

        public void SetDBData(int pIdx, cDBAlarmProc.cData pData)
        {
            Datas[pIdx] = pData;
        }

        public cDBAlarmProc.cData GetDBData(int pAlarmIdx)
        {
            return Datas.FirstOrDefault(p => p.AlarmNumber == pAlarmIdx.ToString());
        }

        public bool Initialize()
        {
            LoadDBAlarmData();
            mAlarmDatasList.Clear();

            for(int i=0; i< Datas.Length; i++)
            {
                bool enable = Convert.ToBoolean(Datas[i].Enable);

                int .TryParse(Datas[i].AlarmNumber, out int           number);
                Enum.TryParse(Datas[i].AlarmLevel , out eAlarmLevel   level );
                Enum.TryParse(Datas[i].Kind       , out eAlarmType    type  );

                cAlarmInfo alarm = new cAlarmInfo(number, level, type, Datas[i].Text, Datas[i].Discription)
                {
                    Enable = enable
                };
                mAlarmDatasList.Add(alarm);
            }

            //Instance.AlarmLogReleasedEvent += (pData, pLog)=> cLog.Instance.Write(eLogKind.ALARM, pLog);
            //Instance.AlarmLogOccuredEvent += (pData, pLog) => cLog.Instance.Write(eLogKind.ALARM, pLog);

            return true;
        }


        public override void SetConfirm()
        {

            bool isRun = cSequenceProc.Instance.RunState != eRunState.Stop || cSequenceProc.Instance.RunMode != eRunMode.Manual;
           foreach (cAlarmInfo alarm in AlarmDatasList)
            {
                alarm.IsCofirmation = true;
                if (alarm.ReleaseFromConfirmation)
                {
                    if(isRun && alarm.Level < eAlarmLevel.High)
                    {
                        SetLocalAlarmRelease(alarm.Number);
                    }
                    else SetLocalAlarmRelease(alarm.Number);
                }
            }
        }



        /// <summary>
        /// 알람 발생
        /// </summary>
        /// <param name="pAlarmNumber">알람이 발생된 번호</param>
        /// <param name="pTag"></param>
        public bool SetLocalAlarmOccur(int pAlarmNumber, string pTag = "")
        {
            SetLocalAlarmOccur(pAlarmNumber, out cAlarmInfo addedAlarm, pTag);

            if (addedAlarm != null)
            {
                return true;
            }
            else return false;
        }      

        public bool SetLocalAlarmOccur(eAlarm pAlarm, string pTag = "")
        {
            return SetLocalAlarmOccur(cEnumConvertor.ToInt(pAlarm), pTag);
        }

        /// <summary>
        /// 알람 해지
        /// </summary>
        /// <param name="pAlarmNumber">알람을 해지할 번호</param>
        public void SetLocalAlarmRelease(int pAlarmNumber)
        {
            SetLocalAlarmRelease(pAlarmNumber, out cAlarmInfo releasedAlarm);

            if (releasedAlarm != null)
            {

            }
        }

        public void ViewAlarmPopup()
        {
            //if (AlarmOccuredEvent != null)
            //{
            //    AlarmOccuredEvent(null, null);
            //}
        }

        public void CloseAlarmPopup()
        {
            //if (AlarmReleasedEvent != null)
            //{
            //    AlarmReleasedEvent(null, null);
            //}
        }

        public eAlarmLevel GetAlarmLevel(int pNumber)
        {
            cAlarmInfo alarm = AlarmDatasList.FirstOrDefault(p => p.Number == pNumber);

            return alarm == null? eAlarmLevel.High: alarm.Level;
        }


        #endregion
    }
}
