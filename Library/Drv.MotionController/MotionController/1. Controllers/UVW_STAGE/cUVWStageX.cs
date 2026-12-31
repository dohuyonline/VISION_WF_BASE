using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;

namespace MotionController
{
    public class cUVWStageX : cBaseAxis, IAxis
    {
        private readonly IAxis mX1;
        private readonly IAxis mX2;

        public cUVWStageX(IController pMaster, cAxisDatas pData, IAxis pX1, IAxis pX2)
        {
            Master = pMaster;
            mX1 = pX1;
            mX2 = pX2;
            AxisName = "X";
            MaxSpeed = pData.MaxSpeed;
            SoftwareLimit = pData.Limit;

            UsingAxisSafetyStatus = new sAxisSafetyUsing()
            {
                EnableCheck = true
            };
        }

        public eDefaultAixsAlarm GetDefaultAlarm()
        {
            return eDefaultAixsAlarm.None;
        }

        private double mTargetPosition = 0;
        /// <summary>
        /// Command Position Of Axis
        /// </summary>
        public new double TargetPosition 
        {
            get
            {
                return mTargetPosition;
            }
            protected set
            {
                if (mAxisStatus.Enable)
                {
                    mAxisStatus.InPosition = false;
                    mAxisStatus.Moving = true;

                }

                mTargetPosition = value;
            }
        }

        /// <summary>
        /// Feedback Position Of Axis 
        /// </summary>
        public double Position 
        { 
            get
            {
                return (mX1.Position + mX2.Position) /2;
            }
            protected set
            {

            }
        }

        public double CommandPosition { get; protected set; }

        public sAxisStatus       mAxisStatus            = new sAxisStatus();

        public sAxisSignalStatus mSignalStatus          = new sAxisSignalStatus();

        /// <summary>
        /// Axis Status (Enable, InPosition, Moving, Accelerating)
        /// </summary>
        public sAxisStatus AxisStatus 
        { 
            get 
            { 
                sAxisStatus x1 = mX1.AxisStatus;
                sAxisStatus x2 = mX2.AxisStatus;

                sAxisStatus status = new sAxisStatus()
                {
                    Accelerating = x1.Accelerating && x2.Accelerating,
                    Moving       = x1.Moving       && x2.Moving      ,
                    InPosition   = x1.InPosition   && x2.InPosition  ,
                    Enable       = x1.Enable       && x2.Enable      ,
                };
                return mAxisStatus;
            }
            protected set
            {
               
            }
        }

        public sAxisSignalStatus SignalStatus        { 
            get 
            { 
                sAxisSignalStatus x1 = mX1.SignalStatus;
                sAxisSignalStatus x2 = mX2.SignalStatus;

                sAxisSignalStatus status = new sAxisSignalStatus()
                {
                    NegativeLimitSwitch = x1.NegativeLimitSwitch && x2.NegativeLimitSwitch ,
                    PositiveLimitSwitch = x1.PositiveLimitSwitch && x2.PositiveLimitSwitch ,
                    NegativeSoftLimit   = x1.NegativeSoftLimit   && x2.NegativeSoftLimit   ,
                    PositiveSoftLimit   = x1.PositiveSoftLimit   && x2.PositiveSoftLimit   ,
                    IsAlarm             = x1.IsAlarm             && x2.IsAlarm             ,
                    IsHome              = x1.IsHome              && x2.IsHome              ,
                    ServoOn             = x1.ServoOn             && x2.ServoOn             
                };
              //  mSignalStatus.NegativeSoftLimit = true;
                return mSignalStatus;
            }
            protected set
            {
                //mSignalStatus = value;
            }
        }

        public override bool WasInitiated
        {
            get
            {
                return mX1.WasInitiated && mX2.WasInitiated;
            }
        }

        public string[] GetAxisAlarmString()
        {

            return new string[0];
        }

        /// <summary>
        /// Servo ON/OFF
        /// </summary>
        /// <param name="pOn">True = On, False = Off</param>
        /// <param name="TimeOut">타임 아웃 시간</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool SetServoOn(bool pOn, int TimeOut = 0)
        {
            return mX1.SetServoOn(pOn, TimeOut) && mX2.SetServoOn(pOn, TimeOut);
        }

        /// <summary>
        /// Axis Halt/Stop
        /// </summary>
        /// <param name="pDeceleration">감속도</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool Halt(double pDeceleration = 0)
        {
            return mX1.Halt(pDeceleration) && mX2.Halt(pDeceleration);
        }

        /// <summary>
        /// Axis Alarm Clear
        /// </summary>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool AlarmClear()
        {
            return mX1.AlarmClear() && mX2.AlarmClear();
        }

        /// <summary>
        /// 단축 이동 함수 속도 비례값 지정
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool Move(double pPosition, double pSpeedPercent, bool pWaitMotionEnd = false)
        {
            cSpeedData speed = MaxSpeed.GetSpeed(pSpeedPercent);
            return mX1.Move(pPosition, speed, pWaitMotionEnd) && mX2.Move(pPosition, speed, pWaitMotionEnd);
        }

        /// <summary>
        ///  단축 이동 함수 속도 상세 지정
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool Move(double pPosition, cSpeedData pSpeed, bool pWaitMotionEnd = false)
        {
            return mX1.Move(pPosition, pSpeed, pWaitMotionEnd) && mX2.Move(pPosition, pSpeed, pWaitMotionEnd);
        }
        public bool Move(double pPosition, int pVelPercent , int pAccPercent , int pDecPercent, bool pWaitMotionEnd = false)
        {
            cSpeedData speed = new cSpeedData()
            {
                Velocity = pVelPercent,
                Acceleration = pAccPercent,
                Deceleration = pDecPercent,
                Jerk = pAccPercent * 10,
                KillDeceleration = pAccPercent * 10
            };
            return mX1.Move(pPosition, speed, pWaitMotionEnd) && mX2.Move(pPosition, speed, pWaitMotionEnd);
        }

        /// <summary>
        /// 단축 증분 이동 속도 비례값 지정
        /// </summary>
        /// <param name="pIncrementValue">증분 값</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool MoveIncrease(double pIncrementValue, int pSpeedPercent, bool pWaitMotionEnd = false)
        {
            cSpeedData speed = MaxSpeed.GetSpeed(pSpeedPercent);
            return mX1.MoveIncrease(pIncrementValue, speed, pWaitMotionEnd) && mX2.MoveIncrease(pIncrementValue, speed, pWaitMotionEnd);
        }

        /// <summary>
        /// 단축 증분 이동 속도 상세 지정
        /// </summary>
        /// <param name="pIncrementValue">증분 값</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool MoveIncrease(double pIncrementValue, cSpeedData pSpeed, bool pWaitMotionEnd = false)
        {
            if(mAxisStatus.Moving) return false;
            return mX1.MoveIncrease(pIncrementValue, pSpeed, pWaitMotionEnd) && mX2.MoveIncrease(pIncrementValue, pSpeed, pWaitMotionEnd);

        }

        /// <summary>
        /// 조그 이동 속도 비례값 지정
        /// </summary>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool MoveJog(double pSpeedPercent)
        {
            return false;

        }
        /// <summary>
        /// 조그 이동 속도 상세 지정
        /// </summary>
        /// <param name="pVelocity">이동 속도</param>
        /// <param name="pAcceleration">가속도</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool MoveJog(double pVelocity, double pAcceleration)
        {
            return false;
        }

        /// <summary>
        /// 즉시 TargetPosition을 변경하여 이동
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool OverrideMove(double pPosition, int pSpeedPercent, bool pWaitMotionEnd = false)
        {
            return false;
        }

        /// <summary>
        /// 즉시 TargetPosition을 변경하여 이동
        /// </summary>
        /// <param name="pPosition">이동할 위치(절대 값)</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <param name="pWaitMotionEnd">True일 경우 위치 값에 도착할 때 까지 기다린다</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool OverrideMove(double pPosition, cSpeedData pSpeed, bool pWaitMotionEnd = false)
        {
            return false;
        }

        /// <summary>
        /// 즉시 이동하는 속도를 변경
        /// </summary>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool OverrideSpeed(int pSpeedPercent)
        {
            return false;
        }

        /// <summary>
        /// 즉시 이동하는 속도를 변경
        /// </summary>
        /// <param name="pVelocity">이동 속도</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool OverrideSpeed(double pVelocity, cSpeedData pSpeed)
        {
            return false;
        }

        /// <summary>
        /// 축의 인포지션 상태를 확인
        /// </summary>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool GetInPosition()
        {
           return AxisStatus.InPosition;
            //return true;
        }

        /// <summary>
        /// 축의 인포지션 상태와 위치 값을 확인
        /// </summary>
        /// <param name="pPosition">비교할 위치 값</param>
        /// <param name="pMargin">무시할 수 있는 위치 값 범위</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool GetInPosition(double pPosition, double pMargin = 0)
        {
            bool vaildPosition =  (Position >= pPosition - pMargin &&  Position <= pPosition + pMargin );
            return (AxisStatus.InPosition && vaildPosition);
        }


        public bool SetPosition(double pPosition, double pCheckBound = 0.01)
        {

            return false;
        }

        public bool GoHome()
        {
            return mX1.GoHome() && mX2.GoHome();
        }

        public bool HomeEnd()
        {
            return mX1.HomeEnd() && mX2.GoHome();
        }
    }
}
