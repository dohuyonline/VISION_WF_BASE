using System;


namespace SignalController
{
    public class cSignalDataBase
    {
        protected ISignalBoard mBoard;
        public int Address        { get; set; }
        public string AddressName { get; set; }
        public string GroupName   { get; set; }
        public Enum   eKey        { get; set; }
        public eXYType XYType { get; set; }
        public string Key         { get; set; }

        public string Name        { get; set; }
        public bool Visible       { get; set; }
        public bool Enable        { get; set; }
        public bool Revers        { get; set; }
        public int Timeout        { get; set; }

        public int DryRunTime { get; set; }
    }


    public class cOutSignalData : cSignalDataBase , ISignal
    {
        public class cChangeEventArg
        {
            public string Key;

            public bool Old;

            public bool New;

            public bool Cancel;
        }

        public delegate void ChangeEventHandler(object sender, cChangeEventArg e);
        public event ChangeEventHandler BeforeChangeEvent = null;

        public delegate void AddAutoOffEventHandler(int pNumber, int pOnHoldTime, bool pNormal);
        public event AddAutoOffEventHandler AddAutoOffEvent = null;

        #region # PROPERTIES #

        public string StringNumber
        {
            get { return string.Format("Y{0}", Address.ToString("000")); }
        }

        #endregion # PUBLIC PROPERTIES #

        #region # CONSTRUCTOR #

        public cOutSignalData()
        {
        }

        #endregion # CONSTRUCTOR #

        #region # CONTROL METHODS #

        public void SetControlBoard(ISignalBoard pBoard)
        {
            mBoard = pBoard;
        }

        public ISignalBoard GetControlBoard() { return mBoard; }

        public bool Get(int pHoldingTime,out bool pResult)
        { 
            pResult = false;
            return false;
        }

        public virtual bool Get()
        {
            try
            {
                if(Convert.ToBoolean( XYType & eXYType.BIT))
                {
                    bool result = mBoard.GetOutputOnlyOne(Address);
                    return Revers ? !result : result;
                }
                else
                {
                    bool result = mBoard.GetOutputOnlyOneWB(Address);
                    return Revers ? !result : result;
                }
            }
            catch (Exception) { throw; }
        }

        public virtual bool Set(bool pOn)
        {
            try
            {
                //비활성화되어 있을경우 제어하지 않음
                if (!Enable) return true;
                bool state = Get();

                cChangeEventArg arg = new cChangeEventArg();

                if (state != pOn && BeforeChangeEvent != null)
                {

                    arg.Key    = Key;
                    arg.New    = pOn;
                    arg.Old    = state;
                    arg.Cancel = false;
                    BeforeChangeEvent(this, arg);
                }

                if (arg.Cancel == false)
                {
                    if (Revers) pOn = !pOn;

                    if (Convert.ToBoolean(XYType & eXYType.BIT))
                    {
                        if (mBoard.SetOutputOnlyOne(Address, pOn))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        if (mBoard.SetOutputOnlyOneWB(Address, pOn))
                        {
                            return true;
                        }
                    }
                }

                return false;
            }
            catch (Exception) { throw; }
        }

        /// <summary>
        /// 쓰레드를 이용한 Output ON/OFF
        /// </summary>
        /// <param name="pTime">ON상태를 유지할 시간</param>
        public void SetAutoReturn(bool pOn, int pTime)
        {
            if (!Enable) return;
            Set(pOn);
            AddAutoOffEvent?.Invoke(this.Address, pTime , !pOn );

        }

        /// <summary>
        /// Output일경우 사용하지 않음
        /// </summary>
        [Obsolete("Output일경우 사용하지 않음", false)]
        public void WaitUntilInput(bool pOn, string pErrorMessage)
        {

        }
        [Obsolete("Output일경우 사용하지 않음", false)]
        public void WaitUntilInput(bool pOn, string pErrorMessage, int pHoldingTime)
        {
        }
        [Obsolete("Output일경우 사용하지 않음", false)]
        public void WaitUntilInput(bool pOn)
        {
        }
        #endregion # CONTROL METHODS #
    }

    //public class cOutVirtual :cOutSignalData
    //{
    //}
}