using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Drv.StepTimeline
{
    [ToolboxItem(true)]
    [DefaultEvent("SelectionChanged")]
    [Description("DirectX STEP 타임라인: 확대·이동, 시퀀스 행, A/B 시간 측정")]
    public sealed class cCtrStepTimeline : Control
    {
        private readonly System.Windows.Forms.Timer mHoverTimer = new System.Windows.Forms.Timer { Interval = 250 };
        private readonly System.Windows.Forms.Timer mFrameTimer = new System.Windows.Forms.Timer { Interval = 16 };
        private readonly System.Windows.Forms.Timer mRecoveryTimer = new System.Windows.Forms.Timer { Interval = 750 };
        private readonly List<LabelInfo> mLabels = new List<LabelInfo>();
        private readonly Dictionary<cStepTimelineEntry, string> mLabelText = new Dictionary<cStepTimelineEntry, string>();
        private readonly cStepTimelineDxRenderer.Batch[] mDrawBatches = new cStepTimelineDxRenderer.Batch[1];
        private cStepTimelineScene mScene;
        private cStepTimelineDxRenderer mRenderer;
        private cStepTimelineDxRenderer.Batch[] mGpuBatches;
        private CancellationTokenSource mPreparation;
        private DateTime mRangeStart = DateTime.Today;
        private double mRangeMs = 1, mViewStart, mViewMs = 1;
        private double mThreshold = 600;
        private bool mHighlightLongSteps = true;
        private int mRowHeight = 24;
        private int mRowOffset;
        private int mLayoutDpi = 96;
        private bool mShowRowScroll;
        private float mRowScrollGrab;
        private Point mPointer, mHoverAnchor;
        private bool mHoverVisible;
        private int mDrawLevel;
        private bool mLabelsDirty = true;
        private bool mFramePending, mNotifyView, mNotifyMeasurement;
        private bool mPreparing, mDisposed;
        private int mRenderFailures;
        private DateTime mRetryAfter;
        private string mRenderStatus = "로그를 열면 타임라인을 준비합니다.";
        private string mRenderError;
        private double? mMeasureA, mMeasureB;
        private Point mMouseDown;
        private double mDragStart;
        private bool mMoved;
        private DragAction mDragAction;
        private cStepTimelineEntry mHover, mSelected;
        private string mTipText = "";

        private enum DragAction { None, Pan, LineA, LineB, CreateMeasurement, RowScroll }
        private sealed class LabelInfo
        {
            public RectangleF Bounds;
            public string Text;
        }

        [Category("Timeline")]
        public event EventHandler SelectionChanged;
        [Category("Timeline")]
        public event EventHandler ViewChanged;
        [Category("Timeline")]
        public event EventHandler MeasurementChanged;
        [Category("Timeline")]
        public event EventHandler RenderStatusChanged;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public cStepTimelineEntry SelectedEntry { get { return mSelected; } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double ScrollFraction { get { return mRangeMs <= mViewMs ? 0 : mViewStart / (mRangeMs - mViewMs); } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double VisibleFraction { get { return mViewMs / mRangeMs; } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime ViewStartTime { get { return AtOffset(mViewStart); } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime ViewEndTime { get { return AtOffset(mViewStart + mViewMs); } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? MeasurementA { get { return mMeasureA.HasValue ? (DateTime?)AtOffset(mMeasureA.Value) : null; } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime? MeasurementB { get { return mMeasureB.HasValue ? (DateTime?)AtOffset(mMeasureB.Value) : null; } }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double? MeasurementDurationMs
        {
            get { return mMeasureA.HasValue && mMeasureB.HasValue ? (double?)Math.Abs(mMeasureB.Value - mMeasureA.Value) : null; }
        }
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RenderStatus { get { return mRenderStatus; } }
        [Category("Timeline"), DefaultValue(600d)]
        [Description("이 시간(ms) 이상인 스텝의 윗부분을 강조합니다.")]
        public double ThresholdMs
        {
            get { return mThreshold; }
            set { if (mThreshold == value) return; mThreshold = value; RequestFrame(); }
        }
        [Category("Timeline"), DefaultValue(true)]
        [Description("기준 시간 이상인 스텝의 주황색 강조 표시를 사용합니다.")]
        public bool HighlightLongSteps
        {
            get { return mHighlightLongSteps; }
            set { if (mHighlightLongSteps == value) return; mHighlightLongSteps = value; RequestFrame(); }
        }
        [Category("Timeline"), DefaultValue(24)]
        [Description("시퀀스 한 행의 높이입니다. 96 DPI 기준 24~72픽셀이며 화면 DPI에 맞게 배율을 적용합니다.")]
        public int RowHeight
        {
            get { return mRowHeight; }
            set
            {
                int height = Math.Max(24, Math.Min(72, value));
                if (mRowHeight == height) return;
                int firstRow = mRowOffset / RowPixels;
                mRowHeight = height;
                UpdateRows();
                SetRowOffset(Math.Min(ScrollMaximum, firstRow * RowPixels));
                mLabelsDirty = true;
                RequestFrame();
            }
        }

        public cCtrStepTimeline()
        {
            // Direct3D presents to this HWND. A WinForms back buffer would cover the presented frame.
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.DoubleBuffer, false);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque |
                ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(30, 45, 62);
            TabStop = true;
            mFrameTimer.Tick += FrameTimerTick;
            mRecoveryTimer.Tick += delegate { mRecoveryTimer.Stop(); RequestFrame(); };
            mHoverTimer.Tick += delegate
            {
                mHoverTimer.Stop();
                if (mHover != null && mDragAction == DragAction.None && Visible)
                {
                    mHoverVisible = true;
                    RequestFrame();
                }
            };
        }

        // Preparation is cancellable and never mutates the scene currently being displayed.
        public async void SetData(IEnumerable<cStepTimelineEntry> entries, DateTime start, DateTime end)
        {
            if (mDisposed) return;
            mPreparation?.Cancel();
            var preparation = new CancellationTokenSource();
            mPreparation = preparation;
            mPreparing = true;
            ClearHover();
            SetRenderStatus("표시 구간 검색 자료와 축소 요약을 준비하는 중...");
            RequestFrame();
            try
            {
                var snapshot = entries.ToArray();
                var scene = await Task.Run(() => cStepTimelineScene.Build(snapshot, start, end, preparation.Token), preparation.Token);
                if (mDisposed || IsDisposed || !ReferenceEquals(mPreparation, preparation)) return;
                preparation.Token.ThrowIfCancellationRequested();
                ReleaseBatches();
                mScene = scene;
                mRangeStart = scene.Origin;
                mRangeMs = scene.RangeMs;
                mViewStart = 0;
                mViewMs = mRangeMs;
                mSelected = null;
                mLabels.Clear();
                mLabelText.Clear();
                mLabelsDirty = true;
                mRowOffset = 0;
                UpdateRows();
                ClearHover();
                ClearMeasurement();
                mRenderFailures = 0;
                mRetryAfter = DateTime.MinValue;
                mRenderError = null;
                SetRenderStatus(scene.SequenceNames.Length == 0 ? "조회 조건에 맞는 스텝이 없습니다." : "표시 자료 준비 완료");
                SelectionChanged?.Invoke(this, EventArgs.Empty);
                RequestFrame(true);
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (!mDisposed && !IsDisposed && ReferenceEquals(mPreparation, preparation))
                    SetRenderStatus("타임라인 준비 실패: " + error.Message);
            }
            finally
            {
                if (ReferenceEquals(mPreparation, preparation))
                {
                    mPreparation = null;
                    mPreparing = false;
                    RequestFrame();
                }
                preparation.Dispose();
            }
        }

        public void Fit() { SetView(0, mRangeMs); }
        public void Zoom(double factor) { ZoomAt(factor, .5); }
        private void ZoomAt(double factor, double anchor)
        {
            if (mScene == null || factor <= 0 || double.IsNaN(factor) || double.IsInfinity(factor)) return;
            double span = Math.Max(Math.Min(1, mRangeMs), Math.Min(mRangeMs, mViewMs * factor));
            SetView(mViewStart + mViewMs * anchor - span * anchor, span);
        }
        public void ScrollTo(double fraction)
        {
            SetView(Math.Max(0, Math.Min(1, fraction)) * (mRangeMs - mViewMs), mViewMs);
        }
        private void SetView(double start, double span)
        {
            double nextSpan = Math.Max(Math.Min(1, mRangeMs), Math.Min(mRangeMs, span));
            double nextStart = Math.Max(0, Math.Min(mRangeMs - nextSpan, start));
            if (nextStart == mViewStart && nextSpan == mViewMs) return;
            mViewStart = nextStart;
            mViewMs = nextSpan;
            mLabelsDirty = true;
            ClearHover();
            RequestFrame(true);
        }
        public void SelectEntry(cStepTimelineEntry entry)
        {
            if (mPreparing || mScene == null) return;
            int row = mScene.RowOf(entry);
            if (entry != null && row < 0) return;
            mSelected = entry;
            if (entry != null)
            {
                double offset = (entry.StartTime - mRangeStart).TotalMilliseconds;
                double duration = entry.DurationMs ?? 0;
                SetView(offset - Math.Max(1, duration * .15), Math.Max(10, duration * 1.3));
                SetRowOffset(Math.Min(ScrollMaximum, Math.Max(0, row * RowPixels)));
            }
            SelectionChanged?.Invoke(this, EventArgs.Empty);
            RequestFrame();
        }
        public void ResetMeasurement()
        {
            if (mScene == null || mScene.SequenceNames.Length == 0 || mPreparing) return;
            mMeasureA = mViewStart + mViewMs * .25;
            mMeasureB = mViewStart + mViewMs * .75;
            RequestFrame(false, true);
        }
        public void ClearMeasurement()
        {
            mMeasureA = mMeasureB = null;
            RequestFrame(false, true);
        }

        private DateTime AtOffset(double milliseconds)
        {
            long ticks = (long)Math.Round(milliseconds * TimeSpan.TicksPerMillisecond);
            return mRangeStart.AddTicks(Math.Min(DateTime.MaxValue.Ticks - mRangeStart.Ticks, Math.Max(-mRangeStart.Ticks, ticks)));
        }
        private Rectangle Plot
        {
            get
            {
                return new Rectangle(LabelWidth, HeaderHeight,
                    Math.Max(1, ClientSize.Width - LabelWidth - ScalePixels(8) - (mShowRowScroll ? ScalePixels(16) : 0)),
                    Math.Max(1, ClientSize.Height - HeaderHeight - ScalePixels(6)));
            }
        }
        private int LabelWidth { get { return ScalePixels(154); } }
        private int HeaderHeight { get { return ScalePixels(64); } }
        private int RowPixels { get { return ScalePixels(mRowHeight); } }
        private int ScalePixels(int value) { return Math.Max(1, (int)Math.Round(value * DeviceDpi / 96.0)); }
        private int ScrollMaximum
        {
            get { return Math.Max(0, (mScene == null ? 0 : mScene.SequenceNames.Length) * RowPixels - Plot.Height); }
        }
        private RectangleF RowScrollTrack
        {
            get
            {
                Rectangle plot = Plot;
                return mShowRowScroll
                    ? new RectangleF(plot.Right + ScalePixels(4), plot.Top, ScalePixels(9), plot.Height)
                    : RectangleF.Empty;
            }
        }
        private RectangleF RowScrollThumb
        {
            get
            {
                RectangleF track = RowScrollTrack;
                if (track.IsEmpty) return track;
                int content = (mScene == null ? 0 : mScene.SequenceNames.Length) * RowPixels;
                float height = Math.Min(track.Height, Math.Max(ScalePixels(24), track.Height * Plot.Height / Math.Max(1, content)));
                float travel = track.Height - height;
                float offset = ScrollMaximum > 0 ? travel * mRowOffset / ScrollMaximum : 0;
                return new RectangleF(track.Left, track.Top + offset, track.Width, height);
            }
        }
        private void SetRowOffset(int value)
        {
            value = Math.Max(0, Math.Min(ScrollMaximum, value));
            if (mRowOffset == value) return;
            mRowOffset = value;
            mLabelsDirty = true;
            ClearHover();
            RequestFrame();
        }
        private void MoveRowThumb(int y)
        {
            RectangleF track = RowScrollTrack, thumb = RowScrollThumb;
            float travel = track.Height - thumb.Height;
            if (travel <= 0) return;
            double fraction = Math.Max(0, Math.Min(1, (y - track.Top - mRowScrollGrab) / travel));
            SetRowOffset((int)Math.Round(fraction * ScrollMaximum));
        }
        private double OffsetAt(int x)
        {
            Rectangle plot = Plot;
            return mViewStart + Math.Max(0, Math.Min(1, (x - plot.Left) / (double)plot.Width)) * mViewMs;
        }
        private float XAt(double time)
        {
            Rectangle plot = Plot;
            return (float)(plot.Left + (time - mViewStart) / mViewMs * plot.Width);
        }
        private float FontPixels { get { return Math.Max(ScalePixels(10), Font.SizeInPoints * DeviceDpi / 72f); } }
        public static Color StepColor(string name) { return cStepTimelineScene.StepColor(name); }

        private void RequestFrame(bool viewChanged = false, bool measurementChanged = false)
        {
            if (mDisposed) return;
            mFramePending = true;
            mNotifyView |= viewChanged;
            mNotifyMeasurement |= measurementChanged;
            if (IsHandleCreated && Visible && !mFrameTimer.Enabled) mFrameTimer.Start();
        }
        private void FrameTimerTick(object sender, EventArgs e)
        {
            mFrameTimer.Stop();
            if (mDisposed || !Visible) return;
            bool view = mNotifyView, measurement = mNotifyMeasurement;
            mNotifyView = mNotifyMeasurement = false;
            bool paint = mFramePending;
            mFramePending = false;
            if (view) ViewChanged?.Invoke(this, EventArgs.Empty);
            if (measurement) MeasurementChanged?.Invoke(this, EventArgs.Empty);
            if (paint) Invalidate();
        }
        private void SetRenderStatus(string status)
        {
            if (mDisposed || mRenderStatus == status) return;
            mRenderStatus = status;
            RenderStatusChanged?.Invoke(this, EventArgs.Empty);
        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            mLayoutDpi = DeviceDpi;
            UpdateRows();
            RequestFrame();
        }
        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (!mDisposed)
            {
                mFrameTimer.Stop();
                mRecoveryTimer.Stop();
                mHoverTimer.Stop();
            }
            ReleaseRenderer();
            base.OnHandleDestroyed(e);
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (mFrameTimer == null || mDisposed) return;
            if (Visible) RequestFrame(); else { mFrameTimer.Stop(); mRecoveryTimer.Stop(); ClearHover(); }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (mFrameTimer == null || mDisposed) return;
            UpdateRows();
            mLabelsDirty = true;
            RequestFrame();
        }
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (mFrameTimer != null) { mLabelsDirty = true; RequestFrame(); }
        }
        private void UpdateRows()
        {
            int available = Math.Max(1, ClientSize.Height - HeaderHeight - ScalePixels(6));
            int total = (mScene == null ? 0 : mScene.SequenceNames.Length) * RowPixels;
            mShowRowScroll = total > available;
            mRowOffset = Math.Min(mRowOffset, Math.Max(0, total - available));
            mLabelsDirty = true;
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            if (mFrameTimer == null || mDisposed) return;
            mRowOffset = (int)Math.Round(mRowOffset * DeviceDpi / (double)Math.Max(1, mLayoutDpi));
            mLayoutDpi = DeviceDpi;
            UpdateRows();
            mLabelsDirty = true;
            ClearHover();
            RequestFrame();
        }

        private bool IsDesignerHosted()
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
            for (Control control = this; control != null; control = control.Parent)
            {
                if (control.Site != null && control.Site.DesignMode) return true;
            }
            return false;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (IsDesignerHosted()) e.Graphics.Clear(Color.Black);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (IsDesignerHosted())
            {
                // 디자이너에서는 DX 장치를 만들지 않고 검정 배경만 표시합니다.
                e.Graphics.Clear(Color.Black);
                return;
            }
            if (mDisposed ||
                ClientSize.Width <= 0 || ClientSize.Height <= 0 || DateTime.UtcNow < mRetryAfter) return;
            try
            {
                if (mRenderer == null)
                    mRenderer = new cStepTimelineDxRenderer(Handle, ClientSize);
                if (mScene == null || mScene.SequenceNames.Length == 0 || ClientSize.Width <= LabelWidth + ScalePixels(20) ||
                    ClientSize.Height <= HeaderHeight + ScalePixels(10))
                {
                    string message = mPreparing ? "타임라인 자료 준비 중..." :
                        mScene == null || mScene.SequenceNames.Length == 0 ? "STEP 로그를 열거나 조회 조건을 변경하세요." :
                        "타임라인 영역을 넓혀 주세요.";
                    mRenderer.RenderOverlay(ClientSize, dx => DrawMessage(dx, message));
                    mRenderFailures = 0;
                    mRenderError = null;
                    mRecoveryTimer.Stop();
                    return;
                }
                if (mGpuBatches == null) mGpuBatches = new cStepTimelineDxRenderer.Batch[mScene.Levels.Length];
                int level = ChooseLevel();
                if (level != mDrawLevel) { mDrawLevel = level; mLabelsDirty = true; }
                if (mGpuBatches[level] == null) mGpuBatches[level] = mRenderer.CreateBatch(mScene.Levels[level]);
                mDrawBatches[0] = mGpuBatches[level];
                PrepareLabels();
                uint selected = mScene.IdOf(mSelected);
                mRenderer.Render(ClientSize, Plot, mViewStart, mViewMs, RowPixels, mRowOffset,
                    mHighlightLongSteps ? (float)mThreshold : float.MaxValue,
                    selected, mDrawBatches, DrawBackground, DrawForeground);
                mRenderFailures = 0;
                mRenderError = null;
                mRecoveryTimer.Stop();
                if (!mPreparing)
                    SetRenderStatus((mRenderer.IsHardwareAccelerated ? "GPU 가속" : "소프트웨어 그리기 (WARP)") +
                        (level == 0 ? " · 개별 스텝 표시" : " · 밀집 구간 요약 표시 · 확대하면 개별 스텝 표시"));
            }
            catch (Exception error)
            {
                ReleaseRenderer();
                mRenderError = "타임라인 그리기 오류: " + error.Message;
                SetRenderStatus(mRenderError);
                mRetryAfter = DateTime.UtcNow.AddMilliseconds(600);
                if (++mRenderFailures <= 3) mRecoveryTimer.Start();
                // Device failure is reported through RenderStatusChanged. Keep this surface blank;
                // a GDI error message would introduce a second rendering path over the DX HWND.
            }
        }
        private void DrawMessage(cStepTimelineDxRenderer dx, string text)
        {
            dx.FillRectangle(ClientRectangle, BackColor);
            dx.DrawText(text, new RectangleF(ScalePixels(12), 0,
                Math.Max(1, ClientSize.Width - ScalePixels(24)), ClientSize.Height), ForeColor, FontPixels, true);
        }
        private int ChooseLevel()
        {
            double width = mViewMs / Plot.Width * 1.5;
            int level = 0;
            for (int i = 1; i < mScene.BinWidthsMs.Length; i++)
            {
                if (mScene.BinWidthsMs[i] > width) break;
                level = i;
            }
            return level;
        }
        private void DrawBackground(cStepTimelineDxRenderer dx)
        {
            Rectangle plot = Plot;
            float font = FontPixels;
            dx.FillRectangle(ClientRectangle, BackColor);
            Color muted = Color.FromArgb(103, 116, 130);
            dx.DrawText("시퀀스", new RectangleF(ScalePixels(10), ScalePixels(23), LabelWidth - ScalePixels(20), ScalePixels(25)), muted, font);
            dx.DrawText("기준 " + mRangeStart.ToString("yyyy-MM-dd HH:mm:ss.fff"),
                new RectangleF(plot.Left, ScalePixels(2), plot.Width, ScalePixels(24)), muted, font);
            int firstRow = mRowOffset / RowPixels;
            int lastRow = Math.Min(mScene.SequenceNames.Length - 1, (mRowOffset + plot.Height) / RowPixels);
            dx.PushClip(new RectangleF(0, plot.Top, plot.Right, plot.Height));
            for (int row = firstRow; row <= lastRow; row++)
            {
                int y = plot.Top + row * RowPixels - mRowOffset;
                dx.DrawText(mScene.SequenceNames[row], new RectangleF(ScalePixels(10), y,
                    LabelWidth - ScalePixels(20), RowPixels), ForeColor, font);
            }
            dx.PopClip();
            double target = mViewMs / Math.Max(1, plot.Width / (double)ScalePixels(130));
            double power = Math.Pow(10, Math.Floor(Math.Log10(target)));
            double unit = target / power;
            double tick = Math.Max(1, (unit <= 1 ? 1 : unit <= 2 ? 2 : unit <= 5 ? 5 : 10) * power);
            double first = Math.Ceiling(mViewStart / tick) * tick;
            for (int i = 0; i < 100; i++)
            {
                double time = first + i * tick;
                if (time > mViewStart + mViewMs) break;
                float x = XAt(time);
                dx.DrawLine(new PointF(x, plot.Top), new PointF(x, plot.Bottom), Color.FromArgb(22, 94, 115, 137));
                dx.DrawLine(new PointF(x, ScalePixels(44)), new PointF(x, ScalePixels(48)), Color.FromArgb(160, 174, 189));
                string label = AtOffset(time).ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
                float labelWidth = ScalePixels(115);
                dx.DrawText(label, new RectangleF(Math.Max(plot.Left, Math.Min(plot.Right - labelWidth, x - labelWidth / 2)),
                    ScalePixels(25), labelWidth, ScalePixels(23)), muted, font, true);
            }
        }
        private void PrepareLabels()
        {
            if (!mLabelsDirty) return;
            mLabelsDirty = false;
            mLabels.Clear();
            if (mDrawLevel != 0) return;
            Rectangle plot = Plot;
            int first = mRowOffset / RowPixels;
            int last = Math.Min(mScene.SequenceNames.Length - 1, (mRowOffset + plot.Height) / RowPixels);
            int limit = Math.Max(1, plot.Width / ScalePixels(70));
            double minimum = mViewMs / plot.Width * ScalePixels(80);
            for (int row = first; row <= last; row++)
            {
                foreach (var entry in mScene.GetLabels(row, mViewStart, mViewStart + mViewMs, minimum, limit))
                {
                    float left = Math.Max(plot.Left, XAt((entry.StartTime - mRangeStart).TotalMilliseconds));
                    float right = Math.Min(plot.Right, XAt((entry.EndTime.Value - mRangeStart).TotalMilliseconds));
                    if (right - left < ScalePixels(70)) continue;
                    string text;
                    if (!mLabelText.TryGetValue(entry, out text))
                    {
                        if (mLabelText.Count >= 4096) mLabelText.Clear();
                        text = entry.StepName + "  " + FormatDuration(entry.DurationMs.Value);
                        mLabelText[entry] = text;
                    }
                    mLabels.Add(new LabelInfo { Text = text, Bounds = new RectangleF(left + ScalePixels(4),
                        plot.Top + row * RowPixels - mRowOffset + 4, right - left - ScalePixels(8), RowPixels - 8) });
                }
            }
        }
        private void DrawForeground(cStepTimelineDxRenderer dx)
        {
            Rectangle plot = Plot;
            dx.PushClip(plot);
            foreach (var label in mLabels) dx.DrawText(label.Text, label.Bounds, Color.White, FontPixels, true);
            if (mSelected != null)
            {
                int row = mScene.RowOf(mSelected);
                double from = (mSelected.StartTime - mRangeStart).TotalMilliseconds;
                double to = ((mSelected.EndTime ?? mSelected.StartTime) - mRangeStart).TotalMilliseconds;
                if (row >= 0 && to >= mViewStart && from <= mViewStart + mViewMs)
                {
                    float left = Math.Max(plot.Left, XAt(from)), right = Math.Min(plot.Right, XAt(to));
                    var bounds = new RectangleF(left, plot.Top + row * RowPixels - mRowOffset + 4,
                        Math.Max(2, right - left), RowPixels - 8);
                    dx.DrawRectangle(bounds, Color.FromArgb(30, 64, 220), 2);
                }
            }
            dx.PopClip();
            DrawMeasurement(dx);
            DrawRowScroll(dx);
            DrawHover(dx);
        }
        private void DrawMeasurement(cStepTimelineDxRenderer dx)
        {
            if (!mMeasureA.HasValue || !mMeasureB.HasValue) return;
            Rectangle plot = Plot;
            float a = XAt(mMeasureA.Value), b = XAt(mMeasureB.Value);
            float left = Math.Max(plot.Left, Math.Min(a, b)), right = Math.Min(plot.Right, Math.Max(a, b));
            if (right > left)
                dx.FillRectangle(new RectangleF(left, plot.Top, right - left, plot.Height), Color.FromArgb(22, 37, 99, 235));
            DrawMeasurementLine(dx, a, "A", Color.FromArgb(37, 99, 235));
            DrawMeasurementLine(dx, b, "B", Color.FromArgb(220, 64, 68));
        }
        private void DrawMeasurementLine(cStepTimelineDxRenderer dx, float x, string name, Color color)
        {
            Rectangle plot = Plot;
            if (x >= plot.Left && x <= plot.Right)
                dx.DrawLine(new PointF(x, plot.Top), new PointF(x, plot.Bottom), color, ScalePixels(2));
            string caption = x < plot.Left ? name + " ◀" : x > plot.Right ? "▶ " + name : name;
            float width = ScalePixels(26), height = ScalePixels(17);
            float handle = Math.Max(plot.Left, Math.Min(plot.Right - width, x - width / 2));
            var bounds = new RectangleF(handle, plot.Top - height, width, height);
            dx.FillRectangle(bounds, color);
            dx.DrawText(caption, bounds, Color.White, ScalePixels(11), true);
        }
        private void DrawRowScroll(cStepTimelineDxRenderer dx)
        {
            if (!mShowRowScroll) return;
            RectangleF track = RowScrollTrack, thumb = RowScrollThumb;
            bool active = mDragAction == DragAction.RowScroll || thumb.Contains(mPointer.X, mPointer.Y);
            dx.FillRectangle(track, Color.FromArgb(239, 243, 247));
            dx.FillRectangle(thumb, active ? Color.FromArgb(115, 137, 159) : Color.FromArgb(174, 189, 203));
        }
        private static string FormatDuration(double milliseconds)
        {
            long total = (long)Math.Round(milliseconds, MidpointRounding.AwayFromZero);
            return (total / 60000).ToString("00", CultureInfo.InvariantCulture) + ":" +
                (total / 1000 % 60).ToString("00", CultureInfo.InvariantCulture) + "." +
                (total % 1000).ToString("000", CultureInfo.InvariantCulture);
        }

        private void DrawHover(cStepTimelineDxRenderer dx)
        {
            if (!mHoverVisible || mHover == null || string.IsNullOrEmpty(mTipText) || mDragAction != DragAction.None) return;
            float padding = ScalePixels(10);
            float width = Math.Min(ScalePixels(430), Math.Max(1, ClientSize.Width - padding * 2));
            float font = FontPixels;
            double estimatedLines = 0;
            foreach (string line in mTipText.Split(new[] { "\r\n" }, StringSplitOptions.None))
            {
                double lineWidth = 0;
                foreach (char character in line) lineWidth += character < 128 ? font * .62 : font;
                estimatedLines += Math.Max(1, Math.Ceiling(lineWidth / Math.Max(1, width - padding * 2)));
            }
            float height = Math.Min(Math.Max(1, ClientSize.Height - padding * 2),
                (float)(estimatedLines * (font + ScalePixels(5))) + padding * 2);
            float left = Math.Max(padding, Math.Min(ClientSize.Width - width - padding, mHoverAnchor.X + ScalePixels(16)));
            float top = mHoverAnchor.Y + ScalePixels(20);
            if (top + height + padding > ClientSize.Height) top = mHoverAnchor.Y - height - ScalePixels(10);
            top = Math.Max(padding, Math.Min(ClientSize.Height - height - padding, top));
            var bounds = new RectangleF(left, top, width, height);
            dx.FillRectangle(new RectangleF(left + ScalePixels(3), top + ScalePixels(3), width, height), Color.FromArgb(30, 30, 45, 62));
            dx.FillRectangle(bounds, Color.FromArgb(252, 253, 255));
            dx.DrawRectangle(bounds, Color.FromArgb(170, 186, 203));
            dx.DrawMultilineText(mTipText, new RectangleF(left + padding, top + padding,
                Math.Max(1, width - padding * 2), Math.Max(1, height - padding * 2)), ForeColor, font);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (mDragAction != DragAction.None || e.Delta == 0) return;
            Rectangle plot = Plot;
            if ((ModifierKeys & Keys.Control) != 0)
            {
                if (plot.Contains(e.Location))
                    ZoomAt(e.Delta > 0 ? .7 : 1 / .7, (e.X - plot.Left) / (double)plot.Width);
                return;
            }
            if (mShowRowScroll)
            {
                int configuredLines = SystemInformation.MouseWheelScrollLines;
                int distance = configuredLines < 0 ? plot.Height : RowPixels * Math.Max(1, configuredLines);
                SetRowOffset(mRowOffset - Math.Sign(e.Delta) * distance);
            }
        }
        private DragAction MeasurementHit(Point point)
        {
            Rectangle plot = Plot;
            if (!mMeasureA.HasValue || !mMeasureB.HasValue || point.Y < plot.Top - ScalePixels(17) || point.Y > plot.Bottom) return DragAction.None;
            float ax = XAt(mMeasureA.Value), bx = XAt(mMeasureB.Value);
            if (point.Y < plot.Top)
            {
                float width = ScalePixels(26);
                float ah = Math.Max(plot.Left, Math.Min(plot.Right - width, ax - width / 2));
                float bh = Math.Max(plot.Left, Math.Min(plot.Right - width, bx - width / 2));
                if (point.X >= bh && point.X <= bh + width) return DragAction.LineB;
                if (point.X >= ah && point.X <= ah + width) return DragAction.LineA;
            }
            if (!plot.Contains(point)) return DragAction.None;
            float da = Math.Abs(point.X - ax), db = Math.Abs(point.X - bx);
            if (da > ScalePixels(6) && db > ScalePixels(6)) return DragAction.None;
            if (da == db) return point.X < ax ? DragAction.LineA : DragAction.LineB;
            return da < db ? DragAction.LineA : DragAction.LineB;
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || mScene == null || mPreparing) return;
            if (mShowRowScroll && RowScrollTrack.Contains(e.X, e.Y))
            {
                Focus();
                RectangleF thumb = RowScrollThumb;
                mRowScrollGrab = thumb.Contains(e.X, e.Y) ? e.Y - thumb.Top : thumb.Height / 2;
                mDragAction = DragAction.RowScroll;
                Capture = true;
                ClearHover();
                MoveRowThumb(e.Y);
                RequestFrame();
                return;
            }
            DragAction measurement = MeasurementHit(e.Location);
            if (!Plot.Contains(e.Location) && measurement == DragAction.None) return;
            Focus();
            mMouseDown = e.Location;
            mDragStart = mViewStart;
            mMoved = false;
            if ((ModifierKeys & Keys.Shift) != 0)
            {
                mDragAction = DragAction.CreateMeasurement;
                mMeasureA = mMeasureB = OffsetAt(e.X);
                RequestFrame(false, true);
            }
            else mDragAction = measurement == DragAction.None ? DragAction.Pan : measurement;
            Capture = true;
            ClearHover();
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool previousThumbHover = RowScrollThumb.Contains(mPointer.X, mPointer.Y);
            mPointer = e.Location;
            if (mDragAction == DragAction.RowScroll)
            {
                Cursor = Cursors.SizeNS;
                MoveRowThumb(e.Y);
                return;
            }
            if (mDragAction == DragAction.LineA || mDragAction == DragAction.LineB || mDragAction == DragAction.CreateMeasurement)
            {
                if (mDragAction == DragAction.LineA) mMeasureA = OffsetAt(e.X); else mMeasureB = OffsetAt(e.X);
                Cursor = Cursors.SizeWE;
                RequestFrame(false, true);
                return;
            }
            if (mDragAction == DragAction.Pan)
            {
                if (Math.Abs(e.X - mMouseDown.X) > ScalePixels(3)) mMoved = true;
                if (mMoved)
                {
                    Cursor = Cursors.SizeWE;
                    SetView(mDragStart - (e.X - mMouseDown.X) / (double)Plot.Width * mViewMs, mViewMs);
                }
                return;
            }
            bool thumbHover = RowScrollThumb.Contains(e.X, e.Y);
            if (previousThumbHover != thumbHover) RequestFrame();
            if (mShowRowScroll && RowScrollTrack.Contains(e.X, e.Y))
            {
                Cursor = Cursors.Hand;
                ClearHover();
                return;
            }
            if (MeasurementHit(e.Location) != DragAction.None)
            {
                Cursor = Cursors.SizeWE;
                ClearHover();
                return;
            }
            Cursor = Cursors.Default;
            var hover = HitTest(e.Location);
            if (hover == mHover) return;
            mHoverTimer.Stop();
            bool hadHover = mHoverVisible;
            mHoverVisible = false;
            mHover = hover;
            mHoverAnchor = e.Location;
            mTipText = hover == null ? "" : hover.SequenceName + " / " + hover.StepName + "\r\n" +
                hover.StartTime.ToString("HH:mm:ss.fff") + " ~ " +
                (hover.EndTime.HasValue ? hover.EndTime.Value.ToString("HH:mm:ss.fff") : "종료 미확인") + "\r\n" +
                (hover.DurationMs.HasValue ? FormatDuration(hover.DurationMs.Value) + " (대기 포함)" : "경과 시간 미확인") +
                (mDrawLevel > 0 ? "\r\n밀집 구간 요약 · 확대하면 개별 스텝을 볼 수 있습니다." : "") +
                (string.IsNullOrEmpty(hover.Notice) ? "" : "\r\n" + hover.Notice);
            if (hover != null) mHoverTimer.Start();
            if (hadHover) RequestFrame();
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            if (mDragAction == DragAction.Pan && !mMoved)
            {
                mSelected = HitTest(e.Location);
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
            mDragAction = DragAction.None;
            Capture = false;
            Cursor = Cursors.Default;
            RequestFrame();
        }
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left && mDrawLevel > 0 && Plot.Contains(e.Location) && MeasurementHit(e.Location) == DragAction.None)
                ZoomAt(.2, (e.X - Plot.Left) / (double)Plot.Width);
        }
        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (!Capture) { mDragAction = DragAction.None; Cursor = Cursors.Default; }
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            mPointer = new Point(-1, -1);
            ClearHover();
            RequestFrame();
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                mDragAction = DragAction.None;
                Capture = false;
                ClearMeasurement();
                e.Handled = true;
            }
        }
        private cStepTimelineEntry HitTest(Point point)
        {
            Rectangle plot = Plot;
            if (mScene == null || mPreparing || !plot.Contains(point)) return null;
            int rowPosition = point.Y - plot.Top + mRowOffset;
            int within = rowPosition % RowPixels;
            if (within < 4 || within >= RowPixels - 4) return null;
            int row = rowPosition / RowPixels;
            return mScene.HitTest(row, OffsetAt(point.X), mViewMs / plot.Width * .75);
        }
        private void ClearHover()
        {
            mHoverTimer.Stop();
            bool redraw = mHoverVisible;
            mHoverVisible = false;
            mHover = null;
            mTipText = "";
            if (redraw) RequestFrame();
        }
        private void ReleaseBatches()
        {
            if (mGpuBatches != null) foreach (var batch in mGpuBatches) batch?.Dispose();
            mGpuBatches = null;
            mDrawBatches[0] = null;
        }
        private void ReleaseRenderer()
        {
            ReleaseBatches();
            mRenderer?.Dispose();
            mRenderer = null;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing && !mDisposed)
            {
                mDisposed = true;
                mPreparation?.Cancel();
                mFrameTimer.Stop();
                mRecoveryTimer.Stop();
                mHoverTimer.Stop();
                mFrameTimer.Dispose();
                mRecoveryTimer.Dispose();
                mHoverTimer.Dispose();
                ReleaseRenderer();
                mScene = null;
                mSelected = mHover = null;
                mLabels.Clear();
                mLabelText.Clear();
            }
            base.Dispose(disposing);
        }
    }
}
