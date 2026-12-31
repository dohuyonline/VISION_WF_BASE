using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using Drv.Net;
using Drv.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VisionBase
{
    public partial class cFrmManualCamCom : cFrmScreenBase
    {

        cTcpClientBase mClient;
        private bool IsLightOn = false;
        public cFrmManualCamCom()
        {
            InitializeComponent();

            SetButtonDesign(lbRun);
            SetButtonDesign(lbLive);
            SetButtonDesign(lbStop);
            SetButtonDesign(lbStatus);
            SetButtonDesign(lbProcessInfo);
            SetButtonDesign(lbSharedMemory);
            SetButtonDesign(lbSharedMemoryOpen);
            SetButtonDesign(lbSharedMemoryClose);
            SetButtonDesign(lbSharedMemoryRead);

            cControlUtill.ControlToInt(txtRunROI);
            cControlUtill.ControlToInt(txtRunProcess);
            cControlUtill.ControlToInt(txtRunExposureTime);

            cControlUtill.ControlToInt(txtLiveR);
            cControlUtill.ControlToInt(txtLiveG);
            cControlUtill.ControlToInt(txtLiveB);

            cControlUtill.ControlToInt(txtW);
            cControlUtill.ControlToInt(txtH);
            cControlUtill.ControlToInt(txtN);
            cmbIndex.SelectedIndex = 0;

        }



        private void CFrmManualSdcCom_Load(object sender, EventArgs e)
        {
            //cCtrComRichTextBox1.SetTcpCom(cSequenceProc.Instance.CamCom);
            //cSequenceProc.Instance.CamCom.MessageReceiveEvent += CamCom_MessageReceiveEvent;
        }

        



        private void CFrmManualSdcCom_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
               
               
            }
        }

        private void LbInit_Click(object sender, EventArgs e)
        {
            if(int.TryParse(txtRunROI.Text,out int roi) == false) return;
            if(int.TryParse(txtRunProcess.Text, out int process) == false) return;
            if (int.TryParse(txtRunExposureTime.Text, out int exposureTime) == false) return;
            if(string.IsNullOrWhiteSpace( txtRunSampleID.Text)) return;

            
        }

        private void LbLive_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtLiveR.Text, out int r)) return;
            if (!int.TryParse(txtLiveG.Text, out int g)) return;
            if (!int.TryParse(txtLiveB.Text, out int b)) return;

            
        }

        private void LbStop_Click(object sender, EventArgs e)
        {
            
        }

        private void LbStatus_Click(object sender, EventArgs e)
        {
            
        }

        private void LbProcessInfo_Click(object sender, EventArgs e)
        {
            
        }

        private void LbSharedMemory_Click(object sender, EventArgs e)
        {
            
        }

        private void LbSharedMemoryOpen_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtW.Text, out int w) == false) return;
            if (int.TryParse(txtH.Text, out int h) == false) return;
            if (int.TryParse(txtN.Text, out int count) == false) return;

            //if (cSequenceProc.Instance.CamCom.OpenSharedMemory(cmbIndex.SelectedIndex,w,h,count))
            //{
            //    MessageBox.Show("Share Memory Open Completed");
            //}
            //else
            //{
            //    MessageBox.Show("Share Memory Open Failed");
            //}

        }

        private void LbSharedMemoryClose_Click(object sender, EventArgs e)
        {
            //cSequenceProc.Instance.CamCom.CloseAllSharedResource(cmbIndex.SelectedIndex);
            cPopupMsgBox.Show("Share Memory Close Completed");
        }

        private void LbSharedMemoryRead_Click(object sender, EventArgs e)
        {
            if(int.TryParse(txtN.Text,out int count) == false) return;

            //if(cSequenceProc.Instance.CamCom.ReadSharedMemory(cmbIndex.SelectedIndex))
            //{
            //    for (int i = 0; i < 8; i++)
            //    {
            //        if (this.Controls[$"picImage{i + 1}"] is PictureBox box)
            //        {
            //            box.BackgroundImage = null;
            //            box.BackgroundImageLayout =  ImageLayout.Zoom;
            //        }
            //    }

            //    for (int i=0; i< cSequenceProc.Instance.CamCom.ReadImageArray.Length; i++)
            //    {
            //        if(this.Controls[$"picImage{i + 1}"] is PictureBox box)
            //        {
            //            box.BackgroundImage = cSequenceProc.Instance.CamCom.ReadImageArray[i];
            //            box.BackgroundImageLayout = ImageLayout.Zoom;
            //        }
            //    }
            //}
        }

        private void picImage1_Click(object sender, EventArgs e)
        {
            if (sender.Equals(picImage1)) dspMain.BaseImage = picImage1.BackgroundImage;
            else if (sender.Equals(picImage2)) dspMain.BaseImage = picImage2.BackgroundImage;
            else if (sender.Equals(picImage3)) dspMain.BaseImage = picImage3.BackgroundImage;
            else if (sender.Equals(picImage4)) dspMain.BaseImage = picImage4.BackgroundImage;
            else if (sender.Equals(picImage5)) dspMain.BaseImage = picImage5.BackgroundImage;
            else if (sender.Equals(picImage6)) dspMain.BaseImage = picImage6.BackgroundImage;
            else if (sender.Equals(picImage7)) dspMain.BaseImage = picImage7.BackgroundImage;

            dspMain.ScaleSet(ImageDisplayPlus.cCtrImageDisplayDx.eSizeMenu.ZoomSize);
        }

        private void lbLightOnOff_Click(object sender, EventArgs e)
        {
            
        }

        private void lbSetBrightness_Click(object sender, EventArgs e)
        {
            
        }
    }
}
