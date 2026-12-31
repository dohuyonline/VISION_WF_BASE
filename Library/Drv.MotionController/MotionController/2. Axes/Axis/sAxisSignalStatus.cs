namespace MotionController
{
    /// <summary>
    /// 모터 상태
    /// </summary>
    public struct sAxisSignalStatus
    {
        /// <summary>
        /// NegativeLimitSwitch -
        /// </summary>
        public bool NegativeLimitSwitch;

        /// <summary>
        /// PositiveLimitSwitch +
        /// </summary>
        public bool PositiveLimitSwitch;

        /// <summary>
        /// NegativeSoftLimit -
        /// </summary>
        public bool NegativeSoftLimit;

        /// <summary>
        /// PositiveSoftLimit +
        /// </summary>
        public bool PositiveSoftLimit;

        public bool IsAlarm;

        public bool IsHome;

        public bool ServoOn;

    }

}