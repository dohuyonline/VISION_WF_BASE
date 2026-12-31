using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cCtrEffectLabel : Label
    {

        #region < Fields >
        private Color mStartGradientColor;
        private Color mEndGradientColor;
        private LinearGradientMode mGradientMode;
        private Border3DStyle m3DStyle;
        private bool mDirectionVertical;
        private bool mIsNormalClose;
        private eShapeStyle mShapeStyle;
        private bool mIsButtonStyle;
        #endregion

        // #region < Properties >

        [Browsable(true), Description("The Button Style.")]
        [Category("확장 스타일")]
        public bool IsButtonStyle
        {
            get { return mIsButtonStyle; }
            set { mIsButtonStyle = value; Invalidate(); }
        }

        [Category("확장 스타일")]
        public eShapeStyle ShapeStyle
        {
            get { return mShapeStyle; }
            set { mShapeStyle = value; Invalidate(); }
        }

        [Browsable(true), Description("The Start Gradient Color."), DefaultValue(typeof(Color))]
        [Category("확장 스타일")]
        public Color StartGradientColor
        {
            get { return mStartGradientColor; }
            set { mStartGradientColor = value; Invalidate(); }
        }

        [Browsable(true), Description("The End Gradient Color."), DefaultValue(typeof(Color))]
        [Category("확장 스타일")]
        public Color EndGradientColor
        {
            get { return mEndGradientColor; }
            set { mEndGradientColor = value; Invalidate(); }
        }

        [Browsable(true), Description("The Gradient Mode."), DefaultValue(typeof(Color))]
        [Category("확장 스타일")]
        public LinearGradientMode GradientMode
        {
            get { return mGradientMode; }
            set { mGradientMode = value; Invalidate(); }
        }

        [Browsable(true), Description("The Border Style."), DefaultValue(typeof(Border3DStyle))]
        [Category("확장 스타일")]
        public new Border3DStyle BorderStyle
        {
            get { return m3DStyle; }
            set
            {
                m3DStyle = value;

                Invalidate();
            }
        }
        [Browsable(true), Description("The Text DirectionVertical"), DefaultValue(typeof(bool))]
        [Category("확장 스타일")]
        public bool DirectionVertical
        {
            get { return mDirectionVertical; }
            set
            {
                mDirectionVertical = value;

                Invalidate();
            }
        }
        public bool IsNormalClose
        {
            get { return mIsNormalClose; }
            set
            {
                mIsNormalClose = value;

                Invalidate();
            }
        }
        // #endregion


        #region < Constructors >
        public cCtrEffectLabel()
        {
            InitializeComponent();

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            UpdateStyles();

            mStartGradientColor = Color.White;
            mEndGradientColor = Color.LightGray;
            mGradientMode = LinearGradientMode.ForwardDiagonal;
            m3DStyle = Border3DStyle.Bump;

            Size = new Size(150, 100);

            SetBorderStyleClickEvent(this, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            SetMouseOverEvent(this, Color.White, Color.Silver);
        }
        #endregion

        #region < Virtual Methods >

        protected override void OnResize(EventArgs e)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                if (ShapeStyle == Control.eShapeStyle.Circle)
                {
                    path.AddEllipse(ClientRectangle);

                    Region = new Region(path);
                }
                else
                {

                }
            }
            base.OnResize(e);
        }
        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            Graphics graphics = pevent.Graphics;

            Rectangle rtRect = new Rectangle(0, 0, Width, Height);

            using (LinearGradientBrush lgb = new LinearGradientBrush(rtRect, StartGradientColor, EndGradientColor, mGradientMode))
                graphics.FillRectangle(lgb, rtRect);

            if (ShapeStyle == Control.eShapeStyle.Rectangle)
            {
                ControlPaint.DrawBorder3D(graphics, rtRect, m3DStyle);
            }
            else
            {
                using (Pen p = new Pen(Brushes.Black, 2))
                {
                    // graphics.DrawEllipse(p, ClientRectangle);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (DirectionVertical)
            {
                DrawImage(e.Graphics);
                DrawString(e.Graphics);
            }
            else
            {
                base.OnPaint(e);
            }
        }

        #endregion

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
        }

        public void PerformClick()
        {
            OnClick(new EventArgs());
        }

        private void DrawImage(Graphics pG)
        {
            if (Image != null)
            {

                Rectangle rec = new Rectangle(Padding.Left,
                    Padding.Top,
                    Width - Padding.Left - Padding.Right,
                    Height - Padding.Top - Padding.Bottom);

                base.DrawImage(pG, Image, rec, ImageAlign);
            }
        }

        private void DrawString(Graphics pG)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.FormatFlags = StringFormatFlags.DirectionVertical;

                if (TextAlign == ContentAlignment.BottomCenter ||
                    TextAlign == ContentAlignment.BottomLeft ||
                    TextAlign == ContentAlignment.BottomRight)
                {
                    sf.LineAlignment = StringAlignment.Far;
                }
                else if (TextAlign == ContentAlignment.TopCenter ||
                         TextAlign == ContentAlignment.TopLeft ||
                         TextAlign == ContentAlignment.TopRight)
                {
                    sf.LineAlignment = StringAlignment.Near;
                }
                else
                {
                    sf.LineAlignment = StringAlignment.Center;
                }

                if (TextAlign == ContentAlignment.BottomRight ||
                    TextAlign == ContentAlignment.MiddleRight ||
                    TextAlign == ContentAlignment.TopRight)
                {
                    sf.Alignment = StringAlignment.Far;
                }
                else if (TextAlign == ContentAlignment.BottomLeft ||
                         TextAlign == ContentAlignment.MiddleLeft ||
                         TextAlign == ContentAlignment.TopLeft)
                {
                    sf.Alignment = StringAlignment.Near;
                }
                else
                {
                    sf.Alignment = StringAlignment.Center;
                }


                using (Brush bs = new SolidBrush(ForeColor))
                {
                    Rectangle rec = new Rectangle(Padding.Left,
                    Padding.Top,
                    Width - Padding.Left - Padding.Right,
                    Height - Padding.Top - Padding.Bottom);

                    pG.DrawString(Text, Font, bs, rec, sf);
                }
            }
        }

        protected void SetBorderStyleClickEvent(cCtrEffectLabel pLb, Border3DStyle pNomarl, Border3DStyle pClick)
        {
            pLb.MouseDown += delegate
            {
                if (mIsButtonStyle) pLb.BorderStyle = pClick;
            };

            pLb.MouseUp += delegate
            {
                if (mIsButtonStyle) pLb.BorderStyle = pNomarl;
            };
        }

        protected void SetMouseOverEvent(cCtrEffectLabel pCtr, Color pOriginColor, Color pMouseOverColor)
        {
            pCtr.MouseEnter += delegate
            {
                if (mIsButtonStyle && !cControlTheme.IsManaged(pCtr)) pCtr.StartGradientColor = pMouseOverColor;
            };
            pCtr.MouseHover += delegate
            {
                if (mIsButtonStyle && !cControlTheme.IsManaged(pCtr)) pCtr.StartGradientColor = pMouseOverColor;
            };
            pCtr.MouseLeave += delegate
            {
                if (mIsButtonStyle && !cControlTheme.IsManaged(pCtr)) pCtr.StartGradientColor = pOriginColor;
            };
        }

        protected void SetButtonDesign(cCtrEffectLabel pCtr)
        {
            SetBorderStyleClickEvent(pCtr, Border3DStyle.RaisedOuter, Border3DStyle.SunkenOuter);
            SetMouseOverEvent(pCtr, Color.White, Color.Silver);
        }

    }
}
