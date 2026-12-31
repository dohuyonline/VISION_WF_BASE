using System;
using System.Linq;
using System.Windows.Forms;


namespace VisionBase
{
    public partial class cFrmFdc : cFrmScreenBase
    {

        DateTime mCellID = DateTime.Now;
        public cFrmFdc()
        {
            InitializeComponent();
            Init();
        }

        private void Init()
        {




            pnSemStatus.Controls.Remove(pnTitle);
            pnTitle.Dock = DockStyle.Top;
            pnSemStatus.Controls.Add(pnTitle);
        }

        private void timer1_Tick(object sender, System.EventArgs e)
        {
            if (Visible == false) return;

            foreach (cCtrFDCItem item in pnSemStatus.Controls.OfType<cCtrFDCItem>().Reverse())
            {

            }
        }


    }
}
