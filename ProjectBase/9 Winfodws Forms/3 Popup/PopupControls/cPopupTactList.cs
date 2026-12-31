using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Drv.Util;

namespace VisionBase
{
    public partial class cPopupTactList : Drv.Control.cThemedUserControl
    {
        List<long> mTimeList;

        public cPopupTactList(string pTitle, List<long> pTimeList)
        {
            InitializeComponent();

            lbTitle.Text = pTitle;
            mTimeList = pTimeList;

        }

        private void btnClearTact_Click(object sender, System.EventArgs e)
        {

            mTimeList.Clear();
        }

        private void timer1_Tick(object sender, System.EventArgs e)
        {

            label1.Text = (mTimeList.Count == 0 ? 0 : mTimeList.Average() / 1000).ToString("00.00s");
            for (int i = 0; i < 30; i++)
            {
                int col = i < 15 ? 1 : 3;
                int low = i < 15 ? i : i - 15;

                if (i < mTimeList.Count)
                {
                    string txtTact = (mTimeList[i] / 1000D).ToString("00.00s");
                    pnTact.GetControlFromPosition(col, low).Text = txtTact;
                }
                else pnTact.GetControlFromPosition(col, low).Text = "00.00s";

            }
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
    }
}
