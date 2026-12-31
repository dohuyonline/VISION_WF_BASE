using System.Collections.Generic;

namespace SignalController
{
    /// <summary>
    ///  I/O 제어 모듈 의 인터페이스
    /// </summary>
    public interface ISignalBoard
    {
        
        /// <summary>
        /// Exception 이벤트
        /// </summary>
        event ExceptionEventHandler ExceptionEvent;

        event OutBitStateChangeEventHandler OutBitStateChangeEvent;
        Dictionary<string, cSignalGroup> InGroup { get; }
        Dictionary<string, cSignalGroup> OutGroup { get; }

        bool IsInitialized { get; }

        bool IsAlarm { get; }
        bool IsSimulator{get; }

        /// <summary>
        /// I/O board 초기화
        /// </summary>
        /// <returns></returns>
        bool Initialize();

        /// <summary>
        /// I/O board 제거
        /// </summary>
        void Dispose();

        /// <summary>
        /// 인풋 상태 가져오기
        /// </summary>
        /// <param name="pNumber">인풋 주소</param>
        /// <returns>상태 </returns>
        bool GetInputOnlyOne(int pNumber);

        bool GetInputOnlyOneWB(int pNumber);

        bool GetOutputOnlyOne(int pNumber);

        bool SetOutputOnlyOne(int pNumber, bool pOn);

        bool GetOutputOnlyOneWB(int pNumber);
        bool SetOutputOnlyOneWB(int pNumber, bool pOn);

        byte[] GetInWord(int pAddress, int pLengthByte);

        byte[] GetOutWord(int pAddress, int pLengthByte);
        void SetOutWord(int pAddress, byte[] pValue);

        short GetInWordDecDirect16(int pAddress);

        short GetOutWordDecDirect16(int pAddress);

        void SetOutWordDecDirect16(int pAddress, short pValue);

        int GetInWordDecDirect32(int pAddress);
        void SetOutWordDecDirect32(int pAddress, int pValue);

        string GetInWordStringDirect(int pAddress);
        void SetOutWordStringDirect(int pAddress, string pValue);
        //void SetOutWordStringDirect(int pAddress, string pValue);
        byte[] GetInput(int pStartBitAddr, int pBitCount);

        byte[] GetOutput(int pStartBitAddr, int pBitCount);

        //void SetOutput(int pStartAddr, byte[] pValue);

        void Update();

        string Name { get; set; }

        //byte[] InBuffer { get; }
        //byte[] OutBuffer { get; }

        //void AddAutoOffQ(int pIdx, int pOnHoldTime);

        void AddInput(string pGroup, cInSignalData pInput);
        void AddOutput(string pGroup, cOutSignalData pOutput);

        ISignal GetSignalInput(string pKey);
        ISignal GetSignalOutput(string pKey);

        ISignal[] GetSignalInputALL();
        ISignal[] GetSignalOutputALL();

        void AddAutoReturn(int pIdx, int pElapsed, bool pNormal);
        void ClearAutoReturnList();
        void SetBufferCount(int pInCnt, int pOutCnt);
    }
}