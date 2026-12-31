using System;
using System.Diagnostics;

namespace MotionController
{
    public class cTestAxis : cBaseAxis, IAxis
    {
        public struct sTestMotion
        {
            public double Acc;
            public double Vel;
            public double Position;
        }

        private double mVel = 1000;
        private double mAcc            = 1000;
        private double mTimeAcc;
        private double mTimeConstant;
        private double mTimeCoef;
        private double mPositionStart  = 0;
        private double mPositionFinish = 0;
        private double mMovingStartTime;
        private double mDirectionRight;
        private bool mMustStop  = false;
        private bool mIsJogging = false;

        public cTestAxis(IController pMaster, cAxisDatas pData)
        {
            Master = pMaster;
            ID = pData.ID;
            AxisName = pData.AxisName;
            MaxSpeed = pData.MaxSpeed;
            SoftwareLimit = pData.Limit;
            AxisDatas = pData;
            UsingAxisSafetyStatus = new sAxisSafetyUsing()
            {
                EnableCheck = true
            };
            SetServoOn(true);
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
                   // mAxisStatus.InPosition = false;
                   // mAxisStatus.Moving = true;

                }

                mTargetPosition = value;
            }
        }

        /// <summary>
        /// Feedback Position Of Axis 
        /// </summary>
        public double Position { get; protected set; }

        public double CommandPosition { get; protected set; }

        public sAxisStatus       mAxisStatus            = new sAxisStatus();
        //public sAxisSafetyUsing  mUsingAxisSafetyStatus = new sAxisSafetyUsing();
        public sAxisSignalStatus mSignalStatus          = new sAxisSignalStatus();

        /// <summary>
        /// Axis Status (Enable, InPosition, Moving, Accelerating)
        /// </summary>
        public sAxisStatus AxisStatus 
        { 
            get { return mAxisStatus;}
            protected set
            {
                mAxisStatus = value;
            }
        }

        //public sAxisSafetyUsing UsingAxisSafetyStatus        { 
        //    get { return mUsingAxisSafetyStatus;}
        //    protected set
        //    {
        //        mUsingAxisSafetyStatus = value;
        //    }
        //}
        public sAxisSignalStatus SignalStatus        { 
            get { 
              //  mSignalStatus.NegativeSoftLimit = true;
                return mSignalStatus;
            }
            protected set
            {
                mSignalStatus = value;
            }
        }
        /// <summary>
        /// Read Axis Alarm Text
        /// </summary>
        /// <returns>Alarm Text Array</returns>
        public string[] GetAxisAlarmString()
        {
             //List<string> alarm = new List<string>();

             //if (mSignalStatus.PositiveSoftLimit) alarm.Add("Positive Software Limit +");
             //  if (mSignalStatus.PositiveSoftLimit) alarm.Add("Negative Software Limit -");

             //  if (Convert.ToBoolean(mSignalStatus & eDefaultAixsAlarm.Positive_Limit)) alarm.Add("Positive Limit +");
             //  if (Convert.ToBoolean(mSignalStatus & eDefaultAixsAlarm.Negative_Limit)) alarm.Add("Negative Limit -");

             //  if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.Servo_Alarm))
             //  {
             //      WasInitiated = false;
             //      alarm.Add("Servo Alarm");
             //  }


            return new string[0];
        }

        public cTestAxis()
        {
            SetServoOn(true);
            mAxisStatus.InPosition = true;
        }
        /// <summary>
        /// Servo ON/OFF
        /// </summary>
        /// <param name="pOn">True = On, False = Off</param>
        /// <param name="TimeOut">타임 아웃 시간</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool SetServoOn(bool pOn, int TimeOut = 0)
        {
            mAxisStatus.InPosition = true;
            mAxisStatus.Enable = pOn;
            mSignalStatus.ServoOn = pOn;
            return true;
        }

        /// <summary>
        /// Axis Halt/Stop
        /// </summary>
        /// <param name="pDeceleration">감속도</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool Halt(double pDeceleration = 0)
        {
            mMustStop = true;
            return true;
        }

        /// <summary>
        /// Axis Alarm Clear
        /// </summary>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool AlarmClear()
        {
            return true;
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
            return Move(pPosition, speed, pWaitMotionEnd);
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
            if(mAxisStatus.Moving) return false;
            mVel = pSpeed.Velocity;
            mAcc = pSpeed.Acceleration;
           

            cMoveEventArg arg = new cMoveEventArg()
            {
                TargetPosition = pPosition,
            };
         
            if (arg.StopMotion)return false;
            TargetPosition = pPosition;
            StartMoving();

            return true;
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
            return Move(pPosition, speed, pWaitMotionEnd);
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
            return MoveIncrease(pIncrementValue, speed, pWaitMotionEnd);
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
            mVel = pSpeed.Velocity;
            mAcc = pSpeed.Acceleration;
           


            cMoveEventArg arg = new cMoveEventArg()
            {
                TargetPosition = Position + pIncrementValue
            };
            MoveEvent(this, arg);
            if (arg.StopMotion)return false;
            TargetPosition = Position + pIncrementValue;
            StartMoving();

            if (pWaitMotionEnd)
            {
                while (true)
                {
                    if (Position == TargetPosition) return true;
                }
            }
            return true;
        }

        /// <summary>
        /// 조그 이동 속도 비례값 지정
        /// </summary>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool MoveJog(double pSpeedPercent)
        {
              if(mAxisStatus.Moving) return false;

            int speedPercent = Convert.ToInt32(Math.Abs(pSpeedPercent));
            cSpeedData speed = MaxSpeed.GetSpeed(speedPercent);
            mVel = speed.Velocity;
            mAcc = speed.Acceleration;

            cMoveEventArg arg = new cMoveEventArg()
            {
                TargetPosition = Position + pSpeedPercent < 0 ? -10 : 10
            };
          
            MoveEvent(this, arg);
            if (arg.StopMotion)return false;

            TargetPosition = Position + pSpeedPercent < 0 ? -0.01 : 0.01;
            mIsJogging = true;
            StartMoving(pSpeedPercent < 0 ? -1000: 1000);
            return true;
        }
        /// <summary>
        /// 조그 이동 속도 상세 지정
        /// </summary>
        /// <param name="pVelocity">이동 속도</param>
        /// <param name="pAcceleration">가속도</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool MoveJog(double pVelocity, double pAcceleration)
        {
            
            return true;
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
            TargetPosition = pPosition;
            return true;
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
            TargetPosition = pPosition;
            return true;
        }

        /// <summary>
        /// 즉시 이동하는 속도를 변경
        /// </summary>
        /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool OverrideSpeed(int pSpeedPercent)
        {
            return true;
        }

        /// <summary>
        /// 즉시 이동하는 속도를 변경
        /// </summary>
        /// <param name="pVelocity">이동 속도</param>
        /// <param name="pSpeed">속도 파라메터</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool OverrideSpeed(double pVelocity, cSpeedData pSpeed)
        {
            return true;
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

            if(vaildPosition == false)
            {
            }


            return (AxisStatus.InPosition && vaildPosition);
        }

        /// <summary>
        /// Set Encoder Feed back Position
        /// </summary>
        /// <param name="pPosition">Position Value</param>
        /// <param name="pCheckBound">설정된 값을 확인할 범위</param>
        /// <returns>True = Succeed, False = Failed</returns>
        public bool SetPosition(double pPosition, double pCheckBound = 0.01)
        {
            Position =  pPosition;
            TargetPosition = pPosition;
            return true;
        }

        public bool GoHome()
        {
            TargetPosition = 0;
            WasInitiated = true;
            return true;
        }

        public bool HomeEnd()
        {
            WasInitiated = true;
            return true;
        }

        private void StartMoving()
        {
            StartMoving(TargetPosition);
        }

        private void StartMoving(double pTargetPosition)
        {
            mMustStop          = false;
            mTimeAcc          = 0;
            mTimeConstant     = 0;
            mTimeCoef         = 0;
            mPositionStart    = Position;
            mPositionFinish   = pTargetPosition;
            mMovingStartTime  = Stopwatch.GetTimestamp();

            mDirectionRight = (mPositionStart <= mPositionFinish) ? 1 : -1;
            Coeff();
            mAxisStatus.Moving = true;
            mAxisStatus.InPosition = false;
        }

        private sTestMotion Traipzoidal(double t)
        {
            sTestMotion m;

            if (t < mTimeAcc)
            {
                m.Acc = mAcc;
                m.Vel = mAcc * t;

                m.Position = mPositionStart + (mAcc * t * t / 2.0) * mDirectionRight;
            }
            else if (t <= mTimeConstant + mTimeAcc)
            {
                m.Acc = 0;
                m.Vel = mVel;


                double pt = mPositionStart;
                double accPt = mAcc * mTimeAcc * mTimeAcc / 2.0;
                double velPt = mVel * t;

                pt -= accPt;

                if (mDirectionRight >= 0) pt += velPt;
                else pt += (velPt - mVel) * mDirectionRight;

                m.Position = pt;

            }
            else if (t < mTimeCoef)
            {
                m.Acc = -mAcc;
                m.Vel = mAcc * (mTimeCoef - t);

                m.Position = mPositionFinish - (mAcc * (mTimeCoef - t) * (mTimeCoef - t) / 2.0) * mDirectionRight;
            }
            else
            {
                m.Acc = 0;
                m.Vel = 0;
                m.Position = mPositionFinish;
            }

            return m;
        }

        private void Coeff()
        {
            double distance = Math.Max(mPositionFinish, mPositionStart) - Math.Min(mPositionFinish, mPositionStart);
            if ((distance) <= (mVel * mVel) / mAcc)
            {
                mTimeAcc = Math.Sqrt(distance / mAcc);
                mTimeConstant = 0;
            }
            else
            {
                mTimeAcc = mVel / mAcc;
                mTimeConstant = (distance - ((mVel * mVel) / mAcc)) / mVel;
            }
            mTimeCoef = mTimeConstant + (mTimeAcc * 2);
        }


        public void Update()
        {
           // if(this.Position != TargetPosition)
            {
                if(mAxisStatus.Moving == true)
                {
                    double      t      = (Stopwatch.GetTimestamp() - mMovingStartTime) / Stopwatch.Frequency;
                    sTestMotion m      = Traipzoidal(t);
                    bool        isStop = m.Acc == 0 && Position == TargetPosition;

                    if(mIsJogging == true)
                    {
                        isStop = false;
                        TargetPosition = Position;
                    }

                    if (isStop || mMustStop)
                    {
                        TargetPosition = Position;
                        mAxisStatus.Accelerating = false;
                        mAxisStatus.Moving       = false;
                        mAxisStatus.InPosition   = true;
                        mMustStop = false;
                        mIsJogging = false;
                        //System.Diagnostics.Debug.WriteLine("0");
                    }
                    else
                    {
                        //System.Diagnostics.Debug.WriteLine(m.Position);
                        Position = m.Position;
                        mAxisStatus.Accelerating = m.Acc != 0;
                        mAxisStatus.InPosition   = false;
                        //System.Diagnostics.Debug.WriteLine("x");
                    }
                }
                else
                {
                  //  mAxisStatus.InPosition = true;
                }
            }
        }
    }
}
