using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageDisplayPlus
{
    /// <summary>파일을 순차적으로 읽어 카메라 표시와 같은 최신 프레임 큐로 전달합니다.</summary>
    public sealed class cFolderLivePlayback : IDisposable
    {
        private readonly cCtrImageDisplayDx mDisplay;
        private readonly Control mLiveButton;
        private readonly string mFolder;
        private readonly object mStateLock = new object();
        private readonly Label mStatus;
        private readonly ToolTip mTip = new ToolTip();
        private readonly System.Windows.Forms.Timer mStatusTimer;
        private readonly ContextMenuStrip mSpeedMenu = new ContextMenuStrip();
        private readonly ContextMenuStrip mOriginalMenu;
        private readonly Color mOriginalButtonColor;
        private readonly ConditionalWeakTable<Image, FrameInformation> mFrameInformation =
            new ConditionalWeakTable<Image, FrameInformation>();
        private CancellationTokenSource mCancellation;
        private Task mWorker;
        private bool mRunning;
        private bool mDisposed;
        private bool mStatusRequested;
        private int mGeneration;
        private int mIntervalMilliseconds = 100;
        private long mLoadedFrames;
        private long mStartPresentedFrames;
        private long mPreviousPresentedFrames;
        private long mPreviousLoadedFrames;
        private readonly Stopwatch mSessionWatch = new Stopwatch();
        private double mPreviousSampleSeconds;
        private double mLastLoadMilliseconds;
        private double mDisplayFps;
        private double mInputFps;
        private int mFileCount;
        private string mError;

        private sealed class FrameInformation
        {
            internal int Generation;
            internal int Index;
            internal string Name;
            internal Size Size;
        }

        public event EventHandler Started;
        public event EventHandler Stopped;

        public bool IsRunning { get { lock (mStateLock) return mRunning; } }

        // 표시 완료 이미지와 재생 세대를 함께 확인하여, 첫 파일 읽기 실패를 기존 이미지와 구분합니다.
        public bool HasPresentedFrame
        {
            get
            {
                FrameInformation information;
                Image image = mDisplay.LastPresentedFrameImage;
                return image != null && mFrameInformation.TryGetValue(image, out information) &&
                    information.Generation == mGeneration;
            }
        }

        public cFolderLivePlayback(cCtrImageDisplayDx display, Control liveButton, string folder)
        {
            mDisplay = display ?? throw new ArgumentNullException(nameof(display));
            mLiveButton = liveButton ?? throw new ArgumentNullException(nameof(liveButton));
            mFolder = folder ?? throw new ArgumentNullException(nameof(folder));
            mOriginalMenu = liveButton.ContextMenuStrip;
            mOriginalButtonColor = liveButton.BackColor;
            mStatus = new Label
            {
                AutoSize = false,
                Height = 58,
                Location = new Point(8, 8),
                BackColor = Color.FromArgb(25, 25, 25),
                ForeColor = Color.White,
                Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 9),
                Visible = false
            };
            display.Controls.Add(mStatus);
            display.SizeChanged += DisplaySizeChanged;
            var maskingDisplay = display as cCtrDisplayTrakerAndMask;
            if (maskingDisplay != null) maskingDisplay.MaskModeChanged += MaskModeChanged;
            DisplaySizeChanged(display, EventArgs.Empty);
            mStatus.BringToFront();
            mStatusTimer = new System.Windows.Forms.Timer { Interval = 500 };
            mStatusTimer.Tick += StatusTimerTick;
            foreach (int interval in new[] { 33, 100, 250, 500, 1000 })
            {
                var item = new ToolStripMenuItem(string.Format("파일 LIVE 간격 {0} ms", interval))
                {
                    Tag = interval,
                    Checked = interval == mIntervalMilliseconds
                };
                item.Click += ChangeInterval;
                mSpeedMenu.Items.Add(item);
            }
            liveButton.ContextMenuStrip = mSpeedMenu;
            liveButton.Enabled = true;
            liveButton.Click += LiveButtonClick;
            mTip.SetToolTip(liveButton, "파일 LIVE 시작 / 정지 (오른쪽 클릭: 재생 간격)\r\n" + folder);
        }

        private void DisplaySizeChanged(object sender, EventArgs e)
        {
            mStatus.Width = Math.Max(1, Math.Min(900, mDisplay.ClientSize.Width - 16));
        }

        private void MaskModeChanged(object sender, EventArgs e)
        {
            var display = (cCtrDisplayTrakerAndMask)sender;
            if (display.IsMaskMode && IsRunning) Stop();
            mStatus.Visible = !display.IsMaskMode && mStatusRequested;
        }

        /// <summary>다른 이미지나 레시피로 전환하면 이전 재생 통계를 숨깁니다.</summary>
        public void HideStatus()
        {
            mStatusRequested = false;
            if (!mStatus.IsDisposed) mStatus.Visible = false;
        }

        private void ChangeInterval(object sender, EventArgs e)
        {
            mIntervalMilliseconds = (int)((ToolStripMenuItem)sender).Tag;
            foreach (ToolStripMenuItem item in mSpeedMenu.Items)
                item.Checked = (int)item.Tag == mIntervalMilliseconds;
            UpdateStatus();
        }

        private void LiveButtonClick(object sender, EventArgs e)
        {
            if (IsRunning) Stop();
            else Start();
        }

        private async void Start()
        {
            if (mDisposed || IsRunning || (mWorker != null && !mWorker.IsCompleted)) return;
            var maskingDisplay = mDisplay as cCtrDisplayTrakerAndMask;
            if (maskingDisplay != null && maskingDisplay.IsMaskMode)
            {
                cPopupMsgBox.Show(mLiveButton.FindForm(), "마스킹 편집을 종료한 뒤 파일 LIVE를 시작하세요.",
                    "파일 LIVE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string[] files;
            try
            {
                string[] extensions = { ".bmp", ".png", ".jpg", ".jpeg", ".tif", ".tiff" };
                files = Directory.EnumerateFiles(mFolder)
                    .Where(file => extensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                    .OrderBy(file => file, StringComparer.OrdinalIgnoreCase).ToArray();
                if (files.Length == 0) throw new IOException("재생할 이미지 파일이 없습니다.");
            }
            catch (Exception error)
            {
                cPopupMsgBox.Show(mLiveButton.FindForm(), mFolder + "\r\n" + error.Message,
                    "파일 LIVE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cancellation = new CancellationTokenSource();
            int generation;
            lock (mStateLock)
            {
                generation = ++mGeneration;
                mRunning = true;
                mCancellation = cancellation;
                mLoadedFrames = 0;
                mLastLoadMilliseconds = 0;
            }
            mError = null;
            mFileCount = files.Length;
            mDisplayFps = mInputFps = mPreviousSampleSeconds = 0;
            mPreviousLoadedFrames = 0;
            mStartPresentedFrames = mPreviousPresentedFrames = mDisplay.PresentedFrameCount;
            mSessionWatch.Restart();
            mStatusRequested = true;
            mStatus.Visible = true;
            mLiveButton.BackColor = Color.DarkGreen;
            try
            {
                // 화면 소유자가 카메라 수신과 학습 입력을 먼저 중지한 뒤 파일 프레임을 게시합니다.
                Started?.Invoke(this, EventArgs.Empty);
                mDisplay.ClearPendingFrames();
                mDisplay.SetVectorOverlay(null);
                UpdateStatus();
                mStatusTimer.Start();
                mWorker = Task.Run(() => ReadFramesAsync(files, generation, cancellation.Token));
                await mWorker;
            }
            catch (OperationCanceledException) { }
            catch (Exception error)
            {
                if (!mDisposed && generation == mGeneration) mError = error.Message;
            }
            finally
            {
                if (!mDisposed && generation == mGeneration)
                {
                    Stop();
                    mLiveButton.Enabled = true;
                    UpdateStatus();
                }
                lock (mStateLock)
                {
                    if (ReferenceEquals(mCancellation, cancellation)) mCancellation = null;
                }
                cancellation.Dispose();
            }
        }

        private async Task ReadFramesAsync(string[] files, int generation, CancellationToken token)
        {
            int index = 0;
            while (true)
            {
                token.ThrowIfCancellationRequested();
                var watch = Stopwatch.StartNew();
                Bitmap image = null;
                try
                {
                    // 확장자가 BMP인 PNG도 실제 파일 형식으로 읽고, 압축 해제를 작업 스레드에서 마칩니다.
                    image = (Bitmap)Image.FromFile(files[index]);
                    var data = image.LockBits(new Rectangle(Point.Empty, image.Size),
                        ImageLockMode.ReadOnly, image.PixelFormat);
                    image.UnlockBits(data);
                    double loadMilliseconds = watch.Elapsed.TotalMilliseconds;
                    mFrameInformation.Add(image, new FrameInformation
                    {
                        Generation = generation,
                        Index = index + 1,
                        Name = Path.GetFileName(files[index]),
                        Size = image.Size
                    });
                    lock (mStateLock)
                    {
                        if (!mRunning || generation != mGeneration || token.IsCancellationRequested) return;
                        mLastLoadMilliseconds = loadMilliseconds;
                        ++mLoadedFrames;
                        // 표시 큐는 최신 한 장만 유지합니다. 별도의 전체 이미지 복사본은 만들지 않습니다.
                        Bitmap owned = image;
                        image = null;
                        mDisplay.PostOwnedFrame(owned, fitIfSizeChanged: true);
                    }
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception error)
                {
                    throw new IOException(Path.GetFileName(files[index]) + ": " + error.Message, error);
                }
                finally { image?.Dispose(); }

                index = (index + 1) % files.Length;
                int wait = Math.Max(0, Volatile.Read(ref mIntervalMilliseconds) - (int)watch.ElapsedMilliseconds);
                if (wait > 0) await Task.Delay(wait, token).ConfigureAwait(false);
            }
        }

        /// <summary>UI 스레드에서 호출합니다. 중지 이후 늦게 읽힌 이미지는 표시하지 않고 해제합니다.</summary>
        public void Stop()
        {
            bool wasRunning;
            lock (mStateLock)
            {
                wasRunning = mRunning;
                mRunning = false;
                mCancellation?.Cancel();
            }
            if (!wasRunning) return;
            mStatusTimer.Stop();
            mDisplay.ClearPendingFrames();
            mSessionWatch.Stop();
            mLiveButton.BackColor = mOriginalButtonColor;
            // 취소 중인 파일 디코딩이 끝나기 전에는 다음 작업을 중복 시작하지 않습니다.
            if (mWorker != null && !mWorker.IsCompleted) mLiveButton.Enabled = false;
            UpdateStatus();
            Stopped?.Invoke(this, EventArgs.Empty);
        }

        private void StatusTimerTick(object sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (mDisposed || mStatus.IsDisposed) return;
            long loaded;
            double loadMilliseconds;
            lock (mStateLock)
            {
                loaded = mLoadedFrames;
                loadMilliseconds = mLastLoadMilliseconds;
            }
            double seconds = mSessionWatch.Elapsed.TotalSeconds;
            double interval = seconds - mPreviousSampleSeconds;
            long presented = mDisplay.PresentedFrameCount;
            if (interval >= 0.25)
            {
                mDisplayFps = (presented - mPreviousPresentedFrames) / interval;
                mInputFps = (loaded - mPreviousLoadedFrames) / interval;
                mPreviousSampleSeconds = seconds;
                mPreviousPresentedFrames = presented;
                mPreviousLoadedFrames = loaded;
            }
            FrameInformation frame;
            Image lastImage = mDisplay.LastPresentedFrameImage;
            string file = lastImage != null && mFrameInformation.TryGetValue(lastImage, out frame) &&
                frame.Generation == mGeneration
                ? string.Format("{0}/{1}  {2}  {3}×{4}", frame.Index, mFileCount, frame.Name,
                    frame.Size.Width, frame.Size.Height) : "첫 이미지 읽는 중";
            mStatus.Text = string.Format(
                "파일 LIVE {0} | 표시 {1:F1} FPS / 공급 {2:F1} FPS | 간격 {3} ms | 누적 표시 {4}\r\n" +
                "읽기·압축 해제 {5:F1} ms | 화면 그리기 {6:F1} ms | {7}",
                IsRunning ? "재생" : "정지", mDisplayFps, mInputFps, mIntervalMilliseconds,
                Math.Max(0, presented - mStartPresentedFrames), loadMilliseconds,
                HasPresentedFrame ? mDisplay.LastFrameRenderMilliseconds : 0, mError ?? file);
        }

        public void Dispose()
        {
            if (mDisposed) return;
            // 폼 종료 중에는 최종 프레임을 학습용 이미지로 다시 복제하지 않습니다.
            Started = null;
            Stopped = null;
            Stop();
            mDisposed = true;
            mLiveButton.Click -= LiveButtonClick;
            if (!mLiveButton.IsDisposed)
            {
                mLiveButton.ContextMenuStrip = mOriginalMenu;
                mLiveButton.BackColor = mOriginalButtonColor;
            }
            mDisplay.SizeChanged -= DisplaySizeChanged;
            var maskingDisplay = mDisplay as cCtrDisplayTrakerAndMask;
            if (maskingDisplay != null) maskingDisplay.MaskModeChanged -= MaskModeChanged;
            mStatusTimer.Dispose();
            mSpeedMenu.Dispose();
            mTip.Dispose();
            Font font = mStatus.Font;
            mStatus.Dispose();
            font.Dispose();
        }
    }
}
