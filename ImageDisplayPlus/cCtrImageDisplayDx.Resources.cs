using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using D2D1 = SharpDX.Direct2D1;
using DX = SharpDX;

namespace ImageDisplayPlus
{
    public partial class cCtrImageDisplayDx
    {
        // ROI와 검사에 사용하는 CPU 이미지는 원본 해상도를 유지합니다.
        // 화면에 필요한 영역만 크기를 제한하여 GPU에 전달합니다.
        private const int MaxDisplayBitmapSide = 4096;
        private const long MaxDisplayBitmapPixels = 16L * 1024 * 1024;
        private readonly DisplayBitmap mBaseDisplay = new DisplayBitmap();
        private readonly DisplayBitmap mOverlayDisplay = new DisplayBitmap();
        private readonly DisplayBitmap mMiniMapDisplay = new DisplayBitmap();
        private bool mRendering;
        private bool mDxDisposed;
        private System.Windows.Forms.Timer mRenderRetryTimer;
        private System.Windows.Forms.Timer mZoomFinishTimer;
        private bool mInteractiveZoom;
        private int mRenderRetryCount;
        private DateTime mNextRenderAttempt;
        private string mLastDxError;
        private DateTime mLastDxErrorTime;
        private static readonly object DxLogLock = new object();
        private long mBaseImageVersion;

        /// <summary>영상 교체나 픽셀 변경마다 증가합니다. 확대·이동·오버레이 변경에는 증가하지 않습니다.</summary>
        [System.ComponentModel.Browsable(false)]
        public long BaseImageVersion { get { return System.Threading.Interlocked.Read(ref mBaseImageVersion); } }

        /// <summary>BaseImage의 픽셀을 직접 수정한 경우 호출하여 표시 및 검출 캐시를 갱신합니다.</summary>
        public void NotifyBaseImagePixelsChanged()
        {
            lock (mLock)
            {
                if (mDxDisposed) return;
                System.Threading.Interlocked.Increment(ref mBaseImageVersion);
                mBaseDisplay.InvalidateContent();
                mMiniMapDisplay.InvalidateContent();
                mVectorOverlay = null;
                Rendering();
            }
        }

        protected sealed class DisplayBitmap : IDisposable
        {
            internal D2D1.Bitmap Bitmap;
            internal Image Image;
            internal Rectangle Source;
            internal Size UploadSize;
            internal D2D1.RenderTarget Target;
            internal double ScaleLevel;
            internal D2D1.Bitmap Overview;
            internal Image OverviewImage;
            internal D2D1.RenderTarget OverviewTarget;
            internal Bitmap Staging;
            internal Bitmap OverviewStaging;

            public void InvalidateContent()
            {
                Image = null;
                OverviewImage = null;
            }

            public void Dispose()
            {
                Bitmap?.Dispose();
                Bitmap = null;
                Overview?.Dispose();
                Overview = null;
                OverviewImage = null;
                OverviewTarget = null;
                Staging?.Dispose();
                Staging = null;
                OverviewStaging?.Dispose();
                OverviewStaging = null;
                Image = null;
                Target = null;
                Source = Rectangle.Empty;
                UploadSize = Size.Empty;
                ScaleLevel = 0;
            }
        }

        protected virtual void DiscardAdditionalDeviceResources() { }
        protected virtual void DrawAdditionalContent() { }

        // 편집 모드에 따라 검출 오버레이와 원본 위의 보조 표시를 함께 숨길 수 있습니다.
        protected virtual bool ShowImageAnnotations { get { return true; } }

        protected void DiscardDeviceResources()
        {
            // 마스크를 포함하여 렌더링 대상에 종속된 자원을 모두 해제합니다.
            DiscardAdditionalDeviceResources();
            mBaseDisplay.Dispose();
            mOverlayDisplay.Dispose();
            mMiniMapDisplay.Dispose();
            mDxRenderMiniMap?.Dispose();
            mDxRenderMiniMap = null;
            mDxRenderMain?.Dispose();
            mDxRenderMain = null;
        }

        private void EnsureDeviceResources()
        {
            if (mDxRenderMain == null)
                CreateDefaultDxControl(this, out mDxRenderMain);
            if (mDxRenderMiniMap == null && pnMiniMap.Visible)
                CreateDefaultDxControl(pnMiniMap, out mDxRenderMiniMap);
            if (mTextFormat == null) InitDx();
        }

        // UI 표시 대기열에서만 호출하며, 독립된 표시용 이미지와 오버레이의 소유권을 받습니다.
        // 검사 중인 원본 이미지는 이 메서드에 직접 전달하지 않습니다.
        private void ApplyOwnedFrame(Image image, Image overlay, bool fitIfSizeChanged, cDisplayOverlay[] vectorOverlay)
        {
            bool adopted = false;
            try
            {
                lock (mLock)
                {
                    if (mDxDisposed || IsDisposed || Disposing) return;
                    Size oldSize = mBaseImage == null ? Size.Empty : mBaseImage.Size;
                    Size newSize = image == null ? Size.Empty : image.Size;
                    Image oldBase = mBaseImage;
                    Image oldOverlay = mOverlayImage;
                    mBaseImage = image;
                    System.Threading.Interlocked.Increment(ref mBaseImageVersion);
                    mOverlayImage = overlay;
                    mVectorOverlay = vectorOverlay;
                    adopted = true;
                    mBaseDisplay.InvalidateContent();
                    mOverlayDisplay.InvalidateContent();
                    mMiniMapDisplay.InvalidateContent();
                    if (!ReferenceEquals(oldBase, image) && !ReferenceEquals(oldBase, overlay)) oldBase?.Dispose();
                    if (!ReferenceEquals(oldOverlay, oldBase) && !ReferenceEquals(oldOverlay, image) &&
                        !ReferenceEquals(oldOverlay, overlay)) oldOverlay?.Dispose();
                    SetMiniMapSize();
                    if (fitIfSizeChanged && image != null && oldSize != newSize)
                        ScaleSet(eSizeMenu.ZoomSize);
                    else Rendering();
                }
            }
            finally
            {
                if (!adopted)
                {
                    image?.Dispose();
                    if (!ReferenceEquals(image, overlay)) overlay?.Dispose();
                }
            }
        }

        private void DisposeDxResources()
        {
            DisposeFrameQueue();
            lock (mLock)
            {
                if (mDxDisposed) return;
                mDxDisposed = true;
                mRenderRetryTimer?.Stop();
                mRenderRetryTimer?.Dispose();
                mRenderRetryTimer = null;
                EndInteractiveZoom();
                mZoomFinishTimer?.Dispose();
                mZoomFinishTimer = null;
                DiscardDeviceResources();
                mBaseImage?.Dispose();
                mBaseImage = null;
                System.Threading.Interlocked.Increment(ref mBaseImageVersion);
                mOverlayImage?.Dispose();
                mOverlayImage = null;
                mVectorOverlay = null;
                mTextFormat?.Dispose();
                mTextFormat = null;
                mWriteFactory?.Dispose();
                mDxFactory?.Dispose();
                mStringFormatCenter.Dispose();
                mStringFormatLeft.Dispose();
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            ResetFrameQueueForHandleDestroyed();
            lock (mLock)
            {
                System.Threading.Interlocked.Exchange(ref mRenderPosted, 0);
                mRenderRetryTimer?.Stop();
                EndInteractiveZoom();
                mNextRenderAttempt = DateTime.MinValue;
                DiscardDeviceResources();
            }
            base.OnHandleDestroyed(e);
        }

        protected void ReportDxError(string operation, Exception error)
        {
            string message = string.Format(
                "[DirectX] {0} ({1}) {2}; HRESULT=0x{3:X8}; image={4}; client={5}; scale={6}\r\n{7}",
                Name, GetType().Name, operation, error.HResult,
                mBaseImage == null ? "none" : mBaseImage.Size.ToString(), ClientSize, DrawScale, error);
            // 드라이버 오류가 반복되어도 화면을 그릴 때마다 로그가 쌓이지 않게 제한합니다.
            if (message == mLastDxError && (DateTime.UtcNow - mLastDxErrorTime).TotalSeconds < 5) return;
            mLastDxError = message;
            mLastDxErrorTime = DateTime.UtcNow;
            Trace.TraceError(message);
            try
            {
                lock (DxLogLock)
                {
                    string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "VisionBase", "Diagnostics");
                    Directory.CreateDirectory(folder);
                    string path = Path.Combine(folder, "DirectX-" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                    if (!File.Exists(path) || new FileInfo(path).Length < 5 * 1024 * 1024)
                        File.AppendAllText(path, DateTime.Now.ToString("O") + " " + message + Environment.NewLine);
                }
            }
            catch (Exception loggingError)
            {
                Trace.TraceError("[DirectX] Could not write diagnostic log: " + loggingError.Message);
            }
        }

        private void HandleRenderFailure(string operation, Exception error)
        {
            ReportDxError(operation, error);
            if (error is DX.SharpDXException || error is ObjectDisposedException)
                DiscardDeviceResources();
            mNextRenderAttempt = DateTime.UtcNow.AddMilliseconds(500);
            // 정지 이미지도 복구를 시도하되 자동 재시도는 세 번으로 제한합니다.
            if (!mDxDisposed && IsHandleCreated && !InvokeRequired && ++mRenderRetryCount <= 3)
            {
                if (mRenderRetryTimer == null)
                {
                    mRenderRetryTimer = new System.Windows.Forms.Timer { Interval = 550 };
                    mRenderRetryTimer.Tick += delegate
                    {
                        mRenderRetryTimer.Stop();
                        Rendering();
                    };
                }
                mRenderRetryTimer.Start();
            }
        }

        private Rectangle VisibleImageRegion(Image image)
        {
            double scale = Math.Max(0.0001, DrawScale);
            int left = (int)Math.Max(0, Math.Min(image.Width, Math.Floor(-ImageDrawPoint.X)));
            int top = (int)Math.Max(0, Math.Min(image.Height, Math.Floor(-ImageDrawPoint.Y)));
            int right = (int)Math.Max(left, Math.Min(image.Width, Math.Ceiling(ClientSize.Width / scale - ImageDrawPoint.X)));
            int bottom = (int)Math.Max(top, Math.Min(image.Height, Math.Ceiling(ClientSize.Height / scale - ImageDrawPoint.Y)));
            return Rectangle.FromLTRB(left, top, right, bottom);
        }

        private void BeginInteractiveZoom()
        {
            if (mDxDisposed) return;
            mInteractiveZoom = true;
            if (mZoomFinishTimer == null)
            {
                mZoomFinishTimer = new System.Windows.Forms.Timer { Interval = 150 };
                mZoomFinishTimer.Tick += delegate
                {
                    EndInteractiveZoom();
                    Rendering();
                };
            }
            mZoomFinishTimer.Stop();
            mZoomFinishTimer.Start();
        }

        private void EndInteractiveZoom()
        {
            mInteractiveZoom = false;
            mZoomFinishTimer?.Stop();
        }

        private static Size BoundedBitmapSize(D2D1.RenderTarget target, Size source, double scale, int sideLimit)
        {
            int maximum = Math.Max(1, Math.Min(sideLimit, target.MaximumBitmapSize));
            double ratio = Math.Min(1, Math.Max(0.0001, scale));
            ratio = Math.Min(ratio, Math.Min((double)maximum / source.Width, (double)maximum / source.Height));
            ratio = Math.Min(ratio, Math.Sqrt((double)MaxDisplayBitmapPixels / ((long)source.Width * source.Height)));
            return new Size(Math.Max(1, (int)Math.Floor(source.Width * ratio)),
                Math.Max(1, (int)Math.Floor(source.Height * ratio)));
        }

        private D2D1.Bitmap CreateDisplayBitmap(D2D1.RenderTarget target, Image image, Rectangle source, Size upload)
        {
            Bitmap staging = null;
            try { return UploadDisplayBitmap(target, image, source, upload, ref staging, null); }
            finally { staging?.Dispose(); }
        }

        private D2D1.Bitmap UploadDisplayBitmap(D2D1.RenderTarget target, Image image, Rectangle source,
            Size upload, ref Bitmap staging, D2D1.Bitmap reusable)
        {
            if (staging == null || staging.Size != upload)
            {
                staging?.Dispose();
                staging = new Bitmap(upload.Width, upload.Height, PixelFormat.Format32bppPArgb);
            }
            // 카메라 픽셀을 직접 추출하고, 지원하지 않는 이미지 형식은 GDI로 변환합니다.
            if (!CopyDisplayPixels(image as Bitmap, source, staging))
            {
                using (var graphics = Graphics.FromImage(staging))
                {
                    graphics.CompositingMode = CompositingMode.SourceCopy;
                    graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                    graphics.PixelOffsetMode = PixelOffsetMode.Half;
                    graphics.DrawImage(image, new Rectangle(Point.Empty, upload), source, GraphicsUnit.Pixel);
                }
            }
            BitmapData data = staging.LockBits(new Rectangle(Point.Empty, upload), ImageLockMode.ReadOnly,
                PixelFormat.Format32bppPArgb);
            try
            {
                if (reusable != null && !reusable.IsDisposed &&
                    reusable.PixelSize.Width == upload.Width && reusable.PixelSize.Height == upload.Height)
                {
                    reusable.CopyFromMemory(data.Scan0, data.Stride);
                    return reusable;
                }
                var properties = new D2D1.BitmapProperties(
                    new D2D1.PixelFormat(DX.DXGI.Format.B8G8R8A8_UNorm, D2D1.AlphaMode.Premultiplied), 96, 96);
                return new D2D1.Bitmap(target, new DX.Size2(upload.Width, upload.Height),
                    new DX.DataPointer(data.Scan0, checked(data.Stride * upload.Height)), data.Stride, properties);
            }
            finally { staging.UnlockBits(data); }
        }

        private void UpdateDisplayBitmap(DisplayBitmap cache, D2D1.RenderTarget target, Image image,
            Rectangle source, Size upload)
        {
            if (cache.Bitmap != null && !cache.Bitmap.IsDisposed && cache.Image == image &&
                cache.Target == target && cache.Source == source && cache.UploadSize == upload) return;
            // 같은 이미지를 확대할 때는 기존 전체 화면 이미지를 미리보기로 재사용합니다.
            // 새 프레임은 미리보기를 별도로 만들지 않고 표시 영역만 변환해 전달합니다.
            if (cache.Bitmap != null && !cache.Bitmap.IsDisposed && cache.Image == image && cache.Target == target &&
                cache.Source == new Rectangle(Point.Empty, image.Size) && source != cache.Source &&
                cache.OverviewImage != image)
            {
                cache.Overview?.Dispose();
                cache.Overview = cache.Bitmap;
                cache.OverviewImage = image;
                cache.OverviewTarget = target;
                cache.Bitmap = null;
            }
            var replacement = UploadDisplayBitmap(target, image, source, upload, ref cache.Staging,
                cache.Target == target ? cache.Bitmap : null);
            var previous = cache.Bitmap;
            cache.Bitmap = replacement;
            cache.Image = image;
            cache.Target = target;
            cache.Source = source;
            cache.UploadSize = upload;
            if (!ReferenceEquals(previous, replacement)) previous?.Dispose();
        }

        private void EnsureOverview(DisplayBitmap cache, Image image)
        {
            if (cache.Overview != null && !cache.Overview.IsDisposed &&
                cache.OverviewImage == image && cache.OverviewTarget == mDxRenderMain) return;
            var wholeImage = new Rectangle(Point.Empty, image.Size);
            var replacement = UploadDisplayBitmap(mDxRenderMain, image, wholeImage,
                BoundedBitmapSize(mDxRenderMain, image.Size, 1, 1024), ref cache.OverviewStaging,
                cache.OverviewTarget == mDxRenderMain ? cache.Overview : null);
            if (!ReferenceEquals(cache.Overview, replacement)) cache.Overview?.Dispose();
            cache.Overview = replacement;
            cache.OverviewImage = image;
            cache.OverviewTarget = mDxRenderMain;
        }

        // 마스크 편집 전용 부분 갱신입니다. 일반 이미지와 LIVE 프레임의 갱신 경로는 바꾸지 않습니다.
        protected bool UpdateDisplayMaskRegion(DisplayBitmap cache, Bitmap image, Rectangle changed)
        {
            cache.OverviewImage = null;
            if (image == null || cache.Image != image || cache.Target != mDxRenderMain ||
                cache.Bitmap == null || cache.Bitmap.IsDisposed || cache.Staging == null ||
                cache.Source.Width <= 0 || cache.Source.Height <= 0 || cache.Staging.Size != cache.UploadSize)
                return false;

            Rectangle affected = Rectangle.Intersect(cache.Source, changed);
            if (affected.Width <= 0 || affected.Height <= 0) return true;
            // 픽셀 중심의 최근접 추출 경계까지 포함하여 지우기 흔적이 남지 않게 합니다.
            int left = Math.Max(0, (int)Math.Floor((double)(affected.Left - cache.Source.Left) * cache.UploadSize.Width / cache.Source.Width) - 1);
            int top = Math.Max(0, (int)Math.Floor((double)(affected.Top - cache.Source.Top) * cache.UploadSize.Height / cache.Source.Height) - 1);
            int right = Math.Min(cache.UploadSize.Width, (int)Math.Ceiling((double)(affected.Right - cache.Source.Left) * cache.UploadSize.Width / cache.Source.Width) + 1);
            int bottom = Math.Min(cache.UploadSize.Height, (int)Math.Ceiling((double)(affected.Bottom - cache.Source.Top) * cache.UploadSize.Height / cache.Source.Height) + 1);
            Rectangle uploadRegion = Rectangle.FromLTRB(left, top, right, bottom);
            if (!CopyDisplayMaskRegion(image, cache.Source, cache.Staging, uploadRegion)) return false;

            BitmapData data = cache.Staging.LockBits(uploadRegion, ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                cache.Bitmap.CopyFromMemory(data.Scan0, data.Stride,
                    new DX.Mathematics.Interop.RawRectangle(left, top, right, bottom));
            }
            finally { cache.Staging.UnlockBits(data); }
            return true;
        }

        protected void DrawDisplayImage(DisplayBitmap cache, Image image)
        {
            if (image == null) { cache.Dispose(); return; }
            Rectangle visible = VisibleImageRegion(image);
            if (visible.Width == 0 || visible.Height == 0) return;

            // 이동할 때는 여유 영역까지 준비한 이미지를 재사용합니다.
            // 해상도를 단계별로 나누어 여러 휠 입력에서 같은 GPU 이미지를 사용합니다.
            double scale = Math.Min(1, Math.Max(0.0001, DrawScale));
            double level = Math.Pow(2, Math.Ceiling(Math.Log(scale, 2)));
            bool coversVisibleArea = cache.Bitmap != null && !cache.Bitmap.IsDisposed &&
                cache.Image == image && cache.Target == mDxRenderMain &&
                cache.Source.Contains(visible);
            // 픽셀 경계선이 보일 때는 확대 중에도 원본 해상도를 사용해 경계와 영상이 어긋나지 않게 합니다.
            bool requiresPixelDetail = ReferenceEquals(cache, mBaseDisplay) && ShouldDrawPixelGrid();
            if (mInteractiveZoom && cache.Image == image && !requiresPixelDetail)
            {
                if (!coversVisibleArea) EnsureOverview(cache, image);
                // 레이어마다 이미지 하나만 그려 반투명 마스크와 오버레이의 중복 적용을 막습니다.
                // 기존 영역을 벗어날 때만 미리보기를 준비하고, 상세 변환은 휠 입력 후에 수행합니다.
                Rectangle activeSource = coversVisibleArea ? cache.Source : new Rectangle(Point.Empty, image.Size);
                var activeBitmap = coversVisibleArea ? cache.Bitmap : cache.Overview;
                var activeDestination = new DX.RectangleF((activeSource.X + ImageDrawPoint.X) * DrawScale,
                    (activeSource.Y + ImageDrawPoint.Y) * DrawScale,
                    activeSource.Width * DrawScale, activeSource.Height * DrawScale);
                mDxRenderMain.DrawBitmap(activeBitmap, activeDestination, 1, D2D1.BitmapInterpolationMode.NearestNeighbor);
                return;
            }
            bool reusable = coversVisibleArea && cache.ScaleLevel == level;
            if (!reusable)
            {
                int maximum = Math.Min(MaxDisplayBitmapSide, mDxRenderMain.MaximumBitmapSize);
                int sourceLimit = (int)Math.Min(int.MaxValue, Math.Floor(maximum / level));
                int width = (int)Math.Min(image.Width,
                    Math.Max(visible.Width, Math.Min((long)visible.Width * 2, sourceLimit)));
                int height = (int)Math.Min(image.Height,
                    Math.Max(visible.Height, Math.Min((long)visible.Height * 2, sourceLimit)));
                int left = Math.Max(0, Math.Min(image.Width - width, visible.Left - (width - visible.Width) / 2));
                int top = Math.Max(0, Math.Min(image.Height - height, visible.Top - (height - visible.Height) / 2));
                Rectangle padded = new Rectangle(left, top, width, height);
                Size upload = BoundedBitmapSize(mDxRenderMain, padded.Size, level, MaxDisplayBitmapSide);
                UpdateDisplayBitmap(cache, mDxRenderMain, image, padded, upload);
                cache.ScaleLevel = level;
            }
            Rectangle source = cache.Source;
            var destination = new DX.RectangleF((source.X + ImageDrawPoint.X) * DrawScale,
                (source.Y + ImageDrawPoint.Y) * DrawScale, source.Width * DrawScale, source.Height * DrawScale);
            mDxRenderMain.DrawBitmap(cache.Bitmap, destination, 1, D2D1.BitmapInterpolationMode.NearestNeighbor);
        }

        private void ResizeDxTarget(D2D1.WindowRenderTarget target, Size size, string operation)
        {
            if (target == null || size.Width <= 0 || size.Height <= 0 || mDxDisposed) return;
            lock (mLock)
            {
                try { target.Resize(new DX.Size2(size.Width, size.Height)); }
                catch (Exception error) { HandleRenderFailure(operation, error); }
            }
        }
    }
}
