// ReSharper disable All
namespace FASTECH.EziPluseR
{
    /// <summary>
    /// 파라미터 정의 ( 0~32)
    /// </summary>
    public enum ePARAMETER
    {
        PULSEPERREVOLUTION = 0,

        /// <summary>
        /// 축의 최대 속도
        /// </summary>
        AXISMAXSPEED = 1,

        /// <summary>
        /// 이동 시작 속도 값 (pps)
        /// </summary>
        AXISSTARTSPEED = 2,

        /// <summary>
        /// 축의 가속 시간(msec)
        /// </summary>
        AXISACCTIME = 3,

        /// <summary>
        /// 축의 감속 시간((msec)
        /// </summary>
        AXISDECTIME = 4,

        SPEEDOVERRIDE,
        JOGHIGHSPEED,
        JOGLOWSPEED,
        JOGACCDECTIME,

        SERVOALARMLOGIC,
        SERVOONLOGIC,
        SERVORESETLOGIC,

        SWLMTPLUSVALUE,
        SWLMTMINUSVALUE,
        SOFTLMTSTOPMETHOD,
        HARDLMTSTOPMETHOD,
        LIMITSENSORLOGIC,

        ORGSPEED,
        ORGSEARCHSPEED,
        ORGACCDECTIME,
        ORGMETHOD,
        ORGDIR,
        ORGOFFSET,
        ORGPOSITIONSET,
        ORGSENSORLOGIC,

        POSITIONLOOPGAIN,
        INPOSITIONVALUE,
        POSTRACKINGLIMIT,
        MOTIONDIR,

        LIMITSENSORDIR,
        ORGTORQUERATIO,

        POSERROVERFLOWLIMIT,

        MAX_PARAM_CNT
    }
}