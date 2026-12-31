using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;


namespace VisionBase
{
    public partial class cPopupBase :Drv.Control.cThemedPopupForm
    {
        protected const int HT_CAPTION = 0x2;
        protected const int WM_NCLBUTTONDOWN = 0x00A1;

        [DllImport("user32.dll")]
        protected static extern int ReleaseCapture();
        [DllImport("User32.dll", EntryPoint = "SendMessage", CharSet = CharSet.Auto)]
        protected static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);


        #region < Fields >
        protected cFrmMain mfrmMain        = null;
        #endregion

        #region < Properties >
        public cFrmMain FormMain
        {
            get { return mfrmMain; }
        }
        #endregion

        #region < Constructors >
        public cPopupBase()
        {
            InitializeComponent();
            ControlBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;
        }
        #endregion

        #region < Event Methods >

        #endregion

        #region < Methods >

        #endregion

        private void PopupBase_Shown(object sender, EventArgs e)
        {

        }

        private void PopupBase_VisibleChanged(object sender, EventArgs e)
        {
            if (Visible)
            {
                //cAccess[] acc = cXml.Load<cAccess[]>(string.Format(@"{0}\Access.xml", cFilePaths.System));

                //if (acc != null)
                //{
                //    cAccess.SetAccess(acc, this, MainSystem.Instance.LoginLevel);
                //}
            }
        }

    }

}
