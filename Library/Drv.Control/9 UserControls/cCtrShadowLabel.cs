using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace Drv.Control
{
    [ToolboxItem(true)]
    public class cCtrShadowLabel : Label
    {
        public enum eClickEventType
        {
            None,
            Bold,
            Box,
            Rectangle
        }

        #region # Members #
        private Container mComponents;

        private float mAngle = 0;

        private bool mDrawGradient = true;

        private bool mDrawShadow = true;

        private Color mEndColor = Color.LightSkyBlue;

        private Color mShadowColor = Color.Black;

        private Color mStartColor = Color.White;

        private float mXOffset = 1;

        private float mYOffset = 1;

        private Rectangle mBoxSizeRect = Rectangle.Empty;
        private int mCornerRadius;
        private Region mRoundedRegion;
        private BorderStyle mBorderStyle;
        private Color mBorderColor = Color.SteelBlue;
        private int mBorderWidth = 1;

        [Category("Appearance"), DefaultValue(typeof(Color), "SteelBlue")]
        public Color BorderColor
        {
            get { return mBorderColor; }
            set { mBorderColor = value; Invalidate(); }
        }

        [Category("Appearance"), DefaultValue(1)]
        [Description("Rounded border width in pixels. Zero hides the rounded border. Empty BorderColor uses ForeColor.")]
        public int BorderWidth
        {
            get { return mBorderWidth; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                mBorderWidth = value;
                Invalidate();
            }
        }

        #endregion

        #region # Properties #
        public eClickEventType ClickEventType { get; set; }

        [Category("Appearance"), Description("Corner radius in client pixels. Zero keeps the original rectangular shape."), DefaultValue(0)]
        public int CornerRadius
        {
            get { return mCornerRadius; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
                if (mCornerRadius == value) return;
                mCornerRadius = value;
                base.BorderStyle = value > 0 ? BorderStyle.None : mBorderStyle;
                UpdateRoundedRegion();
                Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(BorderStyle.None)]
        public new BorderStyle BorderStyle
        {
            get { return mBorderStyle; }
            set
            {
                if (!Enum.IsDefined(typeof(BorderStyle), value))
                    throw new InvalidEnumArgumentException(nameof(value), (int)value, typeof(BorderStyle));
                mBorderStyle = value;
                // Suppress the rectangular non-client border only in rounded mode.
                base.BorderStyle = mCornerRadius > 0 ? BorderStyle.None : value;
                UpdateRoundedRegion();
                Invalidate();
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            UpdateRoundedRegion();
            base.OnSizeChanged(e);
            Invalidate();
        }

        private void UpdateRoundedRegion()
        {
            if (mCornerRadius == 0 && mRoundedRegion == null) return;
            Region next = null;
            if (mCornerRadius > 0 && ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                // Control.Region uses window coordinates, not client coordinates.
                using (GraphicsPath path = CreateRoundedRectanglePath(new Rectangle(Point.Empty, Size), mCornerRadius))
                    next = new Region(path);
            }
            Region previous = mRoundedRegion;
            Region = next;
            mRoundedRegion = next;
            if (previous != null) previous.Dispose();
        }

        [Category("Gradient"), Description("Set to true to draw the gradient background"), DefaultValue(true)]
        public bool DrawGradient
        {
            get { return mDrawGradient; }
            set
            {
                mDrawGradient = value;
                Invalidate();
            }
        }

        [Category("Gradient"), Description("The start color of the gradient"),
         DefaultValue(typeof(Color), "Color.White")]
        public Color StartColor
        {
            get { return mStartColor; }
            set
            {
                mStartColor = value;
                Invalidate();
            }
        }

        [Category("Gradient"), Description("The end color of the gradient"),
         DefaultValue(typeof(Color), "Color.LightSkyBlue")]
        public Color EndColor
        {
            get { return mEndColor; }
            set
            {
                mEndColor = value;
                Invalidate();
            }
        }

        [Category("Gradient"), Description("The angle of the gradient"), DefaultValue(0)]
        public float Angle
        {
            get { return mAngle; }
            set
            {
                mAngle = value;
                Invalidate();
            }
        }

        [Category("Drop Shadow"), Description("Set to true to draw the Drop Shadow"), DefaultValue(true)]
        public bool DrawShadow
        {
            get { return mDrawShadow; }
            set
            {
                mDrawShadow = value;
                Invalidate();
            }
        }

        [Category("Drop Shadow"), Description("The X Offset used to draw the shadow"), DefaultValue(1)]
        public float XOffset
        {
            get { return mXOffset; }
            set
            {
                mXOffset = value;
                Invalidate();
            }
        }

        [Category("Drop Shadow"), Description("The Y Offset used to draw the shadow"), DefaultValue(1)]
        public float YOffset
        {
            get { return mYOffset; }
            set
            {
                mYOffset = value;
                Invalidate();
            }
        }

        [Category("Drop Shadow"), Description("The color used to draw the shadow"),
         DefaultValue(typeof(Color), "Color.Black")]
        public Color ShadowColor
        {
            get { return mShadowColor; }
            set
            {
                mShadowColor = value;
                Invalidate();
            }
        }
        #endregion

        #region # Constructor #
        public cCtrShadowLabel(IContainer pContainer)
        {
            pContainer.Add(this);
            InitializeComponent();
        }

        public cCtrShadowLabel()
        {
            InitializeComponent();
        }


        #region Component Designer generated code


        private void InitializeComponent()
        {
            mComponents = new System.ComponentModel.Container();
            ForeColor = Color.LightSkyBlue;

            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint,
               true);

            UpdateStyles();

        }

        #endregion

        /// <summary>
        ///   
        /// </summary>
        protected override void Dispose(bool pDisposing)
        {
            if (pDisposing && mRoundedRegion != null)
            {
                Region previous = mRoundedRegion;
                mRoundedRegion = null;
                Region = null;
                previous.Dispose();
            }
            if (pDisposing) if (mComponents != null) mComponents.Dispose();
            base.Dispose(pDisposing);
        }

        #endregion

        #region # Events #
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (ClickEventType == eClickEventType.Box || ClickEventType == eClickEventType.Rectangle)
            {

                mBoxSizeRect = new Rectangle(0, 0, Width - 3, Height - 3);
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            mBoxSizeRect = Rectangle.Empty;
            if (ClickEventType == eClickEventType.Box || ClickEventType == eClickEventType.Rectangle)
            {
                Invalidate();
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs p)
        {
            if (Width <= 0 || Height <= 0) return;
            //base.OnPaint(e);
            p.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            if (mDrawGradient)
            {
                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), mStartColor, mEndColor,
                    mAngle, true))
                    p.Graphics.FillRectangle(brush, 0, 0, Width, Height);
            }
            else
            {
                using (var brush = new SolidBrush(BackColor))
                    p.Graphics.FillRectangle(brush, 0, 0, Width, Height);
            }


            if (Image != null)
            {
                Point pt = new Point();
                if (ImageAlign == ContentAlignment.TopLeft) pt = new Point();
                else if (ImageAlign == ContentAlignment.MiddleRight) pt = new Point(Width - Image.Width - Padding.Right, Height / 2 - Image.Height / 2);
                else if (ImageAlign == ContentAlignment.MiddleLeft) pt = new Point(1, Height / 2 - Image.Height / 2);
                else if (ImageAlign == ContentAlignment.BottomRight) pt = new Point(Width - Image.Width - Padding.Right, Height - Image.Height);

                p.Graphics.DrawImage(Image, new Rectangle(pt, Image.Size));
            }

            using (var sf = new StringFormat())
            {
                var align = (int)TextAlign;
                sf.LineAlignment = align <= 4
                    ? StringAlignment.Near : align >= 256 ? StringAlignment.Far : StringAlignment.Center;

                sf.Alignment = align == 1 || align == 16 || align == 256
                    ? StringAlignment.Near
                    : align == 4 || align == 64 || align == 1024 ? StringAlignment.Far : StringAlignment.Center;

                using (Font font = new Font(Font.Name, Font.Size, Font.Style))
                {
                    if (mDrawShadow)
                    {
                        using (var brush = new SolidBrush(mShadowColor))
                            p.Graphics.DrawString(Text, font, brush,
                                new RectangleF(Padding.Left + mXOffset, 0 + mYOffset, Width, Height), sf);
                    }

                    using (var brush = new SolidBrush(Enabled ? ForeColor :
                        cControlTheme.IsManaged(this) ? cControlTheme.Current.DisabledText : Color.LightGray))
                        p.Graphics.DrawString(Text, font, brush,
                            new RectangleF(Padding.Left, Padding.Top, Width, Height), sf);
                }
            }



            if (ClickEventType == eClickEventType.Box && mBoxSizeRect.IsEmpty == false)
            {
                using (GraphicsPath path = CreateRoundedRectanglePath(mBoxSizeRect, Math.Min(Width, Height) / 2))
                {
                    using (Pen pen = new Pen(ForeColor))
                    {
                        p.Graphics.DrawPath(pen, path);
                    }
                }
            }
            else if (ClickEventType == eClickEventType.Rectangle && mBoxSizeRect.IsEmpty == false)
            {
                using (Pen pen = new Pen(ForeColor))
                {
                    if (mCornerRadius > 0)
                    {
                        using (GraphicsPath path = CreateRoundedRectanglePath(mBoxSizeRect, mCornerRadius))
                            p.Graphics.DrawPath(pen, path);
                    }
                    else p.Graphics.DrawRectangle(pen, mBoxSizeRect);
                }
            }
            DrawRoundedBorder(p.Graphics);
        }

        private void DrawRoundedBorder(Graphics graphics)
        {
            if (mCornerRadius <= 0 || mBorderWidth == 0) return;
            int strokes = BorderStyle == BorderStyle.Fixed3D ? 2 : 1;
            float width = Math.Min(mBorderWidth, Math.Min(ClientSize.Width, ClientSize.Height) / (float)(strokes * 2));
            if (width <= 0) return;
            float radius = Math.Min(mCornerRadius, Math.Min(ClientSize.Width, ClientSize.Height) / 2f);
            for (int i = 0; i < strokes; i++)
            {
                float inset = width * (i + 0.5f);
                var bounds = new RectangleF(inset, inset,
                    ClientSize.Width - 2 * inset, ClientSize.Height - 2 * inset);
                if (bounds.Width <= 0 || bounds.Height <= 0) break;
                Color color = !mBorderColor.IsEmpty ? mBorderColor : ForeColor;
                if (BorderStyle == BorderStyle.Fixed3D && i == 1 && mBorderColor.IsEmpty)
                    color = ControlPaint.Light(color);
                using (GraphicsPath path = CreateRoundedRectanglePathCore(bounds, Math.Max(0, radius - inset)))
                using (var pen = new Pen(color, width))
                    graphics.DrawPath(pen, path);
            }
        }
        #endregion

        public static GraphicsPath CreateRoundedRectanglePath(RectangleF rect, int cornerRadius)
        {
            return CreateRoundedRectanglePathCore(rect, cornerRadius);
        }

        private static GraphicsPath CreateRoundedRectanglePathCore(RectangleF rect, float cornerRadius)
        {
            var path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0) return path;
            float radius = Math.Max(0, Math.Min(cornerRadius, Math.Min(rect.Width, rect.Height) / 2f));
            if (radius == 0)
                path.AddRectangle(rect);
            else
            {
                float diameter = radius * 2;
                path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90);
                path.AddArc(rect.Right - diameter, rect.Top, diameter, diameter, 270, 90);
                path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(rect.Left, rect.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
            }
            return path;

        }
    }
}
