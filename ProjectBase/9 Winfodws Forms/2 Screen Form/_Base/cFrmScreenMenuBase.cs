using System;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Drv.Control;
using Drv.Log;
using Drv.Util;


namespace VisionBase
{
    public partial class cFrmScreenMenuBase : cFrmBase
    {
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, Int32 wMsg, bool wParam, Int32 lParam);
        [SuppressMessage("Style", "IDE1006:명명 스타일")]
        private const int WM_SETREDRAW = 11;
        private int mSelectedPageIndex = 0;
        private readonly cFrmBase[] mScreenList = new cFrmBase[7];

        //public override bool IsAlarm 
        //{ 
        //    get{ return mIsAlarm;}
        //    set
        //    {
        //        mIsAlarm = value;
        //        if (ParentMenuForm != null)
        //        {
        //            if (ParentMenuForm is frmScreenMenuBase)
        //            {
        //                frmScreenMenuBase menu = (ParentMenuForm as frmScreenMenuBase);
        //                frmBase[] screen = menu.GetAllScreen();

        //                foreach (Label ctr in menu.GetScreenButtonAll())
        //                {
        //                    int screenIdx = Convert.ToInt32(ctr.Tag);

        //                    if (HasAlarmScreen(screen[screenIdx]))
        //                    {
        //                        ctr.Image = Properties.Resources.alarmArrow;
        //                        ParentMenuForm.IsAlarm = true;
        //                    }
        //                    else
        //                    {
        //                        ctr.Image = null;
        //                        ParentMenuForm.IsAlarm = false;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        public event EventHandler ScreenChangedEvent;
        public override bool Visible
        {
            get
            {
                return base.Visible;
            }
            set
            {
                if (mScreenList[mSelectedPageIndex] != null) mScreenList[mSelectedPageIndex].Visible = value;
                base.Visible = value;
            }
        }
        public cFrmScreenMenuBase()
        {
            InitializeComponent();
        }

        public cFrmScreenMenuBase(bool isSub = false)
        {
            InitializeComponent();

            if (isSub)
            {
                Padding = new Padding(0);
                Size = new Size(1074, 850);
            }
            else
            {
                MaximumSize = new Size(1274, 850); //frmRightMainBase.pnScreen.Size
                MinimumSize = new Size(1274, 850);
            }

            pnRightMenu.BackColor = cStyle.Menu;
            this.BackColor = cStyle.BackGround;

        }
        private void frmScreenMenuBase_Shown(object sender, EventArgs e)
        {
            foreach (Label menu in pnRightMenu.Controls.OfType<cCtrShadowLabel>())
                cControlTheme.SetRole(menu, eControlThemeRole.Menu);
            cGlobalEvents.LoginEvent += cGlobalEvents_LoginEvent;
        }

        private void cGlobalEvents_LoginEvent(eAccessLevel pLevel)
        {
            for (int i = 0; i < mScreenList.Length; i++)
            {
                if (mScreenList[i] != null)
                {
                    Label btn = pnRightMenu.Controls[string.Format("lbMenu{0}", i)] as Label;
                    bool canAccess = mScreenList[i].AccessLevel <= pLevel;
                    if (canAccess == false)
                    {
                        if (mScreenList[i].Visible) { mScreenList[i].Visible = false; }
                        btn.Visible = false;
                    }
                    else
                    {
                        btn.Visible = true;

                    }
                }
            }
        }

        public cFrmBase AddScreen(string pBtnName, cFrmBase pScreen, eAccessLevel pAccessLevel = eAccessLevel.None)
        {
            for (int i = 0; i < mScreenList.Length; i++)
            {
                if (mScreenList[i] == null)
                {
                    Label btn = pnRightMenu.Controls[string.Format("lbMenu{0}", i)] as Label;

                    mScreenList[i] = pScreen;


                    btn.Text = pBtnName;
                    btn.Visible = pScreen != null;

                    if (pScreen != null)
                    {
                        pScreen.ParentMenuForm = this;
                        pScreen.OnIsAlarmChanged = CheckFormAlarm;
                        pScreen.AccessLevel = pAccessLevel;
                        pnScreen.SuspendLayout();
                        pScreen.Name = string.Format("{0}\\{1}", Name, pBtnName);
                        pnScreen.Controls.Add(pScreen);
                        pScreen.Show();
                        pScreen.Size = pnScreen.Size;
                        pnScreen.ResumeLayout();

                        pScreen.WindowState = FormWindowState.Maximized;
                        if (i == 0)
                        {
                            RightMenuClick_Event(btn, null);
                        }
                        else
                        {
                            pScreen.Visible = false;
                        }

                        if (pAccessLevel > cGlobal.LoginLevel)
                        {
                            btn.Visible = false;
                            pScreen.Visible = false;
                        }
                        else
                        {
                            btn.Visible = true;
                        }
                    }

                    if (cUser32.IsDebuggerPresent() == false)
                    {
                        //  btn.Visible = pScreen.Visible = pScreen.AccessLevel <= eAccessLevel.Operator;
                    }
                    CheckFormAlarm();
                    return pScreen;
                }
            }

            throw new Exception("스크린은 최대 7개까지만 추가 할 수 있습니다.");
        }

        //public cFrmBase GetScreen(string pBtnName)
        //{

        //}
        private bool HasAlarmScreen(cFrmBase pFrm)
        {
            if (pFrm == null) return false;
            if (pFrm is cFrmScreenMenuBase)
            {
                cFrmBase[] screen = (pFrm as cFrmScreenMenuBase).GetAllScreen();

                foreach (cFrmBase frm in screen) if (HasAlarmScreen(frm)) { pFrm.IsAlarm = true; return true; }
                return false;
            }
            else
            {
                return pFrm.IsAlarm;
            }
        }

        public void CheckFormAlarm()
        {
            cFrmBase[] screen = GetAllScreen();

            bool isAlarm = false;
            foreach (Label ctr in pnRightMenu.Controls.OfType<cCtrShadowLabel>())
            {
                int screenIdx = Convert.ToInt32(ctr.Tag);


                if (HasAlarmScreen(screen[screenIdx]))
                {
                    ctr.Image = Properties.Resources.alarmArrow;
                    isAlarm = true;
                }
                else
                {
                    ctr.Image = null;
                }
            }
            IsAlarm = isAlarm;
        }

        private void pnRightMenu_VisibleChanged(object sender, EventArgs e)
        {
            pnRightMenu.BackColor = cStyle.Menu;
            BackColor = cStyle.BackGround;
            pnScreen.BackColor = cStyle.BackGround;
            picArrow.BackColor = cStyle.BackGround;
            if (Visible == false) return;
            CheckFormAlarm();
        }


        #region # PAGE CHANGE EVENTS #

        private void SetArrowPoint(Control ctr)
        {
            picArrow.BackColor = cStyle.BackGround;
            picArrow.Visible = true;
            int ctrCenter = ctr.Top + ctr.Height / 2;
            picArrow.Location = new Point(-1, ctrCenter - picArrow.Height / 2);
            picArrow.BringToFront();
        }

        public static void SuspendDrawing(Control parent)
        {
            SendMessage(parent.Handle, WM_SETREDRAW, false, 0);
        }

        public static void ResumeDrawing(Control parent)
        {
            SendMessage(parent.Handle, WM_SETREDRAW, true, 0);
        }

        private void RightMenuClick_Event(object sender, EventArgs e)
        {
            Label lb = sender as Label;
            if (lb == null) return;

            picArrow.Visible = false;

            int screenIdx = Convert.ToInt32(lb.Tag);

            foreach (Label ctr in pnRightMenu.Controls.OfType<cCtrShadowLabel>())
            {
               // if (ctr.BorderStyle != BorderStyle.FixedSingle) continue;
                Font f = ctr.Font;
                cControlTheme.SetRole(ctr, eControlThemeRole.Menu);
                cControlTheme.SetSelected(ctr, sender.Equals(ctr));

                if (sender.Equals(ctr))
                {
                    SetArrowPoint(ctr);
                    ctr.Font = new Font(f.Name, 17, FontStyle.Bold);
                    ctr.ForeColor = cStyle.Accent;
                    cLog.Instance.Write(eLogKind.OPERATION, string.Format("CLICK\t RIGHT_MENU\t {0}", ctr.Text));
                }
                else
                {
                    ctr.Font = new Font(f.Name, 15, FontStyle.Regular);
                    ctr.ForeColor = cStyle.Text;
                }
            }

            ScreenChange(screenIdx);
        }

        private void ScreenChange(int pIdx)
        {
            if (pIdx < 0 || pIdx >= mScreenList.Length) return;
            var next = mScreenList[pIdx];
            if (next == null || next.IsDisposed || next.AccessLevel > cGlobal.LoginLevel) return;
            if (mSelectedPageIndex == pIdx && next.Visible) return;

            pnScreen.SuspendLayout();
            try
            {
                next.Visible = true;
                // A hidden parent makes Visible false even when the child is ready.
                if (Visible && !next.Visible) return;
                next.BringToFront();
                mSelectedPageIndex = pIdx;
                for (int i = 0; i < mScreenList.Length; i++)
                    if (i != pIdx && mScreenList[i] != null)
                        mScreenList[i].Visible = false;
            }
            finally
            {
                pnScreen.ResumeLayout(true);
            }
            ScreenChangedEvent?.Invoke(this, EventArgs.Empty);
        }

        public cFrmBase GetTopScreen()
        {
            for (int i = 0; i < mScreenList.Length; i++)
            {
                if (mScreenList[i] != null && mScreenList[i].Visible) return mScreenList[i];
            }
            return null;
        }

        public cFrmBase[] GetAllScreen()
        {
            return mScreenList.ToArray();
        }

        public Label[] GetScreenButtonAll()
        {
            return pnRightMenu.Controls.OfType<cCtrShadowLabel>().ToArray();
        }


        #endregion

        private void cFrmScreenMenuBase_VisibleChanged(object sender, EventArgs e)
        {

        }
    }
}
