namespace MotionController
{
    /// <summary>
    /// SoftwareLimit 구조체
    /// </summary>
    public struct sSoftwareLimit
    {
        public bool Use;

        /// <summary>
        /// - 방향 Left
        /// </summary>
        public double Negative;

        /// <summary>
        /// + 방향 Right
        /// </summary>
        public double Positive;

        public sSoftwareLimit(double pNegative, double pPositiv)
        {
            Use = false;
            Negative = pNegative;
            Positive = pPositiv;
        }
    }
}