using Drv.Control.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


namespace Drv.Control
{
    [DesignTimeVisible(false), TypeConverter("ItemConverter")]
    public sealed class cCtrExpanderItem : cCtrDoubleBufferPanel
    {

        public Image mUpBtnImage = Resources.Arraw_UP;
        public Image UpBtnImage
        {
            get
            {
                return mUpBtnImage;
            }
            set
            {
                mUpBtnImage = value;
                Invalidate();
            }
        }
        public Image mDownBtnImage = Resources.Arraw_Down;
        public Image DownBtnImage
        {
            get
            {
                return mDownBtnImage;
            }
            set
            {
                mDownBtnImage = value;
                Invalidate();
            }
        }

        private readonly cCtrShadowLabel mLabelTitle = new cCtrShadowLabel();

        private Color mEndGradientColor = Color.White;


        private bool mExtend;
        private bool mTitleHovered;

        private LinearGradientMode mGradientMode = LinearGradientMode.Vertical;


        private Color mStartGradientColor = Color.Silver;


        [Description("그라데이션 모드를 설정 합니다."), RefreshProperties(RefreshProperties.Repaint)]
        public LinearGradientMode GradientMode
        {
            get { return mGradientMode; }
            set
            {
                mGradientMode = value;
                SetBackGround();
            }
        }

        [Description("그라데이션을 시작할 색상을 선택합니다.")]
        public Color StartGradientColor
        {
            get { return mStartGradientColor; }
            set
            {
                mStartGradientColor = value;
                SetBackGround();
            }
        }

        [Description("그라데이션의 마지막 색상을 선택합니다.")]
        public Color EndGradientColor
        {
            get { return mEndGradientColor; }
            set
            {
                mEndGradientColor = value;
                SetBackGround();
            }
        }

        [Description("펼쳤을 경우 아이템 패널의 크기를 지정합니다.")]
        public Size ExpanderSize // = new Size();
        { get; set; }

        [Description("펼쳐져 있는 상태를 나타 냅니다.")]
        public bool Extend
        {
            get { return mExtend; }
            set
            {
                if (Parent is cCtrExpanderPanel)
                    //if (m_Extend != value )
                {
                    mExtend = value;
                    Size = mExtend ? ExpanderSize : mLabelTitle.Size;

                    ChangedEvent?.Invoke(this, new cChangedEventArgs(eChangeType.Extend, -1));
                }
                else
                {
                    mExtend = true;
                    Size = ExpanderSize;
                }
                // Update the direction even when the panel size stays unchanged.
                SetBackGround();
            }
        }

        [Description("아이템의 이름을 지정합니다.")]
        public string TitleName { get { return mLabelTitle.Name; } set { mLabelTitle.Name = value; } }

        [Description("아이템의 텍스트를 지정합니다.")]
        public string TitleText { get { return mLabelTitle.Text; } set { mLabelTitle.Text = value; } }

        [Description("아이템 텍스트의 색상을 지정합니다.")]
        public new Color ForeColor { get { return mLabelTitle.ForeColor; } set { mLabelTitle.ForeColor = value; } }

        [Description("아이템 텍스트의 정렬 방식을 지정합니다.")]
        public ContentAlignment TextAlign
        {
            get { return mLabelTitle.TextAlign; }
            set { mLabelTitle.TextAlign = value; }
        }

        [Description("아이템 텍스트의 폰트를 지정합니다.")]
        public Font TextFont { get { return mLabelTitle.Font; } set { mLabelTitle.Font = value; } }

        [Description("아이템 텍스트바의 높이를 지정합니다.")]
        public int TitleHeight
        {
            get { return mLabelTitle.Height; }
            set
            {
                if (mLabelTitle.Height == value) return;
                mLabelTitle.Height = value;
                OnResize(new EventArgs());
                SetBackGround();
            }
        }

        public cCtrExpanderItem()
        {
            mLabelTitle.Dock = DockStyle.Top;
            mLabelTitle.AutoSize = false;
            mLabelTitle.Text = "   Title";
            mLabelTitle.Parent = this;
            mLabelTitle.BackColor = Color.Transparent;
            //lb_Title.BackColor = Color.White;
            mLabelTitle.TextAlign = ContentAlignment.MiddleLeft;
            mLabelTitle.Click += lb_Title_Click;
            mLabelTitle.Paint += lb_Title_Paint;
            mLabelTitle.MouseDown += lb_Title_MouseDown;
            mLabelTitle.MouseUp += lb_Title_MouseUp;
            mLabelTitle.ImageAlign = ContentAlignment.MiddleLeft;
            mLabelTitle.ForeColor = Color.Black;
            mLabelTitle.SizeChanged += lb_Title_SizeChanged;
            mLabelTitle.Cursor = Cursors.Hand;
            mLabelTitle.MouseEnter += TitleMouseEnter;
            mLabelTitle.MouseLeave += TitleMouseLeave;
            mLabelTitle.EnabledChanged += TitleEnabledChanged;
            // lb_Title.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            mLabelTitle.DrawShadow = false;
            mLabelTitle.DrawGradient = false;
            mLabelTitle.ShadowColor = Color.DimGray;
            mLabelTitle.XOffset = 0.1f;
            mLabelTitle.YOffset = 0.1f;
            mLabelTitle.ClickEventType = cCtrShadowLabel.eClickEventType.Bold;

            Resize += ExpanderItem_Resize;
            SizeChanged += ExpanderItem_SizeChanged;
            if (Parent is cCtrExpanderPanel) Dock = DockStyle.Top;


            mLabelTitle.Height = 30;
            //lb_Title.BorderStyle = BorderStyle.FixedSingle;
            //m_ExPanel.Parent = this;
            //m_ExPanel.BorderStyle = BorderStyle.Fixed3D;
            //m_ExPanel.Dock = DockStyle.Fill;
            //this.Padding = new Padding(10, 0, 10, 0);
            Size = mLabelTitle.Size;
            mLabelTitle.Paint += lb_Title_Paint;
            ExpanderSize = new Size(mLabelTitle.Width, mLabelTitle.Height*2);
        }

        public event ChangedEventHandler ChangedEvent;

        private void lb_Title_MouseUp(object pSender, MouseEventArgs p)
        {
           // this._mouseDownFlag = false;
            //lb_Title.BorderStyle = BorderStyle.None;
            //this.SetBackGround();
        }

        private void lb_Title_MouseDown(object pSender, MouseEventArgs p)
        {
            //this._mouseDownFlag = true;

            //lb_Title.BorderStyle = BorderStyle.Fixed3D;
           // this.SetBackGround();
        }

        private void ExpanderItem_SizeChanged(object pSender, EventArgs p)
        {
            mLabelTitle.Width = Width;
            // throw new Exception("The method or operation is not implemented.");
            SetBackGround();
        }

        private void ExpanderItem_Resize(object pSender, EventArgs p)
        {
            mLabelTitle.Width = Width;
            // throw new Exception("The method or operation is not implemented.");
            SetBackGround();
        }

        private void lb_Title_SizeChanged(object pSender, EventArgs p)
        {
            //''SetBackGround();

            //'' System.Diagnostics.Debug.WriteLine("lb_Title_SizeChanged");
        }

        private void TitleMouseEnter(object sender, EventArgs e)
        {
            mTitleHovered = true;
            SetBackGround();
        }

        private void TitleMouseLeave(object sender, EventArgs e)
        {
            mTitleHovered = false;
            SetBackGround();
        }

        private void TitleEnabledChanged(object sender, EventArgs e)
        {
            SetBackGround();
        }

        private void SetBackGround()
        {
            if (mLabelTitle == null || mLabelTitle.IsDisposed ||
                mLabelTitle.Width <= 5 || mLabelTitle.Height <= 0) return;

            using (var titleImage = new Bitmap(mLabelTitle.Width, mLabelTitle.Height))
            {
                using (var graphics = Graphics.FromImage(titleImage))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    var bounds = new Rectangle(0, 0, mLabelTitle.Width - 5, mLabelTitle.Height);
                    int radius = Math.Min((int)(mLabelTitle.Height * 0.4f),
                        Math.Min(bounds.Width, bounds.Height) / 2);
                    using (var path = CreateRoundedRectanglePath(bounds, radius))
                    using (var brush = new LinearGradientBrush(bounds, StartGradientColor,
                        EndGradientColor, GradientMode))
                        graphics.FillPath(brush, path);

                    if (Parent is cCtrExpanderPanel)
                    {
                        var iconBounds = new RectangleF(
                            mLabelTitle.Width - mLabelTitle.Height - 10, 0,
                            mLabelTitle.Height, mLabelTitle.Height);
                        if (cControlTheme.Enabled)
                        {
                            DrawExpandChevron(graphics, iconBounds);
                        }
                        else
                        {
                            // Keep explicitly supplied images for unthemed library users.
                            Image icon = Extend ? UpBtnImage : DownBtnImage;
                            if (icon != null) graphics.DrawImage(icon, iconBounds);
                            else DrawExpandChevron(graphics, iconBounds);
                        }
                    }
                }

                Image previous = mLabelTitle.Image;
                mLabelTitle.Image = (Image)titleImage.Clone();
                if (previous != null) previous.Dispose();
            }
        }

        private void DrawExpandChevron(Graphics graphics, RectangleF bounds)
        {
            float halfWidth = Math.Min(7f, bounds.Width * 0.22f);
            float halfHeight = halfWidth * 0.55f;
            float centerX = bounds.Left + bounds.Width / 2f;
            float centerY = bounds.Top + bounds.Height / 2f;
            float offset = Extend ? halfHeight : -halfHeight;
            Color color = cControlTheme.Enabled
                ? (!mLabelTitle.Enabled ? cControlTheme.Current.DisabledText
                    : mTitleHovered ? cControlTheme.Current.HoverText : cControlTheme.Current.Text)
                : mLabelTitle.ForeColor;

            using (var pen = new Pen(color, Math.Max(1.5f, bounds.Height * 0.06f)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                graphics.DrawLines(pen, new[]
                {
                    new PointF(centerX - halfWidth, centerY + offset),
                    new PointF(centerX, centerY - offset),
                    new PointF(centerX + halfWidth, centerY + offset)
                });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && mLabelTitle != null)
            {
                Image image = mLabelTitle.Image;
                mLabelTitle.Image = null;
                if (image != null) image.Dispose();
            }
            base.Dispose(disposing);
        }

        private GraphicsPath CreateRoundedRectanglePath(Rectangle pRect, int pCornerRadius)
        {
            var roundedRect = new GraphicsPath();
            if (pCornerRadius <= 0)
            {
                roundedRect.AddRectangle(pRect);
                return roundedRect;
            }
            roundedRect.AddArc(pRect.X, pRect.Y, pCornerRadius*2, pCornerRadius*2, 180, 90);
            roundedRect.AddLine(pRect.X + pCornerRadius, pRect.Y, pRect.Right - pCornerRadius*2, pRect.Y);
            roundedRect.AddArc(pRect.X + pRect.Width - pCornerRadius*2, pRect.Y, pCornerRadius*2, pCornerRadius*2, 270,
                90);
            roundedRect.AddLine(pRect.Right, pRect.Y + pCornerRadius*2, pRect.Right,
                pRect.Y + pRect.Height - pCornerRadius*2);

            roundedRect.AddArc(pRect.X + pRect.Width - pCornerRadius*2, pRect.Y + pRect.Height - pCornerRadius*2,
                pCornerRadius*2, pCornerRadius*2, 0, 90);

            roundedRect.AddLine(pRect.Right - pCornerRadius*2, pRect.Bottom, pRect.X + pCornerRadius*2, pRect.Bottom);
            roundedRect.AddArc(pRect.X, pRect.Bottom - pCornerRadius*2, pCornerRadius*2, pCornerRadius*2, 90, 90);
            roundedRect.AddLine(pRect.X, pRect.Bottom - pCornerRadius*2, pRect.X, pRect.Y + pCornerRadius*2);
            roundedRect.CloseFigure();
            return roundedRect;
        }


        private void lb_Title_Paint(object pSender, PaintEventArgs p)
        {
            //if(BackgroundImage != null)
            //e.Graphics.DrawImage(BackgroundImage, new Point()); 
            //using (Bitmap TitleBackGroundImage = new Bitmap(lb_Title.Width, lb_Title.Height))
            //{
            //    System.Diagnostics.Debug.WriteLine(lb_Title.Size);
            //    //Graphics g = Graphics.FromImage(TitleBackGroundImage);
            //    Graphics g = e.Graphics;
            //    g.SmoothingMode = SmoothingMode.AntiAlias;

            //    //CreateRoundedRectanglePath(new Rectangle(new Point(-10,0),new Size(this.Width,lb_Title.Height)), (int)(lb_Title.Size.Height * 0.5f));

            //    Rectangle Bound = new Rectangle(0, 0, lb_Title.Width - 5, (int)TitleBackGroundImage.PhysicalDimension.Height);

            //    GraphicsPath path = CreateRoundedRectanglePath(Bound, (int)(lb_Title.Size.Height * 0.4f));

            //    using (LinearGradientBrush back = new LinearGradientBrush(path.GetBounds(), StartGradientColor, EndGradientColor, GradientMode))
            //    {
            //        g.FillPath(back, path);
            //    }

            //    if (this.Parent is ExpanderPanel)
            //    {
            //        using (Image DrawImage = (Extend) ? (Image)ArrowImage[0].Clone() : (Image)ArrowImage[1].Clone())
            //        {

            //            g.DrawImage(DrawImage,
            //                new Rectangle(lb_Title.Right - lb_Title.Height - 10, 0, lb_Title.Height, lb_Title.Height),
            //                new Rectangle(0, 0, DrawImage.Width, DrawImage.Height),
            //                 GraphicsUnit.Pixel);
            //        }
            //    }

            //   // lb_Title.Image = (Image)TitleBackGroundImage.Clone();
            //}
        }

        private void lb_Title_Click(object pSender, EventArgs p)
        {
            Extend = !Extend;
            ChangedEvent?.Invoke(this, new cChangedEventArgs(eChangeType.Click, -1));
        }

        protected override void OnResize(EventArgs pEventargs)
        {
            // Size TitleSize = new Size(this.Width, this.TitleHeight);

            if (Extend && Size != mLabelTitle.Size) ExpanderSize = Size;
            // else this.Size = lb_Title.Size;

            //base.OnResize(eventargs);
        }


        //private void InitializeComponent()
        //{
        //    SuspendLayout();
        //    ResumeLayout(false);
        //}
    }
}