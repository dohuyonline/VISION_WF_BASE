using System;
using System.Linq;
using SignalController;
namespace Drv.DIO
{
    public class cAjinDIO : cSignalBoardBase, ISignalBoard
    {
        #region # DEFINED #
        public struct sModuleInfo
        {
            public int ModuleIdx;
            public int Count;
            public string Name;

            public sModuleInfo(int pModuleIdx, int pCount, string pName = "")
            {
                ModuleIdx = pModuleIdx;
                Count = pCount;
                Name = pName;
            }
        }

        public enum eAXT_INTERRUPT_CLASS : uint
        {
            KIND_MESSAGE,
            KIND_CALLBACK,
            KIND_EVENT
        }

        public enum eAXT_EDGE_CLASS : uint
        {
            KIND_RIGING,    //신호가 0->1
            KIND_FALLING,   //신호가 1->0
        }

        public enum eAXT_OPEN_MODE : uint
        {
            KIND_NORESET,    //신호가 0->1
            KIND_RESET   //신호가 1->0
        }   
        #endregion  

        

        protected static bool mIsOpen = default;

        public static bool IsOpen
        {
            get { return mIsOpen; }           
        }      

        protected eAXT_OPEN_MODE mMode = default;
        private sModuleInfo[] mInputModuleInfo;
        private sModuleInfo[] mOutputModuleInfo;

        public eAXT_OPEN_MODE OpenMode
        {
            get{return mMode;}
            set{mMode = value;}
        }

        public cAjinDIO()
        {

        }

        public bool Initialize()
        {
            return false;
        }
        /// <summary>
        /// I/O board 초기화
        /// </summary>
        /// <returns></returns>
        public bool Initialize(sModuleInfo[] pInModule, sModuleInfo[] pOutModule)
        {
            mInputModuleInfo = pInModule;
            mOutputModuleInfo = pOutModule;
            BitXBuffer = new byte[pInModule.Sum(p => p.Count) / 8];
            BitYBuffer = new byte[pOutModule.Sum(p => p.Count) / 8];

            if(IsSimulator) return true;
            return Open();
        }

        public bool Open()
        {
            if(IsSimulator)
            {
                mIsOpen = true;
                return true;
            }
            int isopened = CAXL.AxlIsOpened();
            mIsOpen = isopened  == 1;
            if (mIsOpen == false)
            {
                bool bTemp = OpenDevice(eAXT_OPEN_MODE.KIND_NORESET);
                mIsOpen = bTemp;
                return bTemp;
            }

            return true;
        }
       
        private bool OpenDevice(eAXT_OPEN_MODE uMode)
        {
            uint uTemp = 0;

            switch (uMode)
            {
                case eAXT_OPEN_MODE.KIND_RESET:
                    uTemp = CAXL.AxlOpen(7);
                    break;

                case eAXT_OPEN_MODE.KIND_NORESET:
                    uTemp = CAXL.AxlOpenNoReset(7);
                    break;               
            }

            
            return (uTemp == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS);
        }


        private int Close()
        {
            if(IsSimulator) return 1;
            int nRtn = CAXL.AxlClose();
            return nRtn;
        }

        public void Dispose()
        {
            Close();
        }

        #region # Read Word #
        public uint AxdoReadOutportWord(int pModuleIdx, int pOffset, ref uint pValue)
        {
            if (cAjinDIO.IsOpen)
            {
                return CAXD.AxdoReadOutportWord(pModuleIdx, pOffset, ref pValue);
            }
            else return 0;

        }

        public uint AxdoWriteOutportWord(int pModuleIdx, int pOffset, uint pValue)
        {
            if (cAjinDIO.IsOpen)
            {
                return CAXD.AxdoWriteOutportWord(pModuleIdx, pOffset, pValue);
            }
            else return 0;
        }

        public uint AxdiReadInportWord(int pModuleIdx, int pOffset, ref uint pValue)
        {
            if (cAjinDIO.IsOpen)
            {
                return CAXD.AxdiReadInportWord(pModuleIdx, pOffset, ref pValue);
            }
            else return 0;
        } 
        #endregion

        #region # Read Byte #
        public uint AxdoReadOutportByte(int pModuleIdx, int pOffset, ref uint pValue)
        {
            if (cAjinDIO.IsOpen)
            {
                return CAXD.AxdoReadOutportByte(pModuleIdx, pOffset, ref pValue);
            }
            else return 0;

        }

        public uint AxdoWriteOutportByte(int pModuleIdx, int pOffset, uint pValue)
        {
            if (cAjinDIO.IsOpen)
            {
                return CAXD.AxdoWriteOutportByte(pModuleIdx, pOffset, pValue);
            }
            else return 0;
        }

        public uint AxdiReadInportByte(int pModuleIdx, int pOffset, ref uint pValue)
        {
            if (cAjinDIO.IsOpen)
            {
                return CAXD.AxdiReadInportByte(pModuleIdx, pOffset, ref pValue);
            }
            else return 0;
        } 
        #endregion

        #region # Read Dword #
        protected uint AxdoWriteOutport(int pModuleIdx, uint pValue)
        {
            return CAXD.AxdoWriteOutportDword(pModuleIdx, 0, pValue);

        }
        protected uint AxdiReadInportDword(int pModuleIdx, ref uint pValue)
        {
            return CAXD.AxdiReadInportDword(pModuleIdx, 0, ref pValue);
        } 
        #endregion

        protected override void UpdateIn()
        {
            if(IsSimulator) return;
            if (IsOpen          == false) return;
            if(mInputModuleInfo == null) return;
            if(BitXBuffer         == null) return;

            int Idx = 0;
            for (int i = 0; i < mInputModuleInfo.Length; i++)
            {
                int moduleIdx = mInputModuleInfo[i].ModuleIdx;
                for (int offset = 0; offset < mInputModuleInfo[i].Count / 8; offset++)
                {
                    try
                    {
                        uint newState = 0;
                        uint ret = AxdiReadInportByte(moduleIdx, offset, ref newState);

                        if (ret == 0)
                        {
                            if (BitXBuffer[Idx] != newState)
                            {

                                //cLog.Instance.Write(eLogKind.SIGNAL_EDGE,
                                //    string.Format("INPUT\tMODULE{0}\tOFFSET\t{1}\tVALUE\t{2}\t>\t{3}",
                                //    moduleIdx,
                                //    offset,
                                //    Convert.ToString(mXV[Idx], 2).PadLeft(16, '0'),
                                //    Convert.ToString(newState, 2).PadLeft(16, '0')));

                                BitXBuffer[Idx] = Convert.ToByte(newState);
                            }
                        }
                        else
                        {
                            //cLog.Instance.Write(eLogKind.SIGNAL_EDGE,
                            //            string.Format("ERROR\tMODULE{0}\tOFFSET\t{1}\tERROR NO\t{2}", moduleIdx, offset, ret));
                        }
                    }
                    catch
                    {
                        // ignored
                    }

                    Idx++;
                }
            }
            
        }
        public void SetBufferCount(int pInCnt, int pOutCnt)
        {
            BitXBuffer = new byte[pInCnt / 8];
            BitYBuffer = new byte[pOutCnt / 8];
        }
        protected override void UpdateOut()
        {
            if(IsSimulator) return;
            if (IsOpen           == false) return;
            if(mOutputModuleInfo == null) return;
            if(BitYBuffer         == null) return;

            int Idx = 0;
            for (int i = 0; i < mOutputModuleInfo.Length; i++)
            {
                int moduleIdx = mOutputModuleInfo[i].ModuleIdx;
                for (int offset = 0; offset < mOutputModuleInfo[i].Count / 8; offset++)
                {
                    uint oldState = 0;
                    uint newState = BitYBuffer[Idx];
                    uint ret = AxdoReadOutportByte(moduleIdx, offset, ref oldState);

                    if (ret == 0)
                    {
                        if (newState != oldState)
                        {
                            //cLog.Instance.Write(eLogKind.SIGNAL_EDGE,
                            //string.Format("OUTPUT\tMODULE{0}\tOFFSET\t{1}\tVALUE\t{2}\t>\t{3}",
                            //moduleIdx,
                            //offset,
                            //Convert.ToString(oldState, 2).PadLeft(16, '0'),
                            //Convert.ToString(newState, 2).PadLeft(16, '0')));

                            if (IsOpen)
                            {
                                ret = AxdoWriteOutportByte(moduleIdx, offset, newState);

                                if (ret != 0)
                                {
                                    //cLog.Instance.Write(eLogKind.SIGNAL_EDGE,
                                    //    string.Format("ERROR\tMODULE{0}\tOFFSET\t{1}\tERROR NO\t{2}", moduleIdx, offset, ret));
                                }
                            }
                        }
                    }
                    else
                    {
                        //cLog.Instance.Write(eLogKind.SIGNAL_EDGE,
                        //            string.Format("ERROR\tMODULE{0}\tOFFSET\t{1}\tERROR NO\t{2}", moduleIdx, offset, ret));
                    }
                    Idx++;
                }

            }
        }
    }
}
