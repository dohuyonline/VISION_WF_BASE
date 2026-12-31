using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace Drv.Control
{
    public partial class cCtrEffectPanel : Panel
    {
        #region < Static Fields >
        private const int mSh = 10;
        #endregion

        #region < Fields >
        private Color              mStartColor;
        private Color              mEndColor;
        private Color              mBorderColor;
        private Color              mMainColor;

        private ePanelGradientMode mBackgroundGradientMode;
        private int                mRectRadius;
        private int                mShadowShift;
        private int                mEndWidth;

        private Color              mEdgeColor1;
        private Color              mEdgeColor2;
        private Color              mShadowColor;
        private ePanelStyle        mStyle;
        private eShadowMode        mShadowStyle;
        #endregion

        #region < Properties >
        [Browsable(true), Description("Style of the Shadow.")]
        [Category("확장 스타일")]
        public eShadowMode ShadowStyle
        {
            get { return mShadowStyle; }
            set { mShadowStyle = value; Invalidate(); }
        }

        [Browsable(true), Description("The Width of an Edge.")]
        [Category("확장 스타일")]
        public int EdgeWidth
        {
            get { return mEndWidth; }
            set { mEndWidth = value; Invalidate(); }
        }

        [Browsable(true), Description("The Style of the Panel.")]
        [Category("확장 스타일")]
        public ePanelStyle Style
        {
            get { return mStyle; }
            set { mStyle = value; Invalidate(); }
        }

        [Browsable(true), Description("The Begin Gradient Color."), DefaultValue(typeof(Color), "LightGray")]
        [Category("확장 스타일")]
        public Color StartColor
        {
            get { return mStartColor; }
            set { mStartColor = value; Invalidate(); }
        }

        [Browsable(true), Description("The End Gradient Color."), DefaultValue(typeof(Color), "LightGray")]
        [Category("확장 스타일")]
        public Color EndColor
        {
            get { return mEndColor; }
            set { mEndColor = value; Invalidate(); }
        }

        [Browsable(true), Description("The Shadow Shift.")]
        [Category("확장 스타일")]
        public int ShadowShift
        {
            get { return mShadowShift; }
            set { mShadowShift = value; Invalidate(); }
        }

        [Browsable(true), Description("The Shadow Color."), DefaultValue(typeof(Color), "White")]
        [Category("확장 스타일")]
        public Color ShadowColor
        {
            get { return mShadowColor; }
            set { mShadowColor = value; Invalidate(); }
        }

        [Browsable(true), Description("The Flat Border Color."), DefaultValue(typeof(Color), "Black")]
        [Category("확장 스타일")]
        public Color FlatBorderColor
        {
            get { return mBorderColor; }
            set { mBorderColor = value; Invalidate(); }
        }

        [Browsable(true), Description("The Gradient Type.")]
        [Category("확장 스타일")]
        public ePanelGradientMode BackgroundGradientMode
        {
            get { return mBackgroundGradientMode; }
            set { mBackgroundGradientMode = value; Invalidate(); }
        }

        [Browsable(true), Description("The Corner Round Radius.")]
        [Category("확장 스타일")]
        public int RectRadius
        {
            get { return mRectRadius; }
            set { mRectRadius = value; Invalidate(); }
        }
        #endregion

        #region < Constructors >
        public cCtrEffectPanel()
        {
            InitializeComponent();

            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            UpdateStyles();

            mStartColor = Color.LightGray;
            mEndColor = Color.LightGray;
            mBorderColor = Color.LightGray;
            mShadowColor = Color.White;

            mBackgroundGradientMode = ePanelGradientMode.Vertical;
            mRectRadius = 0;
            mShadowShift = 0;
            mEndWidth = 2;

            mStyle = ePanelStyle.Flat;
            mShadowStyle = eShadowMode.ForwardDiagonal;

            Size = new Size(200, 50);
            Paint += AdvancedPanel_Paint;
        }
        #endregion

        #region < Methods >
        private void AdvancedPanel_Paint(object sender, PaintEventArgs e)
        {
            var panelRect = new Rectangle();

            if (mShadowShift > 0)
                DrawShadow(e.Graphics);

            switch (mShadowStyle)
            {
                case eShadowMode.ForwardDiagonal:
                    panelRect = new Rectangle(0, 0, Width - mShadowShift - 1, Height - mShadowShift - 1);
                    break;

                case eShadowMode.Surrounded:
                    panelRect = new Rectangle(ShadowShift, mShadowShift + mEndWidth, Width - (2 * ShadowShift) - 1, Height - (2 * ShadowShift) - 1);
                    break;

                case eShadowMode.Dropped:
                    panelRect = new Rectangle(0, 0, Width - 1, Height - (2 * ShadowShift) - 1); 
                    break;
            }

            switch (Style)
            {
                case ePanelStyle.Flat:
                    DrawRect(e.Graphics, panelRect);
                    break;

                case ePanelStyle.Lowered:
                    DrawRectLowered(e.Graphics, panelRect);
                    break;

                case ePanelStyle.Raised:
                    DrawRectRaised(e.Graphics, panelRect);
                    break;
            }
        }
        private void DrawRectLowered(Graphics graphics, Rectangle rtRect)
        {
            var darknessEnd = EndColor.GetSaturation();
            var darknessBegin = StartColor.GetSaturation();
            mMainColor = darknessEnd <= darknessBegin ? EndColor : StartColor;

            mEdgeColor1 = ControlPaint.Dark(mMainColor);
            mEdgeColor2 = ControlPaint.Light(mMainColor);

            DrawEdges(graphics, ref rtRect);
            rtRect.Inflate(-mEndWidth, -mEndWidth);
            DrawPanelStyled(graphics, rtRect);
        }
        private void DrawRect(Graphics graphics, Rectangle rtRect)
        {
            using (Brush BackGroundGradientBrush = new SolidBrush(FlatBorderColor))
                DrawFilledRoundedRectangle(graphics, BackGroundGradientBrush, rtRect, mRectRadius);

            rtRect.Inflate(-mEndWidth, -mEndWidth);

            ePanelGradientMode mode = BackgroundGradientMode;

            if (mode == ePanelGradientMode.None)
            {
                using (Brush backgroundGradientBrush = new SolidBrush(BackColor))
                DrawFilledRoundedRectangle(graphics, backgroundGradientBrush, rtRect, mRectRadius);
        }
            else
            {
                using (Brush backgroundGradientBrush = new LinearGradientBrush(rtRect, StartColor, EndColor, (LinearGradientMode)mode))
                    DrawFilledRoundedRectangle(graphics, backgroundGradientBrush, rtRect, mRectRadius);
            }
        }
        private void DrawRectRaised(Graphics graphics, Rectangle rtRect)
        {
            var darknessEnd = EndColor.GetSaturation();
            var darknessBegin = StartColor.GetSaturation();
            mMainColor = darknessEnd >= darknessBegin ? EndColor : StartColor;

            mEdgeColor1 = ControlPaint.Light(StartColor);
            mEdgeColor2 = ControlPaint.Dark(EndColor);

            DrawEdges(graphics, ref rtRect);
            rtRect.Inflate(-mEndWidth, -mEndWidth);
            DrawPanelStyled(graphics, rtRect);
        }
        private void DrawShadow(Graphics graphics)
        {
            Rectangle rtRect = new Rectangle();

            switch (mShadowStyle)
            {
                case eShadowMode.ForwardDiagonal:
                    rtRect = new Rectangle(ShadowShift + mSh, ShadowShift + mSh, Width - ShadowShift - mSh, Height - ShadowShift - mSh);
                    break;

                case eShadowMode.Surrounded:
                    rtRect = new Rectangle(0, 0, Width, Height);
                    break;

                case eShadowMode.Dropped:
                    rtRect = new Rectangle(mShadowShift, 0, Width - 2 * mShadowShift, Height);
                    break;
            }

            GraphicsPath GPath;
            if (mShadowStyle != eShadowMode.Dropped)
                GPath = DrawRoundedRectanglePath(rtRect, mRectRadius);
            else
                GPath = DrawRoundedRectanglePath(rtRect, mRectRadius, true);

            using (PathGradientBrush shadowBrush = new PathGradientBrush(GPath))
            {
                shadowBrush.CenterPoint = new PointF(rtRect.Width / 2, rtRect.Height / 2);

                Color[] color = { Color.Transparent };
                shadowBrush.SurroundColors = color;

                shadowBrush.CenterColor = ShadowColor;
                graphics.FillPath(shadowBrush, GPath);

                shadowBrush.FocusScales = new PointF(0.95f, 0.85f);
                graphics.FillPath(shadowBrush, GPath);
            }
        }
        #endregion

        #region < Virtual Methods >
        protected virtual void DrawEdges(Graphics graphics, ref Rectangle rtEdgeRect)
        {
            Rectangle rtRect = rtEdgeRect;

            rtRect.Inflate(1, 1);

            var edgeBlend = new Blend();
            if (RectRadius >= 150)
            {
                edgeBlend.Positions = new float[] { 0.0f, .2f, .4f, .6f, .8f, 1.0f };
                edgeBlend.Factors = new float[] { .0f, .0f, .2f, .4f, 1f, 1f };
            }
            else
            {
                switch (Style)
                {
                    case ePanelStyle.Lowered:
                        edgeBlend.Positions = new float[] { 0.0f, .49f, .52f, 1.0f };
                        edgeBlend.Factors = new float[] { .0f, .6f, .99f, 1f };
                        break;

                    case ePanelStyle.Raised:
                        edgeBlend.Positions = new float[] { 0.0f, .45f, .51f, 1.0f };
                        edgeBlend.Factors = new float[] { .0f, .0f, .2f, 1f };
                        break;
                }
            }

            using (var edgeBrush = new LinearGradientBrush(rtRect, mEdgeColor1, mEdgeColor2, LinearGradientMode.ForwardDiagonal))
            {
                edgeBrush.Blend = edgeBlend;

                DrawFilledRoundedRectangle(graphics, edgeBrush, rtEdgeRect, mRectRadius);
            }
        }
        protected virtual void DrawPanelStyled(Graphics graphics, Rectangle rtRect)
        {
            ePanelGradientMode mode = BackgroundGradientMode;
            if (mode == ePanelGradientMode.None)
            {
                using (Brush backgroundGradientBrush = new SolidBrush(BackColor))
                    DrawFilledRoundedRectangle(graphics, backgroundGradientBrush, rtRect, mRectRadius);
            }
            else
            {
                using (Brush rectBrush = new LinearGradientBrush(rtRect, StartColor, EndColor, (LinearGradientMode)mode))
                DrawFilledRoundedRectangle(graphics, rectBrush, rtRect, mRectRadius);
        }
        }
        #endregion

        #region < Private Methods >
        private GraphicsPath DrawRoundedRectanglePath(Rectangle rtRect, int nRadius)
        {
            return DrawRoundedRectanglePath(rtRect, nRadius, false);
        }
        private GraphicsPath DrawRoundedRectanglePath(Rectangle rtRect, int nRadius, bool bDropStyle)
        {
            int nX = rtRect.X;
            int nY = rtRect.Y;
            int nWidth = rtRect.Width;
            int nHeight = rtRect.Height;

            int nXW = nX + nWidth;
            int nYH = nY + nHeight;
            int nXWR = nXW - nRadius;
            int nYHR = nYH - nRadius;
            int nXR = nX + nRadius;
            int nYR = nY + nRadius;
            int nR2 = nRadius * 2;
            int nXWR2 = nXW - nR2;
            int nYHR2 = nYH - nR2;
            int nXW2 = nX + nWidth / 2;
            int nYH10 = nYH - nHeight / 20;

            GraphicsPath GPath = new GraphicsPath();
            GPath.StartFigure();

            // Top Left Corner
            if (nR2 > 0)
                GPath.AddArc(nX, nY, nR2, nR2, 180, 90);

            // Top Edge
            GPath.AddLine(nXR, nY, nXWR, nY);

            // Top Right Corner
            if (nR2 > 0)
                GPath.AddArc(nXWR2, nY, nR2, nR2, 270, 90);

            // Right Edge
            GPath.AddLine(nXW, nYR, nXW, nYHR);

            // Bottom Right Corner
            if (nR2 > 0)
                GPath.AddArc(nXWR2, nYHR2, nR2, nR2, 0, 90);

            // Bottom Edge
            if (bDropStyle)
                GPath.AddBezier(new Point(nXWR, nYH), new Point(nXW2, nYH10), new Point(nXW2, nYH10), new Point(nXR, nYH));
            else
                GPath.AddLine(nXWR, nYH, nXR, nYH);

            // Bottom Left Corner
            if (nR2 > 0)
                GPath.AddArc(nX, nYHR2, nR2, nR2, 90, 90);

            //Left Edge
            GPath.AddLine(nX, nYHR, nX, nYR);

            GPath.CloseFigure();

            return GPath;
        }
        private GraphicsPath DrawFilledRoundedRectangle(Graphics graphics, Brush rectBrush, Rectangle rtRect, int nRadius)
        {
            GraphicsPath GPath = DrawRoundedRectanglePath(rtRect, nRadius);
            SmoothingMode SMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.FillPath(rectBrush, GPath);
            graphics.SmoothingMode = SMode;

            return GPath;
        }
        //private GraphicsPath DrawRoundedRectangle(Graphics graphics, Pen pen, Rectangle rtRect, int nRadius)
        //{
        //    GraphicsPath GPath = DrawRoundedRectanglePath(rtRect, nRadius);
        //    SmoothingMode SMode = graphics.SmoothingMode;
        //    graphics.SmoothingMode = SmoothingMode.AntiAlias;
        //    graphics.DrawPath(pen, GPath);
        //    graphics.SmoothingMode = SMode;

        //    return GPath;
        //}
        #endregion
    }
}
