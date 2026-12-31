
using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using D2D1 = SharpDX.Direct2D1;
using DirectWrite = SharpDX.DirectWrite;
using DX = SharpDX;

namespace ImageDisplayPlus
{
    public partial class cCtrImageDisplayDx : UserControl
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


        protected event EventHandler DrawScaleChangedEvent = null;

        #region # Field #

        #region # Direct X Members #
        private readonly D2D1.Factory mDxFactory = new D2D1.Factory(D2D1.FactoryType.MultiThreaded);
        private D2D1.WindowRenderTarget mDxRenderMiniMap = null;

        protected D2D1.WindowRenderTarget mDxRenderMain = null;
        protected DirectWrite.TextFormat mTextFormat = null;
        protected DirectWrite.Factory mWriteFactory = new DirectWrite.Factory();
        #endregion

        protected readonly object mLock = new object();

        private Image mBaseImage;
        private Image mOverlayImage;
        private float mDrawScale = 1.0f;

        protected Point mCurrentMousePoint;
        protected Point mMouseDownPoint;
        protected float mMiniMapScale = 0.2f;

        private Rectangle[] mMenuRegionArray = null;
        #endregion

        #region # Properties #

        protected PointF ImageDrawPoint { get; private set; }

        /// <summary>
        /// 이미지 크기에 비례 하여 그리는 비율
        /// </summary>
        public float DrawScale
        {
            get { return mDrawScale; }
            protected set
            {
                if (mDrawScale != value)
                {
                    mDrawScale = value;
                    DrawScaleChangedEvent?.Invoke(this, new EventArgs());
                }
            }
        }

        /// <summary>
        /// Overlay Image 사용 유무
        /// </summary>
        protected bool UseOverlayImage { get; private set; }

        /// <summary>
        /// 화면 크로스 바 사용 유무
        /// </summary>
        [Category("ImageDisplay"), Description("화면 크로스 바 사용 유무")]
        public bool UseCrossBar { get; set; }

        /// <summary>
        /// 이미지 컨트롤 가능 여부 (확대, 축소 , 이동, 등)
        /// </summary>
        [Category("ImageDisplay"), Description("이미지 컨트롤 가능 여부 (확대, 축소 , 이동, 등)")]
        public bool CanImageContol { get; set; }

        /// <summary>
        /// 이미지 크기 변경 메뉴 표시 
        /// </summary>
        [Category("ImageDisplay"), Description("이미지 크기 변경 메뉴 표시")]
        public bool ShowMenu { get; set; }

        /// <summary>
        /// 좌측 하단에 마우스 위치 표시
        /// </summary>
        [Category("ImageDisplay"), Description("")]
        public bool ShowMousePosition { get; set; }

        /// <summary>
        /// 확대. 축소 비율 증가 값
        /// </summary>
        [Category("ImageDisplay"), Description("")]
        public float ZoomFactor { get; set; }

        /// <summary>
        /// 기본 이미지
        /// </summary>
        [Category("ImageDisplay"), Description("")]
        public Image BaseImage
        {
            get { return mBaseImage; }
            set
            {
                if (mBaseImage != null && ReferenceEquals(mBaseImage, value))
                {
                    // 같은 객체를 다시 지정하는 경우에도 변경된 픽셀을 새 영상 버전으로 취급합니다.
                    NotifyBaseImagePixelsChanged();
                    return;
                }

                lock (mLock)
                {
                    if (mDxDisposed) return;
                    if (!InvokeRequired) EndInteractiveZoom();
                    mVectorOverlay = null;
                    var firstImage = mBaseImage == null;
                    mBaseDisplay.InvalidateContent();
                    mMiniMapDisplay.InvalidateContent();
                    mBaseImage?.Dispose();
                    mBaseImage = null;
                    try
                    {
                        mBaseImage = value?.Clone() as Image;
                    }
                    catch (Exception error) { ReportDxError("Clone base image", error); }
                    System.Threading.Interlocked.Increment(ref mBaseImageVersion);
                    SetMiniMapSize();

                    if (firstImage)
                    {
                        ScaleSet(eSizeMenu.ZoomSize);
                    }
                    else
                    {
                        Rendering();
                    }
                }
            }
        }

        /// <summary>
        /// base image 위에 그려지는 이미지 레이어
        /// </summary>
        [Category("ImageDisplay"), Description("")]
        public Image OverlayImage
        {
            get { return mOverlayImage; }
            set
            {
                if (OverlayImage != null && value != null && OverlayImage.Equals(value)) return;
                if (OverlayImage == null && value == null && mVectorOverlay == null) return;

                lock (mLock)
                {
                    if (mDxDisposed) return;
                    mVectorOverlay = null;
                    mOverlayDisplay.InvalidateContent();
                    mOverlayImage?.Dispose();
                    mOverlayImage = null;
                    try { mOverlayImage = value?.Clone() as Image; }
                    catch (Exception error) { ReportDxError("Clone overlay image", error); }
                    Rendering();
                }
            }
        }

        ///// <summary>
        ///// 마우스 오른쪽 버튼 메뉴 사용 유무
        ///// </summary>
        //[Category("ImageDisplay"), Description("")]
        //public bool CanContextMenuStrip
        //{
        //    get { return ContextMenuStrip != null; }
        //    set { ContextMenuStrip = value ? contextMenuStrip1 : null; }
        //}

        /// <summary>
        /// 미니맵 표시 
        /// </summary>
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

                mMiniMapScale = Math.Max(0.01f, Math.Min(0.5f, mMiniMapScale));

                SetMiniMapSize();
            }
        }

        #endregion

        #region # Constructor #

        public cCtrImageDisplayDx()
        {
            InitializeComponent();
            pnMiniMap.Paint += pnMiniMap_Paint;

            ZoomFactor = 0.1f;

            mStringFormatCenter.Alignment = StringAlignment.Center;
            mStringFormatCenter.LineAlignment = StringAlignment.Center;
            mStringFormatLeft.Alignment = StringAlignment.Near;
            mStringFormatLeft.LineAlignment = StringAlignment.Center;

            // Direct2D는 OnPaint에서 창에 직접 그리므로 WinForms 이중 버퍼를 사용하지 않습니다.
            // 이중 버퍼를 사용하면 OnPaint가 끝날 때 Direct2D 화면이 덮여 깜박일 수 있습니다.
            DoubleBuffered = false;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.DoubleBuffer, false);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque, true);

            // 장치 자원은 UI 스레드에서 처음 화면을 그릴 때 생성합니다.



        }

        #endregion

        #region # Overrid Events #

        protected override void OnLoad(EventArgs e)
        {

            base.OnLoad(e);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            SetMiniMapSize();
            ResizeDxTarget(mDxRenderMain, ClientSize, "Resize main target");

            mMenuRegionArray = new Rectangle[Enum.GetValues(typeof(eSizeMenu)).Length];
            int idx = 0;

            foreach (eSizeMenu m in Enum.GetValues(typeof(eSizeMenu)))
            {
                mMenuRegionArray[idx++] = GetMenuRegoin(m);
                var r = GetMenuRegoin(m);
            }


            base.OnSizeChanged(e);
        }

        protected override void OnMouseDown(MouseEventArgs p)
        {
            Focus();

            mOverlayClickSnapshot = null;
            if (p.Button == MouseButtons.Left) BeginResultOverlayClick(p.Location);

            if (CanImageContol == false) return;

            if (p.Button == MouseButtons.Left)
            {
                mMouseDownPoint = p.Location;

                if (ShowMenu)
                {
                    foreach (var m in from eSizeMenu m in Enum.GetValues(typeof(eSizeMenu))
                                      where new Region(GetMenuRegoin(m)).IsVisible(p.Location)
                                      select m) ScaleSet(m);
                }
            }
            base.OnMouseDown(p);
        }

        protected override void OnMouseMove(MouseEventArgs p)
        {
            UpdateResultOverlayClick(p.Location);
            if (CanImageContol == false) return;

            if (p.Button == MouseButtons.Left)
            {
                PointF mousePoint = ImageDrawPoint;
                mousePoint.X -= (mMouseDownPoint.X - p.X) / DrawScale;
                mousePoint.Y -= (mMouseDownPoint.Y - p.Y) / DrawScale;
                ImageDrawPoint = mousePoint;

                mMouseDownPoint = p.Location;
                Cursor = Cursors.NoMove2D;
            }


            UpdateMouseLocation(p);
            if ((p.Button == MouseButtons.Left && Cursor == Cursors.NoMove2D) || ShowMousePosition) Rendering();//Invalidate();
            base.OnMouseMove(p);
        }

        protected override void OnMouseUp(MouseEventArgs p)
        {
            if (p.Button == MouseButtons.Left) CompleteResultOverlayClick(p.Location);
            else mOverlayClickSnapshot = null;
            mMouseDownPoint = Point.Empty;
            Cursor = Cursors.Default;
            base.OnMouseUp(p);
        }


        protected override void OnMouseWheel(MouseEventArgs p)
        {
            mOverlayClickSnapshot = null;
            Zoom(p.Location, p.Delta > 0);

            base.OnMouseWheel(p);
        }

        #endregion

        protected void UpdateMouseLocation(MouseEventArgs p)
        {
            if (ShowMousePosition)
            {
                mCurrentMousePoint.X = Convert.ToInt32((p.Location.X - ImageDrawPoint.X * DrawScale) / DrawScale);
                mCurrentMousePoint.Y = Convert.ToInt32((p.Location.Y - ImageDrawPoint.Y * DrawScale) / DrawScale);
            }
        }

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

        private void pnMiniMap_VisibleChanged(object sender, EventArgs e)
        {
            if (pnMiniMap.Visible == false) Rendering();
        }
        #endregion

        #region # Methods For OnPaint #

        private bool IsDesignerHosted()
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
            for (Control control = this; control != null; control = control.Parent)
            {
                if (control.Site != null && control.Site.DesignMode) return true;
            }
            return false;
        }

        protected override void OnPaint(PaintEventArgs p)
        {
            if (IsDesignerHosted())
            {
                // 디자이너에서는 DX 렌더링 대신 검정 배경만 그려 잔상을 지웁니다.
                p.Graphics.Clear(Color.Black);
                return;
            }
            RenderFrame();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (IsDesignerHosted()) e.Graphics.Clear(Color.Black);
        }

        private void pnMiniMap_Paint(object sender, PaintEventArgs e)
        {
            if (IsDesignerHosted()) e.Graphics.Clear(Color.Black);
        }

        private void pnMiniMap_Resize(object sender, EventArgs e)
        {
            ResizeDxTarget(mDxRenderMiniMap, pnMiniMap.ClientSize, "Resize minimap target");
        }

        #endregion

        #region # Methods #

        private PointF GetMousePosOnTheImage(PointF p)
        {
            var virtualImgMPos = new PointF
            {
                X = -(ImageDrawPoint.X - p.X / DrawScale),
                Y = -(ImageDrawPoint.Y - p.Y / DrawScale)
            };

            return virtualImgMPos;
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
            if (BaseImage == null) return;

            float ratio = pnMiniMap.Width / (float)BaseImage.Width;
            PointF ImageDownPosition = new PointF(pt.X / ratio * DrawScale, pt.Y / ratio * DrawScale);
            PointF ct = new PointF(Size.Width / 2, Size.Height / 2);
            PointF dt = ImageDrawPoint;
            dt.X = (ct.X - ImageDownPosition.X) / DrawScale;
            dt.Y = (ct.Y - ImageDownPosition.Y) / DrawScale;
            ImageDrawPoint = dt;
            Rendering();

        }

        private void SetMiniMapSize()
        {
            if (pnMiniMap == null || mDxDisposed) return;
            if (InvokeRequired)
            {
                // 이미지 설정 중 mLock을 점유할 수 있으므로 UI 스레드를 동기 호출하지 않습니다.
                if (IsHandleCreated && !IsDisposed)
                    BeginInvoke(new MethodInvoker(SetMiniMapSize));
                return;
            }
            lock (mLock)
            {
            Size mapSize;
            if (BaseImage != null)
            {
                float zommScale = Convert.ToSingle(Math.Min(1.0 * Height / BaseImage.Height, 1.0 * Width / BaseImage.Width));

                mapSize =
                    Size.Ceiling(new SizeF(BaseImage.Width * zommScale * mMiniMapScale, BaseImage.Height * zommScale * mMiniMapScale));
            }
            else
            {
                mapSize =
                   Size.Ceiling(new SizeF(Width * mMiniMapScale, Height * mMiniMapScale));
            }

            if (mapSize.Width == pnMiniMap.Width && mapSize.Height == pnMiniMap.Height) return;
                pnMiniMap.Size = new Size(Math.Max(1, mapSize.Width), Math.Max(1, mapSize.Height));
                pnMiniMap.Location = new Point(Width - pnMiniMap.Width, 0);
            Rendering();
            }
        }

        public void Zoom(Point pAnchor, bool pZoom)
        {
            if (CanImageContol == false) return;
            var virtualImgMPos = GetMousePosOnTheImage(pAnchor);

            var ds = DrawScale;

            var addScale = ds * ZoomFactor;
            if (pZoom) ds += addScale;
            else ds -= addScale;

            if (ds < 0.01) ds = 0.01f;

            BeginInteractiveZoom();
            DrawScale = ds;

            var imgMPos = GetMousePosOnTheImage(pAnchor);

            PointF dt = ImageDrawPoint;
            dt.X -= virtualImgMPos.X - imgMPos.X;
            dt.Y -= virtualImgMPos.Y - imgMPos.Y;
            ImageDrawPoint = dt;
            Rendering();
            //  Invalidate();
        }

        public void ScaleSet(eSizeMenu pM)
        {
            if (BaseImage == null) return;
            if (!InvokeRequired) EndInteractiveZoom();
            DrawScale = pM == eSizeMenu.RealSize
                ? 1
                : Convert.ToSingle(Math.Min(1.0 * Height / BaseImage.Height, 1.0 * Width / BaseImage.Width));

            ImageDrawPoint = new PointF((Width - BaseImage.Width * DrawScale) / 2, (Height - BaseImage.Height * DrawScale) / 2);

            ImageDrawPoint = new PointF(ImageDrawPoint.X / DrawScale, ImageDrawPoint.Y / DrawScale);

            Rendering();
        }

        public Point ToImagePoint(Point pPt)
        {
            Point result = new Point
            {
                X = Convert.ToInt32((pPt.X - ImageDrawPoint.X * DrawScale) / DrawScale),
                Y = Convert.ToInt32((pPt.Y - ImageDrawPoint.Y * DrawScale) / DrawScale)
            };

            return result;
        }
        #endregion//

        public void InitDx()
        {
            mTextFormat?.Dispose();
            mTextFormat = new DirectWrite.TextFormat(mWriteFactory, Font.Name, Font.Size);
        }

        public void CreateDefaultDxControl(System.Windows.Forms.Control pCtr, out D2D1.WindowRenderTarget pTarget)
        {

            D2D1.RenderTargetProperties mDxRenderProperties;
            D2D1.HwndRenderTargetProperties mDxHwndProperties;

            mDxRenderProperties = new D2D1.RenderTargetProperties(new D2D1.PixelFormat(DX.DXGI.Format.B8G8R8A8_UNorm, D2D1.AlphaMode.Premultiplied));
            mDxRenderProperties.DpiX = 96;
            mDxRenderProperties.DpiY = 96;

            mDxHwndProperties = new D2D1.HwndRenderTargetProperties
            {
                Hwnd = pCtr.Handle,
                PixelSize = new DX.Size2(Math.Max(1, pCtr.ClientSize.Width), Math.Max(1, pCtr.ClientSize.Height)),
                PresentOptions = D2D1.PresentOptions.None
            };

            pTarget = new D2D1.WindowRenderTarget(mDxFactory, mDxRenderProperties, mDxHwndProperties);
        }

        public D2D1.Bitmap ToDxBitmap2(D2D1.RenderTarget target, Image image,
            DX.DXGI.Format format = DX.DXGI.Format.R8G8B8A8_UNorm)
        {
            return ToDxBitmap(target, image, format);
        }

        public D2D1.Bitmap ToDxBitmap(D2D1.RenderTarget target, Image image,
            DX.DXGI.Format format = DX.DXGI.Format.R8G8B8A8_UNorm)
        {
            if (image == null) return null;
            try
            {
                var source = new Rectangle(Point.Empty, image.Size);
                return CreateDisplayBitmap(target, image, source,
                    BoundedBitmapSize(target, image.Size, 1, MaxDisplayBitmapSide));
            }
            catch (Exception error)
            {
                ReportDxError("Create display bitmap", error);
                throw;
            }
        }

        public virtual void OnUserRendering() { }

        public void OnRender() { Rendering(); }

        private int mRenderPosted;

        protected virtual void Rendering()
        {
            if (mDxDisposed || IsDisposed || Disposing || !IsHandleCreated || IsDesignerHosted()) return;
            if (InvokeRequired)
            {
                if (Interlocked.Exchange(ref mRenderPosted, 1) == 0)
                {
                    try
                    {
                        BeginInvoke(new MethodInvoker(delegate
                        {
                            Interlocked.Exchange(ref mRenderPosted, 0);
                            Rendering();
                        }));
                    }
                    catch (InvalidOperationException error)
                    {
                        Interlocked.Exchange(ref mRenderPosted, 0);
                        if (!IsDisposed && !Disposing) ReportDxError("Queue rendering", error);
                    }
                }
                return;
            }
            // WinForms가 다시 그리기 요청을 합치므로 이미지, 오버레이, 배율이 연속으로 바뀌거나
            // 마우스 입력이 몰려도 최신 상태를 기준으로 한 번만 그립니다.
            Invalidate();
        }

        private void RenderFrame()
        {
            if (mDxDisposed || IsDisposed || Disposing || !IsHandleCreated || IsDesignerHosted()) return;
            lock (mLock)
            {
                if (mRendering || mDxDisposed || ClientSize.Width <= 0 || ClientSize.Height <= 0 ||
                    DateTime.UtcNow < mNextRenderAttempt) return;
                mRendering = true;
                try
                {
                    EnsureDeviceResources();
                    long frameStarted = System.Diagnostics.Stopwatch.GetTimestamp();
                    RenderingScreen();
                    RecordPresentedFrame((System.Diagnostics.Stopwatch.GetTimestamp() - frameStarted) *
                        1000.0 / System.Diagnostics.Stopwatch.Frequency);
                    RenderingMiniMap();
                    mRenderRetryCount = 0;
                    mRenderRetryTimer?.Stop();
                }
                catch (Exception error) { HandleRenderFailure("Render frame", error); }
                finally { mRendering = false; }
            }
        }

        private void RenderingScreen()
        {
            var target = mDxRenderMain;
            target.BeginDraw();
            try
            {
                int abgr = BackColor.A | (BackColor.B << 8) | (BackColor.G << 16) | (BackColor.R << 24);
                target.Clear(DX.Color.FromAbgr(abgr));
                DrawDisplayImage(mBaseDisplay, mBaseImage);
                DrawPixelGrid();
                bool showAnnotations = ShowImageAnnotations;
                if (showAnnotations)
                {
                    DrawDisplayImage(mOverlayDisplay, mOverlayImage);
                    DrawVectorOverlay();
                }
                else
                {
                    // 숨겨진 검출 오버레이의 GPU 자원만 해제하고 원본 데이터는 보관합니다.
                    mOverlayDisplay.Dispose();
                }
                if (showAnnotations && UseCrossBar && mBaseImage != null)
                {
                    var rect = new DX.RectangleF(ImageDrawPoint.X * DrawScale, ImageDrawPoint.Y * DrawScale,
                        mBaseImage.Width * DrawScale, mBaseImage.Height * DrawScale);
                    using (var cross = new D2D1.SolidColorBrush(target, DX.Color.Red))
                    {
                        target.DrawLine(new DX.Vector2(rect.X, rect.Y + rect.Height / 2),
                            new DX.Vector2(rect.X + rect.Width, rect.Y + rect.Height / 2), cross);
                        target.DrawLine(new DX.Vector2(rect.X + rect.Width / 2, rect.Y),
                            new DX.Vector2(rect.X + rect.Width / 2, rect.Y + rect.Height), cross);
                    }
                }
                int fore = ForeColor.A | (ForeColor.B << 8) | (ForeColor.G << 16) | (ForeColor.R << 24);
                using (var brush = new D2D1.SolidColorBrush(target, DX.Color.FromAbgr(fore)))
                {
                    if (ShowMenu)
                    {
                        foreach (eSizeMenu menu in Enum.GetValues(typeof(eSizeMenu)))
                        {
                            var r = GetMenuRegoin(menu);
                            target.DrawText(menu.ToString(), mTextFormat,
                                new DX.RectangleF(r.X, r.Y, r.Width, r.Height), brush);
                        }
                    }
                    if (ShowMousePosition)
                    {
                        string text = string.Format("[X= {0}, Y= {1}]", mCurrentMousePoint.X, mCurrentMousePoint.Y);
                        target.DrawText(text, mTextFormat, new DX.RectangleF(0, Height - mMenuSize.Height - 5,
                            150, 20), brush);
                    }
                }
                if (showAnnotations) OnUserRendering();
                DrawAdditionalContent();
                if (showAnnotations) DrawViewportOverlay();
            }
            catch (Exception error)
            {
                ReportDxError("Draw main content", error);
                throw;
            }
            finally
            {
                // 트래커나 마스크를 그리다 실패해도 성공한 BeginDraw는 반드시 EndDraw로 마칩니다.
                target.EndDraw();
            }
        }

        public void RenderingMiniMap()
        {
            if (!mRendering || InvokeRequired) { Rendering(); return; }
            if (!pnMiniMap.Visible || mBaseImage == null || mDxRenderMiniMap == null) return;
            var target = mDxRenderMiniMap;
            var source = new Rectangle(Point.Empty, mBaseImage.Size);
            double scale = Math.Min((double)Math.Max(1, pnMiniMap.Width) / source.Width,
                (double)Math.Max(1, pnMiniMap.Height) / source.Height);
            UpdateDisplayBitmap(mMiniMapDisplay, target, mBaseImage, source,
                BoundedBitmapSize(target, source.Size, scale, 1024));
            target.BeginDraw();
            try
            {
                var mapRect = new DX.RectangleF(0, 0, pnMiniMap.Width, pnMiniMap.Height);
                target.DrawBitmap(mMiniMapDisplay.Bitmap, mapRect, 1, D2D1.BitmapInterpolationMode.Linear);
                float ratio = pnMiniMap.Width / (float)mBaseImage.Width;
                var visible = new DX.RectangleF(-ImageDrawPoint.X * ratio, -ImageDrawPoint.Y * ratio,
                    Width / DrawScale * ratio, Height / DrawScale * ratio);
                int gray = 180 | (0xc0 << 8) | (0xc0 << 16) | (0xc0 << 24);
                using (var brush = new D2D1.SolidColorBrush(target, DX.Color.FromAbgr(gray)))
                using (var rectangle = new D2D1.RectangleGeometry(mDxFactory, mapRect))
                using (var highlight = new D2D1.RectangleGeometry(mDxFactory, visible))
                using (var path = new D2D1.PathGeometry(mDxFactory))
                {
                    using (var sink = path.Open())
                    {
                        rectangle.Combine(highlight, D2D1.CombineMode.Xor, sink);
                        sink.Close();
                    }
                    target.FillGeometry(path, brush);
                }
            }
            catch (Exception error)
            {
                ReportDxError("Draw minimap", error);
                throw;
            }
            finally { target.EndDraw(); }
        }
    }
}
