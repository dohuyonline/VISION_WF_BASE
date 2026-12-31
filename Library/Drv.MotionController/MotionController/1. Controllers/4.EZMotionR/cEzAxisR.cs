using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Forms;
using FASTECH.EziPluseE;

namespace MotionController
{
    namespace EziMotionE
    {
        public class cEzAxisR : cBaseAxis, IAxis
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
                        
                        int actPos = 0;
                        EziPlusE.FAS_GetActualPos(ID, ref actPos);
                        return ToRevolution(actPos);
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
                        int cmdPos = 0;
                        EziPlusE.FAS_GetCommandPos(ID, ref cmdPos);
                        return ToRevolution(cmdPos);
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
                    uint uStatus = 0;
                   
                    sAxisStatus state = new sAxisStatus();
                    if(EziPlusE.FAS_GetAxisStatus(ID, ref uStatus) == EziPlusE.FMM_OK)
                    {
                        state.Accelerating = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_MOTIONACCEL);
                        state.Moving       = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_MOTIONING);
                        state.InPosition   = !state.Moving;
                        state.Enable       = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SERVOON);
                        state.Tag          = uStatus;
                    }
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

                    double  dPositivePos = SoftwareLimit.Positive;
                    double  dNegativePos = SoftwareLimit.Negative;

                    EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitPlusValue , ToPulse(SoftwareLimit.Positive));
                    EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitMinusValue, ToPulse(SoftwareLimit.Negative));
                    EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitStopMethod, ToPulse(SoftwareLimit.Negative));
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
                    uint uStatus = 0;
                    sAxisSignalStatus state = new sAxisSignalStatus();
                    if(EziPlusE.FAS_GetAxisStatus(ID, ref uStatus) == EziPlusE.FMM_OK)
                    {

                    }

                    //state.IsAlarm             = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.err);
                    //state.IsHome              = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.;
                    state.PositiveLimitSwitch = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_HWPOSILMT);
                    state.NegativeLimitSwitch = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_HWNEGALMT);
                    state.PositiveSoftLimit   = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SWPOGILMT);
                    state.NegativeSoftLimit   = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SWNEGALMT);
                    state.ServoOn             = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SERVOON);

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

            public cEzControllerE Ctr { get; private set; }

            public cEzAxisR(IController pMaster, cAxisDatas pData)
            {
                Master              = pMaster;
                ID                  = pData.ID;
                AxisName            = pData.AxisName;
                MaxSpeed            = pData.MaxSpeed;
                SoftwareLimit       = pData.Limit;
                PulsePerRevolution  = pData.PulsePerRevolution;

                if(EziPlusE.FAS_IsSlaveExist(ID) == EziPlusE.FMM_OK)
                {
                    throw new Exception(string.Format("ID:{0}의 서보가 없습니다.", ID));
                }
            }

            
            private double ToRevolution(int pPulse)
            {
               return pPulse * PulsePerRevolution;
            }

            private int ToPulse(double pEncoder)
            {
                return Convert.ToInt32(pEncoder / PulsePerRevolution);
            }

            public eDefaultAixsAlarm GetDefaultAlarm()
            {
                eDefaultAixsAlarm alarm = eDefaultAixsAlarm.None;
                
                sAxisStatus axisState = AxisStatus;

                uint uState = Convert.ToUInt32(axisState.Tag);
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_SWPOGILMT)) alarm |= eDefaultAixsAlarm.PositiveSoftware_Limit;
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_SWNEGALMT)) alarm |= eDefaultAixsAlarm.NegativeSoftware_Limit;

                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_HWPOSILMT)) alarm |= eDefaultAixsAlarm.PositiveLimit;
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_HWNEGALMT)) alarm |= eDefaultAixsAlarm.NegativeLimit;

                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_ERRORALL)) alarm |= eDefaultAixsAlarm.Servo_Alarm;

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
                int result = EziPlusE.FAS_ServoEnable(ID,pOn ? 1 : 0);

                if (result == EziPlusE.FMM_OK)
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
                int result;
                if (pDeceleration == 0)
                {
                    result = EziPlusE.FAS_EmergencyStop(ID);
                }
                else
                {
                    result = EziPlusE.FAS_MoveStop(ID);
                }

                return (result == EziPlusE.FMM_OK);
            }

            public bool AlarmClear()
            {
                return EziPlusE.FAS_ServoAlarmReset(ID) == EziPlusE.FMM_OK;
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
                TargetPosition = pPosition;


                cMoveEventArg arg = new cMoveEventArg();
                MoveEvent(this, arg);

                if (arg.StopMotion)
                {
                    //throw new cMotionControlerException(string.Format("{0} Stop Motion Before Move", AxisName));
                    return false;
                }

                pSpeed.Velocity *= VelocityRate;

               int result = EziPlusE.FAS_MoveSingleAxisAbsPos(ID , ToPulse(pPosition), Convert.ToUInt32(pSpeed.Velocity));

                if (pWaitMotionEnd)
                {
                    double startStemp = Stopwatch.GetTimestamp();

                    int TimeOut = 10000;
                    while (true)
                    {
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
                    return result == EziPlusE.FMM_OK ;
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
                int result = EziPlusE.FAS_MoveVelocity(ID,Convert.ToUInt32(pVelocity), (pVelocity > 0)? 1: 0);

                return result == EziPlusE.FMM_OK;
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
                return false;
                //TargetPosition = pPosition;
              

                //cMoveEventArg arg = new cMoveEventArg();
                //MoveEvent(this, arg);

                //if (arg.StopMotion)
                //{
                //    throw new cMotionControlerException(string.Format("{0} Stop Motion Before Move", AxisName));
                //}

                //pSpeed.Velocity *= VelocityRate;

                //uint result = CAXM.AxmMotSetAbsRelMode(ID, 0);
                //if (result != 0) return false;
                
                //for (int i = 0; i < 2; i++)
                //{
                //    if (GetInPosition())
                //    {
                //        result = CAXM.AxmMoveStartPos(ID, pPosition, pSpeed.Velocity, pSpeed.Acceleration, pSpeed.Deceleration);
                //        if (result != 0) continue;
                //        else break;
                //    }
                //    else
                //    {
                //        //System.Diagnostics.Debug.WriteLine(string.Format("Override {0}", pPosition));
                //        result = CAXM.AxmOverridePos(ID, pPosition);
                //        if (result != 0) continue;
                //        else
                //        {
                //            result = CAXM.AxmOverrideVel(ID, pSpeed.Velocity);
                //            break;
                //        }
                //    }
                //}

                //if (result == 0 && pWaitMotionEnd)
                //{
                //    double startStemp = Stopwatch.GetTimestamp();

                //    int TimeOut = 30;
                //    while (true)
                //    {
                //        if (((Stopwatch.GetTimestamp() - startStemp) / Stopwatch.Frequency) > TimeOut)
                //        {
                //            throw new cMotionControlerException(string.Format("{0} Inposition Tmeout", AxisName));
                //        }

                //        if (GetInPosition(pPosition))
                //        {
                //            return true;
                //        }
                //    }
                //}
                //else
                //{
                //    return result == 0;
                //}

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
                int result = EziPlusE.FAS_SetActualPos(ID, ToPulse(pPosition));
                if (result != EziPlusE.FMM_OK)
                {
                    return false;
                }

                result = EziPlusE.FAS_SetCommandPos(ID, ToPulse(pPosition));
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
                //Halt();
                if (SetServoOn(true) && AlarmClear())
                {
                    // Set Origin Parameter
                    int nOrgSpeed = 50000;
                    int nOrgSearchSpeed = 1000;
                    int nOrgAccDecTime = 50;
                    int nOrgMethod = 2; // Origin Method = 2 is 'Limit Origin' in the Ezi-SERVOII Plus-E model.
                    int nOrgDir = 1;//;CW;
                    int nOrgOffset = 0;
                    int nOrgPositionSet = 0;
                    int nOrgTorqueRatio = 50;
                    
                    if (EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.OrgSpeed, nOrgSpeed) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGSPEED]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.OrgSearchSpeed, nOrgSearchSpeed) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGSEARCHSPEED]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgAccDecTime, nOrgAccDecTime) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGACCDECTIME]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgMethod, nOrgMethod) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGMETHOD]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgDir, nOrgDir) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGDIR]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgOffSet, nOrgOffset) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGOFFSET]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgPositionSet, nOrgPositionSet) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGPOSITIONSET]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.OrgTorqueRatio, nOrgTorqueRatio) != EziPlusE.FMM_OK)
                    {
                        Console.WriteLine("Function(FAS_SetParameter[SERVO2_ORGTORQUERATIO]) was failed.");
                        return false;
                    }

                    if (EziPlusE.FAS_MoveOriginSingleAxis(ID) != EziPlusE.FMM_OK)
                    {
                         return false;
                    }
                    return true;

                }
                else
                    return false;

            }

            public bool HomeEnd()
            {
                uint state = 0;
                if(EziPlusE.FAS_GetAxisStatus(ID, ref state) == EziPlusE.FMM_OK)
                {
                    if(Convert.ToBoolean(state & EziPlusE.StatusFlag.FFLAG_ORIGINRETURNING)) return false;
                    else if(Convert.ToBoolean(state & EziPlusE.StatusFlag.FFLAG_ORIGINRETOK)) 
                    {
                        WasInitiated = true;
                        return true;
                    }
                    else return false;

                }
                return false;
            }
        }
    }
}
