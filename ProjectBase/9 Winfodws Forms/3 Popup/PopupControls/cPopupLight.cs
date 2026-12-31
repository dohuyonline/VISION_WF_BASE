using System;
using System.Windows.Forms;
using Drv.Util;

namespace VisionBase
{
    public partial class cPopupLight : Drv.Control.cThemedUserControl
    {


        public cPopupLight()
        {
            InitializeComponent();

        }

        private void btnClearTact_Click(object sender, System.EventArgs e)
        {


        }

        private void timer1_Tick(object sender, System.EventArgs e)
        {

        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            Visible = false;
        }

        private void lbTitle_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != System.Windows.Forms.MouseButtons.Left)
            {
                return;
            }

            cUser32.ReleaseCapture();

            cUser32.SendMessage(this.Parent.Handle, 0xA1, 0x2, 0);
        }

        private void cCtrInputNumber2_Load(object sender, System.EventArgs e)
        {

        }

        private void lbOn_Click(object sender, System.EventArgs e)
        {
            lbLightValue.Value = 255;
        }

        private void lbOff_Click(object sender, System.EventArgs e)
        {
            lbLightValue.Value = 0;
        }
    }
}
