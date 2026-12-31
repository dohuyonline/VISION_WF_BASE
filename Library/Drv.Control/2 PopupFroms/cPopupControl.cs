using System;
using System.Drawing;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cPopupControl :Drv.Control.cThemedPopupForm
    {
        public readonly System.Windows.Forms.Control Control;

        public bool AutoClose { get; set; }
        public cPopupControl(System.Windows.Forms.Control pControl, Point pLocation)
        {
            InitializeComponent();
            ClientSize = new Size(pControl.Width + Padding.Horizontal, pControl.Height + Padding.Vertical);
            Control  = pControl;
            Location = pLocation;
            Control.Dock = DockStyle.Fill;
            Controls.Add(Control);
            Control.VisibleChanged += Control_VisibleChanged;
            AutoClose = true;
        }

        protected override void OnMove(EventArgs e)
        {
            base.OnMove(e);
        }
        public cPopupControl(System.Windows.Forms.Control pControl) : this(pControl,new Point())
        {

        }
        public cPopupControl(System.Windows.Forms.Form pFrm)
        {
            InitializeComponent();
            pFrm.TopLevel = false;
            ClientSize = new Size(pFrm.Width + Padding.Horizontal, pFrm.Height + Padding.Vertical);
            pFrm.FormClosing += PFrm_FormClosing;
            Control = pFrm;
            Location = new Point();
            Control.Dock = DockStyle.Fill;
            Controls.Add(Control);
            Control.VisibleChanged += Control_VisibleChanged;
            pFrm.Show();

        }

        private void PFrm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (sender is Form f)
            {
                DialogResult = f.DialogResult;
            }
        }

        private void cPopupControl_Load(object sender, EventArgs e)
        {
            Rectangle bound = Screen.GetBounds(Location);
            if (Bottom > bound.Bottom)
            {
                Location = new Point(Location.X, bound.Bottom - Height - 50);
            }
            if(Left < bound.Left)
            {
                Location = new Point(bound.Left, Location.Y);
            }
            if(Right > bound.Right)
            {
                Location = new Point(bound.Right - Width, Location.Y);
            }
        }

        private void Control_VisibleChanged(object sender, EventArgs e)
        {
            if(Control.Visible == false) Close();
        }

        protected override void WndProc(ref Message m)
        {
            if (AutoClose && m.Msg == 0x0008)  //KILLFOCUS = 0x0008,  
            {
                Close();
            }

            if (AutoClose && m.Msg == 0x0086) //NCACTIVATE = 0x0086
            {
                if (m.LParam == IntPtr.Zero)
                {
                    Close();
                }
            }

            base.WndProc(ref m);
        }


    }
}
