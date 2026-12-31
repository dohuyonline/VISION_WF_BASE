namespace FASTECH.EziPluseR
{
    /// <summary>
    /// 함수 및 프로토콜 응답코드
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE1006:명명 스타일", Justification = "<보류 중>")]
    internal class ServoReturnCode
    {
        // Referred by ReturnCodes_Define.h
        // typedef enum _FMM_ERROR
        public const int FMM_OK = 0;

        public const int FMM_INVALID_PORT_NUM = 1;
        public const int FMM_INVALID_SLAVE_NUM = 2;

        public const int FMC_DISCONNECTED = 5;
        public const int FMC_TIMEOUT_ERROR = 6;
        public const int FMC_CRCFAILED_ERROR = 7;
        public const int FMC_RECVPACKET_ERROR = 8;

        public const int FMM_POSTABLE_ERROR = 9;

        public const int FMP_FRAMETYPEERROR = 0x80;
        public const int FMP_DATAERROR = 0x81;
        public const int FMP_PACKETERROR = 0x82;

        public const int FMP_RUNFAIL = 0x85;
        public const int FMP_RESETFAIL = 0x86;
        public const int FMP_SERVOONFAIL1 = 0x87;
        public const int FMP_SERVOONFAIL2 = 0x88;
        public const int FMP_SERVOONFAIL3 = 0x89;

        public const int FMP_PACKETCRCERROR = 0x8A;
    }
}