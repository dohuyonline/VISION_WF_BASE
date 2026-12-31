using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using CogVision.ControlPanel;
using CogVision.FindLineTool;
using Drv.Control;
using Drv.OpenCv;
using Drv.Util;
using ImageDisplayPlus;
using ProjectCommon.Points;

namespace VisionBase
{
    public partial class cFrmRecipeVision3D : cFrmScreenBase
    {


        frmLinelFinder mLineFinderAngle = new frmLinelFinder();
        frmModelFinder mModelFinder = new frmModelFinder();
        cAssignIndexesParameters        mAssignIndexesParameters = new cAssignIndexesParameters();

        private Bitmap mBaseImage;
        private cDisplayOverlay[] mLineDetectedOverlays;
        private Bitmap mRotationImage;
        private long mBaseImageVersion;
        private long mRotationImageSourceVersion = -1;
        private cFolderLivePlayback mFolderPlayback;
        private volatile bool mFolderPlaybackActive;
        private readonly Dictionary<Control, bool> mPlaybackControlStates = new Dictionary<Control, bool>();

        private int m2DImgWidth = 0;
        private int m2DImgHeight = 0;
        private string m2DSHMAddress;
        private _Comunication_CAM.cCAMComLink mCameraLink;

        #region # CONSTRUCTOR #
        public cFrmRecipeVision3D()
        {
            InitializeComponent();
            Disposed += CFrmRecipeVision3D_Disposed;

            mLineFinderAngle.TopMost = false;
            mLineFinderAngle.Location = new Point(0, mLineFinderAngle.Height * 1);
            mLineFinderAngle.Dock = DockStyle.Fill;
            mLineFinderAngle.SetDisplay(displayMain);
            mLineFinderAngle.SetLineText("ANGLE LINE");
            mLineFinderAngle.Show();
            mLineFinderAngle.LineDetectedEvent += MLineFinderAngle_LineDetectedEvent; 
            pnLeftLine.Controls.Add(mLineFinderAngle);
           

            mModelFinder.TopMost = false;
            mModelFinder.Location = new Point(0,0);
            mModelFinder.SetDisplay(displayMain);
            mModelFinder.LogContext = "3D 레시피";
            mModelFinder.ModelDetectedEvent += MModelFinder_ModelDetectedEvent;
            mModelFinder.Dock = DockStyle.Fill;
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


            SetButtonDesign(lbFitSize);
            SetButtonDesign(lbRealSize);
            SetButtonDesign(lbLive);
            SetButtonDesign(lbSave);
            SetButtonDesign(lbLoad);

            SetButtonDesign(lbImageLoad);
            SetButtonDesign(lbDetectL);

            SetButtonDesign(lbAddPosition);
            SetButtonDesign(lbRemovePosition);

            //SetMouseOverEvent(lbFitSize, Color.White, Color.Silver);
            //SetMouseOverEvent(lbRealSize, Color.White, Color.Silver);
            //SetMouseOverEvent(lbLive, Color.White, Color.Silver);
            //SetMouseOverEvent(lbGrap, Color.White, Color.Silver);

            //SetBorderStyleClickEvent(lbFitSize, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            //SetBorderStyleClickEvent(lbRealSize, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            //SetBorderStyleClickEvent(lbLive, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            //SetBorderStyleClickEvent(lbSave, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            //SetBorderStyleClickEvent(lbLoad, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);

            mCameraLink = cSequenceProc.Instance.CamCom;
            mCameraLink.MessageReceiveEvent += CamCom_MessageReceiveEvent;
            mFolderPlayback = new cFolderLivePlayback(displayMain, lbLive,
                @"D:\1. Projects\_Y2026\03 FILM INSP\CodeWorks\img");
            mFolderPlayback.Started += FolderPlayback_Started;
            mFolderPlayback.Stopped += FolderPlayback_Stopped;
        }

        private void FolderPlayback_Started(object sender, EventArgs e)
        {
            mFolderPlaybackActive = true;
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
                    // 기존 3D 파일 로드와 같은 32비트 복사 및 90도 회전·반전 정책을 유지한다.
                    ReplaceBaseImage(new Bitmap(displayMain.BaseImage));
                    mLineDetectedOverlays = null;
                    UpdateRotationImage();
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
                    lbLightControl, lbLoad, lbSave, lbAddPosition, lbRemovePosition, btnCropImage, btnSharedMemory };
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

        private void CFrmRecipeVision3D_Disposed(object sender, EventArgs e)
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
            if (mCameraLink != null) mCameraLink.MessageReceiveEvent -= CamCom_MessageReceiveEvent;
            cGlobalEvents.RecipeSelectedEvent -= CGlobalEvents_RecipeSelectedEvent;
            mModelFinder.ModelDetectedEvent -= MModelFinder_ModelDetectedEvent;
            mLineFinderAngle.LineDetectedEvent -= MLineFinderAngle_LineDetectedEvent;
            ReplaceRotationImage(null);
            ReplaceBaseImage(null);
            mLineDetectedOverlays = null;
        }

        private void ReplaceBaseImage(Bitmap image)
        {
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
            if (ReferenceEquals(mRotationImage, image)) return;
            Bitmap previous = mRotationImage;
            mRotationImage = image;
            if (!ReferenceEquals(previous, mBaseImage)) previous?.Dispose();
        }

        private void UpdateRotationImage(cFindLineResult lineResult = null)
        {
            var watch = Stopwatch.StartNew();
            bool completed = false;
            bool reused = mBaseImage != null && mRotationImage != null
                && mRotationImageSourceVersion == mBaseImageVersion;
            try
            {
                if (mBaseImage == null)
                {
                    ReplaceRotationImage(null);
                    return;
                }
                if (!reused)
                {
                    ReplaceRotationImage(null);
                    var rotCenter = new sPoint2D(mBaseImage.Width / 2D, mBaseImage.Height / 2D);
                    // 3D는 고정된 90도 회전과 반전이므로 같은 원본의 결과를 재사용합니다.
                    using (Bitmap rotated = cCvFun.ImageRotation(mBaseImage, 90, rotCenter))
                    {
                        ReplaceRotationImage(cCvFun.FlipTif(rotated));
                    }
                    mRotationImageSourceVersion = mBaseImageVersion;
                }
                completed = true;
            }
            finally
            {
                cFindLinePerformanceLog.WriteStage(lineResult, "결과 후 이미지 회전 및 반전", watch.Elapsed.TotalMilliseconds,
                    "전체 검출 시간과 별도 구간; " + (completed ? (reused ? "원본이 같아 회전·반전 영상 재사용" : "완료") : "중단"));
            }
        }

        private void CamCom_MessageReceiveEvent(object sender, _Comunication_CAM.cCAMComBase e)
        {
            if (mFolderPlaybackActive || IsDisposed || Disposing) return;
            //if (this.Visible == false) return;
            //if (e is _Comunication_CAM.cCAMComMessages.ToETS.ResponseRun)
            //{

            //    if (m2DImgWidth == 0 && m2DImgHeight == 0 && string.IsNullOrWhiteSpace(m2DSHMAddress))
            //    {
            //        var shared = new VisionBase._Comunication_CAM.cCAMComMessages.ToCAM.RequestSharedMemoryStatus()
            //        {
            //            SensorIndex = "0"
            //        };

            //        cSequenceProc.Instance.CamCom.SendMessage(shared);
            //    }
            //    else
            //    {
            //        ReadCamSharedMemory();
            //    }
            //}
            //else if (e is _Comunication_CAM.cCAMComMessages.ToETS.ResponseSharedMemoryStatus state)
            //{
            //    if (state.ResultData.SHM_Open == "OK")
            //    {
            //        m2DImgWidth = state.ResultData.Width;
            //        m2DImgHeight = state.ResultData.Height;
            //        m2DSHMAddress = state.ResultData.SHM_Address;

            //        ReadCamSharedMemory();
            //    }
            //}
        }

        public void ReadCamSharedMemory()
        {
            if (mFolderPlaybackActive || IsDisposed || Disposing) return;
            using (cSharedMemoryImage reader = new cSharedMemoryImage(m2DSHMAddress,
                 m2DImgWidth,
                 m2DImgHeight,
                 7,
                 System.Drawing.Imaging.PixelFormat.Format8bppIndexed))
            {
                reader.Initialize();

                Bitmap frame = reader.ReadBitmap(0);
                if (mFolderPlaybackActive || IsDisposed || Disposing)
                {
                    frame?.Dispose();
                    return;
                }
                mFolderPlayback?.HideStatus();
                ReplaceBaseImage(frame);
                ReplaceRotationImage(null);
                mLineDetectedOverlays = null;
                displayMain.BaseImage = mBaseImage;
                displayMain.SetVectorOverlay(null);

                displayMain.ShowMiniMap = false;
                displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);
            }
        }


        private void MModelFinder_ModelDetectedEvent(object pSender, CogVision.sPMAlignDetectResult[] pResult)
        {
            if (mFolderPlaybackActive) return;
            mFolderPlayback?.HideStatus();
            if (pResult == null || pResult.Length == 0 || displayMain.BaseImage == null) return;
            var resultList = pResult.OrderByDescending(p => p.X).ThenBy(p => p.Y).ToArray();

            if(mAssignIndexesParameters == null) mAssignIndexesParameters = new cAssignIndexesParameters();

            mAssignIndexesParameters.CountXY = cAssignIndexesParameters.GetCount(resultList);
            mAssignIndexesParameters.FirstProductPt = new sPointD(pResult.Max(p => p.X), pResult.Min(p => p.Y));
            mAssignIndexesParameters.PitchProduct = cAssignIndexesParameters.GetPitch(resultList, mAssignIndexesParameters.CountXY);
            mAssignIndexesParameters.SizeProduct = mAssignIndexesParameters.PitchProduct;
            mAssignIndexesParameters.SearchCount = pResult.Length;

            cIndexResult[] results = cAssignIndexesParameters.AssignIndexes(1, pResult, mAssignIndexesParameters).ToArray();

            var overlays = displayMain.GetVectorOverlay().ToList();

            // 번호 위치는 원본 좌표를 따르고 상자와 글자 크기는 화면 픽셀로 고정합니다.
            for (int i = 0; i < results.Length; i++)
            {
                overlays.Add(cDisplayOverlay.ScreenText(results[i].Index.ToString(),
                    new PointF((float)results[i].Result.X, (float)results[i].Result.Y),
                    new SizeF(100, 54), Color.Lime, 40));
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
            WindowState = FormWindowState.Normal;
            Location = new Point(1414 - Size.Width, Location.Y);
        }

        private void timerMonitor_Tick(object sender, EventArgs e)
        {
            displayMain.ShowMiniMap = displayMain.DrawScale > 1.5;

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
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION3D_ANGLE_LINEFINDE_{currentRcpNumber:00}.VLF";
                mLineFinderAngle.LoadParameter(rcpFilePath);
                ReplaceBaseImage(displayMain.BaseImage == null ? null : (Bitmap)displayMain.BaseImage.Clone());
                mLineDetectedOverlays = null;
            }
           // else if (tbVisionSetting.SelectedTab.Equals(tabModel))
            {
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION3D_MODELFINDER_{currentRcpNumber:00}.VMF";
                mModelFinder.LoadParameter(rcpFilePath);
                ReplaceRotationImage(displayMain.BaseImage == null ? null : (Bitmap)displayMain.BaseImage.Clone());

                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION3D_MODELFINDER_{currentRcpNumber:00}.xml";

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
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION3D_ANGLE_LINEFINDE_{currentRcpNumber:00}.VLF";
                if (mLineFinderAngle.SaveParameter(rcpFilePath) == false) return;
            }
            else if (tbVisionSetting.SelectedTab.Equals(tabModel))
            {
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION3D_MODELFINDER_{currentRcpNumber:00}.VMF";
                if (mModelFinder.SaveParameter(rcpFilePath) == false) return;
                rcpFilePath = $@"{cFilePaths.Recipe}\RCP_VISION3D_MODELFINDER_{currentRcpNumber:00}.xml";
                cXml.Save(rcpFilePath,mAssignIndexesParameters);
            }

            cSequenceProc.Instance.SeqInsp3D.LoadParameters();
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

            UpdateRotationImage(pResult);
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


        private void lbImageLoad_Click(object sender, EventArgs e)
        {
            if (mFolderPlaybackActive) return;
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.DefaultExt = "bmp";
                dlg.Multiselect = false;
                dlg.Filter = "Excel Files(*.bmp;*.jpg;*.tif)|*.bmp;*.jpg;*.tif";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    if (dlg.FileName.Length > 0)
                    {
                        using (Image source = Image.FromFile(dlg.FileName))
                        {
                            // 3D 반전에서 사용하는 기존 32비트 변환 방식은 유지합니다.
                            ReplaceBaseImage(new Bitmap(source));
                        }
                        mFolderPlayback?.HideStatus();
                        mLineDetectedOverlays = null;
                        displayMain.BaseImage = mBaseImage;
                        displayMain.SetVectorOverlay(null);
                        UpdateRotationImage();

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
                else if (tbVisionSetting.SelectedTab.Equals(tabPosition))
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
            cSequenceProc.Instance.CamCom.SendMessage(run);
        }

        private void lbLive_Click(object sender, EventArgs e)
        {

        }
    }
}
