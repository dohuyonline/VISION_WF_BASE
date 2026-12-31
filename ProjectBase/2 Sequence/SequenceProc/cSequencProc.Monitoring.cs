using System;
using System.Threading;

namespace VisionBase
{
    public partial class cSequenceProc
    {
        private bool mModeKeyIsAuto = false;
        private bool mDetectedPhotoSensor;
        private bool mFlashingBit = false;
        private DateTime mFlashingBitChangedTime = DateTime.Now;
        private DateTime _datetimeUpdateTemp = DateTime.Now;
        private bool mIsAllDoorOpenRequest = false;
        private DateTime _timeMutingFlash = DateTime.Now;
        private DateTime _timeOutstageMutingFlash = DateTime.Now;
        protected SemaphoreSlim mSemaphoreSlimInStage = new SemaphoreSlim(1, 1);
        protected SemaphoreSlim mSemaphoreSlimOutStage = new SemaphoreSlim(1, 1);

        DateTime mTimeWaitBtnMutting = DateTime.Now;
        DateTime timeWaitBtnMuttingOut = DateTime.Now;



        public override void Monitoring()
        {
            if (cGlobal.IsSimulator) return;


            if ((DateTime.Now - mFlashingBitChangedTime).TotalMilliseconds > 500)
            {
                mFlashingBit = !mFlashingBit;
                mFlashingBitChangedTime = DateTime.Now;
            }



            base.Monitoring();
        }


        private bool Instance_BeforAlarmReleasedEvent(int pAlarm)
        {
            if (cGlobal.IsSimulator) return true;

            //if(pAlarm == (int)eAlarm.MAIN_BOX_FAN_IN_ALARM_01     ) return cIO.Instance.Get(eX.MAIN_BOX_FAN_IN_01 );


            return true;
        }



    }
}
