using System;
using System.IO.Ports;
using System.Linq;

namespace Drv.Net
{
    public class cComPortBase 
    {
        public event EventHandler<bool> ConnectionChangedEvent;
        #region < Fields > #

        private SerialPort mPort       = new SerialPort();
        private string     mPortName   = "COM1";
        private int mBaudRate = 9600;
        private int mDataBits = 8;
        private Parity mParity = Parity.None;
        private StopBits mStopBits = StopBits.One;


        private bool       mEnable     = true;
        public byte        mErrorCount = 0;
        #endregion

        #region < Properties >
        public string Name { get; set; }
        public string Key { get; set; }
        public string[] ConnectionParams { get; set; }

        private bool mIsConnected = false;
        public bool IsConnected
        {
            get
            {
                return mIsConnected;
            }
            private set
            {
                if (mIsConnected != value)
                {
                    mIsConnected = value;
                    ConnectionChangedEvent?.Invoke(this, mIsConnected);
                }
            }
        }

        public bool IsEnable
        {
            get { return mEnable; }
            set
            {
                if (mEnable != value)
                {
                    mEnable = value;
                    if (mEnable == false) Close();
                }
            }
        }
        public bool IsDisposed { get; protected set; }

        public SerialPort Port
        {
            get { return mPort; }
        }
        #endregion

        #region < CONSTRUCTOR >

        public cComPortBase()
        {

        }
        public cComPortBase(string pComPortName)
        {
            mPortName = pComPortName;
        } 

        #endregion

        #region < Methods >

        /// <summary>
        /// 지정된 수량 만큼 패킷 받을때까지 대기
        /// </summary>
        /// <param name="pCnt">받을 수량</param>
        /// <param name="pTimeout_ms">타임 아웃</param>
        /// <returns></returns>
        protected bool WaitReceivePacketCount(int pCnt, int pTimeout_ms)
        {
            if(mPort == null) return false;
            DateTime timeStamp = DateTime.Now;
            while (mPort.BytesToRead < pCnt)
            {
                if(IsDisposed) return false;
                System.Threading.Thread.Sleep(1);
                if ((DateTime.Now - timeStamp).TotalMilliseconds > pTimeout_ms) return false;
                if (IsDisposed) return false;
            }
            return true;
        }
        public bool Open()
        {
            return Open(mPortName, mBaudRate, mDataBits, mParity, mStopBits);
        }

        public bool Open(SerialPort pPort)
        {
            return Open(pPort.PortName, pPort.BaudRate, pPort.DataBits, pPort.Parity, pPort.StopBits);
        }

        public bool Open(string pPortName, int pBaudRate, int pDataBits, Parity pParity, StopBits pStopBits)
        {
            Close();
            string[] ports = SerialPort.GetPortNames();
            //if (ports != null && ports.Length > 0 && ports.Any(p => p == mPortName) == false) return false;
            if (ports != null && ports.Length > 0 && ports.Any(p => p == pPortName) == false) return false;
            try
            {
                mPortName = pPortName;
                mBaudRate = pBaudRate;
                mDataBits = pDataBits;
                mParity = pParity;
                mStopBits = pStopBits;

                mErrorCount = 0;
                IsConnected = false;
                mPort = new SerialPort
                {
                    PortName     = pPortName,
                    BaudRate     = pBaudRate,
                    DataBits     = pDataBits,
                    Parity       = pParity,
                    StopBits     = pStopBits,
                    WriteTimeout = -1,
                    ReadTimeout  = -1
                };
                mPort.Open();
                IsConnected = true;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Close()
        {
            if (mPort != null)
            {
                mPort.Dispose();
                mPort = null;
            }
            IsConnected = false;
        }

        public virtual void Dispose()
        {
            IsDisposed = true;
            Close();
        }

        //public void SetPortName(string pPortName)
        //{
        //    Close();
        //    mPort = new SerialPort();
        //    mPortName = pPortName;
        //}


        #endregion

    }
}
