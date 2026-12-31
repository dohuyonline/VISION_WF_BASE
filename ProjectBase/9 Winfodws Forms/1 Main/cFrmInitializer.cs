using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Alarm;
using DBProc;
using DBProc.SysConfig;
using Drv.Log;
using Drv.Util;
using IO;
using Motion.UserDefine;
using MotionController;
using VisionBase.Database;



namespace VisionBase
{
    public partial class cFrmInitializer :Form
    {
        [Flags]
        public enum eStartProcess
        {
            OpenStart = 0x01 << 0,
            LoadingSystemConfig = 0x01 << 1,
            InitializeLog = 0x01 << 2,
           // InitializeSignal = 0x01 << 3,
           // InitializeAction = 0x01 << 4,
           // InitializeDevice = 0x01 << 3,
            //InitializeAlarm = 0x01 << 4,
            InitializeSequence = 0x01 << 3,

            OpenComplete = 0x01 << 15,

        }

        [Flags]
        public enum eCloseProcess
        {
            CloseStart = 0x0001 << 0,
            DisposeSystemConfig = 0x0001 << 1,
            DisposeSignal = 0x0001 << 2,
            DisposeDevice = 0x0001 << 3,
            DisposeLog = 0x0001 << 4,
            CloseEnd = 0x0001 << 15,
        }

        public enum eProcessCommand
        {
            None,
            Open,
            Close,
            ReOpen
        }

        public static string ProgressMsg = "";

        #region < Fields >
        private eProcessCommand mProcessCommand = eProcessCommand.None;

        private cFrmMain mMainForm;

        private Enum mStartProcess;

        private int mProcessListCount = 0;
        #endregion

        #region < Properties >
        private long CompleteProcess { get; set; }
        private Enum NowProcess { get; set; }

        #endregion

        #region < Constructors >
        public cFrmInitializer()
        {
            InitializeComponent();

            StartOpenProcess();

            System.Threading.Thread thread = new System.Threading.Thread(Process);
            thread.SetApartmentState(System.Threading.ApartmentState.STA);
            thread.IsBackground = true;
            thread.Name = "StartOpenProcess";
            thread.Start();
        }
        #endregion

        #region < Event Methods >
        private void frmInitializer_Load(object sender, EventArgs e)
        {

        }

        public void UpdateProgressMsg(string pMsg)
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate ()
                { lbProgress.Text = pMsg; }));
            }
            else
            {
                lbProgress.Text = pMsg;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (Visible == false)
            {
                timer1.Stop();
                return;
            }

            if (mStartProcess == null) return;
            if (NowProcess == null) return;

            long completeState = CompleteProcess;

            Array processList = mStartProcess.GetType() == typeof(eStartProcess) ? Enum.GetValues(typeof(eStartProcess)) : Enum.GetValues(typeof(eCloseProcess));
            //int nProcessListCount                = processList.Length;
            int nCompleteCount = 0;
            long nowProcessIdx = Convert.ToInt64(NowProcess);


            foreach (Enum checkProcess in processList)
            {
                long processIdx = Convert.ToInt64(checkProcess);
                Control ctr = pnLoadingList.Controls[checkProcess.ToString()];

                if (ctr != null)
                {
                    if (Convert.ToBoolean(completeState & processIdx))
                    {
                        ctr.ForeColor = Color.Green;
                        nCompleteCount++;
                    }
                    else
                    {
                        if (processIdx < nowProcessIdx)
                        {
                            ctr.ForeColor = Color.Red;
                        }
                        else if (Convert.ToBoolean(nowProcessIdx & processIdx))
                        {
                            ctr.ForeColor = Color.SteelBlue;
                        }
                    }
                }
            }
            lbCount.Text = string.Format("{0}/{1}", nCompleteCount, mProcessListCount);
        }
        #endregion

        #region < Methods >

        private void Process()
        {
            while (true)
            {
                System.Threading.Thread.Sleep(100);

                try
                {
                    switch (mProcessCommand)
                    {
                        case eProcessCommand.Open:
                            mProcessCommand = eProcessCommand.None;
                            mStartProcess = eStartProcess.OpenStart;
                            InitLoadingListLabel();
                            SetVisibleOn();
                            LoadProcess();
                            MainOpen();
                            break;

                        case eProcessCommand.Close:
                            mProcessCommand = eProcessCommand.None;
                            mStartProcess = eCloseProcess.CloseStart;
                            InitLoadingListLabel();
                            SetVisibleOn();
                            CloseProcess();
                            MainClose();
                            System.Threading.Thread.Sleep(100);
                            Invoke(new MethodInvoker(delegate () { Close(); }));
                            // Application.Exit();
                            return;

                        case eProcessCommand.ReOpen:
                            mProcessCommand = eProcessCommand.None;
                            SetVisibleOn();
                            MainClose();
                            mStartProcess = eCloseProcess.CloseStart;
                            InitLoadingListLabel();
                            CloseProcess();
                            mStartProcess = eStartProcess.OpenStart;
                            InitLoadingListLabel();
                            LoadProcess();
                            MainOpen();

                            break;

                        default:
                            if (mMainForm.IsDisposed)
                            {
                                StartOpenProcess();
                            }

                            break;
                    }
                }
                catch (Exception ex)
                {
                    // StartCloseProcess();

                    cPopupMsgBox.Show(ex.Message + ex.StackTrace);
                }
            }

        }

        private void InitLoadingListLabel()
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate ()
                {
                    InitLoadingListLabel();
                }));
                return;
            }

            int nY = 0;
            mProcessListCount = 0;

            pnLoadingList.Controls.Clear();

            Array processList = mStartProcess.GetType() == typeof(eStartProcess) ? Enum.GetValues(typeof(eStartProcess)) : Enum.GetValues(typeof(eCloseProcess));

            foreach (var e in processList)
            {

                int nX = 10;

                Label lb = new Label()
                {
                    Name = e.ToString(),
                    AutoSize = true,
                    Location = new Point(nX, nY),
                    ForeColor = Color.Silver,
                    Text = e.ToString()
                };

                pnLoadingList.Controls.Add(lb);
                nY += lb.Height + 5;
                mProcessListCount++;
            }

            pnLoadingList.Height = nY;
            Height = pnLoadingList.Bottom + 20;

            lbCount.Text = string.Format("{0}/{1}", 0, mProcessListCount);
        }

        private void SetVisibleOn()
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate ()
                {
                    SetVisibleOn();
                }));
                return;
            }
            else
            {
                Visible = true;
                timer1.Start();
            }
        }

        private void MainOpen()
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate () { Visible = false; }));
            }
            else
            {
                Visible = false;
            }


            using (mMainForm = new cFrmMain(this))
            {
                try
                {
                    mMainForm.ShowDialog();
                }
                catch (Exception ex)
                {
                    cPopupMsgBox.Show(ex.Message + ex.StackTrace);
                }
            }

        }

        private void MainClose()
        {
            if (mMainForm == null || mMainForm.IsDisposed) return;

            if (mMainForm.InvokeRequired)
            {
                mMainForm.Invoke(new MethodInvoker(delegate ()
                {
                    mMainForm.Close();
                    mMainForm.Dispose();
                    return;
                }));
            }
            else
            {
                mMainForm.Close();
                mMainForm.Dispose();
            }
        }

        public void StartOpenProcess()
        {
            if (Visible == true) return;
            CompleteProcess = 0;
            mProcessCommand = eProcessCommand.Open;
        }

        public void StartCloseProcess()
        {
            if (Visible == true) return;
            CompleteProcess = 0;
            MainClose();
            //  label1.Invoke(new Action(() =>{ label1.Text = "Closing System";}));
            mProcessCommand = eProcessCommand.Close;
            //MainClose();
            //System.Threading.Thread thread = new System.Threading.Thread(Process);
            //thread.SetApartmentState(System.Threading.ApartmentState.STA);
            //thread.IsBackground = true;
            //thread.Name = "StartCloseProcess";
            //thread.Start();
        }

        public void StartReOpenProcess()
        {
            if (Visible == true) return;
            CompleteProcess = 0;
            MainClose();
            mProcessCommand = eProcessCommand.ReOpen;
        }

        #region # Loading #
        private void LoadProcess()
        {
            

            foreach (eStartProcess e in Enum.GetValues(typeof(eStartProcess)))
            {
                System.Threading.Thread.Sleep(100);
                NowProcess = e;
                bool complete = false;
                switch (e)
                {
                    case eStartProcess.OpenStart: complete = true; break;
                    case eStartProcess.LoadingSystemConfig: complete = LoadingSystemConfig(); break;
                    case eStartProcess.InitializeLog: complete = InitializeLog(); break;
                    //case eStartProcess.InitializeSignal: complete = cIO.InitializeSignal(cGlobal.IsSimulator); break;
                    //case eStartProcess.InitializeAction: complete = cActionProc.Initialize(); break;
                    //case eStartProcess.InitializeDevice: complete = true; break;
                   // case eStartProcess.InitializeAlarm: complete = cAlarmProc.Instance.Initialize(); break;
                    case eStartProcess.InitializeSequence:
                        UpdateProgressMsg("Sequence Initialize");
                        complete = cSequenceProc.Instance.Initialize();

                        break;

                    case eStartProcess.OpenComplete: complete = true; break;
                }


                if (complete) CompleteProcess |= cEnumConvertor.ToLong(e);
                else
                {
                    if (cPopupMsgBox.Show("계속 진행 하시겠습니까?", "", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.No)
                    {
                        Invoke(new MethodInvoker(delegate () { Close(); }));
                    }
                }




            }
        }

        private bool LoadingSystemConfig()
        {
            try
            {
                string assemblyName = Assembly.GetExecutingAssembly().GetName().Name;
                DriveInfo[] drive = DriveInfo.GetDrives();

                if (drive.Any(p => p.RootDirectory.FullName == @"D:\"))
                {
                    cFilePaths.SetAssemblyLocation(String.Format(@"D:\Run\{0}", assemblyName));
                }
                else
                {
                    cFilePaths.SetAssemblyLocation(String.Format(@"{0}{1}", drive[0].RootDirectory.FullName, assemblyName));
                }

                string dbFilePath = cFilePaths.SysConfigFilePath;

                //cSQLiteQueryProc.CreateDefaultTest(@"D:\Project\Test.db");

                while (File.Exists(dbFilePath) == false)
                {
                    UpdateProgressMsg("database file check...");
                    cPopupMsgBox.Show("시스템 설정 파일 DB를 찾을 수 없습니다.");

                    if (cPopupMsgBox.Show("파일을 선택 하시겠습니까?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        using (OpenFileDialog dlg = new OpenFileDialog())
                        {
                            dlg.Filter = "(.db)|*.db";
                            dlg.Title = "Open File";

                            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                            {
                                string copyFile = dbFilePath;

                                File.Copy(dlg.FileName, copyFile, true);

                                File.SetAttributes(copyFile, System.IO.FileAttributes.Normal);
                                break;
                            }
                        }
                    }
                    else if (cPopupMsgBox.Show("기본 파일을 생성 하시겠습니까?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        UpdateProgressMsg("create database file");
                        if (cSQLiteQueryProc.CreateDefault(dbFilePath) == true) break;
                    }

                    if (cPopupMsgBox.Show("종료 하시겠습니까?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Application.Exit();
                        return false;
                    }
                }

                string dataDbFilePath = dbFilePath.Replace("SysConfig.db", "Data.db");
                UpdateProgressMsg("Data Initialize");

                string historyDbFilePath = dbFilePath.Replace("SysConfig.db", "History.db");
                UpdateProgressMsg("History Initialize");
                cDBHistoryResultProc.Instance.Initialize(historyDbFilePath, true);
              

                UpdateProgressMsg("Database Initialize");
                cDBAccessProc.Instance.Initialize(dbFilePath, false);
                cDBAlarmProc.Instance.Initialize(dbFilePath, false);
                cDBDeviceProc.Instance.Initialize(dbFilePath, false);
                cDBMAxesProc.Instance.Initialize(dbFilePath, false);
                cDBMBoardProc.Instance.Initialize(dbFilePath, false);
                cDBCameraProc.Instance.Initialize(dbFilePath, false);
                //cDBGrabberProc       .Instance.Initialize(dbFilePath, false);

                cDBParamsProc.Instance.Initialize(dbFilePath, false);
                cDBPositionProc.Instance.Initialize(dbFilePath, false);
                cDBSBoardProc.Instance.Initialize(dbFilePath, false);
                cDBSInputProc.Instance.Initialize(dbFilePath, false);
                cDBSInputVirtualProc.Instance.Initialize(dbFilePath, false);
                cDBSOutputProc.Instance.Initialize(dbFilePath, false);
                cDBSOutputVirtualProc.Instance.Initialize(dbFilePath, false);
                cDBActionProc.Instance.Initialize(dbFilePath, false);
                cDBUserProc.Instance.Initialize(dbFilePath, false);





                UpdateProgressMsg("Parameter Initialize");
                cParameter.Instance.CheckDefineParameter();
                cIO.UpdateProgressMsg = UpdateProgressMsg;

                cFrmParameterEdit.CheckValidation(cFrmParameterEdit.eKindParam.EQUIPMENT);
                cFrmParameterEdit.CheckValidation(cFrmParameterEdit.eKindParam.SYSTEM);
                cFrmParameterEdit.CheckValidation(cFrmParameterEdit.eKindParam.RECIPE);


                cParameter.Instance.InitRecipeParameter();
                cPosition.Instance.LoadPosition(cFilePaths.PositionFilePath);

                cParameter.Instance.Load(cFilePaths.ConfigFilePathSystem, "SYSTEM");
                cParameter.Instance.Load(cFilePaths.ConfigFilePathEQ, "EQUIPMENT");
                
                //cGlobalEvents.LoadAxisHomeDataEvent += LoadAxisHomeDataEvent;
                //cGlobalEvents.LoadInputDataEvent += CGlobalEvents_LoadSignalDataEvent;
                //cGlobalEvents.LoadOutputDataEvent += CGlobalEvents_LoadSignalDataEvent;
                return true;
            }
            catch (Exception ex)
            {
                cPopupMsgBox.Show(ex.Message + ex.StackTrace);
                return false;
            }
        }

        private void CGlobalEvents_LoadSignalDataEvent()
        {
            cIO.InitializeSignal(cGlobal.IsSimulator);
        }

        private bool InitializeLog()
        {
            try
            {
                NowProcess = eStartProcess.InitializeLog;

                string logStoragePath = cParameter.Instance.GetValue<string>("SYSTEM", "LOG_STORAGE_PATH");

                while (Directory.Exists(logStoragePath) == false)
                {
                    cPopupMsgBox.Show("Log 저장 경로가 잘못 되었습니다. 로그 저장 경로를 설정해 주세요.");
                    using (FolderBrowserDialog folder = new FolderBrowserDialog())
                    {
                        folder.SelectedPath = cFilePaths.AssemblyLocation;
                        folder.Description = "Select Log Storage Path";
                        folder.ShowDialog();

                        if (Directory.Exists(folder.SelectedPath))
                        {
                            logStoragePath = folder.SelectedPath;
                            cParameter.Instance.SetValue<string>("SYSTEM", "LOG_STORAGE_PATH", logStoragePath);
                            cParameter.Instance.Save(cFilePaths.ConfigFilePathSystem, "SYSTEM");
                        }
                    }
                }

                cLog.Instance.logStoragePath = logStoragePath;
                foreach (string logName in Enum.GetNames(typeof(eLogKind)))
                {
                    StringBuilder header = new StringBuilder();
                    cLogWriter writer;


                    {
                        //int logFileMaxSizeMB = cParameter.Instance.Get(cParams.eSystem.
                        writer = new cLogWriter(logName, logStoragePath, "log", header.ToString(), true)
                        {
                            // MaxLogSizeMB = fileManager.SysOptn.LogFileMaxSizeMB
                        };
                        writer.AutoTimeWrite = true;
                        if (writer.MaxLogSizeMB == 0) writer.MaxLogSizeMB = 50;
                    }
                    cLog.Instance.Add(writer);
                }

                cLog.Instance.LogStorageDays = cParameter.Instance.GetValue<int>("SYSTEM", "LOG_STORAGE_DAYS");
                cLog.Instance.DeleteOldFile();

                CompleteProcess |= cEnumConvertor.ToLong(eStartProcess.InitializeLog);

                cLog.Instance.Write(eLogKind.OPERATION, string.Format("START\t VERSION \t {0}", cVersion.Ver));
                return true;
            }
            catch (Exception ex)
            {
                cPopupMsgBox.Show(ex.Message + ex.StackTrace);
                return false;
            }
        }

        private bool InitializeMotion()
        {
            try
            {
                cDBMBoardProc.cData[] ctrDB = cDBMBoardProc.Instance.GetRows();
                if (ctrDB.Length == 0)
                {
                    cPopupMsgBox.Show("등록된 Motion Board가 없습니다.");
                    return false;
                }


                foreach (eAxes axis in Enum.GetValues(typeof(eAxes)))
                {
                    int id = (int)axis;
                    int cnt = cDBMAxesProc.Instance.GetRowCount($"ID = '{id}' AND AxisKey = '{axis}'");
                    if (cnt == 0)
                    {
                        cAxisAttribute attr = cAxisAttribute.GetAttribute(axis);

                        cDBMAxesProc.cData data = new cDBMAxesProc.cData
                        {
                            ControlBoardKey = "Main",
                            AxisIndex = id.ToString(),
                            AxisKey = axis.ToString(),
                            ID = id.ToString()
                        };
                        cDBMAxesProc.Instance.InsertRow(data);
                    }
                }


                foreach (ePosition pt in Enum.GetValues(typeof(ePosition)))
                {
                    int id = (int)pt;
                    int cnt = cDBPositionProc.Instance.GetRowCount($"ID = '{id}'");
                    if (cnt == 0)
                    {
                        cAxisAttribute attr = cAxisAttribute.GetAttribute(pt);

                        cPartAttribute partAttr = cPartAttribute.GetAttribute(attr.Axis);
                        cDBPositionProc.cData data = new cDBPositionProc.cData
                        {
                            ID = id.ToString(),
                            GroupKey = partAttr.ToString(),
                            Name = pt.ToString(),
                            Key = pt.ToString(),
                            Discription = "",
                            AxisKey = attr.Axis.ToString(),
                            UseOffset = "False",
                            NegativeMaxOffset = "-10",
                            PositiveMaxOffset = "10",
                            Velocity = "100",
                            Acceletation = "100",
                            Deceletation = "100",
                        };
                        cDBPositionProc.Instance.InsertRow(data);
                    }
                }




                cControllerData[] ctrData = new cControllerData[ctrDB.Length];

                for (int i = 0; i < ctrData.Length; i++)
                {
                    ctrData[i] = new cControllerData();

                    Enum.TryParse(ctrDB[i].ControlBoardType, out eControllerType ctrType);

                    ctrType = cGlobal.IsSimulator ? eControllerType.TEST_CTR : ctrType; //???

                    ctrData[i].ControllerType = ctrType;
                    ctrData[i].ControllerName = ctrDB[i].Key;
                    ctrData[i].InitData = ctrDB[i].Parameter1;

                    cDBMAxesProc.cData[] axesDb = cDBMAxesProc.Instance.GetRows(string.Format("ControlBoardKey = '{0}'", ctrDB[i].Key));
                    if (axesDb.Length == 0) continue;

                    ctrData[i].AxisDatas = new cAxisDatas[axesDb.Length];
                    for (int j = 0; j < axesDb.Length; j++)
                    {

                        ctrData[i].AxisDatas[j] = new cAxisDatas();
                        int.TryParse(axesDb[j].AxisIndex, out int id);

                        ctrData[i].AxisDatas[j].AxisName = axesDb[j].AxisKey;
                        ctrData[i].AxisDatas[j].ID = id;

                        double.TryParse(axesDb[j].MaxVelocity, out double vel);
                        double.TryParse(axesDb[j].MaxAcceleration, out double acc);
                        double.TryParse(axesDb[j].MaxDeceleration, out double dec);
                        double.TryParse(axesDb[j].MaxJerk, out double jeck);
                        double.TryParse(axesDb[j].MaxKillDeceleration, out double kill);

                        ctrData[i].AxisDatas[j].MaxSpeed = new cSpeedData()
                        {
                            Velocity = vel,
                            Acceleration = acc,
                            Deceleration = dec,
                            Jerk = jeck,
                            KillDeceleration = kill
                        };


                        bool.TryParse(axesDb[j].UseNegativeLimitSW, out bool useSwLimitN);
                        bool.TryParse(axesDb[j].UsePositiveLimtSW, out bool useSwLimitP);
                        double.TryParse(axesDb[j].NegativeSoftwareLimit, out double swLimitN);
                        double.TryParse(axesDb[j].PositiveSoftwareLimit, out double swLimitP);
                        double.TryParse(axesDb[j].PulsePerRev, out double PulsePerRevolution);

                        ctrData[i].AxisDatas[j].PulsePerRevolution = PulsePerRevolution;
                        ctrData[i].AxisDatas[j].Limit.Use = useSwLimitN || useSwLimitP;
                        ctrData[i].AxisDatas[j].Limit.Negative = swLimitN;
                        ctrData[i].AxisDatas[j].Limit.Positive = swLimitP;
                    }
                }
                bool complete = cMotion.Instance.Initialize(ctrData);
                if (complete)
                {
                    cMotion.Instance.RequestLogWriteEvent += Instance_RequestLogWriteEvent;
                    cGlobalEvents.LoadAxisHomeData();
                }
                return complete;
            }
            catch (Exception ex)
            {
                cPopupMsgBox.Show(ex.Message + ex.StackTrace);
                return false;
            }
        }

        private void Instance_RequestLogWriteEvent(object sender, string p1)
        {
            cLog.Instance.Write(eLogKind.MOTION, p1);
        }

        private void LoadAxisHomeDataEvent()
        {
            cDBMBoardProc.cData[] ctrDB = cDBMBoardProc.Instance.GetRows();
            if (ctrDB.Length == 0) return;

            cControllerData[] ctrData = new cControllerData[ctrDB.Length];

            for (int boardIdx = 0; boardIdx < ctrData.Length; boardIdx++)
            {
                cDBMAxesProc.cData[] axesDb = cDBMAxesProc.Instance.GetRows(string.Format("ControlBoardKey = '{0}'", ctrDB[boardIdx].Key));
                if (axesDb.Length == 0) continue;

                for (int i = 0; i < axesDb.Length; i++)
                {
                    string key = axesDb[i].AxisKey;
                    cBaseAxis axis = cMotion.Instance[key] as cBaseAxis;

                    double.TryParse(axesDb[i].HomeSpeed, out double Speed);
                    double.TryParse(axesDb[i].HomeSearchSpeed, out double SearchSpeed);
                    int.TryParse(axesDb[i].HomeMethod, out int Method);
                    int.TryParse(axesDb[i].HomeDirection, out int Direction);
                    double.TryParse(axesDb[i].HomeOffset, out double Offset);
                    double.TryParse(axesDb[i].HomingTimeout, out double Timeout);


                    if (axis != null && axis.AxisDatas != null)
                    {
                        axis.AxisDatas.AxisHomeDatas = new cAxisHomeDatas
                        {
                            Speed = Speed,
                            SearchSpeed = SearchSpeed,
                            Method = Method,
                            Direction = Direction,
                            Offset = Offset,
                            Timeout = Timeout
                        };
                    }
                }
            }
        }

        //private void LoadAxisSpeedDataEvent()
        //{
        //}

        //private void LoadAxisLmitDataEvent()
        //{
        //     cDBMBoardProc.cData[] ctrDB =cDBMBoardProc.Instance.GetRows();
        //    if(ctrDB.Length == 0)  return ;

        //    cControllerData[] ctrData = new cControllerData[ctrDB.Length];

        //    for(int boardIdx=0; boardIdx< ctrData.Length; boardIdx++)
        //    {
        //        cDBMAxesProc.cData[] axesDb = cDBMAxesProc.Instance.GetRows(string.Format("ControlBoardKey = '{0}'",ctrDB[boardIdx].Key));
        //        if(axesDb.Length == 0) continue;

        //        for(int i=0 ;i< axesDb.Length; i++)
        //        {
        //            string key = axesDb[i].AxisKey;
        //            cBaseAxis axis = cMotion.Instance[key] as cBaseAxis;
        //            double  Speed;
        //            double  SearchSpeed;
        //            int     Method;
        //            int     Direction;
        //            double  Offset;
        //            double  Timeout;

        //            double.TryParse(axesDb[i].HomeSpeed      , out Speed);
        //            double.TryParse(axesDb[i].HomeSearchSpeed, out SearchSpeed);
        //            int   .TryParse(axesDb[i].HomeMethod     , out Method);
        //            int   .TryParse(axesDb[i].HomeDirection  , out Direction);
        //            double.TryParse(axesDb[i].HomeOffset     , out Offset);
        //            double.TryParse(axesDb[i].HomingTimeout  , out Timeout);


        //            axis.AxisDatas.AxisHomeDatas             = new cAxisHomeDatas();
        //            axis.AxisDatas.AxisHomeDatas.Speed       = Speed;
        //            axis.AxisDatas.AxisHomeDatas.SearchSpeed = SearchSpeed;
        //            axis.AxisDatas.AxisHomeDatas.Method      = Method;
        //            axis.AxisDatas.AxisHomeDatas.Direction   = Direction;
        //            axis.AxisDatas.AxisHomeDatas.Offset      = Offset;
        //            axis.AxisDatas.AxisHomeDatas.Timeout     = Timeout;
        //        }
        //    }
        //}



        #endregion

        #region # Dispose Close #
        private void CloseProcess()
        {
            foreach (eCloseProcess e in Enum.GetValues(typeof(eCloseProcess)))
            {

                NowProcess = e;

                switch (e)
                {
                    case eCloseProcess.CloseStart:
                        break;
                    case eCloseProcess.DisposeSystemConfig:
                        cDBHistoryResultProc.Instance.Dispose();
                        cParameter.Instance.Save(cFilePaths.ConfigFilePathSystem, "SYSTEM");
                        cParameter.Instance.Save(cFilePaths.ConfigFilePathEQ, "EQUIPMENT");
                        break;
                    case eCloseProcess.DisposeSignal:
                        cIO.Instance.Dispose();
                        break;
                    case eCloseProcess.DisposeDevice:

                        cSequenceProc.Instance.Dispose();

                        break;
                    case eCloseProcess.DisposeLog:
                        cLog.Instance.Dispose();
                        break;
                    case eCloseProcess.CloseEnd: break;
                }

                CompleteProcess |= cEnumConvertor.ToLong(e);

                System.Threading.Thread.Sleep(100);
            }
        }


        #endregion

        #endregion


    }
}
