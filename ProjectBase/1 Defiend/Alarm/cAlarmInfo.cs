using System;

namespace Alarm
{
    public class cAlarmInfo
    {
        #region # PROPERTIES #
        /// <summary>
        /// true일 경우 확인만 해도 해지되는 알람
        /// </summary>
        public bool ReleaseFromConfirmation { get; set; }

        /// <summary>
        /// 확인 여부
        /// true일경우 확인 함
        /// </summary>
        public bool IsCofirmation { get; set; }

        /// <summary>
        /// 현재 발생 상태
        /// </summary>
        public bool IsOccurred { get; set; }

        public bool Enable { get; set; }

        /// <summary>
        /// 알람 레벨
        /// </summary>
        public eAlarmLevel Level { get; private set; }

        /// <summary>
        /// 알람 타입
        /// </summary>
        public eAlarmType Type { get; private set; }

        /// <summary>
        /// 알람 번호
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// 알람 텍스트
        /// </summary>
        public string Text { get;  set; }

        public string Tag { get;  set; }

        public string Solution { get; private set; }

        /// <summary>
        /// 
        /// </summary>
        public DateTime RaiseTime { get; set; }

        /// <summary>
        /// 시간 (히스토리에서 데이터 파싱할때 사용)
        /// </summary>
        public DateTime Time { get; set; } 
        #endregion

        #region # CONSTRUCTOR #
        public cAlarmInfo()
        {
        }

        public cAlarmInfo(int pNumber, eAlarmLevel pLevel, eAlarmType pType, string pText, string pSolution, bool pReleaseFromConfirmation = true)
        {
            Number                  = pNumber;
            Level                   = pLevel;
            Type                    = pType;
            Text                    = pText;
            Solution                = pSolution;
            ReleaseFromConfirmation = pReleaseFromConfirmation;
            IsCofirmation           = true;
            IsOccurred              = false;


        } 
        #endregion
    }
}
