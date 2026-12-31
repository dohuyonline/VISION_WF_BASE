using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using Drv.Control;

namespace VisionBase
{
    public partial class cFrmBase : Drv.Control.cThemedForm
    {
        public delegate void IsAlarmChanged();
        private readonly HashSet<PictureBox> mThemeIcons = new HashSet<PictureBox>();

        protected bool mIsAlarm = false;
        public IsAlarmChanged OnIsAlarmChanged = null;

        public virtual bool IsAlarm
        {
            get { return mIsAlarm; }
            set
            {
                if (mIsAlarm != value)
                {
                    mIsAlarm = value;

                    OnIsAlarmChanged?.Invoke();
                }

                //if (ParentMenuForm != null && ParentMenuForm is frmScreenMenuBase)
                //{
                //    frmScreenMenuBase menuBase = ParentMenuForm as frmScreenMenuBase;
                //    menuBase.CheckFormAlarm();
                //}
            }
        }

        public cFrmBase ParentMenuForm { get; set; }
        public eAccessLevel AccessLevel { get; set; }

        public virtual new bool Visible
        {
            get
            {
                return base.Visible;
            }
            set
            {

                base.Visible = value;
            }
        }
        public cFrmBase()
        {
            InitializeComponent();

            TopLevel = false;
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            WindowState = FormWindowState.Maximized;
            Padding = new Padding(10);
            FormBorderStyle = FormBorderStyle.None;

            BackColor = cStyle.BackGround;

        }

        private void SubformBase_VisibleChanged(object sender, EventArgs e)
        {
            if (AccessLevel > cGlobal.LoginLevel)
            {
                Visible = false;
            }

            if (Visible == true) BringToFront();
        }

        protected void SetBorderStyleClickEvent(PictureBox pLb, BorderStyle pNomarl, BorderStyle pClick)
        {
            pLb.MouseDown += delegate
            {
                pLb.BorderStyle = pClick;
            };

            pLb.MouseUp += delegate
            {
                pLb.BorderStyle = pNomarl;
            };
        }


        protected void SetBorderStyleClickEvent(cCtrEffectLabel pLb, Border3DStyle pNomarl, Border3DStyle pClick)
        {
            pLb.MouseDown += delegate
            {
                pLb.BorderStyle = pClick;
            };

            pLb.MouseUp += delegate
            {
                pLb.BorderStyle = pNomarl;
            };
        }

        protected void SetBorderStyleClickEvent(Label pLb, BorderStyle pNomarl, BorderStyle pClick)
        {
            pLb.MouseDown += delegate
            {
                Drv.Util.cCtr.SetLabelBorderStyle(pLb, pClick);
            };

            pLb.MouseUp += delegate
            {
                Drv.Util.cCtr.SetLabelBorderStyle(pLb, pNomarl);
            };
        }

        protected void SetMouseOverEvent(cCtrEffectLabel pCtr, Color pOriginColor, Color pMouseOverColor)
        {
            if (cControlTheme.Enabled)
            {
                cControlTheme.SetRole(pCtr, eControlThemeRole.Button);
                return;
            }
            pCtr.MouseEnter += delegate
            {
                pCtr.StartGradientColor = pMouseOverColor;
            };
            pCtr.MouseHover += delegate
            {
                pCtr.StartGradientColor = pMouseOverColor;
            };
            pCtr.MouseLeave += delegate
            {
                pCtr.StartGradientColor = pOriginColor;
            };
        }

        protected void SetMouseOverEventForIcon(PictureBox pCtr, Color pOriginColor, Color pMouseOverColor)
        {
            if (!mThemeIcons.Add(pCtr)) return;
            pCtr.Disposed += (sender, e) => mThemeIcons.Remove(pCtr);
            IconTint.ApplyBackground(pCtr, cControlTheme.Enabled ? cStyle.Text : pOriginColor);
            pCtr.MouseEnter += delegate
            {
                IconTint.ApplyBackground(pCtr, cControlTheme.Enabled ? cStyle.HoverText : pMouseOverColor);
            };
            pCtr.MouseHover += delegate
            {
                IconTint.ApplyBackground(pCtr, cControlTheme.Enabled ? cStyle.HoverText : pMouseOverColor);
            };
            pCtr.MouseLeave += delegate
            {
                IconTint.ApplyBackground(pCtr, cControlTheme.Enabled ? cStyle.Text : pOriginColor);
            };
        }


        protected override void OnThemeChanged(cControlPalette palette)
        {
            base.OnThemeChanged(palette);
            foreach (PictureBox icon in mThemeIcons)
                IconTint.ApplyBackground(icon, icon.Enabled && icon.Visible &&
                    icon.ClientRectangle.Contains(icon.PointToClient(System.Windows.Forms.Cursor.Position))
                    ? palette.HoverText : palette.Text);
        }

        protected void SetButtonDesign(cCtrEffectLabel pCtr)
        {
            SetBorderStyleClickEvent(pCtr, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            SetMouseOverEvent(pCtr, Color.White, Color.Silver);

        }
    }
}
