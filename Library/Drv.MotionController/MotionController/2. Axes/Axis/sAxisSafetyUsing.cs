namespace MotionController
{
    /// <summary>
    /// 모터 상태
    /// </summary>
    public struct sAxisSafetyUsing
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

        public bool EnableCheck;
    }

}