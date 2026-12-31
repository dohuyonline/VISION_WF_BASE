using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace SignalController
{
    public class cMelsecIF : cSignalBoardBase, ISignalBoard
    {
        
        #region melsec Board Dll Import
        /// <summary>
        /// 디바이스 오픈
        /// </summary>
        /// <param name="chan">통신 라인의 채널</param>
        /// <param name="mode"></param>
        /// <param name="path"></param>
        /// <returns>Success = 0</returns>
        [DllImport("MdFunc32.Dll", EntryPoint = "mdopen")]
        internal static extern short mdOpen(short chan, short mode, out int path);
        /// <summary>
        /// 디바이스 연결 종료
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        [DllImport("MdFunc32.Dll", EntryPoint = "mdclose")]
        internal static extern short mdClose(int path);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="buf"></param>
        /// <returns></returns>
        [DllImport("MdFunc32.Dll", EntryPoint = "mdbdledread")]
        internal static extern short mdBdLedRead(int path, out short buf);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="path"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        [DllImport("MdFunc32.Dll", EntryPoint = "mdbdmodread")]
        internal static extern short mdBdModRead(int path, out short mode);

        [DllImport("MdFunc32.Dll", EntryPoint = "mdbdmodset")]
        internal static extern short mdBdModSet(int path, short mode);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdbdrst")]
        internal static extern short mdBdRst(int path);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdbdswread")]
        internal static extern short mdBdSwRead(int path, out short buf);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdbdverread")]
        internal static extern short mdBdVerRead(int path, out short buf);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdcontrol")]
        internal static extern short mdControl(int path, short stno, short buf);
        [DllImport("MdFunc32.Dll", EntryPoint = "mddevset")]
        internal static extern short mdDevSet(int path, short stno, short devtype, short devno);
        [DllImport("MdFunc32.Dll", EntryPoint = "mddevrst")]
        internal static extern short mdDevRst(int path, short stno, short devtype, short devno);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdinit")]
        internal static extern short mdInit(int path);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdrandr")]
        internal static extern short mdRandR(int path, short stno, ref short dev, out short buf, short bufsiz);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdrandw")]
        internal static extern short mdRandW(int path, short stno, ref short dev, out short buf, short bufsiz);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdreceive")]
        internal static extern short mdReceive(int path, short stno, short devtype, short devno, out short size, out short buf);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdsend")]
        internal static extern short mdSend(int path, short stno, short devtype, short devno, out short size, short buf);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdtyperead")]
        internal static extern short mdTypeRead(int path, short stno, out short buf);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdwaitbdevent")]
        internal static extern short mdWaitBdEvent(int path, short eventno, int timeout, out short signaledno, out short detail);
        [DllImport("MdFunc32.Dll")]
        internal static extern int mdDevSetEx(int path, int netnoEX, int stnoEX, int devtypeEX, int devnoEX);
        [DllImport("MdFunc32.Dll", EntryPoint = "mddevrstex")]
        internal static extern int mdDevRstEx(int path, int netnoEX, int stnoEX, int devtypeEX, int devnoEX);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdrandrex")]
        internal static extern int mdRandREx(int path, int netnoEX, int stnoEX, ref int devtypeEX, ref short buf, int bufsiz);
        [DllImport("MdFunc32.Dll", EntryPoint = "mdrandwex")]
        internal static extern int mdRandWEx(int path, int netnoEX, int stnoEX, ref int devtypeEX, ref short buf, int bufsiz);


        [DllImport("MdFunc32.Dll", EntryPoint = "mdreceiveex")]
        internal static extern int mdReceiveEx(int path, int netnoEX, int stnoEX, int devtypeEX, int devnoEX, ref int sizeEX, ref short buf);

        [DllImport("MdFunc32.Dll", EntryPoint = "mdsendex")]
        internal static extern int mdSendEx(int path, int netnoEX, int stnoEX, int devtypeEX, int devnoEX, ref int sizeEX, ref short buf);
        #endregion

        #region Melsec Device Type
        /// <summary>
        /// 디바이스 타입 (Reference_Manual 52P 참조)
        ///  Devices of other station module
        /// </summary>
        private enum eDeviceType
        {
            /// <summary>
            /// 인풋
            /// </summary>
            Input = 0x01,
            /// <summary>
            /// 아웃풋
            /// </summary>
            Output = 0x02,

            /// <summary>
            /// Link relay Bit
            /// </summary>
            DevBit = 0x17,

            /// <summary>
            /// Link register Word
            /// </summary>
            DevWord = 0x18,
        }

        private enum eDeicesMemory
        {
            /// <summary>
            /// Remote register (for transmission)
            /// </summary>
            RWw = 0x24,
            /// <summary>
            /// Remote register (for reception)
            /// </summary>
            RWr = 0x25
        }

        #endregion

        #region Melsec Device Type
        // Melsec Device Type 정의
        public const short DevX = 1;
        public const short DevY = 2;
        public const short DevSB = 5;
        public const short DevB = 23;//Bit
        public const short DevW = 24;//Word
        public const short RWw = 36; 
        public const short RWr = 37; 

        #endregion

        private short mDeviceX = 1;
        private short mDeviceY = 1;

        public void SetBitDevice(short pX, short pY)
        {
            mDeviceX = pX;
            mDeviceY = pY;
        }

        public class cMelsecInitData
        {
            public int ChannelNumber;

            public int StartXAddressBit = 0;
            public int StartYAddressBit = 0;

            public int StartXAddressWord = 0;
            public int StartYAddressWord = 0;


            public int BitXCount;
            public int BitYCount;

            public int WordXCount;
            public int WordYCount;

            public short BitXAddressType;
            public short BitYAddressType;

            public short WordXAddressType;
            public short WordYAddressType;
        }


        public readonly short CHANNEL;
        public readonly cMelsecInitData ADDR = new cMelsecInitData();
        public readonly int NET_NO = 0;               
        public readonly int STATION_NO = 0xFF; //PC 타입 보드는 자체 어드레스를 사용하므로 0xFF 값을 Station Number로 사용해야 함

        public readonly int WORDX_TOTAL_BYTE_COUNT;
        public readonly int WORDY_TOTAL_BYTE_COUNT;               
        public readonly int BITX_TOTAL_BYTE_COUNT ;              
        public readonly int BITY_TOTAL_BYTE_COUNT ;
        public DateTime timeCanCheck;


        public int CommunicationPath {  get; private set; }



        public cMelsecIF(short pChannel, cMelsecInitData pAddr)
        {
            CHANNEL = pChannel;
            CommunicationPath = -1;

            SetBitDevice(pAddr.BitXAddressType, pAddr.BitYAddressType);

            ADDR = pAddr;


            BITX_TOTAL_BYTE_COUNT = ADDR.BitXCount;
            BITY_TOTAL_BYTE_COUNT = ADDR.BitYCount;

            BitXBuffer = new byte[BITX_TOTAL_BYTE_COUNT];
            BitYBuffer = new byte[BITY_TOTAL_BYTE_COUNT];

            WORDX_TOTAL_BYTE_COUNT = ADDR.WordXCount;
            WORDY_TOTAL_BYTE_COUNT = ADDR.WordYCount;

            WordXBuffer = new byte[WORDX_TOTAL_BYTE_COUNT];
            WordYBuffer = new byte[WORDY_TOTAL_BYTE_COUNT];

        }
        
        /// <summary>
        /// I/O board 초기화
        /// </summary>
        /// <returns></returns>
        public bool Initialize()
        {
            try
            {
                short iErr = mdOpen(CHANNEL, 0xFF, out int path);

                if (iErr == 0)
                {
                    CommunicationPath = path;
                    IsInitialized = true;
                    return true;
                }
                else return false;
            }
            catch (Exception ex) { ExceptionEventMehtod(ex); return false; }

        }

        /// <summary>
        /// I/O board 제거
        /// </summary>
        public void Dispose()
        {
            _ = mdClose(CommunicationPath);
        }

        protected short[] ByteToShort(byte[] pBytes)
        {
            int shortCnt = pBytes.Length / 2 + pBytes.Length % 2;
            short[] shortResult = new short[shortCnt];
            Buffer.BlockCopy(pBytes, 0, shortResult, 0, pBytes.Length);
            return shortResult;
        }

        public byte[] ShortToBytes(short[] pShort)
        {
            if (pShort == null)
                return null;
            int byteCnt = pShort.Length * 2;
            byte[] bytesResult = new byte[byteCnt];
            Buffer.BlockCopy(pShort, 0, bytesResult, 0, bytesResult.Length);
            return bytesResult;
        }
        public byte[] ReadDataFromBuffer(int pStartAddr, int pCount, int pAddressType)
        {
            try
            {
                if (pCount == 0) return null;
                // pCount = 12286;
                short[] RecvDat = new short[pCount / 2];
                if(pAddressType == ADDR.BitXAddressType)
                {
                    Array.Copy(BitXBuffer, pStartAddr, RecvDat, 0 ,RecvDat.Length);
                }
                else if(pAddressType == ADDR.WordXAddressType)
                {
                    Array.Copy(WordXBuffer, pStartAddr, RecvDat,0, RecvDat.Length);
                }
                
                return ShortToBytes(RecvDat);

            }
            catch (Exception ex)
            {
                IsAlarm = true;
                ExceptionEventMehtod(ex);
                return null;
            }
        }
        public byte[] ReadData(int pStartAddr, int pCount, int pAddressType)
        {
            try
            {

                if(pCount == 0) return null;
               // pCount = 12286;
                short[] RecvDat = new short[pCount / 2];

                //short[] RecvDat = new short[104];
                
                int cnt = RecvDat.Length * sizeof (short);
                //if()
                int iErr = mdReceiveEx(CommunicationPath, NET_NO, STATION_NO, pAddressType, pStartAddr, ref pCount, ref RecvDat[0]);

                if (iErr == 0 || iErr == -28150)
                {
                    IsAlarm = false;
                    return ShortToBytes(RecvDat);
                }
                else 
                {
                    IsAlarm = true;
                    //return ShortToBytes(RecvDat);
                    return ShortToBytes(RecvDat);
                }
            }
            catch(Exception ex)
            {
                IsAlarm = true;
                ExceptionEventMehtod(ex);
                return null;
            }
        }

        public  bool SetData(int pStartAddr, int pCount, int pAddressType, byte[] pSendData)
        {
            try
            {
                if(CommunicationPath == 0x51)
                {

                }
                if(pCount == 0) return false;
                short[] writeData = ByteToShort(pSendData);
                int byteSize = sizeof(short) * pCount /2;
                int iErr = mdSendEx(CommunicationPath, NET_NO, STATION_NO, pAddressType, pStartAddr, ref byteSize, ref writeData[0]);

                return (iErr == 0);
            }
            catch(Exception ex)
            {
                IsAlarm = true;
                ExceptionEventMehtod(ex);
                return false;
            }
        }

        public byte[] GetWord(int pStartAddr, int pCount)
        {
            return ReadData(pStartAddr, pCount, cMelsecIF.DevW);
        }

        public byte[] GetYWord(int pStartAddr, int pCount)
        {
            return ReadData(ADDR.StartYAddressWord + pStartAddr, pCount, cMelsecIF.DevW);
        }

        public override void SetOutWordDecDirect16(int pAddress, short pValue)
        {
            byte[] bytes = BitConverter.GetBytes(pValue);
            SetOutWord(pAddress * 2, bytes);
            SetData(ADDR.StartYAddressBit + pAddress,2, ADDR.WordYAddressType, bytes);
        }
        public override short GetInWordDecDirect16(int pAddress)
        {
            byte[] readValueByte = ReadData(ADDR.StartXAddressBit + pAddress, 2, ADDR.WordXAddressType);//240812 HUYGO CHANGE ReadData
            //readValueByte = ReadData(ADDR.StartXAddressBit + pAddress, 2, ADDR.WordXAddressType);//240812 HUYGO CHANGE ReadData
            short value = BitConverter.ToInt16(readValueByte, 0);
            return value;
        }

        public override short GetOutWordDecDirect16(int pAddress)
        {
            byte[] readValueByte = GetOutWord(pAddress, 2);
            short value = BitConverter.ToInt16(readValueByte, 0);
            return value;
        }

        public override void SetOutWordDecDirect32(int pAddress, int pValue)
        {
            byte[] bytes = BitConverter.GetBytes(pValue);
            SetOutWord(pAddress * 2, bytes);
            SetData(ADDR.StartYAddressWord + pAddress, 4, ADDR.WordYAddressType, bytes);
        }

        public override int GetInWordDecDirect32(int pAddress)
        {
            byte[] readValueByte = ReadData(ADDR.StartXAddressWord + pAddress, 4, ADDR.WordXAddressType);//240812 HUYGO CHANGE ReadData

            int value = BitConverter.ToInt32(readValueByte, 0);
            return value;
        }
        public override void SetOutWordStringDirect(int pAddress, string pValue)
        {
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(pValue);
            SetOutWord(pAddress * 2, bytes);
            SetData(ADDR.StartYAddressWord + pAddress, 4, ADDR.WordYAddressType, bytes);
        }
        public override string GetInWordStringDirect(int pAddress)
        {
            byte[] readValueByte = ReadData(ADDR.StartXAddressWord + pAddress, 4, ADDR.WordXAddressType);//240812 HUYGO CHANGE ReadData
            string value = BitConverter.ToString(readValueByte, 0);
            return value;
        }

        public override int GetOutWordDecDirect32(int pAddress)
        {
            byte[] readValueByte = GetOutWord(pAddress, 4);
            int value = BitConverter.ToInt32(readValueByte, 0);
            return value;
        }

        public override void Update()
        {
            if(IsSimulator) return;
            
            byte[] newInBits  = ReadData(ADDR.StartXAddressBit , BITX_TOTAL_BYTE_COUNT , ADDR. BitXAddressType);

            byte[] newInWords = ReadData(ADDR.StartXAddressWord, WORDX_TOTAL_BYTE_COUNT, ADDR.WordXAddressType);
            //byte[] newInWords = ReadData(ADDR.StartXAddressWord, 210, RWr);
            UpdateX(newInBits, newInWords);
            SetData(ADDR.StartYAddressBit , BITY_TOTAL_BYTE_COUNT , ADDR.BitYAddressType , BitYBuffer);
            SetData(ADDR.StartYAddressWord, WORDY_TOTAL_BYTE_COUNT, ADDR.WordYAddressType, WordYBuffer);

            base.Update();
        }

        public void SetBufferCount(int pInCnt, int pOutCnt)
        {
            BitXBuffer = new byte[pInCnt / 8];
            BitYBuffer = new byte[pOutCnt / 8];
        }

    }
}

