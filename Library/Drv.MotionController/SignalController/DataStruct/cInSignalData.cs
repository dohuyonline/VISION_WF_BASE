using System;
using System.Diagnostics;
namespace SignalController
{

    public class cInSignalData : cSignalDataBase , ISignal
    {
        private double mHoldCheckStartTime = 0;
        private bool mHoldValue = false;

        public string StringNumber
        {
            get { return string.Format("X{0}", Address.ToString("000")); }
        }


        public cInSignalData()
        {

        }

        public void SetControlBoard(ISignalBoard pBoard)
        {
            mBoard = pBoard;
        }

        public ISignalBoard GetControlBoard() { return mBoard; }

        #region # CONTROL METHODS #

        public virtual bool Check(bool pOn)
        {
            if(mBoard.IsSimulator) return true;
            return pOn == Get();
        }

        public virtual bool Check(bool pOn, int pHoldingTime)
        {
            if(mBoard.IsSimulator) return true;
            bool isComplete = Get(pHoldingTime,out bool result);
            if (isComplete && result == pOn)
            {
                return true;
            }

            return false;
        }

        public virtual bool Get()
        {
            try
            {
                lock (mBoard)
                {
                    if (Convert.ToBoolean(XYType & eXYType.BIT))
                    {
                            bool result = mBoard.GetInputOnlyOne(Address);
                        return Revers ? !result : result;
                    }
                    else
                    {
                        bool result = mBoard.GetInputOnlyOneWB(Address);
                        return Revers ? !result : result;
                    }
                }
            }
            catch (Exception) { throw; }
        }

        
        public virtual bool Get(int pHoldingTime, out bool pResult)
        {
            try
            {
                pResult = Get();

                if(mHoldCheckStartTime == 0 || mHoldValue != pResult)
                {
                    mHoldCheckStartTime = Stopwatch.GetTimestamp();
                    mHoldValue = pResult;
                }
                else
                {
                    double elapsed = (Stopwatch.GetTimestamp() - mHoldCheckStartTime)/Stopwatch.Frequency;

                    if (elapsed >= pHoldingTime)
                    {
                        mHoldCheckStartTime = 0;
                        return true;
                    }
                }

                return false;
            }
            catch (Exception) { throw; }
        }

        public bool Set(bool pOn)
        {
            if (mBoard is cDummySignal)
            {

                (mBoard as cDummySignal).SetInputOnlyOne(Address, pOn);

                return true;
            }
            else
            {
                throw new Exception("This is Input Signal!");
            }
        }

        public void WaitUntilInput(bool pOn, string pErrorMessage, int pHoldingTime)
        {
            //Debug.WriteLine(string.Format("WaitngStart = {0}", Key));
            Stopwatch watch = new System.Diagnostics.Stopwatch();

            try
            {
                if (!Enable) return;


                watch.Start();
                while (watch.ElapsedMilliseconds < Timeout)
                {
                    //bool result;
                    bool isComplete = Get(pHoldingTime,out bool result);
                    if (isComplete && result == pOn)
                    {
                        return;
                    }
                }
                throw new Exception(pErrorMessage);
            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// 입력 대기(시간 초과시 TimeOut Exception)
        /// </summary>
        /// <param name="pOn">대기할 상태</param>
        /// <param name="pErrorMessage"></param>
        public void WaitUntilInput(bool pOn, string pErrorMessage)
        {
            //System.Diagnostics.Debug.WriteLine(string.Format("WaitngStart = {0}", Key));
            Stopwatch watch = new System.Diagnostics.Stopwatch();

            try
            {
                if (!Enable) return;

                watch.Start();
                while (watch.ElapsedMilliseconds < Timeout)
                {
                    if (Get() == pOn) return;
                }
                if (Get() == pOn) return;
                throw new Exception(pErrorMessage);
            }
            catch (Exception) { throw; }
        }

        /// 입력 대기(시간 초과시 TimeOut Exception)
        /// </summary>
        /// <param name="pOn">대기할 상태</param>
        /// <param name="pErrorMessage"></param>
        public void WaitUntilInput(bool pOn)
        {

            try
            {
                WaitUntilInput(pOn, string.Format("[{0}] {1} is Not detected (Wait State {2})", AddressName, Name, pOn.ToString()));
            }
            catch (Exception) { throw; }
        }
        public void SetAutoReturn(bool pOn, int pTime){ }
        #endregion # CONTROL METHODS #
    }


}