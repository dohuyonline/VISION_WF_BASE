using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using D2D1 = SharpDX.Direct2D1;
using DX = SharpDX;

namespace ImageDisplayPlus
{
    public class cCtrDisplayTrakerAndMask : cCtrDisplayTracker
    {
        private readonly DisplayBitmap mMaskDisplay = new DisplayBitmap();
        private cDisplayOverlay[] mMaskGuideOverlay;
        private long mMaskGuideImageVersion = -1;

        public bool IsPenMode { get; set; }

        public event EventHandler MaskModeChanged;

        #region # CONSTRUCTOR & DISTRUCTOR #


        public cCtrDisplayTrakerAndMask() { }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                lock (mLock)
                {
                    mMaskGuideOverlay = null;
                    mMaskGuideImageVersion = -1;
                }
                mStrokePen?.Dispose();
                mStrokePen = null;
                mMaskPen.Dispose();
                mEraserPen.Dispose();
                mMaskPath.Clear();
                mMovingPath.Clear();
                // MaskImage와 RollBackImage는 학습 파라미터와 공유될 수 있어 여기서 해제하지 않습니다.
            }
            base.Dispose(disposing);
        }

        #endregion

        #region # DRAW METHODS #

        protected override void OnPaint(PaintEventArgs p)
        {
            // 공통 DirectX 그리기에서 현재 모드에 맞는 마스크를 원본 좌표로 한 번만 그립니다.
            base.OnPaint(p);
        }

        #endregion

        #region # PRIVATE METHODS #


        private void MaskDraw(PointF[] points, Pen pen)
        {
            lock (mLock)
            {
                if (MaskImage == null || points == null || points.Length == 0) return;
                using (var graphics = Graphics.FromImage(MaskImage))
                {
                    graphics.CompositingMode = CompositingMode.SourceCopy;
                    graphics.SmoothingMode = SmoothingMode.HighSpeed;
                    if (points.Length == 1)
                    {
                        // 이동하지 않은 클릭도 브러시 크기의 점 하나로 처리합니다.
                        float radius = pen.Width / 2;
                        using (var brush = new SolidBrush(pen.Color))
                            graphics.FillEllipse(brush, points[0].X - radius, points[0].Y - radius, pen.Width, pen.Width);
                    }
                    else graphics.DrawLines(pen, points);
                }
                float margin = pen.Width / 2 + 2;
                float left = points[0].X, right = left, top = points[0].Y, bottom = top;
                foreach (PointF point in points)
                {
                    left = Math.Min(left, point.X);
                    right = Math.Max(right, point.X);
                    top = Math.Min(top, point.Y);
                    bottom = Math.Max(bottom, point.Y);
                }
                Rectangle changed = Rectangle.Intersect(new Rectangle(Point.Empty, MaskImage.Size),
                    Rectangle.FromLTRB((int)Math.Floor(left - margin), (int)Math.Floor(top - margin),
                        (int)Math.Ceiling(right + margin), (int)Math.Ceiling(bottom + margin)));
                if (changed.Width > 0 && changed.Height > 0)
                    mMaskDirtyRegion = mMaskDirtyRegion.IsEmpty ? changed : Rectangle.Union(mMaskDirtyRegion, changed);
                Rendering();
            }
        }

        private void ResetMaskStroke()
        {
            mStrokePen?.Dispose();
            mStrokePen = null;
            mMovingPath.Clear();
            mOldMousePoint = PointF.Empty;
            Capture = false;
        }

        private void ResetMaskHistory(bool allowReplay)
        {
            ResetMaskStroke();
            mMaskPath.Clear();
            mHistorySource = RollBackImage;
            mCanReplayHistory = allowReplay && RollBackImage != null;
        }

        private PointF MaskPoint(MouseEventArgs e)
        {
            float scale = Math.Max(0.0001f, DrawScale);
            return new PointF(e.X / scale - ImageDrawPoint.X, e.Y / scale - ImageDrawPoint.Y);
        }

        #endregion

        #region # PRIVATE MEMBERS #

        /// <summary>
        ///     마우스 이동 위치 저장 변수
        /// </summary>
        private PointF mOldMousePoint;
        private Pen mStrokePen;
        private Rectangle mMaskDirtyRegion;
        private Bitmap mHistorySource;
        private bool mCanReplayHistory;
        /// <summary>
        ///     마스크를 설정한 경루
        /// </summary>
        private readonly List<MaskPathData> mMaskPath = new List<MaskPathData>();

        /// <summary>
        ///     마우스를 클릭하여 이동한 경로
        /// </summary>
        private readonly List<PointF> mMovingPath = new List<PointF>();

        /// <summary>
        ///     마스크 설정모드 ON
        /// </summary>
        private bool mMaskModeEnable;

        /// <summary>
        ///     마스크 펜
        /// </summary>
        private readonly Pen mMaskPen = new Pen(Color.FromArgb(180, 0, 255, 30), 10);

        // private readonly Pen mMaskPen = new Pen(Color.Red, 10);

        /// <summary>
        ///     마스크를 지우는 펜
        /// </summary>
        private readonly Pen mEraserPen = new Pen(Color.Transparent, 10);

        #endregion

        #region # PUBLIC MEMBERS #

        public Bitmap MaskImage;

        public Bitmap RollBackImage;

        #endregion

        #region # PUBLIC PROPERTIES #

        private int mMMaskBrushSize = 10;

        /// <summary>
        ///     브러쉬 크기
        /// </summary>
        public int MaskBrushSize
        {
            get { return mMMaskBrushSize; }
            set
            {
                mMMaskBrushSize = value;
                mMaskPen.Width = value;
                mEraserPen.Width = value;

                mEraserPen.StartCap = mMaskPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                mEraserPen.EndCap = mMaskPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                mEraserPen.LineJoin = mMaskPen.LineJoin = LineJoin.Round;
            }
        }

        public bool IsMaskMode { get { return mMaskModeEnable; } }

        protected override bool ShowImageAnnotations { get { return !mMaskModeEnable; } }
        #endregion

        /// <summary>현재 BaseImage 픽셀 좌표의 마스크 편집 안내 도형을 설정합니다. null이면 지우며 일반 검색 오버레이는 변경하지 않습니다.</summary>
        public void SetMaskGuideOverlay(IEnumerable<cDisplayOverlay> shapes)
        {
            // 도형은 불변 객체이며 호출자가 목록을 수정해도 표시 목록이 바뀌지 않도록 배열만 복사합니다.
            cDisplayOverlay[] snapshot = shapes == null ? null : shapes.ToArray();
            lock (mLock)
            {
                if (IsDisposed || Disposing) return;
                mMaskGuideOverlay = snapshot;
                mMaskGuideImageVersion = BaseImageVersion;
                Rendering();
            }
        }

        public void UpdateMaskImage()
        {
            lock (mLock)
            {
                mMaskDisplay.InvalidateContent();
                mMaskDirtyRegion = Rectangle.Empty;
            }
        }
        #region # PROTECTED OVERRID MOUSE EVENTS #
        protected override void OnMouseMove(MouseEventArgs p)
        {
            if (mMaskModeEnable)
            {
                if (mStrokePen == null || (p.Button & MouseButtons.Left) == 0) return;
                PointF point = MaskPoint(p);
                if (point != mOldMousePoint)
                {
                    MaskDraw(new[] { mOldMousePoint, point }, mStrokePen);
                    mMovingPath.Add(point);
                    mOldMousePoint = point;
                }
                return;
            }

            base.OnMouseMove(p);
        }

        protected override void OnMouseDown(MouseEventArgs p)
        {
            if (!mMaskModeEnable) { base.OnMouseDown(p); return; }
            if (p.Button != MouseButtons.Left || MaskImage == null) return;
            // 마스킹 중에는 숨겨진 트래커를 선택하거나 움직이지 않습니다.
            if (!ReferenceEquals(mHistorySource, RollBackImage)) ResetMaskHistory(true);
            else ResetMaskStroke();
            mStrokePen = (Pen)(IsPenMode ? mMaskPen : mEraserPen).Clone();
            mOldMousePoint = MaskPoint(p);
            mMovingPath.Add(mOldMousePoint);
            Capture = true;
            MaskDraw(new[] { mOldMousePoint }, mStrokePen);
        }

        protected override void OnMouseUp(MouseEventArgs p)
        {

            if (mMaskModeEnable)
            {
                if (p.Button != MouseButtons.Left || mStrokePen == null) return;
                PointF point = MaskPoint(p);
                if (point != mOldMousePoint)
                {
                    MaskDraw(new[] { mOldMousePoint, point }, mStrokePen);
                    mMovingPath.Add(point);
                }
                // 되돌릴 기준 이미지가 있는 경우에만 경로를 보관합니다.
                if (mCanReplayHistory)
                    mMaskPath.Add(new MaskPathData { points = mMovingPath.ToArray(), color = mStrokePen.Color, width = mStrokePen.Width });
                ResetMaskStroke();
                return;
            }

            base.OnMouseUp(p);
        }

        #endregion

        #region # PUBLIC METHODS #

        public void MaskRevers()
        {
            if (MaskImage == null) return;

            lock (mLock)
            {

            // 한 줄씩 변환하여 원본 크기의 임시 바이트 배열을 만들지 않습니다.
            if (MaskImage.PixelFormat != PixelFormat.Format32bppArgb)
            {
                var converted = new Bitmap(MaskImage.Width, MaskImage.Height, PixelFormat.Format32bppArgb);
                try
                {
                    using (var graphics = Graphics.FromImage(converted))
                    {
                        graphics.CompositingMode = CompositingMode.SourceCopy;
                        graphics.DrawImageUnscaled(MaskImage, 0, 0);
                    }
                    Bitmap previous = MaskImage;
                    MaskImage = converted;
                    converted = null;
                    if (!ReferenceEquals(previous, RollBackImage)) previous.Dispose();
                }
                finally { converted?.Dispose(); }
            }

            var rect = new Rectangle(0, 0, MaskImage.Width, MaskImage.Height);
            var bmpData = MaskImage.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                int rowBytes = checked(MaskImage.Width * 4);
                var rgba = new byte[rowBytes];
                byte penB = mMaskPen.Color.B;
                byte penG = mMaskPen.Color.G;
                byte penR = mMaskPen.Color.R;
                byte penA = mMaskPen.Color.A;

                for (int y = 0; y < MaskImage.Height; y++)
                {
                    IntPtr row = new IntPtr(bmpData.Scan0.ToInt64() + (long)y * bmpData.Stride);
                    Marshal.Copy(row, rgba, 0, rowBytes);
                    for (int i = 0; i < rowBytes; i += 4)
                    {
                        if (rgba[i + 3] == 0)
                        {
                            rgba[i] = penB;
                            rgba[i + 1] = penG;
                            rgba[i + 2] = penR;
                            rgba[i + 3] = penA;
                        }
                        else
                        {
                            rgba[i] = rgba[i + 1] = rgba[i + 2] = rgba[i + 3] = 0;
                        }
                    }
                    Marshal.Copy(rgba, 0, row, rowBytes);
                }
            }
            finally
            {
                MaskImage.UnlockBits(bmpData);
            }

            ResetMaskHistory(false);
            UpdateMaskImage();
            Rendering();
            }
        }

        /// <summary>
        ///     마스크 색칠 시작
        /// </summary>
        /// <param name="pMask">마스크 이미지</param>
        /// <param name="pBrushsize"></param>
        public void MaskStart(Bitmap pMask, int pBrushsize)
        {
            lock (mLock)
            {
                if (mMaskModeEnable) return;
                if (pMask == null && BaseImage == null) return;
                Bitmap prepared = pMask;
                try
                {
                    MaskBrushSize = pBrushsize;
                    prepared = pMask ?? new Bitmap(BaseImage.Width, BaseImage.Height, PixelFormat.Format32bppArgb);
                    if (pMask != null) prepared.MakeTransparent(Color.Black);
                    Bitmap previous = MaskImage;
                    MaskImage = prepared;
                    prepared = null;
                    // 같은 비트맵으로 다시 시작하거나 되돌리기 기준과 공유된 경우 해제하지 않습니다.
                    if (!ReferenceEquals(previous, MaskImage) && !ReferenceEquals(previous, RollBackImage)) previous?.Dispose();
                    ResetMaskHistory(true);
                    UpdateMaskImage();
                    mMaskModeEnable = true;
                    Rendering();
                }
                finally
                {
                    // 인수 전 실패한 호출자 이미지는 호출자가 정리할 수 있도록 그대로 둡니다.
                    if (pMask == null) prepared?.Dispose();
                }
            }
            // 시작과 종료는 UI에서 호출하며 잠금을 해제한 뒤 보조 UI에 상태를 알립니다.
            MaskModeChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        ///     마스크 색칠 종료
        /// </summary>
        public void MaskEnd()
        {
            lock (mLock)
            {
                // 다음 편집이나 다른 영상에 이전 모델의 안내 도형이 남지 않게 분리합니다.
                mMaskGuideOverlay = null;
                mMaskGuideImageVersion = -1;
                if (!mMaskModeEnable) return;
                mMaskModeEnable = false;
                ResetMaskHistory(false);
                // 학습용 마스크는 유지하고 화면 표시용 자원만 해제합니다.
                mMaskDisplay.Dispose();
                CanImageContol = true;
                Rendering();
            }
            MaskModeChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        ///     마스크 초기화
        /// </summary>
        public void MaskClear()
        {
            lock (mLock)
            {
            if (BaseImage == null) return;
            var oldMask = MaskImage;
            MaskImage = new Bitmap(BaseImage.Width, BaseImage.Height, PixelFormat.Format32bppArgb);
            if (!ReferenceEquals(oldMask, RollBackImage)) oldMask?.Dispose();
            ResetMaskHistory(false);

            UpdateMaskImage();
            Rendering();
            }
        }

        /// <summary>
        ///     되돌리기
        /// </summary>
        public void MaskUndo()
        {
            lock (mLock)
            {
                if (RollBackImage == null || !ReferenceEquals(mHistorySource, RollBackImage) ||
                    !mCanReplayHistory || mMaskPath.Count == 0) return;
                ResetMaskStroke();
                Bitmap restored = (Bitmap)RollBackImage.Clone();
                try
                {
                    restored.MakeTransparent(Color.Black);
                    Bitmap previous = MaskImage;
                    MaskImage = restored;
                    restored = null;
                    if (!ReferenceEquals(previous, RollBackImage)) previous?.Dispose();
                    mMaskPath.RemoveAt(mMaskPath.Count - 1);
                    UpdateMaskImage();
                    foreach (MaskPathData path in mMaskPath)
                    {
                        using (var pen = new Pen(path.color, path.width) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                            MaskDraw(path.points, pen);
                    }
                    Rendering();
                }
                finally { restored?.Dispose(); }
            }
        }

        /// <summary>
        ///     트레커 안쪽을 제외한 나머지를 마스크 처리 한다.
        /// </summary>
        /// <param name="pTrackerBorder"></param>
        public void MaskOutSideTracker(GraphicsPath pTrackerBorder)
        {
            if (Tracker == null || pTrackerBorder == null || BaseImage == null) return;
            lock (mLock)
            {
                Bitmap replacement = new Bitmap(BaseImage.Width, BaseImage.Height, PixelFormat.Format32bppArgb);
                try
                {
                    using (var back = new Region(new Rectangle(Point.Empty, replacement.Size)))
                    using (var front = new Region(pTrackerBorder))
                    {
                        back.Exclude(front);
                        using (var graphics = Graphics.FromImage(replacement))
                        {
                            graphics.Clear(Color.Transparent);
                            graphics.FillRegion(Brushes.White, back);
                        }
                    }
                    Bitmap previous = MaskImage;
                    MaskImage = replacement;
                    replacement = null;
                    if (!ReferenceEquals(previous, RollBackImage)) previous?.Dispose();
                    ResetMaskHistory(false);
                    UpdateMaskImage();
                    Rendering();
                }
                finally { replacement?.Dispose(); }
            }
        }

        #endregion

        public void UpdateHandle()
        {
            foreach (IShape s in Tracker) s.UpdateShape(ImageDrawPoint, DrawScale);

        }

        protected override void DiscardAdditionalDeviceResources()
        {
            mMaskDisplay?.Dispose();
            base.DiscardAdditionalDeviceResources();
        }

        protected override void DrawAdditionalContent()
        {
            if (mMaskModeEnable)
            {
                // 마스킹 중에는 일반 트래커를 숨기고 편집 마스크와 전용 안내 도형만 덧그립니다.
                if (!mMaskDirtyRegion.IsEmpty)
                {
                    // 크기나 배율이 달라 캐시를 쓸 수 없는 경우에만 전체 표시 영역을 다시 만듭니다.
                    if (!UpdateDisplayMaskRegion(mMaskDisplay, MaskImage, mMaskDirtyRegion))
                        mMaskDisplay.InvalidateContent();
                    mMaskDirtyRegion = Rectangle.Empty;
                }
                DrawDisplayImage(mMaskDisplay, MaskImage);
                // 반투명 마스크 위에 그려 윤곽과 특징을 유지하며 기존 확대·이동 좌표 변환을 그대로 사용합니다.
                if (mMaskGuideImageVersion == BaseImageVersion)
                    DrawVectorOverlay(mMaskGuideOverlay);
            }
            else
            {
                // 저장된 마스크가 남아 있어도 편집 모드 밖에서는 표시하지 않습니다.
                mMaskDisplay.Dispose();
                base.DrawAdditionalContent();
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // cCtrDisplayTrakerAndMask
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);

            this.ContextMenuStrip = null;
            this.Name = "cCtrDisplayTrakerAndMask";
            this.ShowMiniMap = false;
            this.ResumeLayout(false);

        }
    }
}
