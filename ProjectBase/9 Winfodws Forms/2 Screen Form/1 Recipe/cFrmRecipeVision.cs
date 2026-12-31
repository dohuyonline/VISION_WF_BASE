using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using Cognex.VisionPro;
using CogVision;
using CogVision.ControlPanel;
using CogVision.FindLineTool;
using Drv.Control;
using Drv.OpenCv;
using Drv.Util;
using ImageDisplayPlus;
using ProjectCommon.Points;

namespace VisionBase
{
    public partial class cFrmRecipeVision : cFrmScreenBase
    {


        frmLinelFinder mLineFinderAngle = new frmLinelFinder();
        frmModelFinder mModelFinder = new frmModelFinder();
        cAssignIndexesParameters        mAssignIndexesParameters = new cAssignIndexesParameters();

        private Bitmap mBaseImage;
        private cDisplayOverlay[] mLineDetectedOverlays;
        private Bitmap mRotationImage;
        private long mBaseImageVersion;
        private long mRotationImageSourceVersion = -1;
        private double mRotationImageAngle = double.NaN;
        private cFolderLivePlayback mFolderPlayback;
        private volatile bool mFolderPlaybackActive;
        private readonly Dictionary<Control, bool> mPlaybackControlStates = new Dictionary<Control, bool>();

        private int m2DImgWidth = 0;
        private int m2DImgHeight = 0;
        private string m2DSHMAddress;

        private bool mTryGrap = false;
        private DateTime mGrapStartTime = DateTime.Now;

        private readonly object mCamFrameLock = new object();
        private const int CamImageSlotCount = 7;
        private const System.Drawing.Imaging.PixelFormat CamImagePixelFormat = System.Drawing.Imaging.PixelFormat.Format8bppIndexed;
        private _Comunication_CAM.cCAMComLink mCameraLink;
        private cSharedMemoryImage mCamReader;
        private bool mCamReadRequested;
        private bool mCamReadWorkerRunning;
        private bool mCamUiUpdateScheduled;
        private bool mCamPipelineDisposed;
        private bool mCamFormVisible;
        private bool mCamHasPresentedFrame;
        private int mCamConfigurationVersion;
        private int mCamUiScheduleVersion;
        private Bitmap mPendingCamFrame;
        private int mPendingCamConfigurationVersion;

        #region # CONSTRUCTOR #
        public cFrmRecipeVision()
        {
            InitializeComponent();
            Disposed += CFrmRecipeVision_Disposed;

            mLineFinderAngle.TopMost = false;
            mLineFinderAngle.Location = new Point(0, mLineFinderAngle.Height * 1);
            mLineFinderAngle.Dock = DockStyle.Fill;
            mLineFinderAngle.SetDisplay(displayMain);
            mLineFinderAngle.SetLineText("ANGLE LINE");
            mLineFinderAngle.LineDetectedEvent += MLineFinderAngle_LineDetectedEvent;
            mLineFinderAngle.BackColor = cStyle.Menu ;
            mLineFinderAngle.ForeColor = cStyle.Text ;
            mLineFinderAngle.ButtonColor = cStyle.BackGround;
            mLineFinderAngle.Show();
            pnLeftLine.Controls.Add(mLineFinderAngle);
           

            mModelFinder.TopMost = false;
            mModelFinder.Location = new Point(0,0);
            mModelFinder.SetDisplay(displayMain);
            mModelFinder.LogContext = "2D 레시피";
            mModelFinder.ModelDetectedEvent += MModelFinder_ModelDetectedEvent;
            mModelFinder.Dock = DockStyle.Fill;
            mModelFinder.BackColor = cStyle.Menu;
            mModelFinder.ForeColor = cStyle.Text;
            mModelFinder.ButtonColor = cStyle.BackGround;
            mModelFinder.Show();
            //mLineFinderPanelL1.SetLineText("LEFT 1");
            pnModel.Controls.Add(mModelFinder);
          

            // tabModel.Controls.Add(mModelFinder);


            IShape ptOrg = new cShapeCross(0, 0, 10)
            {
                Name = "PT_ORG",
                IsVisible = false,
                UseTranform = false,
                  UseTranformMoving = false,
            };
            displayMain.AddTracker(ptOrg);

            //mLineFinderPanelR2.TopMost = false;
            //mLineFinderPanelR2.Location = new Point(0, mLineFinderPanelR2.Height * 1);
            //mLineFinderPanelR2.Dock = DockStyle.Fill;
            //mLineFinderPanelR2.SetDisplay(displayMain);
            //mLineFinderPanelR2.Show();
            //mLineFinderPanelR2.SetLineText("RIGHT 2");
            //pnLeftLine.Controls.Add(mLineFinderPanelR2);

            //mLineFinderPanelR1.TopMost = false;
            //mLineFinderPanelR1.Location = new Point(0, mLineFinderPanelR1.Height * 0);
            //mLineFinderPanelR1.Dock = DockStyle.Fill;
            //mLineFinderPanelR1.SetDisplay(displayMain);
            //mLineFinderPanelR1.Show();
            //mLineFinderPanelR1.SetLineText("RIGHT 1");
            //pnLeftLine.Controls.Add(mLineFinderPanelR1);


            LoadSelectedRecipe();
            cGlobalEvents.RecipeSelectedEvent += CGlobalEvents_RecipeSelectedEvent;


            //SetButtonDesign(lbFitSize);
            //SetButtonDesign(lbRealSize);
            //SetButtonDesign(lbLive);
            //SetButtonDesign(lbSave);
            //SetButtonDesign(lbLoad);

            SetButtonDesign(lbImageLoad);
            SetButtonDesign(lbDetectL);

            //SetButtonDesign(lbAddPosition);
            //SetButtonDesign(lbRemovePosition);

            //SetMouseOverEvent(lbFitSize, Color.White, Color.Silver);
            //SetMouseOverEvent(lbRealSize, Color.White, Color.Silver);
            //SetMouseOverEvent(lbLive, Color.White, Color.Silver);
            //SetMouseOverEvent(lbGrap, Color.White, Color.Silver);

            SetBorderStyleClickEvent(lbFitSize, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbRealSize, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbLive, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbSave, BorderStyle.None, BorderStyle.Fixed3D);
            SetBorderStyleClickEvent(lbLoad, BorderStyle.None, BorderStyle.Fixed3D);


            foreach (PictureBox c in pnVisionInsp.Controls.OfType<PictureBox>())
            {
                SetMouseOverEventForIcon(c, cStyle.Text, cStyle.HoverText);
            }

            {
                tbVisionSetting.AccentColor = cStyle.Accent;
                tbVisionSetting.ContentColor = cStyle.Menu;
                tbVisionSetting.BorderColor = cStyle.Border;
                pnVisionInsp.BackColor = cStyle.Menu;
                pnVisionInsp.BorderColor = cStyle.Border;

                tbVisionSetting.SelectedIndex = 0;
            }

            mCameraLink = cSequenceProc.Instance.CamCom;
            mCameraLink.MessageReceiveEvent += CamCom_MessageReceiveEvent;
            mModelFinder.ImageLoadEvent += MModelFinder_ImageLoadEvent;
            mFolderPlayback = new cFolderLivePlayback(displayMain, lbLive,
                @"D:\1. Projects\_Y2026\03 FILM INSP\CodeWorks\img");
            mFolderPlayback.Started += FolderPlayback_Started;
            mFolderPlayback.Stopped += FolderPlayback_Stopped;
        }

        private void FolderPlayback_Started(object sender, EventArgs e)
        {
            mFolderPlaybackActive = true;
            int scheduleVersion;
            lock (mCamFrameLock)
            {
                // 이전 촬영 응답과 진행 중인 공유메모리 복사가 파일 재생을 덮지 않도록 무효화한다.
                mTryGrap = false;
                mCamReadRequested = false;
                mCamConfigurationVersion++;
                mCamHasPresentedFrame = false;
                scheduleVersion = mCamUiScheduleVersion;
            }
            DiscardPendingCamFrame(scheduleVersion);
            SetPlaybackControls(true);
            displayMain.OverlayImage = null;
            displayMain.SetVectorOverlay(null);
        }

        private void FolderPlayback_Stopped(object sender, EventArgs e)
        {
            if (!mFolderPlaybackActive) return;
            try
            {
                if (IsDisposed || Disposing || displayMain.IsDisposed) return;
                if (mFolderPlayback.HasPresentedFrame && displayMain.BaseImage != null)
                {
                    // 정지한 마지막 프레임만 한 번 복사하여 이후 학습과 검출에 사용한다.
                    Bitmap lastFrame = (Bitmap)displayMain.BaseImage.Clone();
                    ReplaceRotationImage(null);
                    ReplaceBaseImage(lastFrame);
                    mLineDetectedOverlays = null;
                }
                displayMain.OverlayImage = null;
                displayMain.SetVectorOverlay(mLineDetectedOverlays);
            }
            catch (Exception error)
            {
                System.Diagnostics.Debug.WriteLine("파일 LIVE 정지 이미지 처리 실패: " + error);
            }
            finally
            {
                mFolderPlaybackActive = false;
                SetPlaybackControls(false);
            }
        }

        private void SetPlaybackControls(bool running)
        {
            if (running)
            {
                Control[] controls = { mLineFinderAngle, mModelFinder, lbImageLoad, lbDetectL, lbGrap,
                    lbLightControl, lbLoad, lbSave, btnCropImage, btnSharedMemory };
                mPlaybackControlStates.Clear();
                foreach (Control control in controls)
                {
                    mPlaybackControlStates[control] = control.Enabled;
                    control.Enabled = false;
                }
            }
            else
            {
                foreach (KeyValuePair<Control, bool> state in mPlaybackControlStates)
                    if (!state.Key.IsDisposed) state.Key.Enabled = state.Value;
                mPlaybackControlStates.Clear();
            }
        }

        private void CamCom_MessageReceiveEvent(object sender, _Comunication_CAM.cCAMComBase e)
        {
            bool requestSharedMemoryStatus = false;
            bool requestRead = false;
            lock (mCamFrameLock)
            {
                if (mCamPipelineDisposed || !mCamFormVisible || !mTryGrap || mFolderPlaybackActive) return;

                if (e is _Comunication_CAM.cCAMComMessages.ToETS.ResponseRun)
                {
                    requestSharedMemoryStatus = m2DImgWidth <= 0 || m2DImgHeight <= 0 || string.IsNullOrWhiteSpace(m2DSHMAddress);
                    requestRead = !requestSharedMemoryStatus;
                }
                else if (e is _Comunication_CAM.cCAMComMessages.ToETS.ResponseSharedMemoryStatus state
                    && state.ResultData != null && state.ResultData.SHM_Open == "OK")
                {
                    if (m2DImgWidth != state.ResultData.Width || m2DImgHeight != state.ResultData.Height
                        || m2DSHMAddress != state.ResultData.SHM_Address)
                    {
                        mCamConfigurationVersion++;
                    }
                    m2DImgWidth = state.ResultData.Width;
                    m2DImgHeight = state.ResultData.Height;
                    m2DSHMAddress = state.ResultData.SHM_Address;
                    requestRead = true;
                }
            }

            if (requestSharedMemoryStatus)
            {
                mCameraLink.SendMessage(new _Comunication_CAM.cCAMComMessages.ToCAM.RequestSharedMemoryStatus()
                {
                    SensorIndex = "0"
                });
            }
            else if (requestRead)
            {
                ReadCamSharedMemory();
            }
        }

        public void ReadCamSharedMemory()
        {
            lock (mCamFrameLock)
            {
                if (mCamPipelineDisposed || !mCamFormVisible || !mTryGrap || mFolderPlaybackActive
                    || m2DImgWidth <= 0 || m2DImgHeight <= 0 || string.IsNullOrWhiteSpace(m2DSHMAddress)) return;

                // 카메라 응답이 동시에 들어와도 추가 읽기 요청은 하나만 유지합니다.
                mCamReadRequested = true;
                if (mCamReadWorkerRunning) return;
                mCamReadWorkerRunning = true;
            }
            System.Threading.Tasks.Task.Run(ProcessCamReadRequests);
        }

        private void ProcessCamReadRequests()
        {
            while (true)
            {
                string mapName;
                int width;
                int height;
                int configurationVersion;
                cSharedMemoryImage readerToDispose = null;
                bool stop;
                lock (mCamFrameLock)
                {
                    stop = mCamPipelineDisposed || mFolderPlaybackActive || !mCamReadRequested;
                    if (stop)
                    {
                        mCamReadWorkerRunning = false;
                        if (mCamPipelineDisposed)
                        {
                            readerToDispose = mCamReader;
                            mCamReader = null;
                        }
                    }
                    mCamReadRequested = false;
                    mapName = m2DSHMAddress;
                    width = m2DImgWidth;
                    height = m2DImgHeight;
                    configurationVersion = mCamConfigurationVersion;
                }
                if (stop)
                {
                    readerToDispose?.Dispose();
                    return;
                }

                try
                {
                    // 읽기 작업이 실행되는 동안에는 이 작업만 공유메모리 리더에 접근합니다.
                    if (mCamReader == null || mCamReader.MapName != mapName || mCamReader.Width != width
                        || mCamReader.Height != height || mCamReader.TotalSlots != CamImageSlotCount)
                    {
                        mCamReader?.Dispose();
                        mCamReader = new cSharedMemoryImage(mapName, width, height, CamImageSlotCount, CamImagePixelFormat);
                        mCamReader.Initialize();
                    }

                    Bitmap frame = mCamReader.ReadBitmap(0);
                    if (frame != null) QueueCamFrame(frame, configurationVersion);
                }
                catch (Exception error)
                {
                    mCamReader?.Dispose();
                    mCamReader = null;
                    System.Diagnostics.Debug.WriteLine("Camera recipe image read failed: " + error);
                }
            }
        }

        private void QueueCamFrame(Bitmap frame, int configurationVersion)
        {
            Bitmap discardedFrame;
            bool schedule = false;
            int scheduleVersion;
            lock (mCamFrameLock)
            {
                scheduleVersion = mCamUiScheduleVersion;
                if (mCamPipelineDisposed || !mCamFormVisible || mFolderPlaybackActive || configurationVersion != mCamConfigurationVersion)
                {
                    discardedFrame = frame;
                }
                else
                {
                    discardedFrame = mPendingCamFrame;
                    mPendingCamFrame = frame;
                    mPendingCamConfigurationVersion = configurationVersion;
                    if (!mCamUiUpdateScheduled)
                    {
                        mCamUiUpdateScheduled = true;
                        schedule = true;
                    }
                }
            }
            discardedFrame?.Dispose();
            if (schedule) ScheduleCamFrameUpdate(scheduleVersion);
        }

        private void ScheduleCamFrameUpdate(int scheduleVersion)
        {
            try
            {
                if (IsDisposed || Disposing || !IsHandleCreated)
                {
                    DiscardPendingCamFrame(scheduleVersion);
                    return;
                }
                BeginInvoke(new MethodInvoker(() => PresentCamFrame(scheduleVersion)));
            }
            catch (InvalidOperationException)
            {
                // 핸들이 해제되면 대기 이미지와 UI 갱신 예약 상태를 함께 정리합니다.
                DiscardPendingCamFrame(scheduleVersion);
            }
        }

        private void PresentCamFrame(int scheduleVersion)
        {
            Bitmap frame;
            bool canPresent;
            lock (mCamFrameLock)
            {
                if (scheduleVersion != mCamUiScheduleVersion || !mCamUiUpdateScheduled) return;
                frame = mPendingCamFrame;
                mPendingCamFrame = null;
                canPresent = !mCamPipelineDisposed && mCamFormVisible && !mFolderPlaybackActive
                    && mPendingCamConfigurationVersion == mCamConfigurationVersion;
            }

            try
            {
                if (frame != null && canPresent && !IsDisposed && !Disposing)
                {
                    mFolderPlayback?.HideStatus();
                    bool fitImage = !mCamHasPresentedFrame || mBaseImage == null
                        || mBaseImage.Width != frame.Width || mBaseImage.Height != frame.Height;
                    // BaseImage는 입력 이미지를 복제하므로 폼이 원본을 학습용으로 보관합니다.
                    displayMain.BaseImage = frame;
                    ReplaceBaseImage(frame);
                    frame = null;
                    ReplaceRotationImage(null);
                    mLineDetectedOverlays = null;
                    displayMain.SetVectorOverlay(null);

                    if (fitImage)
                    {
                        displayMain.ShowMiniMap = false;
                        displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);
                    }
                    mCamHasPresentedFrame = true;
                }
            }
            catch (Exception error)
            {
                System.Diagnostics.Debug.WriteLine("Camera recipe image display failed: " + error);
            }
            finally
            {
                frame?.Dispose();
                CompleteCamFrameUpdate(scheduleVersion);
            }
        }

        private void CompleteCamFrameUpdate(int scheduleVersion)
        {
            bool schedule;
            lock (mCamFrameLock)
            {
                if (scheduleVersion != mCamUiScheduleVersion) return;
                schedule = !mCamPipelineDisposed && mPendingCamFrame != null;
                if (!schedule) mCamUiUpdateScheduled = false;
            }
            if (schedule) ScheduleCamFrameUpdate(scheduleVersion);
        }

        private void DiscardPendingCamFrame(int scheduleVersion)
        {
            Bitmap frame;
            lock (mCamFrameLock)
            {
                if (scheduleVersion != mCamUiScheduleVersion) return;
                frame = mPendingCamFrame;
                mPendingCamFrame = null;
                mCamUiUpdateScheduled = false;
                mCamUiScheduleVersion++;
            }
            frame?.Dispose();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            mFolderPlayback?.Stop();
            int scheduleVersion;
            lock (mCamFrameLock)
            {
                mCamFormVisible = false;
                mCamReadRequested = false;
                scheduleVersion = mCamUiScheduleVersion;
            }
            DiscardPendingCamFrame(scheduleVersion);
            base.OnHandleDestroyed(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            lock (mCamFrameLock) mCamFormVisible = Visible;
        }

        private void CFrmRecipeVision_Disposed(object sender, EventArgs e)
        {
            if (mFolderPlayback != null)
            {
                mFolderPlayback.Started -= FolderPlayback_Started;
                mFolderPlayback.Stopped -= FolderPlayback_Stopped;
                mFolderPlayback.Dispose();
                mFolderPlayback = null;
            }
            mFolderPlaybackActive = false;
            mPlaybackControlStates.Clear();
            Bitmap pendingFrame;
            cSharedMemoryImage readerToDispose = null;
            lock (mCamFrameLock)
            {
                mCamPipelineDisposed = true;
                mCamFormVisible = false;
                mCamReadRequested = false;
                mCamUiUpdateScheduled = false;
                mCamUiScheduleVersion++;
                pendingFrame = mPendingCamFrame;
                mPendingCamFrame = null;
                if (!mCamReadWorkerRunning)
                {
                    readerToDispose = mCamReader;
                    mCamReader = null;
                }
            }
            // 실행 중인 읽기 작업은 UI를 기다리지 않고 복사를 마친 뒤 리더를 해제합니다.
            if (mCameraLink != null) mCameraLink.MessageReceiveEvent -= CamCom_MessageReceiveEvent;
            cGlobalEvents.RecipeSelectedEvent -= CGlobalEvents_RecipeSelectedEvent;
            mModelFinder.ImageLoadEvent -= MModelFinder_ImageLoadEvent;
            mModelFinder.ModelDetectedEvent -= MModelFinder_ModelDetectedEvent;
            mLineFinderAngle.LineDetectedEvent -= MLineFinderAngle_LineDetectedEvent;
            pendingFrame?.Dispose();
            readerToDispose?.Dispose();
            ReplaceRotationImage(null);
            ReplaceBaseImage(null);
            mLineDetectedOverlays = null;
        }

        private void ReplaceBaseImage(Bitmap image)
        {
            // 폼이 소유한 원본을 다시 전달받아도 회전 결과를 새로 계산합니다.
            mBaseImageVersion++;
            mRotationImageSourceVersion = -1;
            if (ReferenceEquals(mBaseImage, image)) return;
            Bitmap previous = mBaseImage;
            mBaseImage = image;
            // 검사 도구는 별도 복사본을 보관하므로 폼 소유 이미지만 해제합니다.
            if (!ReferenceEquals(previous, mRotationImage)) previous?.Dispose();
        }

        private void ReplaceRotationImage(Bitmap image)
        {
            mRotationImageSourceVersion = -1;
            mRotationImageAngle = double.NaN;
            if (ReferenceEquals(mRotationImage, image)) return;
            Bitmap previous = mRotationImage;
            mRotationImage = image;
            if (!ReferenceEquals(previous, mBaseImage)) previous?.Dispose();
        }


        private void MModelFinder_ModelDetectedEvent(object pSender, CogVision.sPMAlignDetectResult[] pResult)
        {
            if (mFolderPlaybackActive) return;
            mFolderPlayback?.HideStatus();
            if (pResult == null || pResult.Length == 0 || displayMain.BaseImage == null) return;
            if (mAssignIndexesParameters == null) mAssignIndexesParameters = new cAssignIndexesParameters();

            var resultList = pResult.OrderByDescending(p => p.X).ThenBy(p => p.Y).ToArray();


            mAssignIndexesParameters.CountXY = cAssignIndexesParameters.GetCount(resultList);
            mAssignIndexesParameters.FirstProductPt = new sPointD(pResult.Max(p => p.X), pResult.Min(p => p.Y));
            mAssignIndexesParameters.PitchProduct = cAssignIndexesParameters.GetPitch(resultList, mAssignIndexesParameters.CountXY);
            mAssignIndexesParameters.SizeProduct = mAssignIndexesParameters.PitchProduct;
            mAssignIndexesParameters.SearchCount = pResult.Length;

            cIndexResult[] results = cAssignIndexesParameters.AssignIndexes(1, pResult, mAssignIndexesParameters).ToArray();

            var overlays = displayMain.GetVectorOverlay().ToList();

            // 모든 채움 영역을 먼저 추가하여 뒤에 표시할 번호를 가리지 않게 합니다.
            for (int i = 0; i < results.Length; i++)
            {
                Color fillColor = results[i].Result.IsSuccessful
                    ? (i % 2 == 0 ? Color.LimeGreen : Color.GreenYellow)
                    : (i % 2 == 0 ? Color.Brown : Color.OrangeRed);
                overlays.Add(cDisplayOverlay.FillRectangle(results[i].CheckRect, fillColor));
            }
            // 번호 위치는 원본 좌표를 따르고 상자와 글자 크기는 화면 픽셀로 고정합니다.
            for (int i = 0; i < results.Length; i++)
            {
                if (!results[i].Result.IsSuccessful) continue;
                overlays.Add(cDisplayOverlay.ScreenText(results[i].Index.ToString(),
                    new PointF((float)results[i].Result.X, (float)results[i].Result.Y),
                    new SizeF(60, 32), Color.Lime, 20));
            }
            displayMain.SetVectorOverlay(overlays);
            displayMain.OnRender();
        }

        private void CGlobalEvents_RecipeSelectedEvent()
        {
            LoadSelectedRecipe();
        }
        #endregion



        private void cFrmRecipeFunction_VisibleChanged(object sender, EventArgs e)
        {
            if (!Visible) mFolderPlayback?.Stop();
            int scheduleVersion;
            bool visible = Visible;
            lock (mCamFrameLock)
            {
                mCamFormVisible = visible;
                if (!visible) mCamReadRequested = false;
                scheduleVersion = mCamUiScheduleVersion;
            }
            if (!visible) DiscardPendingCamFrame(scheduleVersion);

            WindowState = FormWindowState.Normal;
            Location = new Point(1414 - Size.Width, Location.Y);

           
        }


        private void timerMonitor_Tick(object sender, EventArgs e)
        {
            displayMain.ShowMiniMap = displayMain.DrawScale > 1.5;
            if (mFolderPlaybackActive)
            {
                lbGrap.Enabled = false;
                return;
            }
            if((DateTime.Now - mGrapStartTime).TotalSeconds > 5)
            {

                lbGrap.Enabled = true;
            }
            else
            {
                lbGrap.Enabled = false;
            }
        }

        private void LoadSelectedRecipe()
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(LoadSelectedRecipe));
                return;
            }
            mFolderPlayback?.Stop();
            mFolderPlayback?.HideStatus();
            int currentRcpNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            string rcpFilePath;

            //if (tbVisionSetting.SelectedTab.Equals(tabLineAngle))
            {
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION_ANGLE_LINEFINDE_{currentRcpNumber:00}.VLF";
                mLineFinderAngle.LoadParameter(rcpFilePath);
                ReplaceBaseImage(displayMain.BaseImage == null ? null : (Bitmap)displayMain.BaseImage.Clone());
                mLineDetectedOverlays = null;
            }
           // else if (tbVisionSetting.SelectedTab.Equals(tabModel))
            {
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION_MODELFINDER_{currentRcpNumber:00}.VMF";
                mModelFinder.LoadParameter(rcpFilePath);
                ReplaceRotationImage(displayMain.BaseImage == null ? null : (Bitmap)displayMain.BaseImage.Clone());

                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION_MODELFINDER_{currentRcpNumber:00}.xml";

                mAssignIndexesParameters = cXml.Load<cAssignIndexesParameters>(rcpFilePath);
            }


            tbVisionSetting_SelectedIndexChanged(null,null);

        }

        private void lbSave_Click(object sender, EventArgs e)
        {
            int currentRcpNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            string rcpFilePath;

            if (tbVisionSetting.SelectedTab.Equals(tabLineAngle))
            {
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION_ANGLE_LINEFINDE_{currentRcpNumber:00}.VLF";
                if (mLineFinderAngle.SaveParameter(rcpFilePath) == false) return;
            }
            else if (tbVisionSetting.SelectedTab.Equals(tabModel))
            {
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION_MODELFINDER_{currentRcpNumber:00}.VMF";
                if (mModelFinder.SaveParameter(rcpFilePath) == false) return;
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION_MODELFINDER_{currentRcpNumber:00}.xml";
                cXml.Save(rcpFilePath,mAssignIndexesParameters);
            }
            cSequenceProc.Instance.SeqInsp2D.LoadParameters();
            cPopupMsgBox.Show("SAVE COMPLETED");


        }

        private void lbLoad_Click(object sender, EventArgs e)
        {
            LoadSelectedRecipe();
        }

        private void lbLightControl_Click(object sender, EventArgs e)
        {
            using (cPopupLight trayLight = new cPopupLight())
            {
                using (cPopupControl popup = new cPopupControl(trayLight))
                {
                    popup.AutoClose = true;
                    popup.Location = PointToScreen(lbLightControl.Location);
                    popup.ShowDialog();
                }
            }

        }

        private void UpdateLineDetect(cFindLineResult pResult)
        {
            try { UpdateLineDetectCore(pResult); }
            finally { cFindLinePerformanceLog.WriteUiCompletion(pResult); }
        }

        private void UpdateLineDetectCore(cFindLineResult pResult)
        {
            if (mFolderPlaybackActive) return;
            if (mBaseImage == null) return;
            mFolderPlayback?.HideStatus();
            mLineDetectedOverlays = mLineFinderAngle.ApplyDisplayOverlay(pResult, mBaseImage.Size);
            // 최신 검출점이나 빈 결과를 반영한 뒤 기존 각도와 회전 이미지는 유지합니다.
            if (pResult == null || pResult.LineSegment == null) return;

            sPointD start1 = new sPointD(pResult.LineSegment.StartX, pResult.LineSegment.StartY);
            sPointD end1 = new sPointD(pResult.LineSegment.EndX, pResult.LineSegment.EndY);

            double angle = cCalculate.GetAngle(start1, end1);

            if (angle > 180) angle -= 360;


            lbAngle.Text = angle.ToString();


            ProjectCommon.Points.sPoint2D rotCenter = new ProjectCommon.Points.sPoint2D(mBaseImage.Width / 2D, mBaseImage.Height / 2D);

            var watch = Stopwatch.StartNew();
            bool completed = false;
            bool reused = mRotationImage != null && mRotationImageSourceVersion == mBaseImageVersion
                && mRotationImageAngle.Equals(angle);
            try
            {
                if (!reused)
                {
                    ReplaceRotationImage(null);
                    ReplaceRotationImage(cCvFun.ImageRotation(mBaseImage, angle, rotCenter));
                    mRotationImageSourceVersion = mBaseImageVersion;
                    mRotationImageAngle = angle;
                }
                completed = true;
            }
            finally
            {
                cFindLinePerformanceLog.WriteStage(pResult, "결과 후 이미지 회전", watch.Elapsed.TotalMilliseconds,
                    "전체 검출 시간과 별도 구간; " + (completed ? (reused ? "원본과 각도가 같아 회전 영상 재사용" : "완료") : "중단"));
            }
        }

        private void MLineFinderAngle_LineDetectedEvent(object pSender, cFindLineResult pResult)
        {
            UpdateLineDetect(pResult);
        }

        private void lbDetectL_Click(object sender, EventArgs e)
        {
            if (mFolderPlaybackActive) return;
            cFindLineResult result = mLineFinderAngle.RunDetectLine();
            UpdateLineDetect(result);
        }

        private void MModelFinder_ImageLoadEvent(object pSender, Bitmap pImage)
        {
            if (mFolderPlaybackActive)
            {
                pImage?.Dispose();
                return;
            }
            // 이벤트가 전달한 이미지의 소유권은 이 폼이 인수합니다.
            mFolderPlayback?.HideStatus();
            ReplaceBaseImage(pImage);
            ReplaceRotationImage(null);
            mLineDetectedOverlays = null;
            cFindLineResult result = mLineFinderAngle.RunDetectLine(mBaseImage);
            UpdateLineDetect(result);
            displayMain.BaseImage = mRotationImage;
        }


        private void lbImageLoad_Click(object sender, EventArgs e)
        {
            if (mFolderPlaybackActive) return;
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.DefaultExt = "bmp";
                dlg.Multiselect = false;
                dlg.Filter = "Image Files(*.bmp;*.jpg;*.tif)|*.bmp;*.jpg;*.tif";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    if (dlg.FileName.Length > 0)
                    {
                        using (Image source = Image.FromFile(dlg.FileName))
                        {
                            ReplaceBaseImage((Bitmap)source.Clone());
                        }
                        mFolderPlayback?.HideStatus();
                        ReplaceRotationImage(null);
                        mLineDetectedOverlays = null;
                        displayMain.BaseImage = mBaseImage;
                        displayMain.SetVectorOverlay(null);
                       
                        displayMain.ShowMiniMap = false;
                        displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);

                    }
                }
            }
        }

        private void tbVisionSetting_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate () { tbVisionSetting_SelectedIndexChanged(sender, e); }));
                return;
            }

            mFolderPlayback?.Stop();
            mFolderPlayback?.HideStatus();
            displayMain.InvisibleTrackerAll();

            IShape trackerLine = displayMain.GetTracker("ANGLE LINE");
            IShape ptOrg = displayMain.GetTracker("PT_ORG");

            ptOrg.IsVisible = false;

            if (tbVisionSetting.SelectedTab.Equals( tabLineAngle))
            {
                displayMain.UseCrossBar = false;
                lbLive.Visible = true;
                lbGrap.Visible = true;
                lbLightControl.Visible = true;
                if(trackerLine != null) trackerLine.IsVisible = true;
                displayMain.BaseImage = mBaseImage;
                displayMain.SetVectorOverlay(mLineDetectedOverlays);
            }
            else
            {
                lbLive.Visible = false;
                lbGrap.Visible = false;
                lbLightControl.Visible = false;
                if (trackerLine != null) trackerLine.IsVisible = false;

                if (tbVisionSetting.SelectedTab.Equals(tabModel))
                {

                    displayMain.UseCrossBar = true;
                    mModelFinder.Enabled = mRotationImage != null;
                    displayMain.BaseImage = mRotationImage;
                //    mRotationImage.Save("1.bmp");
                    displayMain.OverlayImage = null;
                   
                }
                else if (tbVisionSetting.SelectedTab.Equals(tabLineAngle))
                {
                    if(mModelFinder.SelectedTool.IsTrained())
                    {
                        displayMain.UseCrossBar = false;
                        ptOrg.IsVisible = true;
                        using (Bitmap trainedImage = mModelFinder.SelectedTool.GetTrainedImage())
                        {
                            displayMain.BaseImage = trainedImage;
                        }

                        PointF orgPt = mModelFinder.SelectedTool.GetTrainedOrigin();
                        ptOrg.Center = orgPt;

                        for (int i = 1; i < 9999; i++)
                        {
                            string ptName = $"PT_{i}";
                            IShape pt = displayMain.GetTracker(ptName);
                            if (pt == null)
                            {
                                break;
                            }
                            else
                            {
                                pt.IsVisible = true;
                            }
                        }

                    }
                }

            }
            displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);
           // displayMain.OnRender();

        }

        private void lbAddPosition_Click(object sender, EventArgs e)
        {
            for(int i = 1; i< 9999 ; i++)
            {
                string ptName = $"PT_{i}";
                IShape pt = displayMain.GetTracker(ptName);
                if(pt == null)
                {

                    IShape ptOrg = new cShapeCross(displayMain.BaseImage.Width / 2, displayMain.BaseImage.Height / 2, 10)
                    {
                        Name = ptName,
                        IsVisible = true,
                        UseTranform = false,
                        UseTranformMoving = true,
                        BorderColor = Color.Cyan
                    };
                    displayMain.AddTracker(ptOrg);
                    break;
                }
            }
        }

        private void lbRemovePosition_Click(object sender, EventArgs e)
        {
            IShape ptTarget = displayMain.GetSelectedTracker();

            if(ptTarget != null && int.TryParse(ptTarget.Name.Substring(3), out int idx))
            {
                for (int i = idx + 1; i < 9999; i++)
                {
                    string ptName = $"PT_{i}";
                    IShape pt = displayMain.GetTracker(ptName);
                    if (pt == null)
                    {
                        displayMain.RemoveTracker($"PT_{i - 1}");
                        break;
                    }
                    else
                    {
                        IShape prePt = displayMain.GetTracker(ptName);
                        prePt.Center = pt.Center;
                    }
                }
            }
        }

        private void lbFitSize_Click(object sender, EventArgs e)
        {
            displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);
        }

        private void lbRealSize_Click(object sender, EventArgs e)
        {
            displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.RealSize);
        }


        private void BtnCropImage_Click(object sender, EventArgs e)
        {
            //sPMAlignDetectResult[] results = mCogAlignTool.Detect(mRotatedImgBitmap);
        }

        private void lbGrap_Click(object sender, EventArgs e)
        {
            if (mFolderPlaybackActive) return;
            var run = new VisionBase._Comunication_CAM.cCAMComMessages.ToCAM.RequestRun()
            {

                SensorIndex = "0",
                FuncParam = new _Comunication_CAM.cCAMComMessages.ToCAM.RequestFuncParam()
                {
                    ExposureTime = "10",
                    Process = "0",
                    ROI = "1",
                    SampleID = "TEST"
                }
            };
            lock (mCamFrameLock) mTryGrap = true;
            cSequenceProc.Instance.CamCom.SendMessage(run);
            mGrapStartTime = DateTime.Now;
        }

        private void cCtrRoundedTabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
