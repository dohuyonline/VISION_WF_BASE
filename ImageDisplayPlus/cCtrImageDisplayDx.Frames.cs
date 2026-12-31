using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ImageDisplayPlus
{
    public partial class cCtrImageDisplayDx
    {
        private readonly object mFrameQueueLock = new object();
        private OwnedDisplayFrame mPendingFrame;
        private System.Windows.Forms.Timer mFrameTimer;
        private bool mFrameQueueClosed;
        private bool mFrameStartPosted;
        private bool mFrameTimerActive;
        private bool mFrameTickActive;
        private long mFrameQueueGeneration;
        private Image mLastPresentedFrameImage;
        private long mPresentedFrameCount;
        private double mLastFrameRenderMilliseconds;

        /// <summary>새 이미지가 실제 Direct2D 그리기를 마친 횟수입니다. 확대·이동 재그리기는 제외합니다.</summary>
        public long PresentedFrameCount { get { return System.Threading.Interlocked.Read(ref mPresentedFrameCount); } }

        /// <summary>마지막 새 이미지의 화면 변환 및 그리기 시간입니다. 파일 읽기 시간은 제외합니다.</summary>
        public double LastFrameRenderMilliseconds { get { return mLastFrameRenderMilliseconds; } }

        internal Image LastPresentedFrameImage { get { return mLastPresentedFrameImage; } }

        private void RecordPresentedFrame(double milliseconds)
        {
            if (mBaseImage == null || ReferenceEquals(mLastPresentedFrameImage, mBaseImage)) return;
            mLastPresentedFrameImage = mBaseImage;
            mLastFrameRenderMilliseconds = milliseconds;
            System.Threading.Interlocked.Increment(ref mPresentedFrameCount);
        }

        /// <summary>아직 화면에 적용되지 않은 프레임을 해제합니다. 현재 표시 이미지는 유지합니다.</summary>
        public void ClearPendingFrames()
        {
            OwnedDisplayFrame discarded;
            lock (mFrameQueueLock)
            {
                discarded = mPendingFrame;
                mPendingFrame = null;
            }
            DisposeOwnedDisplayFrame(discarded);
        }

        private sealed class OwnedDisplayFrame
        {
            internal readonly Image Image;
            internal readonly Image Overlay;
            internal readonly bool FitIfSizeChanged;
            internal readonly cDisplayOverlay[] VectorOverlay;

            internal OwnedDisplayFrame(Image image, Image overlay, bool fitIfSizeChanged, cDisplayOverlay[] vectorOverlay)
            {
                Image = image;
                Overlay = overlay;
                FitIfSizeChanged = fitIfSizeChanged;
                // 원소는 불변 객체이므로 배열만 복제해 호출자의 배열 변경과 분리합니다.
                VectorOverlay = vectorOverlay == null ? null : (cDisplayOverlay[])vectorOverlay.Clone();
            }
        }

        /// <summary>
        /// 컨트롤의 종료 여부와 관계없이 두 이미지의 소유권을 이 컨트롤로 넘깁니다.
        /// 호출 후에는 전달한 이미지를 다시 사용하거나 해제하면 안 됩니다.
        /// 다른 곳에서 소유한 이미지는 복제해서 전달하며, 대기 중인 프레임은 최신 한 장만 보관합니다.
        /// 벡터 오버레이 배열은 복제해서 보관하며 이미지와 함께 표시합니다.
        /// </summary>
        public void PostOwnedFrame(Image image, Image overlay = null, bool fitIfSizeChanged = true, cDisplayOverlay[] vectorOverlay = null)
        {
            OwnedDisplayFrame incoming;
            try
            {
                incoming = new OwnedDisplayFrame(image, overlay, fitIfSizeChanged, vectorOverlay);
            }
            catch
            {
                // 프레임이나 배열 생성에 실패해도 전달받은 이미지의 소유권을 정리합니다.
                DisposeOwnedFrameImage(image);
                if (!ReferenceEquals(image, overlay)) DisposeOwnedFrameImage(overlay);
                throw;
            }
            OwnedDisplayFrame discarded;
            bool accepted;
            lock (mFrameQueueLock)
            {
                accepted = !mFrameQueueClosed;
                discarded = accepted ? mPendingFrame : incoming;
                if (accepted) mPendingFrame = incoming;
            }

            // 큐 잠금 안에서는 이미지 해제, UI 호출, mLock 획득을 하지 않습니다.
            DisposeOwnedDisplayFrame(discarded);
            if (accepted) SchedulePendingFrame();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SchedulePendingFrame();
        }

        private void SchedulePendingFrame()
        {
            // 프레임을 전달하는 작업 스레드에서는 WinForms 핸들을 생성하지 않습니다.
            if (!IsHandleCreated || IsDisposed || Disposing) return;

            long generation;
            lock (mFrameQueueLock)
            {
                if (mFrameQueueClosed || mPendingFrame == null || mFrameTimerActive || mFrameStartPosted)
                    return;
                mFrameStartPosted = true;
                generation = mFrameQueueGeneration;
            }

            try
            {
                BeginInvoke(new MethodInvoker(delegate { StartFrameTimer(generation); }));
            }
            catch (InvalidOperationException)
            {
                // 예약 중 핸들이 파괴될 수 있습니다. 핸들이 다시 생성되면 보관한 프레임을 예약합니다.
                // 이전 콜백이 새 핸들에서 잡은 예약을 해제하지 않도록 세대 번호를 확인합니다.
                lock (mFrameQueueLock)
                {
                    if (generation == mFrameQueueGeneration) mFrameStartPosted = false;
                }
            }
        }

        private void StartFrameTimer(long generation)
        {
            System.Windows.Forms.Timer timer;
            lock (mFrameQueueLock)
            {
                if (generation != mFrameQueueGeneration) return;
                mFrameStartPosted = false;
                if (mFrameQueueClosed || mPendingFrame == null || mFrameTimerActive) return;
                mFrameTimerActive = true;
                timer = mFrameTimer;
            }

            System.Windows.Forms.Timer created = null;
            try
            {
                if (timer == null)
                {
                    created = new System.Windows.Forms.Timer { Interval = 33 };
                    created.Tick += FrameTimerTick;
                    timer = created;
                }

                bool canStart;
                lock (mFrameQueueLock)
                {
                    canStart = !mFrameQueueClosed && generation == mFrameQueueGeneration;
                    if (canStart && created != null) mFrameTimer = created;
                }
                if (!canStart)
                {
                    DisposeFrameTimer(created);
                    return;
                }
                timer.Start();
            }
            catch (Exception error)
            {
                lock (mFrameQueueLock)
                {
                    if (generation == mFrameQueueGeneration) mFrameTimerActive = false;
                }
                TraceFrameQueueError("Start frame timer", error);
            }
        }

        private void FrameTimerTick(object sender, EventArgs e)
        {
            var timer = (System.Windows.Forms.Timer)sender;
            OwnedDisplayFrame frame;
            long generation;
            lock (mFrameQueueLock)
            {
                if (mFrameQueueClosed || !mFrameTimerActive || mFrameTickActive ||
                    !ReferenceEquals(timer, mFrameTimer)) return;
                frame = mPendingFrame;
                mPendingFrame = null;
                generation = mFrameQueueGeneration;
                if (frame == null) mFrameTimerActive = false;
                else mFrameTickActive = true;
            }

            if (frame == null)
            {
                StopFrameTimer(timer);
                return;
            }

            try
            {
                // ApplyOwnedFrame은 처리에 실패하더라도 전달된 이미지의 소유권을 인수합니다.
                // 이 프레임을 처리하는 동안에도 작업 스레드는 다음 대기 프레임을 교체할 수 있습니다.
                ApplyOwnedFrame(frame.Image, frame.Overlay, frame.FitIfSizeChanged, frame.VectorOverlay);
            }
            catch (Exception error)
            {
                try { ReportDxError("Apply queued frame", error); }
                catch { TraceFrameQueueError("Apply queued frame", error); }
            }
            finally
            {
                bool stop = false;
                lock (mFrameQueueLock)
                {
                    mFrameTickActive = false;
                    if (generation == mFrameQueueGeneration && ReferenceEquals(timer, mFrameTimer) &&
                        mPendingFrame == null)
                    {
                        mFrameTimerActive = false;
                        stop = true;
                    }
                }
                if (stop) StopFrameTimer(timer);
            }
        }

        private void ResetFrameQueueForHandleDestroyed()
        {
            System.Windows.Forms.Timer timer;
            lock (mFrameQueueLock)
            {
                ++mFrameQueueGeneration;
                mFrameStartPosted = false;
                mFrameTimerActive = false;
                timer = mFrameTimer;
                mFrameTimer = null;
                // 새로 생성될 핸들에서 표시할 수 있도록 최신 대기 프레임은 보관합니다.
            }
            DisposeFrameTimer(timer);
        }

        private void DisposeFrameQueue()
        {
            OwnedDisplayFrame frame;
            System.Windows.Forms.Timer timer;
            lock (mFrameQueueLock)
            {
                if (mFrameQueueClosed) return;
                mFrameQueueClosed = true;
                ++mFrameQueueGeneration;
                mFrameStartPosted = false;
                mFrameTimerActive = false;
                frame = mPendingFrame;
                mPendingFrame = null;
                timer = mFrameTimer;
                mFrameTimer = null;
            }
            DisposeOwnedDisplayFrame(frame);
            DisposeFrameTimer(timer);
        }

        private static void DisposeOwnedDisplayFrame(OwnedDisplayFrame frame)
        {
            if (frame == null) return;
            DisposeOwnedFrameImage(frame.Image);
            if (!ReferenceEquals(frame.Image, frame.Overlay)) DisposeOwnedFrameImage(frame.Overlay);
        }

        private static void DisposeOwnedFrameImage(Image image)
        {
            try { image?.Dispose(); }
            catch (Exception error) { TraceFrameQueueError("Dispose dropped frame", error); }
        }

        private static void StopFrameTimer(System.Windows.Forms.Timer timer)
        {
            try { timer?.Stop(); }
            catch (Exception error) { TraceFrameQueueError("Stop frame timer", error); }
        }

        private static void DisposeFrameTimer(System.Windows.Forms.Timer timer)
        {
            if (timer == null) return;
            StopFrameTimer(timer);
            try { timer.Dispose(); }
            catch (Exception error) { TraceFrameQueueError("Dispose frame timer", error); }
        }

        private static void TraceFrameQueueError(string operation, Exception error)
        {
            // 작업 스레드나 컨트롤 해제 이후에도 사용할 수 있는 보조 로그입니다.
            try { Trace.TraceError("[DirectX frame queue] {0}: {1}", operation, error); }
            catch { }
        }
    }
}
