
using System.Diagnostics;
namespace SignalController
{
    public class cOutVirtual : cOutSignalData
    {
        public enum eErrorType { None, Timeout, InputOn, InputOff};

        private readonly sLink[] mLink;

        private sLink[] mOnCheck;
        private sLink[] mOffCheck;
        private long mActionTimeStamp;

        protected bool ActionIsOn {get; private set;}
        protected bool CanAlarmCheck {get; private set;} 

        public int OnDelay {get; set;}
        public int OffDelay {get; set;}


        public eErrorType LastErrorType {get; private set;}
        public int LastErrorSignalNumber {get; private set;}

        public cOutVirtual(sLink[] pLink)
        {
            mLink = pLink;
        }

        public void SetOnCheck(sLink[] pLink)
        {
            mOnCheck = pLink;
        }
        public void SetOffCheck(sLink[] pLink)
        {
            mOffCheck = pLink;
        }

        public override bool Set(bool pOn)
        {
            if(mLink == null) return false;
            else
            {
                bool resut = false;

                if(ActionIsOn != pOn)
                {
                    ActionIsOn = pOn;
                    LastErrorSignalNumber = -1;
                    LastErrorType = eErrorType.None;
                    mActionTimeStamp = Stopwatch.GetTimestamp();
                    CanAlarmCheck = true;
                }

                foreach(sLink link in mLink)
                {
                    ISignal sig = cSignal.Instance[link.BoardKey].GetSignalOutput(link.Key);
                    if(sig == null) continue;

                    else if(link.Option <= 1) sig.Set(pOn);
                    else sig.Set(!pOn);
                }

                return resut;
            }
        }

        public override bool Get()
        {
            if(mLink == null) return false;
            else
            {
                bool result = ActionIsOn;

                foreach(sLink link in mLink)
                {
                    ISignal sig = cSignal.Instance[link.BoardKey].GetSignalOutput(link.Key);
                    if(sig == null) continue;

                    else  if(link.Option <= 1)
                    {
                        if(sig.Get() != ActionIsOn)
                        {
                            result = !ActionIsOn;
                        }
                    }
                    else
                    {
                        if(sig.Get() == ActionIsOn)
                        {
                            result =  !ActionIsOn;
                        }
                    }
                }

                if(CanAlarmCheck)  LastErrorType = ActionIsOn? InputCheck(mOnCheck) : InputCheck(mOffCheck);


                return result;
            }
        }

        public bool GetInputState()
        {
            eErrorType err = ActionIsOn ? InputCheck(mOnCheck) : InputCheck(mOffCheck);

            return err == eErrorType.None;
        }

        public void AlarmReset()
        {
            CanAlarmCheck = false;
            LastErrorType = eErrorType.None;
            LastErrorSignalNumber = -1;
        }

        private eErrorType CheckSenser(sLink[] plink)
        {
            eErrorType err = eErrorType.None;
            foreach (sLink link in plink)
            {
                ISignal sig = cSignal.Instance[link.BoardKey].GetSignalInput(link.Key);
                if (sig == null) continue;

                bool bOn = link.Option == 1;

                if (sig.Get() != bOn)
                {
                    LastErrorSignalNumber = sig.Address;
                    err = bOn ? eErrorType.InputOn : eErrorType.InputOff;
                    break;
                }
            }
            return err;
        }

        private eErrorType InputCheck(sLink[] plink)
        {
            bool isTimeout = false;

            double t = (Stopwatch.GetTimestamp() - mActionTimeStamp) / (double)Stopwatch.Frequency;

            if (ActionIsOn == true && t < OnDelay) isTimeout = true;
            else if (ActionIsOn == false && t < OffDelay) isTimeout = true;

            if(isTimeout == false) return eErrorType.None;

            return CheckSenser(plink);
        }
    }
}
