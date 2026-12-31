using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Drv.Control
{
    public partial class cCtrShapeButton : Button
    {
        #region < Static Fields >
        //private const int GlowAlphaVal = 30;
        #endregion

        #region < Fields >
        private eImageButtonStyle mImageButtonStyle;
        private eImageButtonState mImageButtonState;
        private ContentAlignment mImageAlign;
        private int mRadius;
        private Image mImage;
        private Size mImageSize;
        private Color mBaseColor;
        private Color mOuterColor;
        private Color mInnerColor;
        #endregion

        #region < Properties >
        [Browsable(true), Description("이미지 버튼 스타일을 지정합니다.")]
        [Category("확장 스타일")]
        public eImageButtonStyle ImageButtonStyle
        {
            get { return mImageButtonStyle; }
            set { mImageButtonStyle = value; }
        }

        [Browsable(true), Description("이미지 버튼 상태를 지정합니다.")]
        [Category("확장 스타일")]
        public eImageButtonState ImageButtonState
        {
            get { return mImageButtonState; }
            set { mImageButtonState = value; }
        }

        [Browsable(true), Description("Corner Radius.")]
        [Category("확장 스타일")]
        public int Radius
        {
            get { return mRadius; }
            set { mRadius = value; Invalidate(); }
        }

        [Browsable(true), Description("버튼에 표시할 이미지 파일입니다.")]
        public new Image Image
        {
            get { return mImage; }
            set { mImage = value; Invalidate(); }
        }
        
        [Browsable(true), Description("버튼에 표시할 이미지의 크기입니다.")]
        [Category("확장 스타일")]
        public Size ImageSize
        {
            get { return mImageSize; }
            set { mImageSize = value; Invalidate(); }
        }

        [Browsable(true), Description("버튼에 관한 이미지 정렬 방법입니다.")]
        public new ContentAlignment ImageAlign
        {
            get { return mImageAlign; }
            set { mImageAlign = value; Invalidate(); }
        }

        [Browsable(true), Description("버튼의 나머지 부분이 그려지는 바탕 색상입니다.")]
        [Category("확장 스타일")]
        public Color BaseColor
        {
            get { return mBaseColor; }
            set { mBaseColor = value; Invalidate(); }
        }

        [Browsable(true), Description("기본 색상 위체 그려지는 버튼의 아래쪽 색상입니다.")]
        [Category("확장 스타일")]
        public Color OuterColor
        {
            get { return mOuterColor; }
            set { mOuterColor = value; Invalidate(); }
        }
        [Browsable(true), Description("버튼 맨 위의 강조 표시 색상입니다.")]
        [Category("확장 스타일")]
        public Color InnerColor
        {
            get { return mInnerColor; }
            set { mInnerColor = value; Invalidate(); }
        }

        [Browsable(true), Description("버튼 맨 위의 강조 표시 색상입니다.")]
        public override ContentAlignment TextAlign
        {
            get { return base.TextAlign; }
            set { base.TextAlign = value; }
        }
        #endregion

        #region < Constructor >
        public cCtrShapeButton()
        {
            Radius = 3;
            ImageButtonStyle = eImageButtonStyle.Default;
            ImageButtonState = eImageButtonState.None;
            ImageAlign = ContentAlignment.MiddleLeft;
            BackColor = Color.Transparent;
            BaseColor = Color.Black;
            ImageSize = new Size(32, 32);
            OuterColor = Color.Black;
            InnerColor = Color.White;
            TextAlign = ContentAlignment.MiddleCenter;

            SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            SetStyle(ControlStyles.DoubleBuffer, true);
            SetStyle(ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, true);
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.UserPaint, true);
            UpdateStyles();

            Resize += OnShapeButtonResize;
            Paint += OnShapeButtonPaint;
        }
        #endregion

        #region < Methods >
        private void SetClippingArea(Graphics graphics)
        {
            Rectangle rtAngle = ClientRectangle;

            rtAngle.X++;
            rtAngle.Y++;

            rtAngle.Width -= 3;
            rtAngle.Height -= 3;

            using (GraphicsPath graphicsPath = GetRoundRectangleGraphicsPath(rtAngle, Radius, Radius, Radius, Radius))
                graphics.SetClip(graphicsPath);
        }
        private StringFormat GetStringFormat(ContentAlignment textAlignment)
        {
            StringFormat stringFormat = new StringFormat();

            switch (textAlignment)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.TopCenter:
                case ContentAlignment.TopRight:
                    stringFormat.LineAlignment = StringAlignment.Near;
                    break;

                case ContentAlignment.MiddleLeft:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.MiddleRight:
                    stringFormat.LineAlignment = StringAlignment.Center;
                    break;

                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    stringFormat.LineAlignment = StringAlignment.Far;
                    break;
            }

            switch (textAlignment)
            {
                case ContentAlignment.TopLeft:
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.BottomLeft:
                    stringFormat.Alignment = StringAlignment.Near;
                    break;

                case ContentAlignment.TopCenter:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.BottomCenter:
                    stringFormat.Alignment = StringAlignment.Center;
                    break;

                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    stringFormat.Alignment = StringAlignment.Far;
                    break;
            }

            return stringFormat;
        }
        private GraphicsPath GetRoundRectangleGraphicsPath(RectangleF rectangle, float fR1, float fR2, float fR3, float fR4)
        {
            float fX = rectangle.X;
            float fY = rectangle.Y;
            float fWidth = rectangle.Width;
            float fHeight = rectangle.Height;

            GraphicsPath graphicsPath = new GraphicsPath();

            graphicsPath.AddBezier(fX, fY + fR1, fX, fY, fX + fR1, fY, fX + fR1, fY);
            graphicsPath.AddLine(fX + fR1, fY, fX + fWidth - fR2, fY);
            graphicsPath.AddBezier(fX + fWidth - fR2, fY, fX + fWidth, fY, fX + fWidth, fY + fR2, fX + fWidth, fY + fR2);
            graphicsPath.AddLine(fX + fWidth, fY + fR2, fX + fWidth, fY + fHeight - fR3);
            graphicsPath.AddBezier(fX + fWidth, fY + fHeight - fR3, fX + fWidth, fY + fHeight, fX + fWidth - fR3, fY + fHeight, fX + fWidth - fR3, fY + fHeight);
            graphicsPath.AddLine(fX + fWidth - fR3, fY + fHeight, fX + fR4, fY + fHeight);
            graphicsPath.AddBezier(fX + fR4, fY + fHeight, fX, fY + fHeight, fX, fY + fHeight - fR4, fX, fY + fHeight - fR4);
            graphicsPath.AddLine(fX, fY + fHeight - fR4, fX, fY + fR1);

            return graphicsPath;
        }
        private void DrawBackground(Graphics graphics)
        {
            if (ImageButtonStyle.Equals(eImageButtonStyle.Flat) && ImageButtonState.Equals(eImageButtonState.None))
                return;

            int nAlpha = (ImageButtonState.Equals(eImageButtonState.Pressed)) ? 204 : 127;

            Rectangle rtAngle = ClientRectangle;
            rtAngle.Width--;
            rtAngle.Height--;

            using (GraphicsPath graphicsPath = GetRoundRectangleGraphicsPath(rtAngle, Radius, Radius, Radius, Radius))
            {
                if (!Enabled)
                {
                    using (SolidBrush solidBrush = new SolidBrush(Color.Silver))
                        graphics.FillPath(solidBrush, graphicsPath);
                }
                else
                {
                    using (SolidBrush solidBrush = new SolidBrush(BaseColor))
                        graphics.FillPath(solidBrush, graphicsPath);

                    SetClippingArea(graphics);

                    if (BackgroundImage != null)
                        graphics.DrawImage(BackgroundImage, ClientRectangle);

                    graphics.ResetClip();

                    using (SolidBrush solidBrush = new SolidBrush(Color.FromArgb(nAlpha, BackColor)))
                        graphics.FillPath(solidBrush, graphicsPath);
                }
            }
        }
        private void DrawHighlight(Graphics graphics)
        {
            if (ImageButtonStyle.Equals(eImageButtonStyle.Flat) && ImageButtonState.Equals(eImageButtonState.None))
                return;

            int nAlpha = (ImageButtonState.Equals(eImageButtonState.Pressed)) ? 60 : 150;

            Rectangle rtAngle = new Rectangle(0, 0, Width, Height / 2);

            GraphicsPath graphicsPath = GetRoundRectangleGraphicsPath(rtAngle, Radius, Radius, 0, 0);

            LinearGradientBrush linearGradientBrush = new LinearGradientBrush
            (
                graphicsPath.GetBounds(),
                Color.FromArgb(nAlpha,
                InnerColor),
                Color.FromArgb(nAlpha / 3, InnerColor),
                LinearGradientMode.Vertical
            );

            if (Enabled)
                graphics.FillPath(linearGradientBrush, graphicsPath);

            graphicsPath.Dispose();
            linearGradientBrush.Dispose();
        }
        private void DrawImage(Graphics graphics)
        {
            if (Image == null)
                return;

            Rectangle rtAngle = new Rectangle(8, 8, ImageSize.Width, ImageSize.Height);

            switch (ImageAlign)
            {
                case ContentAlignment.TopCenter:
                    rtAngle = new Rectangle(Width / 2 - ImageSize.Width / 2, 8, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.TopRight:
                    rtAngle = new Rectangle(Width - 8 - ImageSize.Width, 8, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.MiddleLeft:
                    rtAngle = new Rectangle(8, Height / 2 - ImageSize.Height / 2, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.MiddleCenter:
                    rtAngle = new Rectangle(Width / 2 - ImageSize.Width / 2, Height / 2 - ImageSize.Height / 2, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.MiddleRight:
                    rtAngle = new Rectangle(Width - 8 - ImageSize.Width, Height / 2 - ImageSize.Height / 2, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.BottomLeft:
                    rtAngle = new Rectangle(8, Height - 8 - ImageSize.Height, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.BottomCenter:
                    rtAngle = new Rectangle(Width / 2 - ImageSize.Width / 2, Height - 8 - ImageSize.Height, ImageSize.Width, ImageSize.Height);
                    break;

                case ContentAlignment.BottomRight:
                    rtAngle = new Rectangle(Width - 8 - ImageSize.Width, Height - 8 - ImageSize.Height, ImageSize.Width, ImageSize.Height);
                    break;
            }

            if (!Enabled)
            {
                Bitmap bmp = new Bitmap(Image, ImageSize.Width, ImageSize.Height);

                ControlPaint.DrawImageDisabled(graphics, bmp, rtAngle.X, rtAngle.Y, Color.DarkBlue);
            }
            else
                graphics.DrawImage(Image, rtAngle);
        }
        private void DrawText(Graphics graphics)
        {
            StringFormat stringFormat = GetStringFormat(TextAlign);

            Rectangle rectangle = new Rectangle(8, 8, Width - 17, Height - 17);

            Color textColor = Enabled ? ForeColor :
                cControlTheme.IsManaged(this) ? cControlTheme.Current.DisabledText : Color.DarkGray;
            using (var brush = new SolidBrush(textColor))
                graphics.DrawString(Text, Font, brush, rectangle, stringFormat);
            stringFormat.Dispose();
        }
        private void DrawOuterBorder(Graphics graphics)
        {
            if (ImageButtonStyle.Equals(eImageButtonStyle.Flat) && ImageButtonState.Equals(eImageButtonState.None))
                return;

            Rectangle rtAngle = ClientRectangle;
            rtAngle.Width -= 1;
            rtAngle.Height -= 1;

            using (GraphicsPath graphicsPath = GetRoundRectangleGraphicsPath(rtAngle, Radius, Radius, Radius, Radius))
            {
                if (!Enabled)
                {
                    using (Pen pen = new Pen(Color.DarkGray))
                        graphics.DrawPath(pen, graphicsPath);
                }
                else
                {
                    using (Pen pen = new Pen(OuterColor))
                        graphics.DrawPath(pen, graphicsPath);
                }
            }
        }
        private void DrawInnerBorder(Graphics graphics)
        {
            if (ImageButtonStyle.Equals(eImageButtonStyle.Flat) && ImageButtonState.Equals(eImageButtonState.None))
                return;

            Rectangle rtAngle = ClientRectangle;
            rtAngle.X++;
            rtAngle.Y++;

            rtAngle.Width -= 3;
            rtAngle.Height -= 3;

            using (GraphicsPath graphicsPath = GetRoundRectangleGraphicsPath(rtAngle, Radius, Radius, Radius, Radius))
            {
                if (!Enabled)
                {
                    using (Pen pen = new Pen(Color.DarkGray))
                        graphics.DrawPath(pen, graphicsPath);
                }
                else
                {
                    using (Pen pen = new Pen(InnerColor))
                        graphics.DrawPath(pen, graphicsPath);
                }
            }
        }
        #endregion

        #region < Event Methods >
        private void OnShapeButtonResize(object sender, EventArgs e)
        {
            Rectangle rtAngle = ClientRectangle;

            rtAngle.X -= 1;
            rtAngle.Y -= 1;
            rtAngle.Width += 2;
            rtAngle.Height += 2;

            using (GraphicsPath graphicsPath = GetRoundRectangleGraphicsPath(rtAngle, Radius, Radius, Radius, Radius))
                Region = new Region(graphicsPath);
        }
        private void OnShapeButtonPaint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            DrawBackground(e.Graphics);
            DrawHighlight(e.Graphics);
            DrawImage(e.Graphics);
            DrawText(e.Graphics);
            DrawOuterBorder(e.Graphics);
            DrawInnerBorder(e.Graphics);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            ImageButtonState = Control.eImageButtonState.Pressed;
            base.OnMouseDown(mevent);
        }
        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            ImageButtonState = Control.eImageButtonState.None;
            base.OnMouseUp(mevent);
        }
        #endregion
    }
}
