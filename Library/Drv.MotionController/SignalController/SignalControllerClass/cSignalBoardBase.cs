using System;
using System.Collections.Generic;
using System.Linq;
using RobotController;
using Utillity;

namespace SignalController
{
    public class cSignalBoardBase
    {
        public class cAutoReturnNormal
        {
            public int      Index        = -1;
            public int      HoldTime     = 5000;
            public bool     Normal       = false;
            public DateTime ChangedTime  = DateTime.Now;
        }

        public event TEventHandler<string> RequestLogWriteEvent;

        public event ExceptionEventHandler ExceptionEvent;

        public StateChangeEventHandler StateChangeEvent;

        public event OutBitStateChangeEventHandler OutBitStateChangeEvent;
        
        /// <summary>
        /// Input Data
        /// </summary>
        private readonly Dictionary<string, cSignalGroup> mDicInputGroup = new Dictionary<string, cSignalGroup>();

        /// <summary>
        /// Output Data
        /// </summary>
        private readonly Dictionary<string, cSignalGroup> mDicOutputGroup = new Dictionary<string, cSignalGroup>();

        /// <summary>
        /// 지정된 시간 이후 자동으로 노말 상태로 돌아가야 할 리스트
        /// </summary>
        private readonly List<cAutoReturnNormal> mAutoOffList = new List<cAutoReturnNormal>();

        /// <summary>
        /// 지정된 시간이후 자동으로 노말 상태로 돌려야할 queue (실 제어 리스트)
        /// </summary>
        private readonly List<cAutoReturnNormal> mAutoOffQ = new List<cAutoReturnNormal>();


        /// <summary>
        /// 인풋 데이터 리스트
        /// </summary>
        protected List<ISignal> ListInput = new List<ISignal>();

        /// <summary>
        /// 아웃풋 데이터 리스트
        /// </summary>
        protected List<ISignal> ListOutput = new List<ISignal>();

        public Dictionary<string, cSignalGroup> InGroup
        {
            get
            {
                lock (mDicInputGroup)
                {
                    return mDicInputGroup;
                }
            }
        }

        public Dictionary<string, cSignalGroup> OutGroup
        {
            get
            {
                lock (mDicOutputGroup)
                {
                    return mDicOutputGroup;
                }
            }
        }

        public bool IsInitialized { get; protected set; }
        public bool IsAlarm { get; protected set; }
        
        public byte[] BitXBuffer { get; set; }

        public byte[] BitYBuffer { get; set; }

        public byte[] WordXBuffer { get; set; }

        public byte[] WordYBuffer { get; set; }

        public string Name { get; set; }

        public bool IsSimulator {get; set; }



        private void AutoReturn()
        {
            if(mAutoOffQ.Count > 0)
            {
                cAutoReturnNormal[] returnSignals = mAutoOffQ.Where(p => (DateTime.Now - p.ChangedTime).TotalMilliseconds >= p.HoldTime).ToArray();
                if (returnSignals.Length > 0)
                {
                    foreach (cAutoReturnNormal sig in returnSignals)  SetOutputOnlyOne(sig.Index, sig.Normal);
                    for(int i=0; i< returnSignals.Length; i++) mAutoOffQ.Remove(returnSignals[i]);
                }
            }
        }

        private void AddAutoReturnQ(int pIdx, int pOnHoldTime, bool pNormal)
        {
            if (mAutoOffQ.Any(p => p.Index == pIdx))
            {
                cAutoReturnNormal autoSignal = mAutoOffQ.FirstOrDefault(p => p.Index == pIdx);
                if (autoSignal != null) autoSignal.ChangedTime = DateTime.Now;
            }
            else
            {
                mAutoOffQ.Add(new cAutoReturnNormal()
                {
                    Index   = pIdx,
                    HoldTime = pOnHoldTime,
                    Normal  = pNormal,
                    ChangedTime  = DateTime.Now
                });
            }
        }

        private void SetChangedTimeOfAutoRuturnSignal(int pIdx, bool pOn)
        {
            if (mAutoOffList.Count > 0)
            {
                cAutoReturnNormal autoSignal = mAutoOffList.FirstOrDefault(p => p.Index == pIdx);
                if (autoSignal != null && pOn != autoSignal.Normal)
                {
                    AddAutoReturnQ(autoSignal.Index, autoSignal.HoldTime, autoSignal.Normal);
                }
            }
        } 

        public void AddAutoReturn(int pIdx, int pElapsed, bool pNormal)
        {
            if (mAutoOffList.Count == 0 || mAutoOffList.Any(p => p.Index == pIdx) == false)
            {
                mAutoOffList.Add(new cAutoReturnNormal()
                {
                    Index   = pIdx,
                    HoldTime = pElapsed,
                    Normal  = pNormal,
                    ChangedTime  = DateTime.Now
                });
            }
        }

        public void ClearAutoReturnList()
        {
            mAutoOffList.Clear();
        }

        public bool GetInputOnlyOneWB(int pNumber)
        {
            return cBitCalculate.GetBit(WordXBuffer, pNumber);
        }

        public bool GetOutputOnlyOneWB(int pNumber)
        {
            try
            {
                return cBitCalculate.GetBit(WordYBuffer, pNumber);
            }
            catch
            {
                return false;
            }
        }

        public bool SetOutputOnlyOneWB(int pNumber, bool pOn)
        {
            cBitCalculate.SetBit(WordYBuffer, pNumber, pOn);
           //SetChangedTimeOfAutoRuturnSignal(pNumber, pOn); //??? 나중에 워드 비트는 따로 구현 하자
            return true;
        }

        public bool GetInputOnlyOne(int pNumber)
        {
            return cBitCalculate.GetBit(BitXBuffer, pNumber);
        }

        public bool GetOutputOnlyOne(int pNumber)
        {
            try
            {
                return cBitCalculate.GetBit(BitYBuffer, pNumber);
            }
            catch
            {
                return false;
            }
        }

        public bool SetOutputOnlyOne(int pNumber, bool pOn)
        {
            ISignal sig = ListOutput.FirstOrDefault(p => p.Address == pNumber);

            if (sig != null)
            {
                cOutputBitBeforeChangeEventArg arg = new cOutputBitBeforeChangeEventArg()
                {
                     NewState = pOn,
                     Signal = sig,
                     IsCancel = false
                };
                OutBitStateChangeEvent?.Invoke(arg);

                if(arg.IsCancel) return false;
            }
            
            cBitCalculate.SetBit(BitYBuffer, pNumber, pOn);

            SetChangedTimeOfAutoRuturnSignal(pNumber, pOn);

            return true;
        }

        public bool SetInputOnlyOne(int pNumber, bool pOn)
        {
            cBitCalculate.SetBit(BitXBuffer, pNumber, pOn);
           
            return true;
        }

        public byte[] GetInput(int pStartAddr, int pCount) 
        {  
            int Count = pCount / 8;

            if (pCount % 8 != 0) Count += 1;

            int startModuleAddr = pStartAddr / 8;

            byte[] RecvDat = new byte[Count];

            Array.Copy(BitXBuffer, startModuleAddr, RecvDat, 0, Count);
            
            return RecvDat;
        }

        public byte[] GetOutput(int pStartAddr, int pCount)
        {
            int Count = pCount / 8;

            if (pCount % 8 != 0) Count += 1;

            int startModuleAddr = pStartAddr / 8;

            byte[] RecvDat = new byte[Count];

            Array.Copy(BitYBuffer, startModuleAddr, RecvDat, 0, Count);

            return RecvDat;
        }

        public byte[] GetInWord(int pAddress, int pLengthByte)
        {
            if (pAddress < 0)
            {
                return new byte[pLengthByte];
            }

            byte[] result = new byte[pLengthByte];
            Array.Copy(WordXBuffer, pAddress, result, 0, result.Length);

            return result;
        }
        public byte[] GetOutWord(int pAddress, int pLengthByte)
        {
            if (pAddress < 0)
            {
                return new byte[pLengthByte];
            }

            byte[] result = new byte[pLengthByte];
            Array.Copy(WordYBuffer, pAddress, result, 0, result.Length);

            return result;
        }



        public void SetOutWord(int pAddress, byte[] pValue)
        {
            Array.Copy(pValue, 0, WordYBuffer, pAddress, pValue.Length);
        }

        public virtual void SetOutWordDecDirect16(int pAddress, short pValue )
        {
            byte[] bytes = BitConverter.GetBytes(pValue);
            SetOutWord(pAddress, bytes);
            Update();
        }
        public virtual short GetInWordDecDirect16(int pAddress)
        {
            Update();
            byte[] readValueByte = GetInWord(pAddress, 2);
            short value = BitConverter.ToInt16(readValueByte, 0);
            return value;
        }

        public virtual short GetOutWordDecDirect16(int pAddress)
        {
            byte[] readValueByte = GetOutWord(pAddress, 2);
            short value = BitConverter.ToInt16(readValueByte, 0);
            return value;
        }

        public virtual void SetOutWordDecDirect32(int pAddress, int pValue)
        {
            byte[] bytes = BitConverter.GetBytes(pValue);
            SetOutWord(pAddress, bytes);
            Update();
        }

        public virtual int GetInWordDecDirect32(int pAddress)
        {
            Update();
            byte[] readValueByte = GetInWord(pAddress, 4);
            int value = BitConverter.ToInt32(readValueByte, 0);
            return value;
        }
        public virtual void SetOutWordStringDirect(int pAddress, string pValue)
        {
            byte[] bytes = System.Text.Encoding.ASCII.GetBytes(pValue);
            SetOutWord(pAddress, bytes);
            Update();
        }

        public virtual string GetInWordStringDirect(int pAddress)
        {
            Update();
            byte[] readValueByte = GetInWord(pAddress, 4);
            string value = BitConverter.ToString(readValueByte, 0);
            return value;
        }
        public virtual int GetOutWordDecDirect32(int pAddress)
        {
            byte[] readValueByte = GetOutWord(pAddress, 4);
            int value = BitConverter.ToInt32(readValueByte, 0);
            return value;
        }

        //public void SetOutput(int pStartAddr, byte[] pValue) 
        //{
        //}



        public virtual void Update()
        {
            UpdateIn();
            UpdateOut();

            AutoReturn();
        }

        protected virtual void UpdateIn()
        {
           
        }

        protected virtual void UpdateOut()
        {
            
        }

        protected void UpdateX(byte[] pInBits , byte[] pInWords)
        {
            if(pInBits != null)
            {
                if (BitXBuffer == null) BitXBuffer = new byte[pInBits.Length];

                for(int i=0; i< pInBits.Length; i++)
                {
                    if(BitXBuffer[i] != pInBits[i])
                    {
                        RequestLogWrite($"CHANGED BYTE\t{Name}\t{i}\t{Convert.ToString(BitXBuffer[i],2)}\t{Convert.ToString(pInBits[i],2)}");

                        BitXBuffer[i] = pInBits[i];
                    }
                }
            }

            if(pInWords != null)
            {
                if(WordXBuffer == null || WordXBuffer.Length == 0) return;
                if(WordXBuffer == null) WordXBuffer = new byte[pInWords.Length];

                for (int i = 0; i < pInWords.Length; i++)
                {
                    if (WordXBuffer[i] != pInWords[i])
                    {
                        RequestLogWrite($"CHANGED BIT\t{Name}\t{i}\t{Convert.ToString(WordXBuffer[i], 2)}\t{Convert.ToString(pInWords[i], 2)}");
                        WordXBuffer[i] = pInWords[i];
                    }
                }
            }
        }

        /// <summary>
        /// Input 그룹 추가
        /// </summary>
        /// <param name="pGroup">추가할 그룹의 명칭을 지정합니다.</param>
        public void AddInputGroup(string pGroup)
        {
            if (mDicInputGroup.ContainsKey(pGroup)) return;
            mDicInputGroup.Add(pGroup, new cSignalGroup(this as ISignalBoard));
        }

        /// <summary>
        /// Output 그룹 추가
        /// </summary>
        /// <param name="pGroup">추가할 그룹의 명칭을 지정합니다.</param>
        public void AddOutputGroup(string pGroup)
        {
            if (mDicOutputGroup.ContainsKey(pGroup)) return;
            mDicOutputGroup.Add(pGroup, new cSignalGroup(this as ISignalBoard));
        }

        /// <summary>
        /// Input 데이터 추가
        /// </summary>
        /// <param name="pGroup">Input 신호의 그룹 명칭</param>
        /// <param name="pInput">추가할 InSignalData</param>
        public void AddInput(string pGroup, cInSignalData pInput)
        {
            if (!mDicInputGroup.ContainsKey(pGroup))
            {
                AddInputGroup(pGroup);
            }
            mDicInputGroup[pGroup].AddSignal(pInput);
            ListInput.Add(pInput);
        }

        /// <summary>
        /// Output 데이터 추가
        /// </summary>
        /// <param name="pGroup">Output 신호의 그룹 명칭</param>
        /// <param name="pOutput">추가할 OutSignalData</param>
        public void AddOutput(string pGroup, cOutSignalData pOutput)
        {
            if (!mDicOutputGroup.ContainsKey(pGroup))
            {
                AddOutputGroup(pGroup);

            }
            ListOutput.Add(pOutput);
            mDicOutputGroup[pGroup].AddSignal(pOutput);
            pOutput.AddAutoOffEvent += AddAutoReturnQ;
        }

        public ISignal GetSignalInput(string pKey)
        {
            foreach (var s in mDicInputGroup)
            {
                if (s.Value[pKey] != null)
                    return s.Value[pKey];
            }
            return null;
        }

        public ISignal GetSignalOutput(string pKey)
        {
            foreach (var s in mDicOutputGroup)
            {
                if (s.Value[pKey] != null)
                    return s.Value[pKey];
            }
            return null;
        }

        public ISignal[] GetSignalInputALL()
        {
            List<ISignal> list = new List<ISignal>();
            foreach (var s in mDicInputGroup) list.AddRange(s.Value.ListISignal);

            return list.ToArray();
        }
        public ISignal[] GetSignalOutputALL()
        {
            List<ISignal> list = new List<ISignal>();
            foreach (var s in mDicOutputGroup) list.AddRange(s.Value.ListISignal);

            return list.ToArray();
        }

        public void ExceptionEventMehtod(Exception ex)
        {
            ExceptionEvent?.Invoke(ex);
        }
        public void RequestLogWrite(string pStr)
        {
            RequestLogWriteEvent?.Invoke(this, pStr);
        }
    }
}
