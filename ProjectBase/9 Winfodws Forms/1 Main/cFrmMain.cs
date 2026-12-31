using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Alarm;

using Drv.Control;
using Drv.Log;
using Drv.Util;
using IO;
using MotionController;

using VisionBase.Properties;

namespace VisionBase
{
    public partial class cFrmMain : Drv.Control.cThemedForm
    {


        public enum eBottomMenu { Main, Recipe, Manual, Monitor, History, System }

        private bool mIsDoorOpen = false;
        private DateTime timeHasLogin;




        #region < Fields >
        private static cFrmBase mTopScreen = null;
        private readonly cFrmInitializer mInitializer;
        private readonly cFrmMainScreen mMain = new cFrmMainScreen() { Name = "Main" };
        private readonly cFrmRecipe mRecipe = new cFrmRecipe() { Name = "Recipe" };
        private readonly cFrmScreenMenuBase mManual = new cFrmScreenMenuBase() { Name = "Manual" };
        private readonly cFrmScreenMenuBase mMonitor = new cFrmScreenMenuBase() { Name = "Monitor" };
        private readonly cFrmScreenMenuBase mHistory = new cFrmScreenMenuBase() { Name = "History" };
        private readonly cFrmAlarm mAlarm = new cFrmAlarm() { Name = "Alarm" };
        private readonly cFrmScreenMenuBase mSystem = new cFrmScreenMenuBase() { Name = "System" };
        //private cPopupAlarm        mAlarm;
        private bool mFlashingBit = false;

        #endregion

        #region < Constructor >
        public cFrmMain(cFrmInitializer pInitializer)
        {
            InitializeComponent();
            mInitializer = pInitializer;
            ctrWatch.StartTick();

            //if(cGlobal.SystemConfig.DisplaySize == 2)
            //{
            //    MaximumSize = new Size(1920, 1080);
            //    Width = 1920;
            //    Height = 1080;
            //}


        }
        private void frmMain_Load(object sender, System.EventArgs e)
        {

            
            pnMainScreen.MaximumSize = pnMainScreen.Size;
            InitializeScreen();
            SetMainPage();

            
            pnTop.BackColor = cStyle.Menu;
            pnBottomMenu.BackColor = cStyle.Menu;


            Icon = Properties.Resources.ETS_INCARRIER;
            cAlarmProc.Instance.AlarmLogOccuredEvent += Instance_AlarmLogOccuredEvent;
            cAlarmProc.Instance.AlarmLogReleasedEvent += Instance_AlarmLogReleasedEvent;
            cAlarmProc.Instance.AlarmOccuredEvent += Instance_AlarmOccuredEvent;
            cAlarmProc.Instance.AlarmReleasedEvent += Instance_AlarmReleasedEvent;


            int currentRcpNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            lbRecipe.Text = cGlobal.GetRecipeName(currentRcpNumber);

            cGlobalEvents.RecipeSelectedEvent += cGlobalEvents_RecipeSelectedEvent;
            cGlobalEvents.LoginEvent += cGlobalEvents_LoginEvent;

            cGlobalEvents.ValidationFailEvent += Instance_ValidationFailEvent;
            //cIO.Instance.InputOnTimeoutEvent += Instance_InputOnTimeoutEvent;
            //cIO.Instance.InputOffTimeoutEvent += Instance_InputOffTimeoutEvent;

            cMotion.Instance.EventAlarm += Instance_EventAlarm;
            cMotion.Instance.BeforeMoveEvent += Instance_BeforeMoveEvent;

            foreach (Label menu in pnBottomMenu.Controls.OfType<cCtrShadowLabel>())
                cControlTheme.SetRole(menu, eControlThemeRole.Menu);
            lbEqName.ForeColor = cStyle.Text;
            lbVer.ForeColor = cStyle.Text;
            ctrWatch.ForeColor = cStyle.Text;
            lbLoginLevel.ForeColor = cStyle.Text;
            btnLogin.ForeColor = cStyle.Text;
            
            foreach (Label lb in panel1.Controls.OfType<Label>()) lb.ForeColor = cStyle.Text;

            picArrow.BackColor = cStyle.BackGround;

            InitUserArea();

            //InitJobToolBlock();
            //frmCamTeaching.SetJobEditor(g.CAM_PN1);

        }

        private void btnExit_Click(object sender, System.EventArgs e)
        {
            if (cSequenceProc.Instance.RunState != eRunState.Stop)
            {
                cPopupMsgBox.Show("It cannot be shut down during auto run.");
                return;
            }
            else
            {
                if (cPopupMsgBox.Show("Do You Want Exit Program?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MAIN\t btnExit_Click"));
                    mInitializer.StartCloseProcess();

                    //Close();
                }
            }
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Thread.Sleep(200);
            Application.DoEvents();


            //Application.ExitThread();
        }

        #endregion


        #region < Events  >

        private void Instance_ValidationFailEvent(string category, string id)
        {
           
        }

        private void Instance_BeforeMoveEvent(IAxis pSender, cMoveEventArg e)
        {
            return;
        }

        private void Instance_EventAlarm(IAxis sender, int pAlarmID, string pMsg)
        {
        }

        private void cGlobalEvents_LoginEvent(eAccessLevel pLevel)
        {
            lbLoginLevel.Text = string.Format("Login Level: {0}", pLevel);
        }

        private void cGlobalEvents_RecipeSelectedEvent()
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate ()
                { cGlobalEvents_RecipeSelectedEvent(); }));
            }
            int n = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            lbRecipe.Text = cGlobal.GetRecipeName(n);
        }


        private void Instance_AlarmLogOccuredEvent(object pData, string pLog)
        {



        }
        private void Instance_AlarmLogReleasedEvent(object pData, string pLog)
        {
            // cLog.Instance.Write(eLogKind.ALARM, pLog);
        }

        private void Instance_AlarmOccuredEvent(eAlarm pAlarm, string pTag, string pLogText)
        {

            if (cSequenceProc.Instance.RunMode == eRunMode.Auto && cSequenceProc.Instance.RunState == eRunState.Runing)
            {
                cLog.Instance.Write(eLogKind.ALARM, pLogText);
                if (cAlarmProc.Instance.IsLocalAlarm(eAlarmLevel.High))
                {
                   // cSequenceProc.Instance.Stop();
                    if (InvokeRequired) Invoke(new MethodInvoker(delegate () { BtnBottomMenu_Click(btnAlarm, null); }));
                    else BtnBottomMenu_Click(btnAlarm, null);
                }
            }

            if (cSequenceProc.Instance.RunMode == eRunMode.Manual && (cAlarmProc.Instance.IsLocalAlarm(eAlarmLevel.High) || cAlarmProc.Instance.IsLocalAlarm(eAlarmLevel.Low)))
            {

            }

            cSequenceProc.Instance.UnuseBuzzer = false;


        }
        private void Instance_AlarmReleasedEvent(eAlarm pAlarm, string pTag, string pLogText)
        {

        }


        #endregion

        #region < Events >

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (cPopupLogin login = new cPopupLogin())
            {
                login.ShowDialog();

                if (login.LoginLevel != eAccessLevel.None)
                {
                    cGlobal.LoginLevel = login.LoginLevel;
                    cGlobalEvents.SetLoginEvent(cGlobal.LoginLevel);
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MAIN\t btnLogin_Click\t {0}", cGlobal.LoginLevel.ToString()));
                }
            }
        }

        private void pnMainScreen_ControlAdded(object sender, ControlEventArgs e)
        {
            pnMainScreen.SuspendLayout();
            mTopScreen = e.Control as cFrmBase;
            mTopScreen.Show();
            mTopScreen.BringToFront();
            mTopScreen.WindowState = FormWindowState.Maximized;
            pnMainScreen.ResumeLayout();
        }

        private void lbEqName_AutoSizeChanged(object sender, EventArgs e)
        {
            lbVer.Text = cVersion.Ver;
            lbVer.Left = lbEqName.Right;
        }

        private void BtnBottomMenu_Click(object sender, EventArgs e)
        {
            Label lb = sender as Label;
            if (lb == null) return;

            foreach (Label ctr in pnBottomMenu.Controls.OfType<cCtrShadowLabel>())
            {
                Font f = ctr.Font;
                cControlTheme.SetRole(ctr, eControlThemeRole.Menu);
                cControlTheme.SetSelected(ctr, sender.Equals(ctr));

                if (sender.Equals(ctr))                                                                                                     //클릭한 버튼의 모양을 변경
                {
                    MoveArrowPoint(ctr);
                    ctr.Font = new Font(f.Name, 18, FontStyle.Bold);
                    ctr.ForeColor = cStyle.Accent;
                    IconTint.Apply(ctr, cStyle.Accent);
                }
                else                                                                                                                        //클릭 하지 않은 버튼의 모양을 변경
                {
                    ctr.Font = new Font(f.Name, 15, FontStyle.Regular);
                    ctr.ForeColor = cStyle.Text;
                    IconTint.Apply(ctr, cStyle.Text);
                }
            }

            if (sender.Equals(btnMain) && mTopScreen.Name != "Main")
                ChangeScreen("Main");
            else if (sender.Equals(btnRecipe) && mTopScreen.Name != "Recipe")
                ChangeScreen("Recipe");
            else if (sender.Equals(btnManual) && mTopScreen.Name != "Manual")
                ChangeScreen("Manual");
            else if (sender.Equals(btnMonitor) && mTopScreen.Name != "Monitor")
                ChangeScreen("Monitor");
            else if (sender.Equals(btnHistory) && mTopScreen.Name != "History")
                ChangeScreen("History");
            else if (sender.Equals(btnAlarm) && mTopScreen.Name != "Alarm")
                ChangeScreen("Alarm");
            else if (sender.Equals(btnSystem) && mTopScreen.Name != "System")
            {
                picArrow.Visible = false;
                ChangeScreen("System");
            }

            pnBottomMenu.BringToFront();
        }

        protected override void OnThemeChanged(cControlPalette palette)
        {
            base.OnThemeChanged(palette);
            foreach (cCtrShadowLabel menu in pnBottomMenu.Controls.OfType<cCtrShadowLabel>())
                IconTint.Apply(menu, menu.ForeColor);
        }

        private void btnShowAlarm_Click(object sender, EventArgs e)
        {
            mAlarm.Show();
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MAIN\t btnShowAlarm_Click"));
        }
        #endregion

        #region # UI #

        private void MoveArrowPoint(Control ctr)
        {
            int ctrCenter = ctr.Left + ctr.Width / 2;
            picArrow.BackColor = cStyle.BackGround;
            picArrow.Visible = true;
            picArrow.Location = new Point(ctrCenter - picArrow.Width / 2, -1);
            picArrow.BringToFront();

        }

        public void ChangeMainScreen()
        {
            BtnBottomMenu_Click(btnMain, new EventArgs());
        }
        public void ChangeScreen(string pScreenName)
        {
            var next = pnMainScreen.Controls
            .OfType<cFrmBase>()
            .FirstOrDefault(form => form.Name == pScreenName);

            if (next == null || next.IsDisposed)
                return;

            if (next.AccessLevel > cGlobal.LoginLevel)
                return;

            if (ReferenceEquals(mTopScreen, next) && next.Visible)
                return;

            cLog.Instance.Write(
                eLogKind.OPERATION,
                string.Format("CHANGE\t SCREEN\t {0}", pScreenName));

            pnMainScreen.SuspendLayout();

            try
            {
                // 다음 화면을 앞으로 가져온 후 이전 화면을 숨깁니다.
                foreach (cFrmBase form in pnMainScreen.Controls.OfType<cFrmBase>())
                {
                    if (!ReferenceEquals(form, next) && form.Visible)
                        form.Visible = false;
                }

                if (next.WindowState != FormWindowState.Maximized)
                    next.WindowState = FormWindowState.Maximized;

                // 이전 화면을 유지한 상태에서 다음 화면을 표시합니다.
                next.Visible = true;

                if (pnMainScreen.Visible && !next.Visible)
                    return;

                next.BringToFront();
                mTopScreen = next;


            }
            finally
            {
                pnMainScreen.ResumeLayout(true);
            }

            // cLog.Instance.Write(eLogKind.OPERATION, string.Format("CHANGE\t SCREEN\t {0}", pScreenName));
            // foreach (cFrmBase form in pnMainScreen.Controls.OfType<cFrmBase>())
            // {
            //     if (form.Name != pScreenName)
            //     {
            //         form.Visible = false;
            //         form.ResumeLayout();
            //     }
            // }
            //// Refresh();
            // foreach (cFrmBase form in pnMainScreen.Controls.OfType<cFrmBase>())
            // {
            //     if (form.Name == pScreenName)
            //     {
            //         //form.SuspendLayout();
            //         form.Visible = true;
            //         form.Show();
            //         mTopScreen = form;
            //         mTopScreen.WindowState = FormWindowState.Maximized;
            //         // form.ResumeLayout();
            //     }
            //     else
            //     {
            //         // form.Visible = false;
            //     }
            //   //  Application.DoEvents();
            // }

        }

        public void SetMainPage()
        {
            BtnBottomMenu_Click(btnMain, null);
        }
        #endregion

        private void InitializeScreen()
        {

            pnMainScreen.Controls.Add(mMain);
            pnMainScreen.Controls.Add(mRecipe);
            pnMainScreen.Controls.Add(mManual);
            pnMainScreen.Controls.Add(mMonitor);
            pnMainScreen.Controls.Add(mHistory);
            pnMainScreen.Controls.Add(mAlarm);
            pnMainScreen.Controls.Add(mSystem);

            mRecipe.AddScreen("Parameter", new cFrmRecipeParameters(), eAccessLevel.Engineer);
            //mRecipe.AddScreen("Model\r\nTray", new cFrmRecipeVisionTray(), eAccessLevel.Engineer);
            mRecipe.AddScreen("Model\r\nVision", new cFrmRecipeVisionCalibration(), eAccessLevel.Engineer);
            //mRecipe.AddScreen("Model\r\nVision3D", new cFrmRecipeVision3D(), eAccessLevel.Engineer);
            // mRecipe.AddScreen("Position\r\nOffset", new cFrmRecipeOffset(), eAccessLevel.Engineer);
            //  mRecipe.AddScreen("Align", new cFrmCamTeaching(), eAccessLevel.Engineer);

            //mManual .AddScreen("Interlock"                              , new frmScreenBase());
            {
                // mManual.AddScreen("I/O", new cFrmSignalViwe(eIOBoard.CCLINK), eAccessLevel.Operator);
                // mManual.AddScreen("Robot", new cFrmRobotSignalViwe(eIOBoard.CCLINK), eAccessLevel.Operator);
                //var manMotor = mManual.AddScreen("Motion", new cFrmScreenMenuBase(true)) as cFrmScreenMenuBase;
                //{
                //   // manMotor.AddScreen("Axes", new cFrmManualAxes(), eAccessLevel.Operator);
                //    manMotor.AddScreen("Action", new cFrmSignalAction(), eAccessLevel.Operator);

                //}
                mManual.AddScreen("Vision\r\nCAM", new cFrmManualCamCom(), eAccessLevel.Maker);
                mManual.AddScreen("Vision\r\nSDC", new cFrmManualSdcCom(), eAccessLevel.Maker);
                mManual.AddScreen("Sequence", new cFrmManualSequence(), eAccessLevel.Maker);
            }

            // var manDevice = mManual.AddScreen("Device"                  , new frmScreenMenuBase(true)) as frmScreenMenuBase;
            {

            }

            {
                //mMonitor.AddScreen("ECM", new cFrmEcm(), eAccessLevel.Operator);
                //mMonitor.AddScreen("FDC", new cFrmFdc(), eAccessLevel.Operator);
                //mMonitor.AddScreen("MFC", new cFrmTestMfc(), eAccessLevel.Operator);
            }

            //mHistory.AddScreen("Alarm", new cFrmHistoryAlarm(), eAccessLevel.Operator);
            mHistory.AddScreen("INSP", new cFrmHistoryInsp(), eAccessLevel.Operator);
            mHistory.AddScreen("STEP\r\nTimeline", new cFrmHistoryStepTimeline(), eAccessLevel.Operator);
            //mHistory.AddScreen("Host\r\nMessage", new cFrmHostMessage(), eAccessLevel.Operator);

            //mHistory.AddScreen("Opcall", new cFrmHostMessage());
            //mHistory.AddScreen("Terminal", new cFrmHostMessage());

            {

            }
            //mHistory.AddScreen("Runtime"                                , new frmScreenBase());
            {
                var sysOption = mSystem.AddScreen("Option", new cFrmScreenMenuBase(true), eAccessLevel.Engineer) as cFrmScreenMenuBase;
                {
                    cFrmParameterSetBase eqParameterSetBase = new cFrmParameterSetBase(cFilePaths.ConfigFilePathEQ, "EQUIPMENT");
                    eqParameterSetBase.AutoScroll = true;
                    eqParameterSetBase.ValueChangedEvent += EqParameterSetBase_ValueChangedEvent;
                    sysOption.AddScreen("System", new cFrmParameterSetBase(cFilePaths.ConfigFilePathSystem, "SYSTEM"), eAccessLevel.Master);
                    sysOption.AddScreen("Equipment", eqParameterSetBase, eAccessLevel.Master);

                    sysOption.AddScreen("System\r\nParameter", new cFrmParameterEdit(cFrmParameterEdit.eKindParam.SYSTEM), eAccessLevel.Maker);
                    sysOption.AddScreen("Equipment\r\nParameter", new cFrmParameterEdit(cFrmParameterEdit.eKindParam.EQUIPMENT), eAccessLevel.Maker);
                }

                var sysParam = mSystem.AddScreen("Equipment", new cFrmScreenMenuBase(true), eAccessLevel.Master) as cFrmScreenMenuBase;
                {
                    //sysParam.AddScreen("Alarm", new cFrmSysConfigEquipmentAlarm(), eAccessLevel.Master);
                    sysParam.AddScreen("Network\r\nDevice", new cFrmSysConfigEquipmentNetworkDevice(), eAccessLevel.Master);
                    //sysParam.AddScreen("Position", new cFrmSysConfigEquipmentPosition(), eAccessLevel.Maker);
                    sysParam.AddScreen("Recipe\r\nParameter", new cFrmParameterEdit(cFrmParameterEdit.eKindParam.RECIPE), eAccessLevel.Maker);
                }

                //var sysMotor = mSystem.AddScreen("Motor", new cFrmScreenMenuBase(true), eAccessLevel.Maker) as cFrmScreenMenuBase;
                //{
                //    sysMotor.AddScreen("Controller\r\nSetting", new cFrmSysConfigMotorSetting(), eAccessLevel.Maker);
                //    sysMotor.AddScreen("Axis List", new cFrmSysConfigMotorAxes(), eAccessLevel.Maker);
                //    sysMotor.AddScreen("Speed", new cFrmSysConfigMotorAxesSpeed(), eAccessLevel.Maker);
                //    sysMotor.AddScreen("Limit", new cFrmSysConfigMotorAxesLimit(), eAccessLevel.Maker);
                //    sysMotor.AddScreen("Home", new cFrmSysConfigMotorAxesHome(), eAccessLevel.Maker);
                //}

                //var sysConfig = mSystem.AddScreen("I/O", new cFrmScreenMenuBase(true), eAccessLevel.Maker) as cFrmScreenMenuBase;
                //{
                //    sysConfig.AddScreen("Board\r\nSetting", new cFrmSysConfigSignalSetting(), eAccessLevel.Maker);
                //    sysConfig.AddScreen("Input", new cFrmSysConfigSignalList(true, true), eAccessLevel.Maker);
                //    sysConfig.AddScreen("Output", new cFrmSysConfigSignalList(false, true), eAccessLevel.Maker);
                //    sysConfig.AddScreen("Input WB", new cFrmSysConfigSignalList(true, false), eAccessLevel.Maker);
                //    sysConfig.AddScreen("Output WB", new cFrmSysConfigSignalList(false, false), eAccessLevel.Maker);
                //    //sysConfig.AddScreen("V Input\r\nLogical"                , new cFrmSysConfigSignalVirtual(true)           , eAccessLevel.Maker);
                //    //sysConfig.AddScreen("V Output\r\nLogical"               , new cFrmSysConfigSignalVirtual(false)          , eAccessLevel.Maker);
                //    //sysConfig.AddScreen("V Output\r\nAction"                , new cFrmSysConfigSignalVirtualOutAciton()      , eAccessLevel.Maker);
                //}

                //mSystem.AddScreen("I/O\r\nAction", new cFrmSignalActionSetting(eIOBoard.CCLINK), eAccessLevel.Maker);
            }
            //sysConfig.GetAllScreen()[0].IsAlarm = true;



            lbVer.Text = cVersion.Ver;

            //using(Drv.Control.Setting.frmSetString setBool = new Drv.Control.Setting.frmSetString("ABCD"))
            //{
            //    setBool.ShowDialog();
            //}

            if (cUser32.IsDebuggerPresent())
            {
                cGlobal.LoginLevel = eAccessLevel.Maker;
                cGlobalEvents.SetLoginEvent(cGlobal.LoginLevel);
            }
        }

        private void EqParameterSetBase_ValueChangedEvent(object sender, Control e)
        {
            //bool useOnline = cParamScreenMaker.GetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ONLINE.ToString());
            //bool byPassMode = cParamScreenMaker.GetValue(e, "EQUIPMENT", cParams.eEquipment.USE_BY_PASS_MODE.ToString());
            //bool lotateMode = cParamScreenMaker.GetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE.ToString());
            //bool lotateModeOneCycle = cParamScreenMaker.GetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_ONECYCLE.ToString());
            //bool lotateModeWithMcr = cParamScreenMaker.GetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_WITH_MCR.ToString());
            //bool lotateModeWithZoneZ = cParamScreenMaker.GetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_WITH_ZONE_A.ToString());

            //if (useOnline == true && byPassMode == true) cParamScreenMaker.SetValue(e, "EQUIPMENT", cParams.eEquipment.USE_BY_PASS_MODE.ToString(), false);
            //if (useOnline == true && lotateMode == true) cParamScreenMaker.SetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE.ToString(), false);
            //if (lotateMode == false && lotateModeOneCycle == true) cParamScreenMaker.SetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_ONECYCLE.ToString(), false);
            //if (lotateMode == false && lotateModeWithMcr == true) cParamScreenMaker.SetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_WITH_MCR.ToString(), false);
            //if (lotateMode == false && lotateModeWithZoneZ == true) cParamScreenMaker.SetValue(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_WITH_ZONE_A.ToString(), false);

            //cParamScreenMaker.SetEnable(e, "EQUIPMENT", cParams.eEquipment.USE_BY_PASS_MODE.ToString(), useOnline == false);
            //cParamScreenMaker.SetEnable(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE.ToString(), useOnline == false);
            //cParamScreenMaker.SetEnable(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_ONECYCLE.ToString(), lotateMode);
            //cParamScreenMaker.SetEnable(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_WITH_MCR.ToString(), lotateMode);
            //cParamScreenMaker.SetEnable(e, "EQUIPMENT", cParams.eEquipment.USE_ROTATE_TEST_MODE_WITH_ZONE_A.ToString(), lotateMode);


        }

        private void InitUserArea()
        {


        }


        private void timerMonitoring_Tick(object sender, EventArgs e)
        {

            lbCtrComState.Image = cSequenceProc.Instance.CtrCom.IsConnected ? Resources._Green15 : Resources._Gray15;
            //lbVisionComState.Image = cSequenceProc.Instance.SdcCom.IsConnected ? Resources._Green15 : Resources._Gray15;
            //lbCamComState.Image = cSequenceProc.Instance.CamCom.IsConnected ? Resources._Green15 : Resources._Gray15;
            //lbBackLight.Image = cSequenceProc.Instance.LightCtrl.IsConnected ? Resources._Green15 : Resources._Gray15;


            //lbVisionState.Image = cDevice.Vision.IsConnected ? Resources._Green15 : Resources._Gray15;
            //ISignalBoard net = cIO.Instance[eIOBoard.Net];
            //lbDeviceNetState.Image = net.IsAlarm ? Resources._Red15 : net.IsInitialized ? Resources._Green15 : Resources._Gray15;

            //ISignalBoard ccLink = cIO.Instance[eIOBoard.CCLINK];
            //lbCcLinkState.Image = ccLink.IsAlarm ? Resources._Red15 : ccLink.IsInitialized ? Resources._Green15 : Resources._Gray15;

            //lbAccuraConnectedGPS.Image = cDevice.Accura.IsConnected("GPS") ? Resources._Green15 : Resources._Gray15;

            //lbStateMcr.Image = cDevice.Mcr.IsConnected("MAIN") ? Resources._Green15 : Resources._Gray15;

            //lbT5MtpStatus.Image = cDevice.SignalHostMtp.IsConnected ? Resources._Green15 : Resources._Gray15;
            //lbT5UpcStatus.Image = cDevice.SignalHostUpc.IsConnected ? Resources._Green15 : Resources._Gray15;

            //lbStateTemp1.Image = cDevice.Temp.IsConnected(0) ? Resources._Green15 : Resources._Gray15;
            //lbStateTemp2.Image = cDevice.Temp.IsConnected(1) ? Resources._Green15 : Resources._Gray15;
            //lbStateTemp3.Image = cDevice.Temp.IsConnected(2) ? Resources._Green15 : Resources._Gray15;
            //lbStateTemp4.Image = cDevice.Temp.IsConnected(3) ? Resources._Green15 : Resources._Gray15;

            //lbStateFan1.Image = cDevice.Fan.IsConnected(0) ? Resources._Green15 : Resources._Gray15;
            //lbStateFan2.Image = cDevice.Fan.IsConnected(1) ? Resources._Green15 : Resources._Gray15;
            //lbStateFan3.Image = cDevice.Fan.IsConnected(2) ? Resources._Green15 : Resources._Gray15;
            //lbStateFan4.Image = cDevice.Fan.IsConnected(3) ? Resources._Green15 : Resources._Gray15;

            //lbStateKeyenceSensor.Image = cDevice.KeyenceSensor.IsConnected(0) ? Resources._Green15 : Resources._Gray15;


            if (cAlarmProc.Instance.IsLocalAlarm())
            {
                btnAlarm.ForeColor = Color.DarkRed;
                btnAlarm.Image = mFlashingBit ? Properties.Resources.Alarm_Red : Properties.Resources.AlarmW;
            }
            else
            {
                btnAlarm.ForeColor = Color.White;
                btnAlarm.Image = Properties.Resources.AlarmW;
            }


            btnBuzzerOFF.Image = cSequenceProc.Instance.UnuseBuzzer ? Resources.Melody_off : Resources.Melody_On;


           
            mFlashingBit = !mFlashingBit;

            lbSystemAlarm.Visible = mSystem.IsAlarm;

            try
            {
                bool useAutoBackup = cParameter.Instance.Get(cParams.eSystem.USE_AUTO_BACKUP);
                if (useAutoBackup)
                {
                    string autuBackupPath = cParameter.Instance.Get(cParams.eSystem.BACKUP_STORAGE_PATH);

                    if (Directory.Exists(autuBackupPath) == false) Directory.CreateDirectory(autuBackupPath);


                    string filePath = $@"{autuBackupPath}\MTP_RunBackup_{DateTime.Now:yyMMdd}.zip";

                    if (File.Exists(filePath) == false)
                    {
                        string tempFolder = $@"{autuBackupPath}\temp";

                        if (Directory.Exists(tempFolder)) { Directory.Delete(tempFolder, true); }
                        if (Directory.Exists(tempFolder) == false) Directory.CreateDirectory(autuBackupPath);

                        CopyBackupDirectory(cFilePaths.AssemblyLocation, tempFolder);
                        ZipFile.CreateFromDirectory(tempFolder, filePath);
                        if (Directory.Exists(tempFolder)) { Directory.Delete(tempFolder, true); }
                        int storageDay = cParameter.Instance.Get(cParams.eSystem.BACKUP_STORAGE_DAYS);
                        cLog.DeleteOldFile(autuBackupPath, storageDay);
                    }

                }


                if (cGlobal.LoginLevel != eAccessLevel.Operator && cGlobal.LoginLevel != eAccessLevel.None && !cUser32.IsDebuggerPresent())
                {
                    Application.DoEvents();
                    int downState = cUser32.GetAsyncKeyState(0x01);
                    if (downState != 0)
                    {
                        timeHasLogin = DateTime.Now;
                    }
                    else if ((DateTime.Now - timeHasLogin).TotalSeconds > 600)
                    {
                        cGlobal.LoginLevel = eAccessLevel.Operator;
                        cGlobalEvents.SetLoginEvent(cGlobal.LoginLevel);
                    }
                }
            }
            catch (Exception ex)
            {
                cLog.Instance.Write(ex);
            }
        }

        public static void CopyBackupDirectory(string sourceFolder, string destFolder)
        {
            if (!Directory.Exists(destFolder))
                Directory.CreateDirectory(destFolder);

            string[] files = Directory.GetFiles(sourceFolder);
            string[] folders = Directory.GetDirectories(sourceFolder);

            foreach (string file in files)
            {
                string name = Path.GetFileName(file);
                string dest = Path.Combine(destFolder, name);
                File.Copy(file, dest);
            }

            foreach (string folder in folders)
            {
                if (folder.ToUpper().EndsWith("LOG")) continue;

                string name = Path.GetFileName(folder);
                string dest = Path.Combine(destFolder, name);
                CopyBackupDirectory(folder, dest);
            }
        }

        private void lbMessage_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (e.Clicks > 1)
            {
                WindowState = FormWindowState.Maximized;
            }
            else
            {

                cUser32.ReleaseCapture();

                cUser32.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void btnBuzzerOFF_Click(object sender, EventArgs e)
        {
            cSequenceProc.Instance.UnuseBuzzer = !cSequenceProc.Instance.UnuseBuzzer;
            cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t MAIN\t btnBuzzerOFF_Click"));
        }

        private void lbOnline_Click(object sender, EventArgs e)
        {

        }

        private void picArrow_Click(object sender, EventArgs e)
        {


        }
    }
}
