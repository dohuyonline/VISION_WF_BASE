namespace MotionController
{
    /// <summary>
    /// 각각의 축을 묶고 있는 인터페이스
    /// </summary>
    public interface IAxes
    {
        /// <summary>
        /// 축의 이름으로 축을 가져온다
        /// </summary>
        /// <param name="pName">축 이름</param>
        /// <returns>제어할 축 반환</returns>
        IAxis this[string pName] { get; }

        /// <summary>
        /// 축의 ID로 축을 가져온다
        /// </summary>
        /// <param name="pNAxis">축 ID</param>
        /// <returns>제어할 축 반환</returns>
        IAxis this[int pNAxis] { get; }


        /// <summary>
        /// 다축 이동 함수
        /// </summary>
        /// <param name="pAxes">이동할 축 배열</param>
        /// <param name="pPos">이동할 위치 배열</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool MxMove(string[] pAxes, double[] pPos, int pSpeedPercent, bool pWaitMotionEnd = false);

        /// <summary>
        /// 다축 이동 함수
        /// </summary>
        /// <param name="pAxes">이동할 축 배열</param>
        /// <param name="pPos">이동할 위치 배열</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool MxMove(string[] pAxes, double[] pPos, cSpeedData pSpeed, bool pWaitMotionEnd = false);

    }
}