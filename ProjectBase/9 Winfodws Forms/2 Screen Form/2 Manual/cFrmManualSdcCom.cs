using Drv.Net;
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
    public partial class cFrmManualSdcCom : cFrmScreenBase
    {

        cTcpClientBase mClient;

        public cFrmManualSdcCom()
        {
            InitializeComponent();

            // SetButtonDesign(lbInit);
            // SetButtonDesign(lbGetStatus);
            // SetButtonDesign(lbSetParam);
            // SetButtonDesign(lbGetParam);
            // SetButtonDesign(lbHearbeat);
            // SetButtonDesign(lbGetError);
            //// SetButtonDesign(lbRequestData);
            // SetButtonDesign(lbEms);

            cmbRcpModel.SelectedIndex = 0;

        }



        private void CFrmManualSdcCom_Load(object sender, EventArgs e)
        {
        }

        private void CFrmManualSdcCom_VisibleChanged(object sender, EventArgs e)
        {
            if(Visible == true)
            {
            }
        }

        private void LbInit_Click(object sender, EventArgs e)
        {

        }

        private void LbGetStatus_Click(object sender, EventArgs e)
        {
        }

        private void LbSetParam_Click(object sender, EventArgs e)
        {
            
        }

        private void LbGetParam_Click(object sender, EventArgs e)
        {
            
        }

        private void LbHearbeat_Click(object sender, EventArgs e)
        {
            
        }

        private void LbGetError_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRequestData_Click(object sender, EventArgs e)
        {
           
        }

        private void LbEms_Click(object sender, EventArgs e)
        {
            
        }




        private void LbRcpAdd_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpUpdate_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpDelete_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpLoad_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpCurrent_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpList_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpInfo_Click(object sender, EventArgs e)
        {
            
        }

        private void LbRcpAddPt_Click(object sender, EventArgs e)
        {

        }

        private void LbRcpDeletePt_Click(object sender, EventArgs e)
        {

        }

        private void cCtrEffectLabel18_Click(object sender, EventArgs e)
        {
            
        }
    }
}
