using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using FASTECH.EziPluseE;

using static MotionController.EziMotionE.cEzAxisE;

namespace MotionController
{
    namespace EziMotionE
    {
        public class cEzAxisE : cBaseAxis, IAxis
        {
            public bool IsConnected {get; private set;}

            public delegate double dgToRevolution(int pPulse);
            public delegate int dgToPulse(double pEncoder);

            public dgToRevolution ToRevolution;
            public dgToPulse      ToPulse;


            public double Position 
            {
                get                                                                                                                 
                {                                                                                                                   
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
                get                                                                                                                 
                {                                                                                                                   
                    try
                    {
                        int cmdPos = 0;
                        EziPlusE.FAS_GetCommandPos(ID, ref cmdPos);
                        return ToRevolution(cmdPos);
                    }
                    catch (Exception ex) { throw new cMotionControlerException(ex.Message + ex.StackTrace); }
                }
            }

            public sAxisStatus AxisStatus 
            {
                get
                {
                    uint uStatus = 0;
                   
                    sAxisStatus state = new sAxisStatus();
                    if(EziPlusE.FAS_GetAxisStatus(ID, ref uStatus) == EziPlusE.FMM_OK)
                    {
                        state.Accelerating = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_MOTIONACCEL);
                        state.Moving       = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_MOTIONING  );
                        state.InPosition   = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_INPOSITION );
                        state.Enable       = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SERVOON    );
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

                    EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitPlusValue, ToPulse(SoftwareLimit.Positive));
                    EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitMinusValue, ToPulse(SoftwareLimit.Negative));
                    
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
                    EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitStopMethod, UsingAxisSafetyStatus.PositiveSoftLimit? 0 : 2); //0 = ESTOP, 1 =STOP, 2 = No Stop

                }
            }

            public sAxisSignalStatus SignalStatus 
            { 
                get
                {
                    sAxisStatus state = AxisStatus;

                    uint uStatus = Convert.ToUInt32(state.Tag);
                    
                    sAxisSignalStatus signalStatus = new sAxisSignalStatus()
                    {
                        IsAlarm             = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_ERRORALL    ),
                        IsHome              = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_ORIGINSENSOR),
                        PositiveLimitSwitch = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_HWPOSILMT   ),
                        NegativeLimitSwitch = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_HWNEGALMT   ),
                        PositiveSoftLimit   = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SWPOGILMT   ),
                        NegativeSoftLimit   = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SWNEGALMT   ),
                        ServoOn             = Convert.ToBoolean(uStatus & EziPlusE.StatusFlag.FFLAG_SERVOON     ),

                    };

                    return signalStatus;
                }
            }

            public double OrgOffset { get; set; }

            public int HomeMethod { get; set; }

            public cEzControllerE Ctr { get; private set; }

            public cEzAxisE(IController pMaster, cAxisDatas pData , string pHost)
            {
                AxisDatas = pData;
                Master              = pMaster;
                ID                  = pData.ID;
                AxisName            = pData.AxisName;
                MaxSpeed            = pData.MaxSpeed;

                
                string ip =  string.Format("{0}.{1}",pHost,ID);
                if(Connect(ip))
                {
                    PulsePerRevolution  = pData.PulsePerRevolution;
                    ToRevolution        = (pPulse) => pPulse / PulsePerRevolution;
                    ToPulse             = (pEncoder)=> Convert.ToInt32(pEncoder * PulsePerRevolution);

                    SoftwareLimit       = pData.Limit;
                }
                else
                {

                     throw new Exception(string.Format("ID:{0}연결에 실패 하였습니다.", ip));
                }
            }

            public bool Connect(string pIP)
            {
                Disconnect();
                if (IPAddress.TryParse(pIP, out IPAddress ipAddress))

                {
                    IsConnected = EziPlusE.FAS_Connect(ipAddress, ID);
                    if (IsConnected)
                    {
                        SetSoftLimt();
                    }
                    return IsConnected;
                }
                else
                    return false;
            }

            public void Disconnect()
            {
                try
                {
                    EziPlusE.FAS_Close(ID);
                }
                catch(Exception ex)
                {
                    Debug.Assert(true, ex.Message, ex.StackTrace);
                }
                IsConnected = false;
            }

            public bool ReConnect()
            {
                int result = EziPlusE.FAS_Reconnect(ID);

                if(result == EziPlusE.FMM_OK) return true;
                else { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }
            }

            private void SetSoftLimt()
            {
                EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitPlusValue, (int)SoftwareLimit.Positive);
                EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.SWLimitPlusValue, (int)SoftwareLimit.Negative);
            }


            //private double ToRevolution(int pPulse)
            //{
            //   return pPulse / PulsePerRevolution; 
            //}

            //private int ToPulse(double pEncoder)
            //{
            //    return Convert.ToInt32(pEncoder * PulsePerRevolution);
            //}


            public eDefaultAixsAlarm GetDefaultAlarm()
            {
                eDefaultAixsAlarm alarm = eDefaultAixsAlarm.None;
                
                sAxisStatus axisState = AxisStatus;

                uint uState = Convert.ToUInt32(axisState.Tag);
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_SWPOGILMT)) alarm |= eDefaultAixsAlarm.PositiveSoftware_Limit;
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_SWNEGALMT)) alarm |= eDefaultAixsAlarm.NegativeSoftware_Limit;
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_HWPOSILMT)) alarm |= eDefaultAixsAlarm.PositiveLimit         ;
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_HWNEGALMT)) alarm |= eDefaultAixsAlarm.NegativeLimit         ;
                if(Convert.ToBoolean(uState & EziPlusE.StatusFlag.FFLAG_ERRORALL )) alarm |= eDefaultAixsAlarm.Servo_Alarm           ;

                return alarm;
            }

            public string[] GetAxisAlarmString()
            {
                List<string> alarm = new List<string>();

               eDefaultAixsAlarm defaultAlarm = GetDefaultAlarm();

               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.PositiveSoftware_Limit)) { alarm.Add("Positive Software Limit +");         }
               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.NegativeSoftware_Limit)) { alarm.Add("Negative Software Limit -");         }
               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.PositiveLimit         )) { alarm.Add("Positive Limit +");                  }
               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.NegativeLimit         )) { alarm.Add("Negative Limit -");                  }
               if (Convert.ToBoolean(defaultAlarm & eDefaultAixsAlarm.Servo_Alarm           )) { alarm.Add("Servo Alarm"); WasInitiated = false; }

                uint alarmCode = 0;
                uint result = CAXM.AxmStatusReadServoAlarm(ID, 0, ref alarmCode);
                if (result == EziPlusE.FMM_OK)
                {
                    if (alarmCode != 0)
                    {
                        byte[] alarmString = new byte[1024];
                        result = CAXM.AxmStatusGetServoAlarmString(ID, alarmCode, alarmString.Length, alarmString);
                        if (result == EziPlusE.FMM_OK)
                        {
                            alarm.Add(Encoding.Default.GetString(alarmString));
                        }
                        else
                        {
                            LogMessage(this, $"Result {result}, Code {EziPlusE.ToCode(result)}");
                        }
                    }
                }
                else
                {
                    LogMessage(this, $"Result {result}, Code {EziPlusE.ToCode(result)}");
                }
                if (alarm.Count > 0) return alarm.ToArray();
                else return null;
            }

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
                    LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}");
                    return false;
                }
            }

            public bool Halt(double pDeceleration = 0)
            {
                int result = pDeceleration == 0? EziPlusE.FAS_EmergencyStop(ID) : EziPlusE.FAS_MoveStop(ID);

                if(result == EziPlusE.FMM_OK) return true;
                else { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }
            }

            public bool AlarmClear()
            {
                int result = EziPlusE.FAS_ServoAlarmReset(ID);

                if(result == EziPlusE.FMM_OK) return true;
                else { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }
            }

            public bool Move(double pPosition, double pSpeedPercent, bool pWaitMotionEnd = false)
            {
                cSpeedData speed = MaxSpeed.GetSpeed(pSpeedPercent);
                return Move(pPosition, MaxSpeed.GetSpeed(pSpeedPercent), pWaitMotionEnd);
            }

            public bool Move(double pPosition, int pVelPercent , int pAccPercent , int pDecPercent, bool pWaitMotionEnd = false)
            {
                cSpeedData speed = MaxSpeed.GetSpeed(pVelPercent, pAccPercent, pDecPercent);
                return Move(pPosition,speed , pWaitMotionEnd);
            }

            public bool Move(double pPosition, cSpeedData pSpeed, bool pWaitMotionEnd = false)
            {
                cMoveEventArg arg = new cMoveEventArg() { TargetPosition = pPosition };
                MoveEvent(this, arg);
                if (arg.StopMotion) return false;


                TargetPosition   = pPosition;
                uint Velocity = Convert.ToUInt32(pSpeed.Velocity * PulsePerRevolution);
                int result = EziPlusE.FAS_MoveSingleAxisAbsPos(ID , ToPulse(pPosition), Velocity);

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
                    if (result == EziPlusE.FMM_OK)
                        return true;
                    else
                    { LogMessage(this, $"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }
                }
            }



            public bool MoveIncrease(double pIncrementValue, int pSpeedPercent, bool pWaitMotionEnd = false)
            {
                return Move(Position + pIncrementValue, pSpeedPercent, pWaitMotionEnd);
            }

            public bool MoveIncrease(double pIncrementValue, cSpeedData pSpeed, bool pWaitMotionEnd = false)
            {
                return Move(Position + pIncrementValue, pSpeed, pWaitMotionEnd);
            }

            public bool MoveJog(double pSpeedPercent)
            {
                double Velocity = MaxSpeed.Velocity / 100 * pSpeedPercent;
                double Acceleration = MaxSpeed.Acceleration / 100 * Math.Abs( pSpeedPercent);
                Velocity = Convert.ToInt32(Velocity * PulsePerRevolution);
                return MoveJog(Velocity , Acceleration);
            }

            public bool MoveJog(double pVelocity, double pAcceleration)
            {
                uint vel = Convert.ToUInt32(Math.Abs(pVelocity));
                int result = EziPlusE.FAS_MoveVelocity(ID, vel, (pVelocity > 0)? 1: 0);

                if(result == EziPlusE.FMM_OK) return true;
                else { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }
            }

            public bool OverrideMove(double pPosition, int pSpeedPercent, bool pWaitMotionEnd = false)
            {
                return true;
            }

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

            public bool OverrideSpeed(int pSpeedPercent)
            {
                return true;
            }

            public bool OverrideSpeed(double pVelocity, cSpeedData pSpeed)
            {
                return true;
            }

            public bool GetInPosition()
            {
                return AxisStatus.InPosition;
            }

            public bool GetInPosition(double pPosition, double pMargin = 0.1)
            {
                bool encoderPositionOK = Position <= pPosition + pMargin && Position >= pPosition - pMargin;
                bool inpositionBitOK   = GetInPosition();
                return encoderPositionOK && inpositionBitOK;
            }

            public bool SetPosition(double pPosition, double pCheckBound = 0.01)
            {
                int result = EziPlusE.FAS_SetActualPos(ID, ToPulse(pPosition));
                if (result != EziPlusE.FMM_OK) return false;

                result = EziPlusE.FAS_SetCommandPos(ID, ToPulse(pPosition));
                if (result != EziPlusE.FMM_OK) return false;

                return (Position <= pPosition + pCheckBound && Position >= pPosition - pCheckBound);

            }

            public bool GoHome()
            {
                WasInitiated = false;
                bool r1 = SetServoOn(true);
                bool r2 = AlarmClear();
                //if (SetServoOn(true) && AlarmClear())
                {
                    int nOrgSpeed       = ToPulse(AxisDatas.AxisHomeDatas.Speed);
                    int nOrgSearchSpeed = ToPulse(AxisDatas.AxisHomeDatas.SearchSpeed); 
                    int nOrgAccDecTime  = 10                                                                        ;
                    int nOrgMethod      = AxisDatas.AxisHomeDatas.Method                                            ; //0 = ORG, 1 = ORG +Z, 2 = LIMIT , 3 = LIMIT + Z, 4 = SET, 5 = Z ORG, 6 = TOQUE, 7 = TOQUE + Z,
                    int nOrgDir         = AxisDatas.AxisHomeDatas.Direction                                         ; //0 = CW, 1 = CCW
                    int nOrgOffset      = ToPulse(AxisDatas.AxisHomeDatas.Offset);
                    int nOrgPositionSet = 0                                                                         ;
                    int result = EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.OrgSpeed, nOrgSpeed);
                    if(result != EziPlusE.FMM_OK)  { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    result = EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.OrgSearchSpeed, nOrgSearchSpeed);
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    result = EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgAccDecTime, nOrgAccDecTime);
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    result = EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgDir, nOrgDir) ;
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    result = EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgOffSet, nOrgOffset);
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    result = EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgPositionSet, nOrgPositionSet);
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    //result = EziPlusE.FAS_SetParameter(ID, EziPlusE.PARMS.OrgTorqueRatio, nOrgTorqueRatio);
                    //if(result != EziPlusE.FMM_OK) return false;

                    result = EziPlusE.FAS_SetParameter(ID,EziPlusE.PARMS.OrgMethod, nOrgMethod);
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    result = EziPlusE.FAS_MoveOriginSingleAxis(ID);
                    if(result != EziPlusE.FMM_OK) { LogMessage(this,$"Result {result}, Code {EziPlusE.ToCode(result)}"); return false; }

                    return true;
                }
            }

            public bool HomeEnd()
            {
                uint state = 0;
                if(EziPlusE.FAS_GetAxisStatus(ID, ref state) == EziPlusE.FMM_OK)
                {
                    bool running  = Convert.ToBoolean(state & EziPlusE.StatusFlag.FFLAG_ORIGINRETURNING);
                    bool complete = Convert.ToBoolean(state & EziPlusE.StatusFlag.FFLAG_ORIGINRETOK);

                    WasInitiated = running == false && complete;
                    return WasInitiated;

                }
                return false;
            }
        }
    }
}
