using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cPopupListSet :Drv.Control.cThemedPopupForm
    {
        private readonly string[] mItemlist;

        public int SelectedItemIdx { get; private set; }

        public cPopupListSet(int pSelectedItemIdx, params string[] plist )
        {
            InitializeComponent();

            mItemlist = plist;
            SelectedItemIdx = pSelectedItemIdx;
            MouseWheel += UctrListSet_MouseWheel;
            ReflashText();
        }

        public cPopupListSet(string pSelectedItem, params string[] plist )
        {
            InitializeComponent();

            mItemlist = plist;

            for(int i=0; i< plist.Length; i++)
            {
                if(plist[i] == pSelectedItem)
                {
                    SelectedItemIdx = i;
                    break;
                }
            }

            MouseWheel += UctrListSet_MouseWheel;
            ReflashText();
        }

        protected override void WndProc(ref Message m)
        {
             if (m.Msg == 0x0008)  //KILLFOCUS = 0x0008,  
            {
                this.Close();
            }

            if (m.Msg == 0x0086 && this.Focused) //NCACTIVATE = 0x0086
            {
                this.Close();
            }

            base.WndProc(ref m);
        }

        private void UctrListSet_MouseWheel(object sender, MouseEventArgs e)
        {
            if (e.Delta > 0) SelectedItemIdx++;
            else SelectedItemIdx--;

            ReflashText();
        }


        private void ReflashText()
        {
            cControlTheme.SetSelected(lbSelectedItem, true);
            if (SelectedItemIdx < 0)
            {
                SelectedItemIdx = 0;
            }
            else if (SelectedItemIdx >= mItemlist.Length)
            {
                SelectedItemIdx = mItemlist.Length - 1;
            }

            lbSelectedItem.Text = mItemlist[SelectedItemIdx];

            for (int i = 0; i < 4; i++)
            {
                int idx = SelectedItemIdx + i + 1;
                string text = (idx < mItemlist.Length) ? mItemlist[idx] : "";
                Controls[string.Format("lbItemUp{0}", i)].Text = text;
            }

            for (int i = 0; i < 4; i++)
            {
                int idx = SelectedItemIdx - i - 1;
                string text = (idx >= 0) ? mItemlist[idx] : "";
                Controls[string.Format("lbItemDn{0}", i)].Text = text;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.Cancel;
            Close();
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            SelectedItemIdx++;
            ReflashText();
        }

        private void btnDown_Click(object sender, EventArgs e)
        {
            SelectedItemIdx--;
            ReflashText();
        }

        private void ItemClickEvent(object sender, EventArgs e)
        {
            if (sender.Equals(lbItemUp0)) SelectedItemIdx += 1;
            else if (sender.Equals(lbItemUp1)) SelectedItemIdx += 2;
            else if (sender.Equals(lbItemUp2)) SelectedItemIdx += 3;
            else if (sender.Equals(lbItemUp3)) SelectedItemIdx += 4;
            else if (sender.Equals(lbItemDn0)) SelectedItemIdx -= 1;
            else if (sender.Equals(lbItemDn1)) SelectedItemIdx -= 2;
            else if (sender.Equals(lbItemDn2)) SelectedItemIdx -= 3;
            else if (sender.Equals(lbItemDn3)) SelectedItemIdx -= 4;
            else
            {
            }
            ReflashText();
            for(int i =0; i< 10; i++)
            {
                Application.DoEvents();
                Thread.Sleep(1);
            }
                DialogResult = System.Windows.Forms.DialogResult.OK;
                Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            DialogResult = System.Windows.Forms.DialogResult.OK;
            Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timer1.Interval > 50)
            {
                timer1.Interval -= 50;
            }

            if (timer1.Tag.Equals(btnUp)) SelectedItemIdx++;
            else SelectedItemIdx--;

            ReflashText();
        }

        private void UpDnStartEvent(object sender, MouseEventArgs e)
        {
            timer1.Tag = sender;
            timer1.Interval = 500;
            timer1.Start();

            if (timer1.Tag.Equals(btnUp)) SelectedItemIdx++;
            else SelectedItemIdx--;

            ReflashText();
        }

        private void UpDnEndEvent(object sender, MouseEventArgs e)
        {
            timer1.Stop();
        }

        private void frmListSet_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                UpDnStartEvent(btnDown, null);
            }
            else if (e.KeyCode == Keys.Up)
            {
                UpDnStartEvent(btnUp, null);
            }
            else if (e.KeyCode == Keys.Enter)
            {
                btnSelect_Click(btnSelect, null);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnClose_Click(btnClose, null);
            }
        }

        private void frmListSet_KeyUp(object sender, KeyEventArgs e)
        {
            timer1.Stop();
        }

        private void frmListSet_LocationChanged(object sender, EventArgs e)
        {
        }

        private void frmListSet_Load(object sender, EventArgs e)
        {
            Rectangle bound = Screen.PrimaryScreen.Bounds;
            if (Bottom > bound.Bottom)
            {
                Location = new Point(Location.X, bound.Bottom - Height);
            }
        }
    }
}
