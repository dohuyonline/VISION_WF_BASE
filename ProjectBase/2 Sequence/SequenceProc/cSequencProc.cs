using Alarm;
using Cognex.VisionPro;
using Cognex.VisionPro.Implementation.Internal;
using Cognex.VisionPro.ToolBlock;
using DBProc.SysConfig;
using Drv.Control;
using Drv.Device;
using Drv.Log;
using IO;
using IO.UserDefine.Address;
using Motion.UserDefine;
using MotionController;
using Sequence;
using SignalController;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using VisionBase._Comunication_CTR;
using VisionBase.Database;
using static VisionBase._Comunication_CTR.cCTRComMessages;
using cPopupMsgBox = Drv.Control.cPopupMsgBox;

namespace VisionBase
{
    public partial class cSequenceProc : cSequenceProcBase
    {

        public delegate void RecipeControlEventHandler(object pSender, cCTRComMessages.FromControl.RequestRecipeControl pMsgRcpCtr);
        public delegate void VisionReceiveEventHandler(object pSender, cCTRComBase pMsg);
        public event RecipeControlEventHandler RecipeControlEvent;
        public event VisionReceiveEventHandler VisionReceiveEvent;
        public static void SetPairHandShke(cHandShake p1, cHandShake p2, SendDataDelegate p2ReceiveMethod = null)
        {
            p1.GetMateAble = () => p2.Able;
            p1.GetMateStart = () => p2.Start;
            p1.GetMateComplete = () => p2.Complete;
            p1.GetMateRelease = () => p2.Release;
            p1.SendData = p2ReceiveMethod;

            p2.GetMateAble = () => p1.Able;
            p2.GetMateStart = () => p1.Start;
            p2.GetMateComplete = () => p1.Complete;
            p2.GetMateRelease = () => p1.Release;
        }

        public bool InterlockState { get; private set; }
        public bool InterlockConfirm { get; private set; }

        public bool IsLoadingStop { get; private set; }

        public string StopReason { get; private set; }


        public string ManualStopLossCode { get; private set; }
        public string ManualStopLossCodeText { get; private set; }



        #region < Singleton >
        private static readonly cSequenceProc mInstance = new cSequenceProc();
        public static cSequenceProc Instance { get { return mInstance; } }
        #endregion
        
        public cCTRComLink CtrCom { get; private set; }
        public bool IsCalibMode { get; set; }

        //public cDigitalControllerPDS LightCtrl { get; private set; }
        private readonly object mStartLock = new object();
        private eRunMode mRunMode = eRunMode.Manual;

        public cSeqCalibrationProcessing SeqCalibProcess;
        public cSeqInspImageProcessing SeqInspProcess;
        public cSeqGetImageProcessing SeqGetImage;
        public  CogToolBlock CogToolBlockCalib;
        public CogToolBlock CogToolBlockAlign;
        public ISequence[] SeqList
        {
            get
            {
                return mSeqList.ToArray();
            }
        }

        public eRunMode RunMode { get => mRunMode; }

        private eDryRunMode mIsDryRunMode = eDryRunMode.NormalMode;

        public eDryRunMode IsDryRunMode
        {
            get
            {
                return mIsDryRunMode;
            }
            set
            {
                if (mIsDryRunMode != value)
                {
                    mIsDryRunMode = value;

                    foreach (ISequence seq in mSeqList) seq.IsDryRunMode = mIsDryRunMode;
                }
            }
        }

        public bool UnuseBuzzer { get; internal set; }
        public bool bIsInitFinish { get; internal set; }

        #region < Constructors >
        public cSequenceProc()
        {

        }
        public void Dispose()
        {
            IsDisposed = true;
            foreach (ISequence seq in mSeqList) seq.Dispose();

        }

        #endregion

        #region < Events >
        //private void mSeqAutoRunMain_LogWriteEvent(object pData, string pLog)
        //{
        //    cLog.Instance.Write(eLogKind.STEP, pLog);
        //}
        #endregion

        public override bool Initialize()
        {
            // int port = cParameter.Instance.Get(cParams.eEquipment.SERVER_PORT);

            bIsInitFinish = false;
            IPEndPoint CtrAddr = cDBDeviceProc.Instance.GetIPAddress("CONTROL");
            CtrCom = new cCTRComLink(CommunicationConfig.IsVision);
            CtrCom.ChangeConnedtedEvent += CtrCom_ChangeConnedtedEvent;
            CtrCom.MessageReceiveEvent += CtrCom_MessageReceiveEvent;
            CtrCom.LogWriteEvent += CtrCom_LogWrittenEvent;
            CtrCom.ExceptionEvent += CtrCom_ExceptionEvent;
            CtrCom.SetAddress(CtrAddr.Address.ToString(), CtrAddr.Port);//"192.168.0.11"
            CtrCom.StartService();

            SeqCalibProcess = new cSeqCalibrationProcessing("CALIB");
            SeqGetImage     = new cSeqGetImageProcessing("GETIMAGE_CAM1");
            SeqInspProcess  = new cSeqInspImageProcessing("INSP");

            IPEndPoint lightAddr = cDBDeviceProc.Instance.GetIPAddress("LIGHT");
            if(lightAddr == null) lightAddr = new IPEndPoint(IPAddress.Parse("192.168.0.60"),1500);
            // for test
            var candidate = CogSerializer.LoadObjectFromFile("D://Run//VisionBase//Recipe//RCP_01_CALIBRATION.vpp") as CogToolBlock;
            if (candidate == null) throw new InvalidOperationException("VPP root must be CogToolBlock");
            if (candidate.Inputs["InputImage"] == null /*|| 
                candidate.Outputs["IsOK"] == null || 
                candidate.Outputs["Score"] == null || 
                candidate.Outputs["ErrorCode"] == null*/)
                throw new InvalidOperationException("Required ToolBlock terminals missing");
            CogToolBlockCalib = candidate;
            //
            SeqCalibProcess.SetToolBlock(CogToolBlockCalib);
            SeqInspProcess.SetToolBlock(CogToolBlockAlign);
            mSeqList.Add(SeqCalibProcess);
            mSeqList.Add(SeqGetImage);
            mSeqList.Add(SeqInspProcess);

            int currentRcpNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

            foreach (ISequence seq in Instance.SeqList)
            {
                seq.AlarmEvent += seq_AlarmEvent;
                seq.StepLogWriteEvent += Seq_StepLogWriteEvent;
            }

            ChangedRunStateEvent += CSequenceProc_ChangedRunStateEvent;

            cAlarmProc.Instance.BeforAlarmReleasedEvent += Instance_BeforAlarmReleasedEvent;

            foreach (eAxes axis in Enum.GetValues(typeof(eAxes)))
            {
                cMotion.Instance.GetAxis(axis).BeforeMoveEvent += Axis_BeforeMoveEvent; ;
            }

            LoadSelectedRecipe();
            base.Initialize();

            bIsInitFinish = true;
            foreach (ISequence seq in mSeqList) if (seq.RunMode == eRunMode.Always) seq.StartSequence();
            return true;
        }

        private void LightCtrl_ChangeConnedtedEvent(object sender, bool e)
        {
            //throw new NotImplementedException();
        }

        private void LightCtrl_ExceptionEvent(object pSender, Exception ex)
        {
            //throw new NotImplementedException();
        }

        private void LightCtrl_LogWrittenEvent(object pData, string pLog)
        {
            //throw new NotImplementedException();
        }

        private void CtrCom_ExceptionEvent(object pSender, Exception ex)
        {
            cLog.Instance.Write(ex);
        }

        private void CtrCom_LogWrittenEvent(object pSender, sLogMsg pMsg)
        {
            cLog.Instance.Write(eLogKind.CTR_COM, pMsg.Msg);
        }

        private void CtrCom_ChangeConnedtedEvent(object pSender, bool pIsConnected)
        {
            //AAA VISION_CONTROL_DISCONNETED
        }

        public bool GetDoorClosed()
        {
            return cIO.Instance.Get(eX.FRONT_SLIDE_DOOR_OPEN_CHECK) == false;
        }

        public void SetDoorAllOpen(bool pOn)
        {
            mIsAllDoorOpenRequest = pOn;
            cIO.Instance.Set(eY.FRONT_SLIDE_DOOR_OPEN, pOn);
        }

        public bool GetDoorOpenSolAnyOn()
        {
            return cIO.Instance.Get(eY.FRONT_SLIDE_DOOR_OPEN);
        }

        public bool GetDoorOpenSolAllOn()
        {
            return cIO.Instance.Get(eY.FRONT_SLIDE_DOOR_OPEN);
        }

        private void CSequenceProc_ChangedRunStateEvent(eRunState pOld, eRunState pNew)
        {
            if (RunMode == eRunMode.Home)
            {
                return;
            }

        }



        #region # LOG WRITE EVENT#
        private void Seq_StepLogWriteEvent(object pData, string pLog)
        {
            cLog.Instance.Write(eLogKind.STEP, pLog);
        }

        private void WriteAlignerExceptionLog(object pSender, Exception ex)
        {
            cLog.Instance.Write(eLogKind.EXCEPTION, ex);
        }


        #endregion

        private void seq_AlarmEvent(eAlarm pAlarm, string pTag, string pAlarmLog)
        {
            int idx = Convert.ToInt32(pAlarm);
            cAlarmProc.Instance.SetLocalAlarmOccur(pAlarm, pTag);
        }
        internal void LoadParameters()
        {
            foreach (ISequence seq in mSeqList)
            {
                _ = Task.Run(() => { seq.LoadParameters(); });
            }
        }
        public override void AutoRun()
        {
            try
            {
                foreach (ISequence seq in mSeqList) if (seq.RunMode == eRunMode.Always) seq.RunMethod();
            }
            catch (Exception ex)
            {
                cLog.Instance.Write(ex);
            }


            base.AutoRun();
        }
        public void SetSpeed(int pSpeed)
        {

        }

        public void OneCycleRun()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            foreach (ISequence seq in mSeqList) if (seq.RunMode == mRunMode) seq.RunMethod();
        }

        #region # START #
        public bool StartHome()
        {
            return true;
        }

        public void SetManualMode()
        {
            if (RunState != eRunState.Stop) return;
            foreach (ISequence seq in mSeqList) seq.Reset();
            mRunMode = eRunMode.Manual;
        }
        public bool Prepare()
        {



            if (cAlarmProc.Instance.IsLocalAlarm(eAlarmLevel.High))
            {
                cPopupMsgBox.Show("Release Alarm Clear");
                return false;
            }

            // return true; //!!!
            if (cGlobal.IsSimulator == false)
            {
                if (cMotion.Instance.EnableAll == false)
                {
                    cPopupMsgBox.Show("you have to Homing");
                    return false;
                }

                //if (cIO.Instance.Get(eX.INTERNAL_TEACH_MODE_KEY) == false) oKeyCnt++;
                //if (oKeyCnt > 0)
                //{
                //    cPopupMsgBox.Show("Remove the Inner Key");
                //    return false;
                //}

                bool doorCloed = GetDoorClosed();
                if (doorCloed == false)
                {
                    cPopupMsgBox.Show("Close The Door ");
                    return false;
                }

                bool doorOpenSol = GetDoorOpenSolAllOn() == false;
                if (doorOpenSol == false)
                {
                    cPopupMsgBox.Show("Lock The Door ");
                    return false;
                }

                if (cIO.Instance.Get(eX.AUTO_MODE_KEY) == false)// 240723 SKIP DOOR
                {
                    cPopupMsgBox.Show("Change the mode to Auto");
                    return false;
                }

                if (cMotion.Instance.EnableAll == false)
                {
                    cPopupMsgBox.Show("Need to Homing");
                    return false;
                }


                bool r1 = cIO.Instance.Get(eX.INTERNAL_AREA_SENSOR_01);
                bool r2 = cIO.Instance.Get(eX.INTERNAL_AREA_SENSOR_02);


                foreach (eAction action in Enum.GetValues(typeof(eAction))) cActionProc.Reset(action);



                //if (cDevice.TrayVision.mConnectionList.Count != 0)
                //{
                //    if (!cDevice.TrayVision.mConnectionList[0].IsConnected && IsDryRunMode != eDryRunMode.DryRunWithCarrier)
                //    {
                //        MessageBox.Show("TRAY VISION DISCONNECT!");
                //        return false;
                //        //cAlarmProc.Instance.SetLocalAlarmOccur(eAlarm.TRAY_VISION_DISCONNECT);
                //    }
                //}

            }
            return true;

        }
        public bool SetAutoMode()
        {
            if (RunState != eRunState.Stop) return false;

            lock (mStartLock)
            {
                if (Prepare() == false) return false;

                if (LoadSelectedRecipe() == false) return false;
                mRunMode = eRunMode.Auto;

                return true;
            }
        }

        public void StartSequence()
        {
            //if (Prepare() == false) return;

            //SeqHoming.ImmediateStop();
            //bool isRuning = mSeqList.Any(p => p.RunMode == eRunMode.Auto && p.RunState != eRunState.Stop);
            //if (isRuning) return;

            //RunState = eRunState.Runing;
            //foreach (ISequence seq in mSeqList) if (seq.RunMode == eRunMode.Auto) seq.StartSequence();
            //foreach (ISequence seq in mSeqList) if (seq.RunMode == eRunMode.Always) seq.StartSequence();
        }
        #endregion

        public void Stop()
        {
            if (RunState != eRunState.Stop)
            {
                RunState = eRunState.Stopping;
                foreach (ISequence seq in mSeqList) seq.RequestStop();
            }
        }

        public void StopLoading()
        {
            if (RunState != eRunState.Stop)
            {
                IsLoadingStop = true;

                Stop();
            }
        }

        public void Stop(string pReasonCode, string pReasonCodeText)
        {
            if (RunState != eRunState.Stop)
            {
                ManualStopLossCode = pReasonCode;
                ManualStopLossCodeText = pReasonCodeText;
                Stop();
            }
        }

        public void StopInterlock(string pReasonCodeText)
        {
            if (InterlockState == false)
            {
                InterlockConfirm = false;
                // StopReason = pReasonCodeText;

                InterlockState = true;
            }
            Stop();
        }

        public void InterlockRelease()
        {
            InterlockConfirm = true;
        }

        public void ImmediateStop()
        {

            RunState = eRunState.Stop;
            // SaveSelectedRecipe();
            foreach (ISequence seq in mSeqList) seq.ImmediateStop();

        }

        public void Reset()
        {
            RunState = eRunState.Stop;
            foreach (ISequence seq in mSeqList) seq.Reset();
        }

        public bool LoadSelectedRecipe()
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

            int strCurrentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

            if (strCurrentNumber == 0)
            {
                cPopupMsgBox.Show("You must select work recipe!");
                return false;
            }


            string rcpFilePath = $@"{cFilePaths.Recipe}\RCP_{strCurrentNumber:00}.xml";

            //string recipePath = string.Format(@"{0}\{1}.xml", cFilePaths.Recipe, selectedRecipeName);

            if (File.Exists(rcpFilePath))
            {
                cParameter.Instance.Load(rcpFilePath, groupKeys);
                cPosition.Instance.LoadPosition(cFilePaths.PositionFilePath);
                _ = Task.Run(() =>
                    {
                cGlobalEvents.SetRecipeSelectedEvent();
                });

                LoadParameters();
                //_ = Task.Run(() => { SeqInsp2D.LoadParameters();});
                //_ = Task.Run(() => { SeqInsp3D.LoadParameters(); });

                //int Speed = cParameter.Instance.Get(cParams.cRcp.eDefault.SERVO_SPEED);
                //int Speed2 = cParameter.Instance.Get(cParams.cRcp.eDefault.ROBOT_SPEED);
                //// foreach (ISequence seq in mSeqList) seq.StartSequence();
                return true;
            }
            else
            {
                cPopupMsgBox.Show("Recipe Load failed. Check The Recipe File");
                return false;
            }
        }

        public bool SaveSelectedRecipe()
        {
            string[] groupKeys = cDBParamsProc.Instance.GetRecipeGroupList();

            int currentNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);

            if (currentNumber == 0)
            {
                cPopupMsgBox.Show("You must select work recipe!");
                return false;
            }
            string recipePath = $@"{cFilePaths.Recipe}\RCP_{currentNumber:00}.xml";

            if (File.Exists(recipePath))
            {
                cParameter.Instance.Save(recipePath, groupKeys);
                return true;
            }
            else
            {
                cPopupMsgBox.Show("Recipe Save failed. Check The Recipe File");
                return false;
            }
        }

    }
    public class cImageInfo
    {
        public ICogImage Image;
        public string Camera;
        public string InnerID;
        public string CellID;
        public string Process;
        public string Result;
        public DateTime TimeStart;
        public DateTime TimeFinish;
        public string FileNameSrc;
        public string FileNameDst;
        public string LastErrorMessage;

    }
}
