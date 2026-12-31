using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MotionController
{
    namespace Ajin
    {
        public class cAjinAxis : cBaseAxis, IAxis
        {
            /// <summary>
            /// Feedback Position Of Axis 
            /// </summary>
            public double Position 
            {
                get                                                                                                                 //
                {                                                                                                                   //
                    try
                    {
                        double dActPos = 0;
                        CAXM.AxmStatusGetActPos(ID, ref dActPos);
                        return dActPos;
                    }
                    catch (Exception ex) { throw new cMotionControlerException(ex.Message + ex.StackTrace); }
                }
            }

            public double CommandPosition
            {
                get                                                                                                                 //
                {                                                                                                                   //
                    try
                    {
                        double dCmdPos = 0;
                        CAXM.AxmStatusGetCmdPos(ID, ref dCmdPos);
                        return dCmdPos;
                    }
                    catch (Exception ex) { throw new cMotionControlerException(ex.Message + ex.StackTrace); }
                }
            }
            /// <summary>
            /// Axis Status (Enable, InPosition, Moving, Accelerating)
            /// </summary>
            public sAxisStatus AxisStatus 
            {
                get
                {
                    sAxisStatus state = new sAxisStatus();
                    uint uStatus = 0;
                    _ = CAXM.AxmStatusReadMotion(ID, ref uStatus);

                    state.Accelerating = Convert.ToBoolean(uStatus & 0x02) || Convert.ToBoolean(uStatus & 0x04);
                    state.Moving = Convert.ToBoolean(uStatus & 0x01);

                    //인포지션
                    uStatus = 0;
                    _ = CAXM.AxmStatusReadInMotion(ID, ref uStatus);
                    state.InPosition = !Convert.ToBoolean(uStatus);

                    uStatus = 0;

                    _ = CAXM.AxmSignalIsServoOn(ID, ref uStatus);
                    state.Enable = Convert.ToBoolean(uStatus);

                    return state;
                }
            }


            public override sSoftwareLimit SoftwareLimit
            {
                get
                {
                    return base.SoftwareLimit;
                }
                set
                {
                     base.SoftwareLimit = value;

                    int     nAxisNo      = ID;
                    uint    uUse         = SoftwareLimit.Use? 1U: 0U;
                    uint    uStopMode    = 0;
                    uint    uSelection   = 0; 
                    double  dPositivePos = SoftwareLimit.Positive;
                    double  dNegativePos = SoftwareLimit.Negative;

                    CAXM.AxmSignalSetSoftLimit(nAxisNo, uUse, uStopMode, uSelection, dPositivePos, dNegativePos);
                 }
            }

            public override sAxisSafetyUsing UsingAxisSafetyStatus
            {
                get
                {
                    return base.UsingAxisSafetyStatus;
                }
                set
                {
                    base.UsingAxisSafetyStatus = value;
                }
            }

            public sAxisSignalStatus SignalStatus 
            { 
                get
                {
                    sAxisSignalStatus state = new sAxisSignalStatus();
                    uint uStatus1 = 0;
                    uint uStatus2 = 0;
                    _ = CAXM.AxmSignalReadServoAlarm(ID, ref uStatus1);
                    state.IsAlarm             = Convert.ToBoolean(uStatus1);
                    _ = CAXM.AxmSignalReadLimit(ID, ref uStatus1, ref uStatus2);
                    state.PositiveLimitSwitch = Convert.ToBoolean(uStatus1);
                    state.NegativeLimitSwitch = Convert.ToBoolean(uStatus2);
                    _ = CAXM.AxmSignalReadSoftLimit(ID, ref uStatus1, ref uStatus2);
                    state.PositiveSoftLimit = Convert.ToBoolean(uStatus1);
                    state.NegativeSoftLimit = Convert.ToBoolean(uStatus2);

                    _ = CAXM.AxmHomeReadSignal(ID, ref uStatus1);
                    state.IsHome              = Convert.ToBoolean(uStatus1);

                    _ = CAXM.AxmSignalIsServoOn(ID, ref uStatus1);
                    state.ServoOn             = Convert.ToBoolean(uStatus1);

                    return state;
                }
            }

            /// <summary>
            /// 원점 복귀 Offset
            /// </summary>
            public double OrgOffset { get; set; }

            /// <summary>
            /// 원점 복귀 방법
            /// </summary>
            public int HomeMethod { get; set; }

            /// <summary>
            /// AjinController 마스터 컨트롤러
            /// </summary>
            public Ajin.cAjinController Ctr { get; private set; }

            public cAjinAxis(IController pMaster, cAxisDatas pData)
            {
                Master = pMaster;
                ID = pData.ID;
                AxisName = pData.AxisName;
                MaxSpeed = pData.MaxSpeed;
                SoftwareLimit = pData.Limit;
                AxisDatas = pData;

                TargetPosition = Position;
                //if (SoftwareLimit.Use)
                //{
                //    try
                //    {
                //        CAXM.AxmSignalSetSoftLimit(ID,
                //           (uint)(SoftwareLimit.Use? 0x00 : 0x01),
                //           // 0x01,//???
                //            0x00,
                //            0x00,
                //            SoftwareLimit.Positive,            
                //            SoftwareLimit.Negative);
                //    }
                //    catch (Exception ex)
                //    {
                //        System.Diagnostics.Debug.WriteLine(ex.Message);
                //    }
                //}

            }

            public eDefaultAixsAlarm GetDefaultAlarm()
            {
                eDefaultAixsAlarm alarm = eDefaultAixsAlarm.None;

                uint positiveLimit = 0;
                uint NegativeLimit = 0;
                uint result = CAXM.AxmSignalReadSoftLimit(ID, ref positiveLimit, ref NegativeLimit);
                if (result == 0)
                {
                    if (positiveLimit == 1) alarm |= eDefaultAixsAlarm.PositiveSoftware_Limit;
                    if (NegativeLimit == 1) alarm |= eDefaultAixsAlarm.NegativeSoftware_Limit;
                }

                result = CAXM.AxmSignalReadLimit(ID, ref positiveLimit, ref NegativeLimit);
                if (result == 0)
                {
                    if (positiveLimit == 1) alarm |= eDefaultAixsAlarm.PositiveLimit;
                    if (NegativeLimit == 1) alarm |= eDefaultAixsAlarm.NegativeLimit;
                }

                uint servoAlarm = 0;
                result = CAXM.AxmSignalReadServoAlarm(ID, ref servoAlarm);
                if (result == 0)
                {
                    if (servoAlarm == 1) alarm |= eDefaultAixsAlarm.Servo_Alarm;
                }

                return alarm;
            }

            /// <summary>
            /// Read Axis Alarm Text
            /// </summary>
            /// <returns>Alarm Text Array</returns>
            public string[] GetAxisAlarmString()
            {
                List<string> alarm = new List<string>();

               eDefaultAixsAlarm defaultAlarm = GetDefaultAlarm();

               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.PositiveSoftware_Limit)) alarm.Add("Positive Software Limit +");
               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.NegativeSoftware_Limit)) alarm.Add("Negative Software Limit -");

               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.PositiveLimit)) alarm.Add("Positive Limit +");
               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.NegativeLimit)) alarm.Add("Negative Limit -");

               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.Servo_Alarm))
               {
                   WasInitiated = false;
                   alarm.Add("Servo Alarm");
               }

               uint alarmCode = 0;
               uint result = CAXM.AxmStatusReadServoAlarm(ID, 0, ref alarmCode);
                if (result == 0 && alarmCode != 0)
                {
                    byte[] alarmString = new byte[1024];
                    result = CAXM.AxmStatusGetServoAlarmString(ID, alarmCode, alarmString.Length, alarmString);

                    if (result == 0)
                    {
                        alarm.Add(Encoding.Default.GetString(alarmString));
                    }
                }

                if (alarm.Count > 0) return alarm.ToArray();
                else return null;
            }

            /// <summary>
            /// Servo ON/OFF
            /// </summary>
            /// <param name="pOn">True = On, False = Off</param>
            /// <param name="TimeOut">타임 아웃 시간</param>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool SetServoOn(bool pOn, int TimeOut = 0)
            {
                uint result = CAXM.AxmSignalServoOn(ID, (uint)(pOn ? 1 : 0));
                SetAxmStatusSetReadServoLoadRatio();
                if (result == 0)
                {
                    if (TimeOut != 0)
                    {
                        double startStemp = Stopwatch.GetTimestamp();

                        while (true)
                        {
                            if (((Stopwatch.GetTimestamp() - startStemp) / Stopwatch.Frequency) > TimeOut)
                            {
                                throw new cMotionControlerException(string.Format("Servo{0} Tmeout", pOn ? "On" : "Off"));
                            }

                            if (pOn == AxisStatus.Enable)
                            {
                                break;
                            }
                        }
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }

            /// <summary>
            /// Axis Halt/Stop
            /// </summary>
            /// <param name="pDeceleration">감속도</param>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool Halt(double pDeceleration = 0)
            {
                uint result;
                if (pDeceleration == 0)
                {
                    result = CAXM.AxmMoveEStop(ID);
                }
                else
                {
                    result = CAXM.AxmMoveStop(ID, pDeceleration);
                }

                return (result == 0);
            }

            /// <summary>
            /// Axis Alarm Clear (50ms Block)
            /// </summary>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool AlarmClear()
            {
                if (CAXM.AxmSignalServoAlarmReset(ID, 1) == 0)
                {
                    System.Threading.Thread.Sleep(50);
                    CAXM.AxmSignalServoAlarmReset(ID, 0);
                }

                return true;
            }
            //[DllImport("AXL.dll")] public static extern uint AxmStatusSetReadServoLoadRatio(int lAxisNo, uint dwSelMon);
            //[DllImport("AXL.dll")] public static extern uint AxmStatusReadServoLoadRatio(int lAxisNo, ref double dpMonitorValue);
            public void SetAxmStatusSetReadServoLoadRatio()
            {
                CAXM.AxmStatusSetReadServoLoadRatio(ID, 2);
            }

            public override double GetLoadRatio()
            {
                double result = 0;
                CAXM.AxmStatusReadServoLoadRatio(ID,ref result);
                return result;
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
                return Move(pPosition, MaxSpeed.GetSpeed(pSpeedPercent), pWaitMotionEnd);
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
               // return OverrideMove(pPosition, pSpeed, pWaitMotionEnd);
               


                cMoveEventArg arg = new cMoveEventArg()
                {
                    TargetPosition = pPosition,
                };
                MoveEvent(this, arg);
                TargetPosition = pPosition;
                if (arg.StopMotion)
                {
                    //throw new cMotionControlerException(string.Format("{0} Stop Motion Before Move", AxisName));
                    return false;
                }

                pSpeed.Velocity *= VelocityRate;

                uint result = CAXM.AxmMotSetAbsRelMode(ID, 0);

                if (result != 0) return false;

                 result = CAXM.AxmMoveStartPos(ID, pPosition, pSpeed.Velocity, pSpeed.Acceleration, pSpeed.Deceleration);

                if (pWaitMotionEnd)
                {
                    double startStemp = Stopwatch.GetTimestamp();

                    int TimeOut = 1000;
                    while (true)
                    {
                        if(AxisStatus.Moving) startStemp = Stopwatch.GetTimestamp();
                        Application.DoEvents();
                        if (((Stopwatch.GetTimestamp() - startStemp) / Stopwatch.Frequency) > TimeOut)
                        {
                            throw new cMotionControlerException(string.Format("{0} Inposition Tmeout", AxisName));
                        }

                        if (GetInPosition(pPosition))
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    return result == 0;
                }
            }
            public bool Move(double pPosition, int pVelPercent , int pAccPercent , int pDecPercent, bool pWaitMotionEnd = false)
            {
                return false;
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
                return Move(Position + pIncrementValue, pSpeedPercent, pWaitMotionEnd);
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
                return Move(Position + pIncrementValue, pSpeed, pWaitMotionEnd);
            }

            /// <summary>
            /// 조그 이동 속도 비례값 지정
            /// </summary>
            /// <param name="pSpeedPercent">이동할 속도 1 ~ 100% (설정된 최대 속도에 비례한 최대 속도)</param>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool MoveJog(double pSpeedPercent)
            {
              double Velocity = MaxSpeed.Velocity / 100 * pSpeedPercent;
              double Acceleration = MaxSpeed.Acceleration / 100 * Math.Abs( pSpeedPercent);
  

                return MoveJog(Velocity, Acceleration);
            }
            /// <summary>
            /// 조그 이동 속도 상세 지정
            /// </summary>
            /// <param name="pVelocity">이동 속도</param>
            /// <param name="pAcceleration">가속도</param>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool MoveJog(double pVelocity, double pAcceleration)
            {
                cMoveEventArg arg = new cMoveEventArg()
                {
                    TargetPosition = Position + pVelocity < 0 ? -10 : 10
                };

                MoveEvent(this, arg);
                if (arg.StopMotion) return false;

                uint result = CAXM.AxmMoveVel(ID, pVelocity, pAcceleration, pAcceleration);

                return result == 0;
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
              

                cMoveEventArg arg = new cMoveEventArg();
                MoveEvent(this, arg);

                if (arg.StopMotion)
                {
                    throw new cMotionControlerException(string.Format("{0} Stop Motion Before Move", AxisName));
                }

                pSpeed.Velocity *= VelocityRate;

                uint result = CAXM.AxmMotSetAbsRelMode(ID, 0);
                if (result != 0) return false;
                
                for (int i = 0; i < 2; i++)
                {
                    if (GetInPosition())
                    {
                        result = CAXM.AxmMoveStartPos(ID, pPosition, pSpeed.Velocity, pSpeed.Acceleration, pSpeed.Deceleration);
                        if (result != 0) continue;
                        else break;
                    }
                    else
                    {
                        //System.Diagnostics.Debug.WriteLine(string.Format("Override {0}", pPosition));
                        result = CAXM.AxmOverridePos(ID, pPosition);
                        if (result != 0) continue;
                        else
                        {
                            result = CAXM.AxmOverrideVel(ID, pSpeed.Velocity);
                            break;
                        }
                    }
                }

                if (result == 0 && pWaitMotionEnd)
                {
                    double startStemp = Stopwatch.GetTimestamp();

                    int TimeOut = 30;
                    while (true)
                    {
                        if (((Stopwatch.GetTimestamp() - startStemp) / Stopwatch.Frequency) > TimeOut)
                        {
                            throw new cMotionControlerException(string.Format("{0} Inposition Tmeout", AxisName));
                        }

                        if (GetInPosition(pPosition))
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    return result == 0;
                }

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
                uint uStatus = 0;
                CAXM.AxmStatusReadInMotion(ID, ref uStatus);
                bool inpos = uStatus == 0;
               // System.Diagnostics.Debug.WriteLine(string.Format("{0} Inpos = {1}", AxisName,inpos));
                return inpos;
            }

            /// <summary>
            /// 축의 인포지션 상태와 위치 값을 확인
            /// </summary>
            /// <param name="pPosition">비교할 위치 값</param>
            /// <param name="pMargin">무시할 수 있는 위치 값 범위</param>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool GetInPosition(double pPosition, double pMargin = 0.1)
            {
                if (GetInPosition())
                {
                    if (Position <= pPosition + pMargin && Position >= pPosition - pMargin)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }

            /// <summary>
            /// Set Encoder Feed back Position
            /// </summary>
            /// <param name="pPosition">Position Value</param>
            /// <returns>True = Succeed, False = Failed</returns>
            public bool SetPosition(double pPosition, double pCheckBound = 0.01)
            {
                uint result = CAXM.AxmStatusSetActPos(ID, pPosition);
                if (result != 0)
                {
                    return false;
                }

                result = CAXM.AxmStatusSetCmdPos(ID, pPosition);
                if (result != 0)
                {
                    return false;
                }

                if (Position <= pPosition + pCheckBound && Position >= pPosition - pCheckBound)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public bool GoHome()
            {
                WasInitiated = false;
                cMoveEventArg arg = new cMoveEventArg()
                {
                    TargetPosition = 0,
                };

                MoveEvent(this, arg);
                TargetPosition = 0;
                if (arg.StopMotion) return false;
              


                //Halt();
                if (SetServoOn(true) && AlarmClear())
                {
                    System.Threading.Thread.Sleep(500);
                    CAXM.AxmSignalSetLimit(ID, 0, 1, 1);
                    int nHmDir = AxisDatas.AxisHomeDatas.Direction;
                    uint uHomeSignal = (uint)AxisDatas.AxisHomeDatas.Method ;
                    uint uZphas = 1;
                    uint dHomeClrTime = 1000;
                    double dHomeOffset = AxisDatas.AxisHomeDatas.Offset;
                    if(uHomeSignal == 2) uHomeSignal = 0x04;

                    double speed = AxisDatas.AxisHomeDatas.Speed;

                    CAXM.AxmHomeSetMethod(ID, nHmDir, uHomeSignal, uZphas, dHomeClrTime, dHomeOffset);
                    CAXM.AxmHomeSetVel(ID, speed, 50,20,1,400,400);
                    if (CAXM.AxmHomeSetStart(ID) == 0) return true;
                    else return false;
                }
                else return false;

            }

            public bool HomeEnd()
            {
                uint result = 0;
                CAXM.AxmHomeGetResult(ID,ref result);
                
      
                if (result == 1)
                {
                    //SetPosition(0);
                    WasInitiated = true;
                    return true;
                }
                else
                {
                    return result == 1;
                }
            }
        }
    }
}
