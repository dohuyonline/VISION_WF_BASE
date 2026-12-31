using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;
using Drv.Control;
using Drv.OpenCv;
using Drv.Util;
using ImageDisplayPlus;
using ProjectCommon.Points;

namespace VisionBase
{
    public partial class cFrmRecipeVisionCalibration : cFrmScreenBase
    {

        #region # CONSTRUCTOR #
        public cFrmRecipeVisionCalibration()
        {
            InitializeComponent();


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

            
            
        }


        
        private void CGlobalEvents_RecipeSelectedEvent()
        {
            LoadSelectedRecipe();
        }
        #endregion



        private void cFrmRecipeFunction_VisibleChanged(object sender, EventArgs e)
        {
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
            
            int currentRcpNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            string rcpFilePath;

            tbVisionSetting_SelectedIndexChanged(null,null);

        }

        private void lbSave_Click(object sender, EventArgs e)
        {
            int currentRcpNumber = cParameter.Instance.Get(cParams.eEquipment.WORK_RECIPE);
            string rcpFilePath;

          

            //cSequenceProc.Instance.SeqInsp3D.LoadParameters();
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

        
        private void lbImageLoad_Click(object sender, EventArgs e)
        {
            //if (mFolderPlaybackActive) return;
            //using (OpenFileDialog dlg = new OpenFileDialog())
            //{
            //    dlg.DefaultExt = "bmp";
            //    dlg.Multiselect = false;
            //    dlg.Filter = "Excel Files(*.bmp;*.jpg;*.tif)|*.bmp;*.jpg;*.tif";

            //    if (dlg.ShowDialog() == DialogResult.OK)
            //    {
            //        if (dlg.FileName.Length > 0)
            //        {
            //            using (Image source = Image.FromFile(dlg.FileName))
            //            {
            //                // 3D 반전에서 사용하는 기존 32비트 변환 방식은 유지합니다.
            //                ReplaceBaseImage(new Bitmap(source));
            //            }
            //            mFolderPlayback?.HideStatus();
            //            mLineDetectedOverlays = null;
            //            displayMain.BaseImage = mBaseImage;
            //            displayMain.SetVectorOverlay(null);
            //            UpdateRotationImage();

            //            displayMain.ShowMiniMap = false;
            //            displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);

            //        }
            //    }
            //}
        }

        private void tbVisionSetting_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(delegate () { tbVisionSetting_SelectedIndexChanged(sender, e); }));
                return;
            }
            displayMain.InvisibleTrackerAll();

            //if (tbVisionSetting.SelectedTab.Equals( tabLineAngle))
            //{
            //    displayMain.UseCrossBar = false;
            //    lbLive.Visible = true;
            //    lbGrap.Visible = true;
            //    lbLightControl.Visible = true;
            //    if(trackerLine != null) trackerLine.IsVisible = true;
            //    displayMain.BaseImage = mBaseImage;
            //    displayMain.SetVectorOverlay(mLineDetectedOverlays);
            //}
            //else
            //{
            //    lbLive.Visible = false;
            //    lbGrap.Visible = false;
            //    lbLightControl.Visible = false;
            //    if (trackerLine != null) trackerLine.IsVisible = false;

            //    if (tbVisionSetting.SelectedTab.Equals(tabModel))
            //    {

            //        displayMain.UseCrossBar = true;
            //        mModelFinder.Enabled = mRotationImage != null;
            //        displayMain.BaseImage = mRotationImage;
            //    //    mRotationImage.Save("1.bmp");
            //        displayMain.OverlayImage = null;
                   
            //    }
            //    else if (tbVisionSetting.SelectedTab.Equals(tabPosition))
            //    {
            //        if(mModelFinder.SelectedTool.IsTrained())
            //        {
            //            displayMain.UseCrossBar = false;
            //            ptOrg.IsVisible = true;
            //            using (Bitmap trainedImage = mModelFinder.SelectedTool.GetTrainedImage())
            //            {
            //                displayMain.BaseImage = trainedImage;
            //            }

            //            PointF orgPt = mModelFinder.SelectedTool.GetTrainedOrigin();
            //            ptOrg.Center = orgPt;

            //            for (int i = 1; i < 9999; i++)
            //            {
            //                string ptName = $"PT_{i}";
            //                IShape pt = displayMain.GetTracker(ptName);
            //                if (pt == null)
            //                {
            //                    break;
            //                }
            //                else
            //                {
            //                    pt.IsVisible = true;
            //                }
            //            }

            //        }
            //    }

            //}
            //displayMain.ScaleSet(cCtrImageDisplayDx.eSizeMenu.ZoomSize);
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
            //var run = new VisionBase._Comunication_CAM.cCAMComMessages.ToCAM.RequestRun()
            //{

            //    SensorIndex = "0",
            //    FuncParam = new _Comunication_CAM.cCAMComMessages.ToCAM.RequestFuncParam()
            //    {
            //        ExposureTime = "10",
            //        Process = "0",
            //        ROI = "1",
            //        SampleID = "TEST"
            //    }
            //};
            //cSequenceProc.Instance.CamCom.SendMessage(run);
        }

        private void lbLive_Click(object sender, EventArgs e)
        {

        }
    }
}
