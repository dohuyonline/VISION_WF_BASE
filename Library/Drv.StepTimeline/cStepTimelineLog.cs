using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;

namespace Drv.StepTimeline
{
    public sealed class cStepTimelineEntry
    {
        public string SequenceName { get; internal set; }
        public string StepName { get; internal set; }
        public string NextStepName { get; internal set; }
        public string RunState { get; internal set; }
        public DateTime StartTime { get; internal set; }
        public DateTime? EndTime { get; internal set; }
        public double? DurationMs { get; internal set; }
        public string SourceFile { get; internal set; }
        public int LineNumber { get; internal set; }
        public string RawText { get; internal set; }
        public string Notice { get; internal set; }
        internal int Order { get; set; }

        internal cStepTimelineEntry()
        {
            SequenceName = string.Empty;
            StepName = string.Empty;
            NextStepName = string.Empty;
            RunState = string.Empty;
            SourceFile = string.Empty;
            RawText = string.Empty;
            Notice = string.Empty;
        }

        /// <summary>Creates a timeline step without requiring a STEP log file.</summary>
        public cStepTimelineEntry(string sequenceName, string stepName, DateTime startTime,
            DateTime? endTime, string notice = null) : this()
        {
            if (string.IsNullOrWhiteSpace(sequenceName))
                throw new ArgumentException("A sequence name is required.", nameof(sequenceName));
            if (string.IsNullOrWhiteSpace(stepName))
                throw new ArgumentException("A step name is required.", nameof(stepName));
            if (endTime.HasValue && endTime.Value < startTime)
                throw new ArgumentException("The end time must not precede the start time.", nameof(endTime));

            SequenceName = sequenceName;
            StepName = stepName;
            StartTime = startTime;
            EndTime = endTime;
            DurationMs = endTime.HasValue ? (double?)(endTime.Value - startTime).TotalMilliseconds : null;
            Notice = notice ?? string.Empty;
        }

        internal void AddNotice(string text)
        {
            Notice = string.IsNullOrEmpty(Notice) ? text : Notice + " / " + text;
        }
    }

    public sealed class cStepTimelineLog
    {
        // Bound memory use while keeping a failed/cancelled import from replacing the current view.
        private const int MaxRecords = 500000;
        public List<cStepTimelineEntry> Entries { get; private set; } = new List<cStepTimelineEntry>();
        public List<string> FileErrors { get; private set; } = new List<string>();
        public int CompletedCount { get; private set; }
        public int SkippedLines { get; private set; }
        public int DuplicateLines { get; private set; }
        public int NoticeCount { get; private set; }

        public static cStepTimelineLog Read(string[] paths, CancellationToken cancellation, IProgress<string> progress)
        {
            var result = new cStepTimelineLog();
            var rowSources = new Dictionary<string, string>(StringComparer.Ordinal);
            var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
            culture.DateTimeFormat.Calendar.TwoDigitYearMax = 2099;
            string[] formats = { "yy-MM-dd HH:mm:ss.FFFFFFF", "yyyy-MM-dd HH:mm:ss.FFFFFFF",
                "yy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss" };
            int order = 0;

            foreach (string path in paths.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                cancellation.ThrowIfCancellationRequested();
                progress?.Report(Path.GetFileName(path) + " 읽는 중...");
                try
                {
                    // Read only the length observed at open: an active writer cannot extend this import forever.
                    using (var file = new FileStream(path, FileMode.Open, FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete))
                    using (var snapshot = new SnapshotStream(file))
                    using (var reader = new StreamReader(snapshot, Encoding.UTF8, true, 65536))
                    {
                        int lineNumber = 0;
                        var previousTimes = new Dictionary<string, DateTime>(StringComparer.Ordinal);
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            cancellation.ThrowIfCancellationRequested();
                            lineNumber++;
                            if (string.IsNullOrWhiteSpace(line)) continue;
                            string[] fields = line.Split('\t');
                            DateTime time;
                            double elapsed;
                            if (fields.Length != 6 ||
                                !DateTime.TryParseExact(fields[0].Trim(), formats, culture,
                                    DateTimeStyles.None, out time) ||
                                !double.TryParse(fields[3].Trim(), NumberStyles.Float,
                                    CultureInfo.InvariantCulture, out elapsed) ||
                                double.IsNaN(elapsed) || double.IsInfinity(elapsed) || elapsed < 0 ||
                                elapsed * TimeSpan.TicksPerMillisecond > time.Ticks ||
                                string.IsNullOrWhiteSpace(fields[1]) ||
                                string.IsNullOrWhiteSpace(fields[4]) || string.IsNullOrWhiteSpace(fields[5]))
                            {
                                result.SkippedLines++;
                                continue;
                            }

                            for (int i = 0; i < fields.Length; i++) fields[i] = fields[i].Trim();
                            string rowKey = string.Join("\t", fields);
                            string firstSource;
                            // Keep repeated events inside one file; only suppress copies from another file.
                            if (rowSources.TryGetValue(rowKey, out firstSource) &&
                                !string.Equals(firstSource, path, StringComparison.OrdinalIgnoreCase))
                            {
                                result.DuplicateLines++;
                                continue;
                            }
                            if (result.Entries.Count >= MaxRecords)
                                throw new InvalidDataException("STEP 로그가 500,000건을 초과합니다. 파일 수를 줄여 다시 여세요.");
                            rowSources[rowKey] = path;
                            long durationTicks = (long)Math.Round(elapsed * TimeSpan.TicksPerMillisecond);
                            var entry = new cStepTimelineEntry
                            {
                                SequenceName = fields[1], RunState = fields[2],
                                StepName = fields[4], NextStepName = fields[5],
                                StartTime = time.AddTicks(-durationTicks), EndTime = time,
                                DurationMs = elapsed, SourceFile = path, LineNumber = lineNumber,
                                RawText = line, Order = order++
                            };
                            DateTime previousTime;
                            if (previousTimes.TryGetValue(entry.SequenceName, out previousTime) && time < previousTime)
                                entry.AddNotice("파일 안의 시각 역전: PC 시간 변경 또는 기록 순서를 확인하세요.");
                            previousTimes[entry.SequenceName] = time;
                            result.Entries.Add(entry);
                            if (lineNumber % 10000 == 0)
                                progress?.Report(Path.GetFileName(path) + " · " + lineNumber.ToString("N0") + "줄 읽음");
                        }
                    }
                }
                catch (InvalidDataException)
                {
                    // A size-limit failure must stop the import instead of presenting a partial timeline as complete.
                    throw;
                }
                catch (IOException ex)
                {
                    // Some files may have been read partially; keep their records with a visible file error.
                    result.FileErrors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    result.FileErrors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }

            cancellation.ThrowIfCancellationRequested();
            progress?.Report("스텝 시간 구간 정리 중...");
            result.Entries.Sort((a, b) =>
            {
                int compare = a.EndTime.Value.CompareTo(b.EndTime.Value);
                return compare != 0 ? compare : a.Order.CompareTo(b.Order);
            });
            var latest = new Dictionary<string, cStepTimelineEntry>(StringComparer.Ordinal);
            foreach (var entry in result.Entries)
            {
                cancellation.ThrowIfCancellationRequested();
                cStepTimelineEntry previous;
                if (latest.TryGetValue(entry.SequenceName, out previous))
                {
                    if (!string.Equals(previous.NextStepName, entry.StepName, StringComparison.Ordinal))
                        entry.AddNotice("스텝 연결 불일치: 중간 로그 누락 또는 재시작 가능");
                    double gap = (entry.StartTime - previous.EndTime.Value).TotalMilliseconds;
                    // The elapsed value is rounded to ms, and timestamp capture is slightly later than the transition.
                    if (Math.Abs(gap) > 5)
                        entry.AddNotice(string.Format(CultureInfo.InvariantCulture,
                            "시간 불연속 {0:+0.###;-0.###;0} ms: 타이머 초기화·누락·시간 변경 가능", gap));
                }
                latest[entry.SequenceName] = entry;
            }

            result.CompletedCount = result.Entries.Count;
            result.NoticeCount = result.Entries.Count(p => !string.IsNullOrEmpty(p.Notice));
            foreach (var last in latest.Values)
            {
                // A transition proves entry into the next step, but does not prove its duration or completion.
                result.Entries.Add(new cStepTimelineEntry
                {
                    SequenceName = last.SequenceName, StepName = last.NextStepName, NextStepName = "—",
                    RunState = last.RunState, StartTime = last.EndTime.Value,
                    SourceFile = last.SourceFile, LineNumber = last.LineNumber, RawText = last.RawText,
                    Notice = "다음 전환 로그가 없어 종료 시각과 경과 시간을 알 수 없습니다.", Order = order++
                });
            }
            return result;
        }

        private sealed class SnapshotStream : Stream
        {
            private readonly Stream source;
            private long remaining;
            public SnapshotStream(Stream source) { this.source = source; remaining = source.Length; }
            public override bool CanRead { get { return true; } }
            public override bool CanSeek { get { return false; } }
            public override bool CanWrite { get { return false; } }
            public override long Length { get { throw new NotSupportedException(); } }
            public override long Position { get { throw new NotSupportedException(); } set { throw new NotSupportedException(); } }
            public override int Read(byte[] buffer, int offset, int count)
            {
                int read = source.Read(buffer, offset, (int)Math.Min(count, remaining));
                remaining -= read;
                return read;
            }
            public override void Flush() { }
            public override long Seek(long offset, SeekOrigin origin) { throw new NotSupportedException(); }
            public override void SetLength(long value) { throw new NotSupportedException(); }
            public override void Write(byte[] buffer, int offset, int count) { throw new NotSupportedException(); }
        }
    }
}
