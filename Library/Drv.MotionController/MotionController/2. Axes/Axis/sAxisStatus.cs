namespace MotionController
{
    /// <summary>
    /// 모터 상태
    /// </summary>
    public struct sAxisStatus
    {
        /// <summary>
        /// 서보 ON/ OFF 상태
        /// </summary>
        public bool Enable;

        /// <summary>
        /// 정지 되어 있는 상태
        /// </summary>
        public bool InPosition;

        /// <summary>
        /// 이동중
        /// </summary>
        public bool Moving;

        /// <summary>
        /// 가속/감속 중
        /// </summary>
        public bool Accelerating;

        public object Tag;
    }

}