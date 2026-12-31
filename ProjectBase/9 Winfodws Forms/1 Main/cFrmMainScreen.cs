using Alarm;
using Drv.Control;
using Drv.Log;
using Drv.OpenCv;
using ImageDisplayPlus;
using IO;
using IO.UserDefine.Address;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Interop;
using VisionBase._Comunication_CTR;
using static VisionBase._Comunication_CTR.cCTRComMessages.FromControl;
using static VisionBase.cSeqCalibrationProcessing;

namespace VisionBase
{
    public partial class cFrmMainScreen : cFrmBase
    {
        private enum eDoorLockMode
        {
            Close,
            Open,
            Monitor
        }

        private readonly Image mStartImage;
        private readonly Image mStopImage;

        private bool mFlashingBit = false;

        private int m2DImgWidth = 0;
        private int m2DImgHeight = 0;
        private string m2DSHMAddress;
        private readonly object mPreviewSizeLock = new object();
        private Size m2DPreviewSize;
        private Size m3DPreviewSize;

        public cFrmMainScreen()
        {
            InitializeComponent();
            CachePreviewDisplaySizes(this, EventArgs.Empty);
            //displayVision2D.SizeChanged += CachePreviewDisplaySizes;
            //displayVision3D.SizeChanged += CachePreviewDisplaySizes;
            ComponentResourceManager resources = new ComponentResourceManager(typeof(cFrmMainScreen));
            mStartImage = resources.GetObject("lbAlign.Image") as Image;
            mStopImage = resources.GetObject("lbStop.Image") as Image;

            this.BackColor = cStyle.BackGround;

            {
                //pn3DInsp.BackColor = cStyle.Menu;
                //pnVisionInsp.BackColor = cStyle.Menu;

                //foreach (Label lb in pn3DInsp.Controls.OfType<Label>()) lb.ForeColor = cStyle.Text;
                //foreach (Label lb in pnVisionInsp.Controls.OfType<Label>()) lb.ForeColor = cStyle.Text;

                //lb2DStep.ForeColor = cStyle.Accent;
                lb3DStep.ForeColor = cStyle.Accent;

                lbBoader1.BackColor = cStyle.Border;
                lbBoader2.BackColor = cStyle.Border;
            }


        }
        private void frmMainScreen_Load(object sender, System.EventArgs e)
        {

            cGlobalEvents.RecipeSelectedEvent += CGlobalEvents_RecipeSelectedEvent;
            //cSequenceProc.Instance.CtrCom.MessageReceiveEvent += CtrCom_MessageReceiveEvent;

        }
        private void CachePreviewDisplaySizes(object sender, EventArgs e)
        {
            // UI 스레드의 크기 변경 이벤트에서 저장하고, 프레임 수신 시에는 저장된 크기를 사용합니다.
            lock (mPreviewSizeLock)
            {
                //m2DPreviewSize = displayVision2D.Size;
                //m3DPreviewSize = displayVision3D.Size;
            }
        }
        private void CGlobalEvents_RecipeSelectedEvent()
        {

        }

        private void UpdateTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                //lb2DStep.Text = cSequenceProc.Instance.SeqInsp.Step.ToString();
                //lb3DStep.Text = cSequenceProc.Instance.SeqInsp3D.Step.ToString();

                //lbWaferExist   .Image = cIO.Instance.Get(eX.WAFER_EXIST ) ?  Resources._Green_20 : Resources._Gray_20;
                //lbVacuumSensor .Image = cIO.Instance.Get(eX.VACUUM_IS_ON) ?  Resources._Green_20 : Resources._Gray_20;
                //lbAlign        .Text  = cSequenceProc.Instance.RunState != eRunState.Stop? "Stop": "Align";
                //lbAlign        .Image = cSequenceProc.Instance.RunState != eRunState.Stop ? mStopImage : mStartImage;
                //lbAxisPositionX.Text  = cMotion.Instance[eAxes.X].Position.ToString("0.00");
                //lbAxisPositionY.Text  = cMotion.Instance[eAxes.Y].Position.ToString("0.00");
                //lbAxisPositionT.Text  = cMotion.Instance[eAxes.T].Position.ToString("0.00");
            }
            catch (Exception)
            {

            }
        }
        private void timer_MainMonitoring_Tick(object sender, EventArgs e)
        {

           mFlashingBit = !mFlashingBit;
        }


        int idxfile = 0;

        private void lbTrigger_Click(object sender, EventArgs e)
        {
            //cSequenceProc.Instance.SeqInsp2D.LoadParameters();
            //cSequenceProc.Instance.SeqInsp2D.StartSequence();

            //if (cSequenceProc.Instance.SeqInsp2D.IsStopped)
            //{
            //    string[] files = Directory.GetFiles(@"D:\FilmTestImg");
                
            //    if (idxfile >= files.Length) idxfile = 0;
            //    Bitmap bit2 = cCvFun.LoadImageGrayScale(files[idxfile++]);


            //}

        }

        private void LbTriggerByGrap_Click(object sender, EventArgs e)
        {

        }
        private void cFrmMainScreen_VisibleChanged(object sender, EventArgs e)
        {
            //displayVision2D.OnRender();
            //displayVision3D.OnRender();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            cCTRComMessages.FromControl.RequestTrigger request = new cCTRComMessages.FromControl.RequestTrigger();
            request.FuncParam.InnerID = DateTime.Now.ToString("hhmmssfff");
            request.FuncParam.CellID = $"CELL_TEST_{DateTime.Now.ToString("ss")}";
            request.FuncParam.Process = "CALIB";
            request.SaveParam.FileName = "TEST";
            cSequenceProc.Instance.SeqGetImage.Instance_VisionReceiveEvent(this, request);
        }
    }
}
