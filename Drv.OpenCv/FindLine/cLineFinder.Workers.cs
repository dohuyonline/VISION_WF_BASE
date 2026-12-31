using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cLineFinder
    {
        private const long MaxPreparedBatchBytes = 32L * 1024 * 1024;
        private readonly List<CaliperWorker> mCaliperWorkers = new List<CaliperWorker>();

        // 작업자마다 영상과 배열을 소유합니다. 같은 검출기의 실행은 mCacheLock으로 직렬화됩니다.
        private sealed class CaliperWorker : IDisposable
        {
            internal readonly Mat Transform = new Mat(2, 3, MatType.CV_64FC1);
            internal readonly Mat Strip = new Mat();
            internal readonly Mat Projection = new Mat();
            internal double[] Profile = new double[0], Sum = new double[0], Gradient = new double[0];
            internal int[] Invalid = new int[0], SearchCoordinates = new int[0], WidthCoordinates = new int[0];
            internal readonly List<Edge> Edges = new List<Edge>();

            internal void Prepare(int columns, int rows)
            {
                if (Profile.Length < columns)
                {
                    Profile = new double[columns];
                    Sum = new double[columns + 1];
                    Gradient = new double[columns];
                    Invalid = new int[columns + 1];
                    SearchCoordinates = new int[columns];
                }
                if (WidthCoordinates.Length < rows) WidthCoordinates = new int[rows];
                Sum[0] = 0;
                Invalid[0] = 0;
                Edges.Clear();
            }

            public void Dispose()
            {
                Transform.Dispose();
                Strip.Dispose();
                Projection.Dispose();
            }
        }

        private struct CaliperJob
        {
            internal Mat Gray;
            internal Rectangle Bounds;
            internal int Index;
        }

        private void DetectCalipers(Bitmap image, cLineFinderParameters p, long? imageVersion,
            List<CaliperRegion> regions, double dx, double dy, double wx, double wy,
            cLineFinderRunResult result, ImagePreparation preparation,
            out long prepareTicks, out long detectTicks, out int workersUsed)
        {
            prepareTicks = detectTicks = 0;
            workersUsed = 0;
            var jobs = new List<CaliperJob>(p.CaliperCount);
            var leases = new List<Mat>();
            long batchBytes = 0;
            System.Drawing.Size imageSize = image.Size;
            try
            {
                foreach (CaliperRegion region in regions)
                {
                    if (jobs.Count > 0 && (batchBytes + Area(region.Bounds) > MaxPreparedBatchBytes || leases.Count >= 256))
                    {
                        long started = Stopwatch.GetTimestamp();
                        workersUsed = Math.Max(workersUsed, RunCaliperBatch(jobs, imageSize, p, dx, dy, wx, wy, result));
                        detectTicks += Stopwatch.GetTimestamp() - started;
                        ReleaseCaliperBatch(leases, jobs);
                        batchBytes = 0;
                    }
                    long prepareStarted = Stopwatch.GetTimestamp();
                    bool temporary;
                    GrayRegion prepared = GetGrayRegion(image, region.Bounds, imageVersion.HasValue, preparation, out temporary);
                    try
                    {
                        // 별도 Mat 헤더가 픽셀 참조를 보유하므로 이후 캐시 퇴출 중에도 작업 영상이 살아 있습니다.
                        var lease = new Mat(prepared.Gray, new Rect(0, 0, prepared.Gray.Width, prepared.Gray.Height));
                        leases.Add(lease);
                        batchBytes += Area(prepared.Bounds);
                        foreach (int index in region.Indices)
                            jobs.Add(new CaliperJob { Gray = lease, Bounds = prepared.Bounds, Index = index });
                    }
                    finally { if (temporary) prepared.Gray.Dispose(); }
                    prepareTicks += Stopwatch.GetTimestamp() - prepareStarted;
                }
                if (jobs.Count > 0)
                {
                    long started = Stopwatch.GetTimestamp();
                    workersUsed = Math.Max(workersUsed, RunCaliperBatch(jobs, imageSize, p, dx, dy, wx, wy, result));
                    detectTicks += Stopwatch.GetTimestamp() - started;
                }
            }
            finally { ReleaseCaliperBatch(leases, jobs); }
        }

        private int RunCaliperBatch(List<CaliperJob> jobs, System.Drawing.Size imageSize,
            cLineFinderParameters p, double dx, double dy, double wx, double wy, cLineFinderRunResult result)
        {
            double sampleCount = (Math.Ceiling(p.SearchLength) + 1) * Math.Ceiling(p.ProjectionLength) * jobs.Count;
            // 작은 작업은 스케줄링 비용을 피하고 큰 작업만 최대 4개 작업자로 나눕니다.
            int workerCount = jobs.Count >= 8 && sampleCount >= 262144
                ? Math.Min(Math.Min(4, Environment.ProcessorCount), jobs.Count / 4) : 1;
            while (mCaliperWorkers.Count < workerCount) mCaliperWorkers.Add(new CaliperWorker());
            Action<int> runWorker = workerIndex =>
            {
                CaliperWorker worker = mCaliperWorkers[workerIndex];
                for (int j = workerIndex; j < jobs.Count; j += workerCount)
                {
                    CaliperJob job = jobs[j];
                    double t = (job.Index + 0.5) / p.CaliperCount;
                    double cx = p.StartX + (p.EndX - p.StartX) * t;
                    double cy = p.StartY + (p.EndY - p.StartY) * t;
                    long started = Stopwatch.GetTimestamp();
                    cLineFinderPoint point = FindCaliper(job.Gray, job.Bounds, imageSize, p,
                        job.Index, cx, cy, dx, dy, wx, wy, worker);
                    point.Diagnostics.ElapsedMilliseconds = Milliseconds(Stopwatch.GetTimestamp() - started);
                    // 결과는 원래 캘리퍼 번호에 저장하여 처리 순서와 무관하게 직선을 계산합니다.
                    result.Points[job.Index] = point;
                }
            };
            if (workerCount == 1) runWorker(0);
            else Parallel.For(0, workerCount, new ParallelOptions { MaxDegreeOfParallelism = workerCount }, runWorker);
            return workerCount;
        }

        private static void ReleaseCaliperBatch(List<Mat> leases, List<CaliperJob> jobs)
        {
            foreach (Mat lease in leases) lease.Dispose();
            leases.Clear();
            jobs.Clear();
        }
    }
}
