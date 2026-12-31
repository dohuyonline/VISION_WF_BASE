using cPopupMsgBox = Drv.Control.cPopupMsgBox;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Drv.Log;
using Drv.StepTimeline;

namespace VisionBase
{
    public sealed partial class cFrmHistoryStepTimeline : cFrmScreenBase
    {
        private const string TimeFormat = "HH:mm:ss.fff";
        private CancellationTokenSource mImportCancellation;
        private cStepTimelineLog mLog;
        private DateTime mDataStart;
        private DateTime mDataEnd;
        private bool mUpdatingScroll;
        private bool mChangingSequences;
        private string mLastRenderError;

        public cFrmHistoryStepTimeline()
        {
            InitializeComponent();
            mOpen.Click += async delegate { await OpenLogsAsync(); };

            mTimeline.ViewChanged += delegate { UpdateScroll(); };
            mTimeline.MeasurementChanged += delegate { UpdateMeasurement(); };
            mTimeline.RenderStatusChanged += TimelineRenderStatusChanged;
            mTimeScroll.ValueChanged += delegate
            {
                if (!mUpdatingScroll)
                {
                    int travel = mTimeScroll.Maximum - mTimeScroll.LargeChange + 1;
                    mTimeline.ScrollTo(travel > 0 ? mTimeScroll.Value / (double)travel : 0);
                }
            };
            mTimeline.RowHeight = 24;
            mSequences.ItemCheck += SequenceItemCheck;
            mSelectAllSequences.Click += delegate { SetAllSequences(true); };
            mClearSequences.Click += delegate { SetAllSequences(false); };
            UpdateMeasurement();
        }

        private async Task OpenLogsAsync()
        {
            if (mImportCancellation != null) return;
            string[] paths;
            using (var dialog = new OpenFileDialog { Title = "STEP 로그 선택 (여러 파일 선택 가능)",
                Filter = "STEP 로그 (*.log;*.txt)|*.log;*.txt|모든 파일 (*.*)|*.*", Multiselect = true, CheckFileExists = true })
            {
                var writer = cLog.Instance.GetLogWriter(eLogKind.STEP);
                if (writer != null)
                {
                    if (Directory.Exists(writer.FilePathDirectory)) dialog.InitialDirectory = writer.FilePathDirectory;
                    else if (Directory.Exists(writer.LogDirectory)) dialog.InitialDirectory = writer.LogDirectory;
                }
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                paths = dialog.FileNames;
            }
            var cancellation = new CancellationTokenSource();
            mImportCancellation = cancellation;
            SetLoading(true);
            try
            {
                var data = await Task.Run(() => cStepTimelineLog.Read(paths, cancellation.Token, null), cancellation.Token);
                if (IsDisposed || Disposing) return;
                cancellation.Token.ThrowIfCancellationRequested();
                if (data.CompletedCount == 0)
                {
                    cPopupMsgBox.Show(this, "완료된 STEP 전환 로그가 없습니다.\r\n읽기 오류 " + data.FileErrors.Count + "건 · 기존 화면을 유지합니다.",
                        "STEP 로그 읽기", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                mLog = data;
                mDataStart = data.Entries.Min(p => p.StartTime);
                mDataEnd = data.Entries.Max(p => p.EndTime ?? p.StartTime);
                // Keep the full log range inclusive at millisecond display precision.
                mDataStart = new DateTime(mDataStart.Ticks - mDataStart.Ticks % TimeSpan.TicksPerMillisecond);
                long remainder = mDataEnd.Ticks % TimeSpan.TicksPerMillisecond;
                if (remainder != 0)
                {
                    long padding = TimeSpan.TicksPerMillisecond - remainder;
                    if (mDataEnd.Ticks > DateTime.MaxValue.Ticks - padding)
                        throw new InvalidDataException("로그 시각이 지원하는 조회 범위를 벗어났습니다.");
                    mDataEnd = mDataEnd.AddTicks(padding);
                }
                if (mDataEnd <= mDataStart) mDataEnd = mDataStart.AddMilliseconds(1);
                PopulateSequences();
                RefreshView();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    cPopupMsgBox.Show(this, ex.Message, "STEP 로그 읽기", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                mImportCancellation = null;
                cancellation.Dispose();
                if (!IsDisposed && !Disposing) SetLoading(false);
            }
        }

        private void SetLoading(bool loading)
        {
            mOpen.Enabled = !loading;
            mSequences.Enabled = !loading;
            mSelectAllSequences.Enabled = !loading && mLog != null;
            mClearSequences.Enabled = !loading && mLog != null;
        }

        private void SetAllSequences(bool selected)
        {
            if (mLog == null || mImportCancellation != null) return;
            mChangingSequences = true;
            mSequences.BeginUpdate();
            try
            {
                for (int i = 0; i < mSequences.Items.Count; i++) mSequences.SetItemChecked(i, selected);
            }
            finally
            {
                mSequences.EndUpdate();
                mChangingSequences = false;
            }
            RefreshView();
        }

        private void PopulateSequences()
        {
            mChangingSequences = true;
            mSequences.BeginUpdate();
            try
            {
                mSequences.Items.Clear();
                foreach (string sequence in mLog.Entries.Select(p => p.SequenceName).Distinct().OrderBy(p => p, StringComparer.Ordinal))
                    mSequences.Items.Add(sequence, true);
            }
            finally
            {
                mSequences.EndUpdate();
                mChangingSequences = false;
            }
        }

        private void SequenceItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (mChangingSequences || mLog == null) return;
            // ItemCheck fires before CheckedItems reflects the new state.
            var sequences = new HashSet<string>(mSequences.CheckedItems.Cast<string>(), StringComparer.Ordinal);
            string sequence = (string)mSequences.Items[e.Index];
            if (e.NewValue == CheckState.Checked) sequences.Add(sequence);
            else sequences.Remove(sequence);
            RefreshView(sequences);
        }

        private void RefreshView(HashSet<string> sequences = null)
        {
            if (mLog == null) return;
            if (sequences == null)
                sequences = new HashSet<string>(mSequences.CheckedItems.Cast<string>(), StringComparer.Ordinal);
            var entries = mLog.Entries.Where(p => sequences.Contains(p.SequenceName)).ToList();
            mTimeline.SetData(entries, mDataStart, mDataEnd);
        }

        private void TimelineRenderStatusChanged(object sender, EventArgs e)
        {
            string status = mTimeline.RenderStatus;
            bool failed = status.StartsWith("타임라인 준비 실패:", StringComparison.Ordinal) ||
                status.StartsWith("타임라인 그리기 오류:", StringComparison.Ordinal);
            if (!failed) { mLastRenderError = null; return; }
            if (IsDisposed || Disposing || !IsHandleCreated || mLastRenderError == status) return;
            mLastRenderError = status;
            BeginInvoke(new Action(() =>
            {
                if (!IsDisposed && !Disposing && mLastRenderError == status)
                    cPopupMsgBox.Show(this, status, "STEP 타임라인", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }));
        }

        private void UpdateMeasurement()
        {
            DateTime? a = mTimeline.MeasurementA;
            DateTime? b = mTimeline.MeasurementB;
            double? duration = mTimeline.MeasurementDurationMs;
            mMeasurement.Text = a.HasValue && b.HasValue && duration.HasValue
                ? "A " + a.Value.ToString(TimeFormat, CultureInfo.InvariantCulture) +
                    "   B " + b.Value.ToString(TimeFormat, CultureInfo.InvariantCulture) +
                    "   Δ " + FormatMeasurementDuration(duration.Value)
                : "Shift+드래그로 A/B 측정선을 지정하세요.";
        }

        private static string FormatMeasurementDuration(double milliseconds)
        {
            long total = (long)Math.Round(milliseconds, MidpointRounding.AwayFromZero);
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}.{2:000}",
                total / 60000, total / 1000 % 60, total % 1000);
        }

        private void UpdateScroll()
        {
            mUpdatingScroll = true;
            try
            {
                mTimeScroll.LargeChange = Math.Max(1, Math.Min(100001, (int)Math.Round(mTimeline.VisibleFraction * 100001)));
                mTimeScroll.SmallChange = Math.Max(1, mTimeScroll.LargeChange / 10);
                int travel = mTimeScroll.Maximum - mTimeScroll.LargeChange + 1;
                mTimeScroll.Value = Math.Max(0, Math.Min(travel, (int)Math.Round(mTimeline.ScrollFraction * travel)));
                mTimeScroll.Enabled = travel > 0;
            }
            finally { mUpdatingScroll = false; }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                mImportCancellation?.Cancel();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
