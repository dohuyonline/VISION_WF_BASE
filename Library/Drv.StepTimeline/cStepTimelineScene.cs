using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;

namespace Drv.StepTimeline
{
    /// <summary>
    /// Immutable CPU-side timeline data. Built off the UI thread once per import/filter change;
    /// panning and zooming use the prepared GPU instances and logarithmic interval lookups.
    /// </summary>
    internal sealed class cStepTimelineScene
    {
        private const int PreferredOverviewBins = 4096;
        private const int TotalOverviewBinBudget = 65536;
        private static readonly Color SummaryColor = Color.FromArgb(92, 115, 142);
        private static readonly Color[] Palette = {
            Color.FromArgb(38, 116, 199), Color.FromArgb(116, 74, 185),
            Color.FromArgb(27, 135, 118), Color.FromArgb(185, 75, 125),
            Color.FromArgb(56, 133, 65), Color.FromArgb(126, 105, 49),
            Color.FromArgb(54, 117, 143), Color.FromArgb(155, 79, 64)
        };
        private readonly Dictionary<string, int> mRowByName = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<cStepTimelineEntry, uint> mIdByEntry = new Dictionary<cStepTimelineEntry, uint>();
        private LaneIndex[] mLanes;

        public DateTime Origin { get; private set; }
        public double RangeMs { get; private set; }
        public string[] SequenceNames { get; private set; }
        public cStepTimelineDxRenderer.Instance[][] Levels { get; private set; }
        public double[] BinWidthsMs { get; private set; }

        public static cStepTimelineScene Build(IEnumerable<cStepTimelineEntry> entries,
            DateTime origin, DateTime end, CancellationToken cancellation)
        {
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            var scene = new cStepTimelineScene
            {
                Origin = origin,
                RangeMs = Math.Max(1, (end - origin).TotalMilliseconds)
            };
            var grouped = new Dictionary<string, List<cStepTimelineEntry>>(StringComparer.Ordinal);
            int total = 0;
            foreach (var entry in entries)
            {
                if ((total++ & 1023) == 0) cancellation.ThrowIfCancellationRequested();
                if (entry == null) throw new ArgumentException("Timeline entries must not contain null.", nameof(entries));
                if (!scene.mIdByEntry.ContainsKey(entry))
                    scene.mIdByEntry.Add(entry, (uint)scene.mIdByEntry.Count + 1u);
                List<cStepTimelineEntry> row;
                if (!grouped.TryGetValue(entry.SequenceName, out row))
                {
                    row = new List<cStepTimelineEntry>();
                    grouped.Add(entry.SequenceName, row);
                }
                row.Add(entry);
            }
            cancellation.ThrowIfCancellationRequested();
            scene.SequenceNames = grouped.Keys.OrderBy(p => p, StringComparer.Ordinal).ToArray();
            scene.mLanes = new LaneIndex[scene.SequenceNames.Length];

            // Keep overview storage bounded even if a log contains many distinct sequence names.
            int desiredBins = Math.Min(PreferredOverviewBins,
                Math.Max(1, TotalOverviewBinBudget / Math.Max(1, scene.SequenceNames.Length)));
            int binCount = 1, summaryLevelCount = 1;
            while (binCount * 2 <= desiredBins) { binCount *= 2; summaryLevelCount++; }
            var prepared = new List<cStepTimelineDxRenderer.Instance>[summaryLevelCount + 1];
            prepared[0] = new List<cStepTimelineDxRenderer.Instance>(total);
            for (int level = 1; level < prepared.Length; level++)
                prepared[level] = new List<cStepTimelineDxRenderer.Instance>();
            scene.BinWidthsMs = new double[prepared.Length];
            double width = scene.RangeMs / binCount;
            for (int level = 1; level < prepared.Length; level++)
                scene.BinWidthsMs[level] = width * (1 << (level - 1));
            var colors = new Dictionary<string, Color>(StringComparer.Ordinal);

            for (int row = 0; row < scene.SequenceNames.Length; row++)
            {
                cancellation.ThrowIfCancellationRequested();
                string name = scene.SequenceNames[row];
                scene.mRowByName.Add(name, row);
                var rowEntries = grouped[name].ToArray();
                Array.Sort(rowEntries, (a, b) =>
                {
                    int comparison = a.StartTime.CompareTo(b.StartTime);
                    if (comparison != 0) return comparison;
                    comparison = a.Order.CompareTo(b.Order);
                    return comparison != 0 ? comparison : scene.mIdByEntry[a].CompareTo(scene.mIdByEntry[b]);
                });
                cancellation.ThrowIfCancellationRequested();
                var lane = new LaneIndex(rowEntries, origin, cancellation);
                scene.mLanes[row] = lane;
                var summary = new SummaryBuilder(binCount, width, scene.RangeMs);
                var unknown = new List<cStepTimelineDxRenderer.Instance>();

                for (int i = 0; i < rowEntries.Length; i++)
                {
                    if ((i & 1023) == 0) cancellation.ThrowIfCancellationRequested();
                    cStepTimelineEntry entry = rowEntries[i];
                    Color color;
                    if (!colors.TryGetValue(entry.StepName, out color))
                    {
                        color = StepColor(entry.StepName);
                        colors.Add(entry.StepName, color);
                    }
                    uint flags = entry.EndTime.HasValue ? 0u : 1u;
                    if (!string.IsNullOrEmpty(entry.Notice)) flags |= 2u;
                    var instance = new cStepTimelineDxRenderer.Instance
                    {
                        StartMs = lane.Starts[i], EndMs = lane.Ends[i], Row = row, Color = color,
                        DurationMs = (float)(entry.DurationMs ?? 0), Flags = flags,
                        Id = scene.IdOf(entry)
                    };
                    prepared[0].Add(instance);
                    if (!entry.EndTime.HasValue) unknown.Add(instance);
                    else summary.Add(lane.Starts[i], lane.Ends[i], entry.DurationMs ?? 0, (flags & 2u) != 0);
                }

                SummaryBin[] bins = summary.Finish();
                for (int level = 1; level < prepared.Length; level++)
                {
                    cancellation.ThrowIfCancellationRequested();
                    foreach (SummaryBin bin in bins)
                    {
                        if (!bin.Present) continue;
                        prepared[level].Add(new cStepTimelineDxRenderer.Instance
                        {
                            StartMs = bin.Start, EndMs = bin.End, Row = row, Color = SummaryColor,
                            DurationMs = (float)bin.MaxDuration, Flags = 4u | (bin.HasNotice ? 2u : 0u), Id = 0
                        });
                    }
                    // Unknown duration is a point marker, never an invented bar or a summary statistic.
                    prepared[level].AddRange(unknown);
                    if (level + 1 < prepared.Length) bins = Coarsen(bins);
                }
            }
            cancellation.ThrowIfCancellationRequested();
            scene.Levels = new cStepTimelineDxRenderer.Instance[prepared.Length][];
            for (int level = 0; level < prepared.Length; level++)
            {
                cancellation.ThrowIfCancellationRequested();
                scene.Levels[level] = prepared[level].ToArray();
            }
            return scene;
        }

        public int RowOf(cStepTimelineEntry entry)
        {
            int row;
            return entry != null && mIdByEntry.ContainsKey(entry) &&
                mRowByName.TryGetValue(entry.SequenceName, out row) ? row : -1;
        }

        public uint IdOf(cStepTimelineEntry entry)
        {
            uint id;
            return entry != null && mIdByEntry.TryGetValue(entry, out id) ? id : 0u;
        }

        public cStepTimelineEntry HitTest(int row, double timeMs, double toleranceMs)
        {
            if (row < 0 || row >= mLanes.Length) return null;
            LaneIndex lane = mLanes[row];
            int index = lane.Find(timeMs, timeMs);
            if (index < 0 && toleranceMs > 0)
                index = lane.Find(timeMs - toleranceMs, timeMs + toleranceMs);
            return index < 0 ? null : lane.Entries[index];
        }

        public IEnumerable<cStepTimelineEntry> GetLabels(int row, double fromMs,
            double toMs, double minDurationMs, int maxCount)
        {
            if (row < 0 || row >= mLanes.Length || maxCount <= 0 || toMs < fromMs)
                return new cStepTimelineEntry[0];
            return mLanes[row].Labels(fromMs, toMs, Math.Max(0, minDurationMs), maxCount);
        }

        public static Color StepColor(string name)
        {
            string upper = (name ?? "").ToUpperInvariant();
            if (upper == "READY" || upper.Contains("WAIT") || upper == "IDLE")
                return Color.FromArgb(106, 119, 133);
            uint hash = 2166136261;
            unchecked { foreach (char ch in upper) hash = (hash ^ ch) * 16777619; }
            return Palette[(int)(hash % (uint)Palette.Length)];
        }

        private sealed class LaneIndex
        {
            public readonly cStepTimelineEntry[] Entries;
            public readonly double[] Starts;
            public readonly double[] Ends;
            private readonly double[] mMaxEnds;
            private readonly double[] mMaxDurations;

            public LaneIndex(cStepTimelineEntry[] entries, DateTime origin, CancellationToken cancellation)
            {
                Entries = entries;
                Starts = new double[entries.Length];
                Ends = new double[entries.Length];
                for (int i = 0; i < entries.Length; i++)
                {
                    if ((i & 1023) == 0) cancellation.ThrowIfCancellationRequested();
                    Starts[i] = (entries[i].StartTime - origin).TotalMilliseconds;
                    Ends[i] = ((entries[i].EndTime ?? entries[i].StartTime) - origin).TotalMilliseconds;
                }
                mMaxEnds = new double[Math.Max(1, entries.Length * 4)];
                mMaxDurations = new double[mMaxEnds.Length];
                if (entries.Length > 0) BuildTree(1, 0, entries.Length - 1, cancellation);
            }

            private void BuildTree(int node, int left, int right, CancellationToken cancellation)
            {
                if ((node & 1023) == 0) cancellation.ThrowIfCancellationRequested();
                if (left == right)
                {
                    mMaxEnds[node] = Ends[left];
                    mMaxDurations[node] = Entries[left].EndTime.HasValue ? Entries[left].DurationMs ?? 0 : -1;
                    return;
                }
                int middle = left + (right - left) / 2;
                BuildTree(node * 2, left, middle, cancellation);
                BuildTree(node * 2 + 1, middle + 1, right, cancellation);
                mMaxEnds[node] = Math.Max(mMaxEnds[node * 2], mMaxEnds[node * 2 + 1]);
                mMaxDurations[node] = Math.Max(mMaxDurations[node * 2], mMaxDurations[node * 2 + 1]);
            }

            public int Find(double from, double to)
            {
                return Entries.Length == 0 ? -1 : Find(1, 0, Entries.Length - 1, from, to);
            }
            private int Find(int node, int left, int right, double from, double to)
            {
                if (Starts[left] > to || mMaxEnds[node] < from) return -1;
                if (left == right) return left;
                int middle = left + (right - left) / 2;
                // Match the topmost raw instance without collecting every overlapping candidate.
                int found = Find(node * 2 + 1, middle + 1, right, from, to);
                return found >= 0 ? found : Find(node * 2, left, middle, from, to);
            }

            public IEnumerable<cStepTimelineEntry> Labels(double from, double to, double minimum, int limit)
            {
                var result = new List<cStepTimelineEntry>(Math.Min(limit, 256));
                if (Entries.Length > 0) Labels(1, 0, Entries.Length - 1, from, to, minimum, limit, result);
                result.Reverse();
                return result;
            }
            private void Labels(int node, int left, int right, double from, double to,
                double minimum, int limit, List<cStepTimelineEntry> result)
            {
                if (result.Count >= limit || Starts[left] > to || mMaxEnds[node] < from || mMaxDurations[node] < minimum) return;
                if (left == right)
                {
                    if (Entries[left].EndTime.HasValue) result.Add(Entries[left]);
                    return;
                }
                int middle = left + (right - left) / 2;
                Labels(node * 2 + 1, middle + 1, right, from, to, minimum, limit, result);
                Labels(node * 2, left, middle, from, to, minimum, limit, result);
            }
        }

        private struct SummaryBin
        {
            public bool Present;
            public double Start;
            public double End;
            public double MaxDuration;
            public bool HasNotice;
        }

        private static SummaryBin[] Coarsen(SummaryBin[] children)
        {
            var result = new SummaryBin[(children.Length + 1) / 2];
            for (int i = 0; i < result.Length; i++)
            {
                SummaryBin first = children[i * 2];
                SummaryBin second = i * 2 + 1 < children.Length ? children[i * 2 + 1] : new SummaryBin();
                if (!first.Present) result[i] = second;
                else if (!second.Present) result[i] = first;
                else result[i] = new SummaryBin
                {
                    Present = true, Start = Math.Min(first.Start, second.Start), End = Math.Max(first.End, second.End),
                    MaxDuration = Math.Max(first.MaxDuration, second.MaxDuration), HasNotice = first.HasNotice || second.HasNotice
                };
            }
            return result;
        }

        /// <summary>
        /// Bounded time-bin overview built in O(records * log(bins) + bins), including long overlapping intervals.
        /// Empty bins remain empty. A displayed summary bin must be no wider than 1–2 screen pixels;
        /// subpixel gaps inside it are intentionally represented as aggregate coverage, not as a real step.
        /// </summary>
        private sealed class SummaryBuilder
        {
            private readonly int mCount;
            private readonly double mWidth;
            private readonly double mRange;
            private readonly int[] mPresenceDiff;
            private readonly int[] mFullDiff;
            private readonly int[] mNoticeDiff;
            private readonly double[] mStarts;
            private readonly double[] mEnds;
            private readonly double[] mMaximumTree;

            public SummaryBuilder(int count, double width, double range)
            {
                mCount = count; mWidth = width; mRange = range;
                mPresenceDiff = new int[count + 1];
                mFullDiff = new int[count + 1];
                mNoticeDiff = new int[count + 1];
                mStarts = new double[count];
                mEnds = new double[count];
                mMaximumTree = new double[Math.Max(4, count * 4)];
                for (int i = 0; i < count; i++) { mStarts[i] = double.PositiveInfinity; mEnds[i] = double.NegativeInfinity; }
            }

            public void Add(double start, double end, double duration, bool notice)
            {
                if (end < 0 || start > mRange) return;
                start = Math.Max(0, start);
                end = Math.Min(mRange, Math.Max(start, end));
                int first = Math.Min(mCount - 1, Math.Max(0, (int)Math.Floor(start / mWidth)));
                int last = end > start
                    ? Math.Min(mCount - 1, Math.Max(first, (int)Math.Ceiling(end / mWidth) - 1)) : first;
                mPresenceDiff[first]++; mPresenceDiff[last + 1]--;
                if (notice) { mNoticeDiff[first]++; mNoticeDiff[last + 1]--; }
                if (first == last) IncludeEdge(first, start, end);
                else
                {
                    IncludeEdge(first, start, (first + 1) * mWidth);
                    IncludeEdge(last, last * mWidth, end);
                    if (first + 1 < last) { mFullDiff[first + 1]++; mFullDiff[last]--; }
                }
                RaiseMaximum(1, 0, mCount - 1, first, last, duration);
            }

            private void IncludeEdge(int bin, double start, double end)
            {
                mStarts[bin] = Math.Min(mStarts[bin], start);
                mEnds[bin] = Math.Max(mEnds[bin], end);
            }
            private void RaiseMaximum(int node, int left, int right, int from, int to, double value)
            {
                if (from <= left && right <= to) { mMaximumTree[node] = Math.Max(mMaximumTree[node], value); return; }
                int middle = left + (right - left) / 2;
                if (from <= middle) RaiseMaximum(node * 2, left, middle, from, to, value);
                if (to > middle) RaiseMaximum(node * 2 + 1, middle + 1, right, from, to, value);
            }
            private void CollectMaximum(int node, int left, int right, double inherited, double[] values)
            {
                double value = Math.Max(inherited, mMaximumTree[node]);
                if (left == right) { values[left] = value; return; }
                int middle = left + (right - left) / 2;
                CollectMaximum(node * 2, left, middle, value, values);
                CollectMaximum(node * 2 + 1, middle + 1, right, value, values);
            }
            public SummaryBin[] Finish()
            {
                var result = new SummaryBin[mCount];
                var duration = new double[mCount];
                CollectMaximum(1, 0, mCount - 1, 0, duration);
                int present = 0, full = 0, notice = 0;
                for (int i = 0; i < mCount; i++)
                {
                    present += mPresenceDiff[i]; full += mFullDiff[i]; notice += mNoticeDiff[i];
                    if (present == 0) continue;
                    result[i] = new SummaryBin
                    {
                        Present = true,
                        Start = full > 0 ? i * mWidth : mStarts[i],
                        End = full > 0 ? Math.Min(mRange, (i + 1) * mWidth) : mEnds[i],
                        MaxDuration = duration[i], HasNotice = notice > 0
                    };
                }
                return result;
            }
        }
    }
}
