namespace SignalController
{
    /// <summary>
    /// I/O 신호 인터페이스
    /// </summary>
    public interface ISignal 
    {

        string AddressName { get; set; }

        /// <summary>
        /// Signal의 제어 Number
        /// </summary>
        int Address { get; }

        /// <summary>
        /// Signal의 제어 Key 값
        /// </summary>
        string Key { get; }

        eXYType XYType { get; }

    /// <summary>
    /// Tag 대부분 Signal의 설명 이름
    /// </summary>
        string Name { get; set; }

        /// <summary>
        /// 신호의 보여짐 속성을 설정합니다.
        /// </summary>
        bool Visible { get; }

        /// <summary>
        /// 신호를 활성화 합니다.
        /// </summary>
        bool Enable { get; }

        /// <summary>
        /// 신호를 반전하여 사용합니다.
        /// </summary>
        bool Revers { get; set; }

        //bool UseMonitoring { get; set; }

        /// <summary>
        /// 신호의 번호를 String으로 반환 합니다.
        /// Ex) X001 or Y001
        /// </summary>
        string StringNumber { get; }

        string GroupName { get; set; }

        int Timeout { get; }

        int DryRunTime { get; }
        

        /// <summary>
        /// 해당 신호에 연결된 I/O보드를 설정합니다.
        /// </summary>
        /// <param name="pBoard">해당신호에 연결할 Board를 설정합니다.</param>
        void SetControlBoard(ISignalBoard pBoard);

        ISignalBoard GetControlBoard();

        /// <summary>
        /// 신호의 현재 상태 값을 반환합니다.
        /// </summary>
        /// <returns>현재 상태 값 True=ON / False=OFF</returns>
        bool Get();

        bool Get(int pHoldingTime,out bool pResult);

        /// <summary>
        /// 신호의 상태를 변경합니다
        /// Input일경우 Error 발생
        /// </summary>
        /// <param name="pOn">제어할 상태 값을 설정합니다 True=On/ False=Off</param>
        /// <returns>신호 제어의 성공여부를 반환 합니다.</returns>
        bool Set(bool pOn);

        void SetAutoReturn(bool pOn, int pTime);

        void WaitUntilInput(bool pOn);

        /// <summary>
        /// 해당신호의 상태를 기다 립니다.
        /// Output일경우 Error발생
        /// </summary>
        /// <param name="pOn">기다릴 상태 값을 설정합니다.</param>
        /// <param name="pErrorMessage">Time out시 발생할 에러의 Text를 설정합니다.</param>
        void WaitUntilInput(bool pOn, string pErrorMessage);


        void WaitUntilInput(bool pOn, string pErrorMessage,int pHoldingTime);
    }
}