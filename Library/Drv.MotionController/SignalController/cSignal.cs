using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Drv.DIO;
using SignalController.Attributes;
using SignalController.EZ;

namespace SignalController
{
    /// <summary>
    /// I/O 컨트롤러
    /// </summary>
    public class cSignal
    {
        #region < Singleton >
        private static readonly cSignal mInstance = new cSignal();
        public static cSignal Instance { get { return mInstance; } }
        #endregion


        /// <summary>
        /// 모니터링 쓰레드에서 부터 상태 변경 이벤트
        /// </summary>
        //public event StateChangeEventHandler StateChangeEvent;
        //public event InputTimeoutEventHandler InputOnTimeoutEvent;
        //public event InputTimeoutEventHandler InputOffTimeoutEvent;


        #region # PRIVATE MEMBERS #

        private bool mIsDisposed = false;
        /// <summary>
        /// 모니터링 쓰레드
        /// </summary>
        private Thread mUpdateThread;

        /// <summary>
        /// I/O 제어 보드 리스트 
        /// </summary>
        private readonly List<ISignalBoard> mListControlBoard = new List<ISignalBoard>();

        #endregion # PRIVATE MEMBERS #

        #region # PROPERTIES #

        public ISignalBoard this[string pKey]
        {
            get
            {
                return mListControlBoard.FirstOrDefault(predicate => predicate.Name == pKey);
            }
        }

        public ISignalBoard this[Enum pKey]
        {
            get
            {
                return this[pKey.ToString()];
            }
        }

        #endregion

        #region # INITIALIZE AND  DISPOSE #

        /// <summary>
        /// I/O board 초기화
        /// </summary>
        /// <returns></returns>
        public ISignalBoard AddBoard(eBoardType pBoardTypeType, string pKey, params object[] pInitializeData)
        {
            try
            {

                ISignalBoard board = mListControlBoard.FirstOrDefault(p => p.Name == pKey);

                if (board != null) return board;

                if (pBoardTypeType == eBoardType.DeviceNet)
                {
                    board = new cDeviceNet();
                    if (pInitializeData.Length >= 2)
                    {
                        int.TryParse(pInitializeData[0].ToString(), out int inCount);
                        int.TryParse(pInitializeData[1].ToString(), out int outCount);
                        board.SetBufferCount(inCount, outCount);
                        board.Initialize();
                    }
                }
                else if (pBoardTypeType == eBoardType.DeviceNetx)
                {
                    board = new cDeviceNetx();
                    board.Initialize();
                }
                else if (pBoardTypeType == eBoardType.DeviceNetCifx)
                {
                    cDeviceNetCifx cifx = new cDeviceNetCifx();
                    if (pInitializeData.Length >= 2)
                    {
                        int.TryParse(pInitializeData[0].ToString(), out int inCount);
                        int.TryParse(pInitializeData[1].ToString(), out int outCount);
                        cifx.SetBufferCount(inCount, outCount);
                        cifx.Initialize();
                    }
                    board = cifx;
                }
                else if (pBoardTypeType == eBoardType.Melsec || pBoardTypeType == eBoardType.CC_LINK)
                {
                    //if ((pInitializeData[0] is cMelsecIF.cMelsecInitData initData) == false) throw new Exception("Can't convert pInitializeData to MelsecInitData");

                    int.TryParse(pInitializeData[0].ToString(), out int xCount);
                    int.TryParse(pInitializeData[1].ToString(), out int yCount);

                    short.TryParse(pInitializeData[2].ToString(), out short chnnel);
                    int.TryParse(pInitializeData[3].ToString(), out int wxCount);
                    int.TryParse(pInitializeData[4].ToString(), out int wyCount);
                    int.TryParse(pInitializeData[5].ToString(), out int xStart);
                    int.TryParse(pInitializeData[6].ToString(), out int yStart);
                    int.TryParse(pInitializeData[7].ToString(), out int wXStart);
                    int.TryParse(pInitializeData[8].ToString(), out int wyStart);

                    cMelsecIF.cMelsecInitData InitData = new cMelsecIF.cMelsecInitData();

                    InitData.ChannelNumber = chnnel;
                    InitData.BitXCount = xCount;
                    InitData.BitYCount = yCount;
                    InitData.WordXCount = wxCount;
                    InitData.WordYCount = wyCount;

                    InitData.StartXAddressWord = wXStart;
                    InitData.StartYAddressWord = wyStart;
                    InitData.StartXAddressBit = xStart;
                    InitData.StartYAddressBit = yStart;

                    if (pBoardTypeType == eBoardType.CC_LINK)
                    {
                        InitData.BitXAddressType = cMelsecIF.DevX;
                        InitData.BitYAddressType = cMelsecIF.DevY;
                        InitData.WordXAddressType = cMelsecIF.RWr;
                        InitData.WordYAddressType = cMelsecIF.RWw;
                    }
                    else
                    {
                        InitData.BitXAddressType = cMelsecIF.DevB;
                        InitData.BitYAddressType = cMelsecIF.DevB;
                        InitData.WordXAddressType = cMelsecIF.DevW;
                        InitData.WordYAddressType = cMelsecIF.DevW;
                    }
                    cMelsecIF cclink = new cMelsecIF(chnnel, InitData);
                    cclink.Initialize();

                    board = cclink;
                }
                else if (pBoardTypeType == eBoardType.AJIN)
                {
                    cAjinDIO dio = new cAjinDIO();

                    board = dio;
                    cAjinDIO.sModuleInfo[] inputModule = new cAjinDIO.sModuleInfo[1];
                    cAjinDIO.sModuleInfo[] outputModule = new cAjinDIO.sModuleInfo[1];

                    inputModule[0] = new cAjinDIO.sModuleInfo(0, 16);
                    outputModule[0] = new cAjinDIO.sModuleInfo(0, 16);

                    dio.Initialize(inputModule, outputModule);
                }
                else if (pBoardTypeType == eBoardType.EZSERVO_INNER_IO)
                {
                    cEzIO ezio = new cEzIO();
                    board = ezio;
                    ezio.Initialize();
                }
                else
                {
                    board = new cDummySignal();
                    board.Initialize();
                }

                board.Name = pKey;
                mListControlBoard.Add(board);

                return board;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// I/O board 제거
        /// </summary>
        public void Dispose()
        {
            mIsDisposed = true;
            foreach (ISignalBoard b in mListControlBoard) b.Dispose();
        }

        #endregion # INITIALIZE AND  DISPOSE #

        private eXYType GetSignalType(Enum pIO)
        {
            cXYDefineAttribute attr = cXYDefineAttribute.GetAttribute(pIO.GetType());
            cAddressAttribute groupAttr = cAddressAttribute.GetAttribute(pIO);

            bool isInput = Convert.ToBoolean(attr.Type & eXYType.X);
            ISignalBoard board = this[attr.BoardKey];
            cSignalGroup group = isInput ? board.InGroup[groupAttr.GroupName] : board.OutGroup[groupAttr.GroupName];

            return attr.Type;
        }

        private ISignal GetSignal(Enum pIO, out bool isBit)
        {
            cXYDefineAttribute attr = cXYDefineAttribute.GetAttribute(pIO.GetType());
            cAddressAttribute groupAttr = cAddressAttribute.GetAttribute(pIO);

            bool isInput = Convert.ToBoolean(attr.Type & eXYType.X);
            ISignalBoard board = this[attr.BoardKey];
            cSignalGroup group = isInput ? board.InGroup[groupAttr.GroupName] : board.OutGroup[groupAttr.GroupName];

            isBit = Convert.ToBoolean(attr.Type & eXYType.BIT);
            return group[pIO];
        }

        public ISignal GetSignal(Enum pIO)
        {
            cXYDefineAttribute attr = cXYDefineAttribute.GetAttribute(pIO.GetType());
            cAddressAttribute groupAttr = cAddressAttribute.GetAttribute(pIO);

            bool isInput = Convert.ToBoolean(attr.Type & eXYType.X);
            ISignalBoard board = this[attr.BoardKey];
            cSignalGroup group = isInput ? board.InGroup[groupAttr.GroupName] : board.OutGroup[groupAttr.GroupName];

            return group[pIO];
        }

        public bool Set(Enum pIO, bool pON)
        {

            ISignal signal = GetSignal(pIO, out bool isBit);
            if (isBit && signal != null)
            {
                return signal.Set(pON);
            }
            else
            {
                return signal.Set(pON);
            }
        }

        public bool Get(Enum pIO)
        {
            ISignal signal = GetSignal(pIO, out bool isBit);

            if (isBit && signal != null)
            {
                return signal.Get();
            }
            else
            {
                return false;
            }
        }

        #region # SIGNAL UPDATE METHOD #
        public static double ToFormatValue(string pFormat)
        {
            double value = 1;
            if (string.IsNullOrWhiteSpace(pFormat)) value = 1;
            else if (pFormat.Count(p => p == '.') == 0) value = 1;
            else if (pFormat.All(p => p == '.' || p == '0') == false) value = 1;
            else if (pFormat.Count(p => p == '.') == 1)
            {
                int commaIndex = pFormat.IndexOf(".");
                int len = pFormat.Length - commaIndex - 1;
                value = Math.Pow(10, len);

            }
            return value;
        }

        public static string DecToFormat(long pDec, string pFormat)
        {
            pFormat = pFormat.Trim();

            double formatValue = ToFormatValue(pFormat);

            string value = (pDec / formatValue).ToString(pFormat);

            return value;
        }
        public void StartUpdateThread()
        {
            mUpdateThread = new System.Threading.Thread(UpdateThread)
            {
                IsBackground = true,
                Name = "Signal Update"
            };
            mUpdateThread.Start();
        }

        public void UpdateThread()
        {
            while (mIsDisposed == false)
            {
                try
                {
                    foreach (ISignalBoard board in mListControlBoard)
                    {
                        board.Update();
                    }

                    //foreach (cOutVirtual vOut in ListOutput.OfType<cOutVirtual>())
                    //{
                    //    if(vOut.LastErrorType != cOutVirtual.eErrorType.None
                    //        && vOut.LastErrorSignalNumber != -1)
                    //    {
                    //             if(vOut.LastErrorType == cOutVirtual.eErrorType.InputOn  && InputOnTimeoutEvent  != null) InputOnTimeoutEvent (vOut.LastErrorSignalNumber);
                    //        else if(vOut.LastErrorType == cOutVirtual.eErrorType.InputOff && InputOffTimeoutEvent != null) InputOffTimeoutEvent(vOut.LastErrorSignalNumber);

                    //        vOut.AlarmReset();
                    //    }
                    //}

                    Thread.Sleep(1);
                }
                catch { }
            }
        }

        #endregion # SIGNAL MONITORING METHOD #
    }
}