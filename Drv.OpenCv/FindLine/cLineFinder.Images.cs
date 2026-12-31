using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace Drv.OpenCv
{
    public sealed partial class cLineFinder
    {
        private const long MaxCachedBytes = 64L * 1024 * 1024;
        private readonly object mCacheLock = new object();
        private readonly List<GrayRegion> mGrayRegions = new List<GrayRegion>();
        private Bitmap mCachedImage;
        private long? mCachedVersion;
        private long mCachedBytes, mCacheClock;

        private sealed class CaliperRegion
        {
            internal Rectangle Bounds;
            internal readonly List<int> Indices = new List<int>();
        }

        private sealed class GrayRegion
        {
            internal Rectangle Bounds;
            internal Mat Gray;
            internal long LastUse;
        }

        private sealed class ImagePreparation
        {
            internal long LockTicks, ConvertTicks, NewPixels, ReusedPixels;
            internal int CacheHits;
        }

        private static double Milliseconds(long ticks)
        {
            return ticks * 1000.0 / Stopwatch.Frequency;
        }

        private static long Area(Rectangle rectangle)
        {
            return (long)rectangle.Width * rectangle.Height;
        }

        private static List<CaliperRegion> CreateCaliperRegions(System.Drawing.Size imageSize,
            cLineFinderParameters p, double dx, double dy, double wx, double wy)
        {
            var regions = new List<CaliperRegion>();
            // 실제 투영과 같은 검색축/기준선축으로 범위를 구하고 보간용 주변 픽셀도 포함합니다.
            double marginX = Math.Abs(dx) * p.SearchLength / 2 + Math.Abs(wx) * p.ProjectionLength / 2 + 2;
            double marginY = Math.Abs(dy) * p.SearchLength / 2 + Math.Abs(wy) * p.ProjectionLength / 2 + 2;
            for (int i = 0; i < p.CaliperCount; i++)
            {
                double t = (i + 0.5) / p.CaliperCount;
                double cx = p.StartX + (p.EndX - p.StartX) * t;
                double cy = p.StartY + (p.EndY - p.StartY) * t;
                int left = (int)Math.Max(0, Math.Min(imageSize.Width, Math.Floor(cx - marginX)));
                int top = (int)Math.Max(0, Math.Min(imageSize.Height, Math.Floor(cy - marginY)));
                int right = (int)Math.Max(0, Math.Min(imageSize.Width, Math.Ceiling(cx + marginX)));
                int bottom = (int)Math.Max(0, Math.Min(imageSize.Height, Math.Ceiling(cy + marginY)));
                Rectangle bounds = Rectangle.FromLTRB(left, top, right, bottom);
                if (bounds.Width < 2 || bounds.Height < 2) continue;
                if (bounds.Width >= 32767 || bounds.Height >= 32767)
                    throw new ArgumentException("각 캘리퍼 검색 영역의 한 변을 32767픽셀 미만으로 설정하세요.");

                CaliperRegion best = null;
                Rectangle bestUnion = bounds;
                long bestGrowth = long.MaxValue;
                foreach (CaliperRegion region in regions)
                {
                    if (!region.Bounds.IntersectsWith(bounds)) continue;
                    Rectangle union = Rectangle.Union(region.Bounds, bounds);
                    long growth = Area(union) - Area(region.Bounds);
                    // 회전된 가느다란 영역의 병합으로 빈 공간이 과도하게 커지는 것을 막습니다.
                    if (union.Width >= 32767 || union.Height >= 32767 || Area(union) > MaxCachedBytes
                        || growth > Area(bounds) || growth >= bestGrowth) continue;
                    best = region; bestUnion = union; bestGrowth = growth;
                }
                if (best == null)
                {
                    best = new CaliperRegion { Bounds = bounds };
                    regions.Add(best);
                }
                else best.Bounds = bestUnion;
                best.Indices.Add(i);
            }
            return regions;
        }

        private void PrepareImageCache(Bitmap image, long? version)
        {
            if (!version.HasValue || !ReferenceEquals(mCachedImage, image) || mCachedVersion != version)
            {
                ClearImageCacheCore();
                mCachedImage = image;
                mCachedVersion = version;
            }
        }

        private GrayRegion GetGrayRegion(Bitmap image, Rectangle bounds, bool retain,
            ImagePreparation preparation, out bool temporary)
        {
            GrayRegion selected = null;
            foreach (GrayRegion region in mGrayRegions)
            {
                if (region.Bounds.Contains(bounds) && (selected == null || Area(region.Bounds) < Area(selected.Bounds)))
                    selected = region;
            }
            if (selected != null)
            {
                selected.LastUse = ++mCacheClock;
                preparation.CacheHits++;
                preparation.ReusedPixels += Area(bounds);
                temporary = false;
                return selected;
            }
            long pixels = Area(bounds);
            temporary = !retain || pixels > MaxCachedBytes;
            if (!temporary)
            {
                // ROI를 계속 움직여도 이전 영역이 무제한 쌓이지 않도록 오래된 순서로 해제합니다.
                while (mCachedBytes + pixels > MaxCachedBytes && mGrayRegions.Count > 0)
                {
                    int oldest = 0;
                    for (int i = 1; i < mGrayRegions.Count; i++)
                        if (mGrayRegions[i].LastUse < mGrayRegions[oldest].LastUse) oldest = i;
                    GrayRegion removed = mGrayRegions[oldest];
                    mGrayRegions.RemoveAt(oldest);
                    mCachedBytes -= Area(removed.Bounds);
                    removed.Gray.Dispose();
                }
            }
            var created = new GrayRegion
            {
                Bounds = bounds, Gray = CreateGrayRegion(image, bounds, preparation), LastUse = ++mCacheClock
            };
            preparation.NewPixels += pixels;
            if (!temporary)
            {
                mGrayRegions.Add(created);
                mCachedBytes += pixels;
            }
            return created;
        }

        public void ClearImageCache()
        {
            lock (mCacheLock) ClearImageCacheCore();
        }

        private void ClearImageCacheCore()
        {
            foreach (GrayRegion region in mGrayRegions) region.Gray.Dispose();
            mGrayRegions.Clear();
            mCachedBytes = mCacheClock = 0;
            mCachedImage = null;
            mCachedVersion = null;
        }

        public void Dispose()
        {
            lock (mCacheLock)
            {
                ClearImageCacheCore();
                foreach (CaliperWorker worker in mCaliperWorkers) worker.Dispose();
                mCaliperWorkers.Clear();
            }
        }

        private static Mat CreateGrayRegion(Bitmap bitmap, Rectangle bounds, ImagePreparation preparation)
        {
            PixelFormat format = bitmap.PixelFormat;
            int channels;
            if (format == PixelFormat.Format8bppIndexed) channels = 1;
            else if (format == PixelFormat.Format24bppRgb) channels = 3;
            else if (format == PixelFormat.Format32bppRgb || format == PixelFormat.Format32bppArgb) channels = 4;
            else
            {
                long started = Stopwatch.GetTimestamp();
                using (var converted = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format24bppRgb))
                {
                    using (Graphics graphics = Graphics.FromImage(converted))
                        graphics.DrawImage(bitmap, new Rectangle(0, 0, bounds.Width, bounds.Height), bounds, GraphicsUnit.Pixel);
                    preparation.ConvertTicks += Stopwatch.GetTimestamp() - started;
                    return CreateGrayRegion(converted, new Rectangle(0, 0, bounds.Width, bounds.Height), preparation);
                }
            }

            byte[] palette = null;
            bool identityPalette = channels == 1;
            if (channels == 1)
            {
                palette = new byte[256];
                Color[] colors = bitmap.Palette.Entries;
                identityPalette = colors.Length == 256;
                for (int i = 0; i < colors.Length; i++)
                {
                    Color color = colors[i];
                    palette[i] = (byte)((color.R * 77 + color.G * 150 + color.B * 29 + 128) >> 8);
                    if (color.R != i || color.G != i || color.B != i) identityPalette = false;
                }
            }
            var gray = new Mat();
            BitmapData data = null;
            try
            {
                long started = Stopwatch.GetTimestamp();
                data = bitmap.LockBits(bounds, ImageLockMode.ReadOnly, format);
                preparation.LockTicks += Stopwatch.GetTimestamp() - started;
                started = Stopwatch.GetTimestamp();
                Mat source = null;
                try
                {
                    MatType type = channels == 1 ? MatType.CV_8UC1 : channels == 3 ? MatType.CV_8UC3 : MatType.CV_8UC4;
                    if (data.Stride > 0)
                    {
                        // 잠금이 유지되는 동안만 원본 메모리를 직접 참조하고 회색 결과는 별도로 소유합니다.
                        source = Mat.FromPixelData(bounds.Height, bounds.Width, type, data.Scan0, data.Stride);
                    }
                    else
                    {
                        if (data.Stride == 0) throw new ArgumentException("영상의 행 간격이 올바르지 않습니다.");
                        source = new Mat(bounds.Height, bounds.Width, type);
                        var row = new byte[checked(bounds.Width * channels)];
                        for (int y = 0; y < bounds.Height; y++)
                        {
                            IntPtr pointer = new IntPtr(data.Scan0.ToInt64() + (long)y * data.Stride);
                            Marshal.Copy(pointer, row, 0, row.Length);
                            Marshal.Copy(row, 0, source.Ptr(y), row.Length);
                        }
                    }
                    if (channels == 1 && identityPalette) source.CopyTo(gray);
                    else if (channels == 1) Cv2.LUT(source, palette, gray);
                    else Cv2.CvtColor(source, gray, channels == 4 ? ColorConversionCodes.BGRA2GRAY : ColorConversionCodes.BGR2GRAY);
                }
                finally
                {
                    source?.Dispose();
                    preparation.ConvertTicks += Stopwatch.GetTimestamp() - started;
                }
                return gray;
            }
            catch { gray.Dispose(); throw; }
            finally
            {
                if (data != null)
                {
                    long started = Stopwatch.GetTimestamp();
                    bitmap.UnlockBits(data);
                    preparation.LockTicks += Stopwatch.GetTimestamp() - started;
                }
            }
        }
    }
}
