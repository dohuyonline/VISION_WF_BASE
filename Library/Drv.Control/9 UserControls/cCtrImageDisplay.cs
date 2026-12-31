using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;


namespace Drv.Control
{
    public partial class cCtrImageDisplay : UserControl
    {
        #region # DEFINED #
        public enum eSizeMenu
        {
            /// <summary>
            ///     실제 크기
            /// </summary>
            RealSize = 0,

            /// <summary>
            ///     컨트롤 화면에 꽉찬 크기
            /// </summary>
            ZoomSize = 1
        } 
        #endregion

        #region # Private Readonly Members #

        /// <summary>
        ///     하단의 메뉴 크기
        /// </summary>
        private readonly Size mMenuSize = new Size(70, 20);

        /// <summary>
        ///     이미지 가운데 설정 Formet
        /// </summary>
        private readonly StringFormat mStringFormatCenter = new StringFormat();

        /// <summary>
        ///     이미지 왼쪽 설정 Formet
        /// </summary>
        private readonly StringFormat mStringFormatLeft = new StringFormat();

        #endregion

        #region # Field #
        private Image    mCrossBarImg;
        private Image    mBaseImage;
        private Image    mOverlayImage;

        protected Image  mBackgroundImg = null;
        protected Point  mCurrentMousePoint;
        protected Point  mMouseDownPoint;
        protected PointF mDrawPoint;
        protected float  mDrawScale = 1.0f;
        protected float  mMiniMapScale = 0.2f;

        #endregion

        #region # Properties #
        [Category("ImageDisplay"), Description("")]
        public bool  UseCrossBar       { get; set; }

        [Category("ImageDisplay"), Description("")]             
        public bool  CanImageContol    { get; set; }

        [Category("ImageDisplay"), Description("")]
        public bool  ShowMenu          { get; set; }

        [Category("ImageDisplay"), Description("")]
        public bool  ShowMousePosition { get; set; }

        [Category("ImageDisplay"), Description("")]
        public float ZoomFactor        { get; set; }

        [Category("ImageDisplay"), Description("")]
        public Image BaseImage
        {
            get { return mBaseImage; }
            set
            {
                var zoom = false;
                if (mBaseImage != null) mBaseImage.Dispose();
                else zoom = true;

                mBaseImage = value;

                if (mBaseImage == null) return;              
                if (mBaseImage.PixelFormat == PixelFormat.DontCare) return;

                if (zoom) ScaleSet(eSizeMenu.ZoomSize);

                if (mCrossBarImg == null || mCrossBarImg.Width != mBaseImage.Width
                    || mCrossBarImg.Height != mBaseImage.Height)
                {
                    mCrossBarImg = new Bitmap(mBaseImage.Width, mBaseImage.Height);
                    DrawCrossBar(mCrossBarImg);

                    SetMiniMapSize();

                    ScaleSet(eSizeMenu.ZoomSize);
                }
                DrawBackgroundImage();
                Invalidate();
            }
        }

        [Category("ImageDisplay"), Description("")]
        public Image OverlayImage
        {
            get { return mOverlayImage; }
            set
            {
                if (mOverlayImage != null) mOverlayImage.Dispose();
                mOverlayImage = value;
                Transparentize(mOverlayImage as Bitmap, Color.Black);
                DrawBackgroundImage();
                Invalidate();
            }
        }


        public void Transparentize(Bitmap pImage, Color pColor)
        {
            if(pImage is null) return;

            Color targetColor = pColor;
            pImage.MakeTransparent(targetColor); 

        }

        [Category("ImageDisplay"), Description("")]
        public bool CanContextMenuStrip
        {
            get { return ContextMenuStrip != null; }
            set { ContextMenuStrip = value ? contextMenuStrip1 : null; }
        }

        [Category("ImageDisplay"), Description("")]
        public bool ShowMiniMap
        {
            get
            {
                try
                {
                    return pnMiniMap.Visible;
                }
                catch
                {
                    return false;
                }
            }
            set
            {
                try
                {
                    if (pnMiniMap.Visible != value)
                    {
                        pnMiniMap.Visible = value;
                        SetMiniMapSize();
                    }

                }
                catch
                {
                    // ignored
                }
            }
        }

        [Category("ImageDisplay"), Description("")]
        public float MiniMapScale
        {
            get { return mMiniMapScale; }
            set
            {
                mMiniMapScale = value;

                if (mMiniMapScale > 0.5) mMiniMapScale = 0.5f;

                SetMiniMapSize();
                Invalidate();
            }
        }

        #endregion

        #region # Constructor #

        public cCtrImageDisplay()
        {
            InitializeComponent();

            ZoomFactor = 0.03f;

            mStringFormatCenter.Alignment = StringAlignment.Center;
            mStringFormatCenter.LineAlignment = StringAlignment.Center;
            mStringFormatLeft.Alignment = StringAlignment.Near;
            mStringFormatLeft.LineAlignment = StringAlignment.Center;
        }

        #endregion

        #region # Overrid Events #

        protected override void OnSizeChanged(EventArgs e)
        {
            SetMiniMapSize();
            base.OnSizeChanged(e);
        }

        protected override void OnMouseDown(MouseEventArgs p)
        {
            Focus();

            if (CanImageContol == false) return;

            if (p.Button == MouseButtons.Left)
            {
                mMouseDownPoint = p.Location;

                if (ShowMenu)
                    foreach (
                        var m in
                            from eSizeMenu m in Enum.GetValues(typeof(eSizeMenu))
                            where new Region(GetMenuRegoin(m)).IsVisible(p.Location)
                            select m) ScaleSet(m);
            }
            base.OnMouseDown(p);
        }

        protected override void OnMouseMove(MouseEventArgs p)
        {
            if (CanImageContol == false) return;

            if (p.Button == MouseButtons.Left)
            {
                mDrawPoint.X -= (mMouseDownPoint.X - p.X) / mDrawScale;
                mDrawPoint.Y -= (mMouseDownPoint.Y - p.Y) / mDrawScale;
                mMouseDownPoint = p.Location;
                Cursor = Cursors.NoMove2D;
            }

            if (ShowMousePosition)
            {
                mCurrentMousePoint.X = Convert.ToInt32((p.Location.X - mDrawPoint.X * mDrawScale) / mDrawScale);
                mCurrentMousePoint.Y = Convert.ToInt32((p.Location.Y - mDrawPoint.Y * mDrawScale) / mDrawScale);
            }

            if (ShowMousePosition)
            {
                Rectangle rc = new Rectangle(new Point(0, Height - mMenuSize.Height - 5), new Size(150, 20));
                Invalidate(rc);
            }

            if (p.Button == MouseButtons.Left && Cursor == Cursors.NoMove2D) Invalidate();
            base.OnMouseMove(p);
        }

        protected override void OnMouseUp(MouseEventArgs p)
        {
            mMouseDownPoint = Point.Empty;
            Cursor = Cursors.Default;
            base.OnMouseUp(p);
        }


        protected override void OnMouseWheel(MouseEventArgs p)
        {
            Zoom(p.Location, p.Delta > 0);

            base.OnMouseWheel(p);
        }

        #endregion

        #region # Events #
        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog FileDialog = new SaveFileDialog())
                {
                    FileDialog.Filter = "Image File (*.png)|*.png";
                    FileDialog.ShowDialog();

                    using (System.IO.FileStream sw = new System.IO.FileStream(FileDialog.FileName, System.IO.FileMode.Create))
                    {
                        BaseImage.Save(sw, System.Drawing.Imaging.ImageFormat.Png);

                    }
                }
            }
            catch (Exception ex) { cPopupMsgBox.Show(ex.Message + ex.StackTrace); }
        }

        private void ToolStripMenuItem_Click(object pSender, EventArgs p)
        {
            if (BaseImage != null) ScaleSet(pSender.Equals(ts_RealSize) ? eSizeMenu.RealSize : eSizeMenu.ZoomSize);
        }

        private void pnMiniMap_MouseDown(object sender, MouseEventArgs e)
        {
            MoveDrawPointByMiniMap(e.Location);
        }

        private void pnMiniMap_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left) MoveDrawPointByMiniMap(e.Location);
        } 
        #endregion

        #region # Methods For OnPaint #

        private void DrawBackgroundImage()
        {
            mBackgroundImg = MergeImage(BaseImage, (UseCrossBar) ? mCrossBarImg : null, OverlayImage);
        }

        private void DrawMiniMap(Graphics pMiniGraphic = null)
        {
            if (!pnMiniMap.Visible || BaseImage == null) return;
            try
            {
                using (Image miniMapImage = new Bitmap(pnMiniMap.Width, pnMiniMap.Height))
                {
                    using (var g = Graphics.FromImage(miniMapImage))
                    {
                        g.DrawImage(mBackgroundImg, new RectangleF(new Point(), miniMapImage.Size));

                        if (UseCrossBar && mCrossBarImg != null) g.DrawImage(mCrossBarImg, new RectangleF(new Point(), miniMapImage.Size));

                        using (Brush tranparentBrush = new SolidBrush(Color.FromArgb(180, 0xc0, 0xc0, 0xc0)))
                        using (var highlightRegion =  new Region(new Rectangle(0, 0, pnMiniMap.Width, pnMiniMap.Height)))
                        {
                            var ratio = miniMapImage.Width / (float)BaseImage.Width;
                            var highlightingRect = new RectangleF
                                                   {
                                                       X = -mDrawPoint.X * ratio,
                                                       Y = -mDrawPoint.Y * ratio,
                                                       Width = Width / mDrawScale * ratio,
                                                       Height = Height / mDrawScale * ratio
                                                   };


                            if (highlightingRect.Width > 0 && highlightingRect.Height > 0) highlightRegion.Exclude(highlightingRect);
                            g.FillRegion(tranparentBrush, highlightRegion);
                        }
                    }

                    if (pMiniGraphic == null) pMiniGraphic = pnMiniMap.CreateGraphics();

                    pMiniGraphic.DrawImage(miniMapImage, new RectangleF(new Point(), miniMapImage.Size));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
            if (pMiniGraphic != null) pMiniGraphic.Dispose();
        }

        protected void ReDraw(Graphics pG)
        {
            try
            {
                if (BaseImage             == null) return;
                if (BaseImage.PixelFormat == PixelFormat.DontCare)return;
                RectangleF destRec = new RectangleF(mDrawPoint.X * mDrawScale, mDrawPoint.Y * mDrawScale, BaseImage.Width * mDrawScale, BaseImage.Height * mDrawScale);
                pG.DrawImage(mBackgroundImg, destRec);

                using (var br = new SolidBrush(ForeColor))
                {
                    if (ShowMenu)
                        foreach (eSizeMenu m in Enum.GetValues(typeof(eSizeMenu)))
                        {

                            var r = GetMenuRegoin(m);
                            pG.DrawString(m.ToString(), Font, br, r, mStringFormatCenter);
                        }

                    if (ShowMousePosition)
                    {
                        var r = new Rectangle(new Point(0, Height - mMenuSize.Height - 5), new Size(150, 20));
                        pG.DrawString(
                            string.Format("[X= {0}, Y= {1}]", mCurrentMousePoint.X, mCurrentMousePoint.Y),
                            Font, br, r, mStringFormatLeft);
                    }
                }

                DrawMiniMap();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        protected override void OnPaint(PaintEventArgs p) { base.OnPaint(p); ReDraw(p.Graphics); }

        #endregion

        #region # Methods #

        private PointF GetMousePosOnTheImage(PointF p)
        {
            var virtualImgMPos = new PointF
                                 {
                                     X = -(mDrawPoint.X - p.X / mDrawScale),
                                     Y = -(mDrawPoint.Y - p.Y / mDrawScale)
                                 };


            return virtualImgMPos;
        }

        private Rectangle GetPositionRegoin()
        {
            var pt = new Point(5, Height - mMenuSize.Height - 5);

            return new Rectangle(pt, mMenuSize);
        }

        private Rectangle GetMenuRegoin(eSizeMenu pM)
        {
            var i = Convert.ToInt32(pM);

            var pt = new Point(Width - mMenuSize.Width - 5 - mMenuSize.Width * i,
                Height - mMenuSize.Height - 5);

            return new Rectangle(pt, mMenuSize);
        }

        private void MoveDrawPointByMiniMap(Point pt)
        {
            if(BaseImage is null) return;

            var ratio = pnMiniMap.Width / (float)BaseImage.Width;
            PointF ImageDownPosition = new PointF(pt.X / ratio * mDrawScale, pt.Y / ratio * mDrawScale);
            PointF ct = new PointF(Size.Width / 2, Size.Height / 2);
            mDrawPoint.X = (ct.X - ImageDownPosition.X) / mDrawScale;
            mDrawPoint.Y = (ct.Y - ImageDownPosition.Y) / mDrawScale;
            Invalidate();
        }

        private void SetMiniMapSize()
        {
            if (BaseImage != null)
            {
                float zommScale = Convert.ToSingle(Math.Min(1.0 * Height / BaseImage.Height, 1.0 * Width / BaseImage.Width));

                pnMiniMap.Size =
                    Size.Ceiling(new SizeF((BaseImage.Width * zommScale) * mMiniMapScale,
                        (BaseImage.Height * zommScale) * mMiniMapScale));
               
            }
            else
            {
                pnMiniMap.Size =
                   Size.Ceiling(new SizeF(Width * mMiniMapScale,Height * mMiniMapScale));
            }
            pnMiniMap.Location = new Point(Width - pnMiniMap.Width, 0);
            pnMiniMap.Invalidate();                   
        }

        protected unsafe void DrawCrossBar(Image pImg, int pOffsetX = 0, int pOffsetY = 0)
        {
            if (pImg == null) throw new NullReferenceException(" pImage는 null일수 없습니다.");
            int width = pImg.Width, height = pImg.Height;

            if (pImg.PixelFormat == PixelFormat.Format8bppIndexed)
            {
                if (!(pImg is Bitmap src))
                    throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                BitmapData data = null;

                try
                {
                    data = src.LockBits(new Rectangle(Point.Empty, src.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format8bppIndexed);
                    var pointer = (byte*)data.Scan0.ToPointer();

                    for (var x = 0; x < width; x++)
                    {
                        *(pointer + data.Stride * (height / 2 + pOffsetY - 1) + x) = 255;
                        *(pointer + data.Stride * (height / 2 + pOffsetY + 1) + x) = 255;
                    }
                    for (var y = 0; y < height; y++)
                    {
                        *(pointer + y * data.Stride + (width / 2 + pOffsetX - 1)) = 255;
                        *(pointer + y * data.Stride + (width / 2 + pOffsetX + 1)) = 255;
                    }

                    for (var x = 0; x < width; x++) *(pointer + data.Stride * (height / 2 + pOffsetY + 0) + x) = 0;
                    for (var y = 0; y < height; y++) *(pointer + y * data.Stride + (width / 2 + pOffsetX + 0)) = 0;
                }
                finally
                {
                    if (data != null) src.UnlockBits(data);
                }
            }
            else
                using (var g = Graphics.FromImage(pImg))
                using (var pen = new Pen(Color.Red, 1))
                {
                    //가로선
                    g.DrawLine(pen, new Point(0, height / 2 + pOffsetY), new Point(width, height / 2 + pOffsetY));

                    //세로 선
                    g.DrawLine(pen, new Point(width / 2 + pOffsetX, 0), new Point(width / 2 + pOffsetX, height));
                }
        }

        protected static Image MergeImage(params Image[] pLayer)
        {
            if (pLayer[0] == null) return null;

            var output = new Bitmap(pLayer[0].Width, pLayer[0].Height, PixelFormat.Format32bppArgb);

            using (var grp = Graphics.FromImage(output))
            {
                for (int i = 0; i < pLayer.Length; i++)
                {
                    if(pLayer[i] != null) grp.DrawImage(pLayer[i], Point.Empty);
                }
            }
            return output;
        }

        protected static Image MergeImage(Image pLayer1, Image pLayer2)
        {
            if (pLayer1 == null) throw new NullReferenceException(" pLayer1는 null일수 없습니다.");
            if (pLayer2 == null) throw new NullReferenceException(" pLayer2는 null일수 없습니다.");
            var output = new Bitmap(pLayer1.Width, pLayer1.Height, PixelFormat.Format32bppArgb);

            using (var grp = Graphics.FromImage(output))
            {
                grp.DrawImage(pLayer1, Point.Empty);
                grp.DrawImage(pLayer2, Point.Empty);
            }

            return output;
        }

        public void Zoom(Point pAnchor, bool pZoom)
        {
            if (CanImageContol == false) return;
            var virtualImgMPos = GetMousePosOnTheImage(pAnchor);

            var ds = mDrawScale;

            var addScale = ds * ZoomFactor;
            if (pZoom) ds += addScale;
            else ds -= addScale;

            if (ds < 0.1) ds = 0.1f;

            mDrawScale = ds;

            var imgMPos = GetMousePosOnTheImage(pAnchor);

            mDrawPoint.X -= virtualImgMPos.X - imgMPos.X;
            mDrawPoint.Y -= virtualImgMPos.Y - imgMPos.Y;

            Invalidate();
        }

        public void ScaleSet(eSizeMenu pM)
        {
            if (BaseImage == null) return;
            mDrawScale = pM == eSizeMenu.RealSize
                ? 1
                : Convert.ToSingle(Math.Min(1.0 * Height / BaseImage.Height, 1.0 * Width / BaseImage.Width));

            mDrawPoint = new PointF((Width - BaseImage.Width * mDrawScale) / 2, (Height - BaseImage.Height * mDrawScale) / 2);
                
            mDrawPoint = new PointF(mDrawPoint.X / mDrawScale, mDrawPoint.Y / mDrawScale);

            Invalidate();
        }

        #endregion
    }
}