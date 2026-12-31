namespace MotionController
{
    /// <summary>
    /// 축을 제어할 인터페이스
    /// </summary>
    public interface IAxis
    {
        /// <summary>
        /// Occurs Before Axis Move Evnet
        /// </summary>
        event AxisMoveHandler BeforeMoveEvent;

        double GetLoadRatio();
        cSpeedData MaxSpeed { get; set; }

        /// <summary>
        /// Parent Motion Control
        /// </summary>
        IController Master { get; }

        /// <summary>
        /// Axis Name String
        /// </summary>
        string AxisName { get; }

        /// <summary>
        /// Axis Control Key
        /// </summary>
        int ID { get; }

        double VelocityRate { get; set; }

        bool WasInitiated { get; set; }

        /// <summary>
        /// Command Position Of Axis
        /// </summary>
        double TargetPosition { get; set; }

        /// <summary>
        /// Feedback Position Of Axis 
        /// </summary>
        double Position { get; }

        double CommandPosition { get; }

        cAxisDatas AxisDatas { get;}
        sSoftwareLimit SoftwareLimit { get; set; }

        /// <summary>
        /// Axis Safety Status (H/W And S/W Limit State)
        /// </summary>
        sAxisSafetyUsing UsingAxisSafetyStatus { get;}

        /// <summary>
        /// Axis Status (Enable, InPosition, Moving, Accelerating)
        /// </summary>
        sAxisStatus AxisStatus { get;  }

        /// <summary>
        /// Axis Safety Status (H/W And S/W Limit State)
        /// </summary>
        sAxisSignalStatus SignalStatus { get; }

        /// <summary>
        /// Read Axis Alarm Text
        /// </summary>
        /// <returns>Alarm Text Array</returns>
        string[] GetAxisAlarmString();

        eDefaultAixsAlarm GetDefaultAlarm();
        /// <summary>
        /// Servo ON/OFF
        /// </summary>
        /// <param name="pOn">True = On, False = Off</param>
        /// <param name="TimeOut">타임 아웃 시간</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool SetServoOn(bool pOn,int TimeOut = 0);

        /// <summary>
        /// Axis Halt/Stop
        /// </summary>
        /// <param name="pDeceleration">감속도</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool Halt(double pDeceleration = 0);

        /// <summary>
        /// Axis Alarm Clear
        /// </summary>
        /// <returns>True = Succeed, False = Failed</returns>
        bool AlarmClear();

        /// <summary>
        /// 단축 이동 함수 속도 비례값 지정
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool Move(double pPosition, double pSpeedPercent,bool pWaitMotionEnd = false);

        /// <summary>
        ///  단축 이동 함수 속도 상세 지정
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool Move(double pPosition, cSpeedData pSpeed, bool pWaitMotionEnd = false);

        bool Move(double pPosition, int pVelPercent , int pAccPercent , int pDecPercent, bool pWaitMotionEnd = false);

        /// <summary>
        /// 단축 증분 이동 속도 비례값 지정
        /// </summary>
        /// <param name="pIncrementValue">증분 값</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool MoveIncrease(double pIncrementValue, int pSpeedPercent, bool pWaitMotionEnd = false);

        /// <summary>
        /// 단축 증분 이동 속도 상세 지정
        /// </summary>
        /// <param name="pIncrementValue">증분 값</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool MoveIncrease(double pIncrementValue, cSpeedData pSpeed, bool pWaitMotionEnd = false);

        /// <summary>
        /// 조그 이동 속도 비례값 지정
        /// </summary>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool MoveJog(double pSpeedPercent);
        /// <summary>
        /// 조그 이동 속도 상세 지정
        /// </summary>
        /// <param name="pVelocity">이동 속도</param>
        /// <param name="pAcceleration">가속도</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool MoveJog(double pVelocity, double pAcceleration);

        /// <summary>
        /// 즉시 TargetPosition을 변경하여 이동
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool OverrideMove(double pPosition, int pSpeedPercent, bool pWaitMotionEnd = false);

        /// <summary>
        /// 즉시 TargetPosition을 변경하여 이동
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool OverrideMove(double pPosition, cSpeedData pSpeed, bool pWaitMotionEnd = false);

        /// <summary>
        /// 즉시 이동하는 속도를 변경
        /// </summary>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool OverrideSpeed(int pSpeedPercent);

        /// <summary>
        /// 즉시 이동하는 속도를 변경
        /// </summary>
        /// <param name="pVelocity">이동 속도</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool OverrideSpeed(double pVelocity, cSpeedData pSpeed);

        /// <summary>
        /// 축의 인포지션 상태를 확인
        /// </summary>
        /// <returns>True = Succeed, False = Failed</returns>
        bool GetInPosition();

        /// <summary>
        /// 축의 인포지션 상태와 위치 값을 확인
        /// </summary>
        /// <param name="pPosition">비교할 위치 값</param>
        /// <param name="pMargin">무시할 수 있는 위치 값 범위</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool GetInPosition(double pPosition, double pMargin = 0.01);

        /// <summary>
        /// Set Encoder Feed back Position
        /// </summary>
        /// <param name="pPosition">Position Value</param>
        /// <param name="pCheckBound">설정된 값을 확인할 범위</param>
        /// <returns>True = Succeed, False = Failed</returns>
        bool SetPosition(double pPosition, double pCheckBound = 0.01);


        bool GoHome();

        bool HomeEnd();
    }
}