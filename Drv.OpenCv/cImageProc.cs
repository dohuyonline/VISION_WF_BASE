using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;

namespace Drv.OpenCv
{
    public class cImageProc
    {
        public struct RotatedRectInfo
        {
            public double CenterX; // 회전 사각형의 중심 X 좌표
            public double CenterY; // 회전 사각형의 중심 Y 좌표
            public double Width;   // 회전 사각형의 가로 크기
            public double Height;  // 회전 사각형의 세로 크기
            public double Angle;   // 회전 각도 (Degree, 시계 방향)
        }

        public unsafe static Bitmap[] CropRotatedRect(Bitmap pBmp, RotatedRectInfo[] rects)
        {
            if (pBmp == null || rects == null || rects.Length == 0) return null;

            int srcWidth = pBmp.Width;
            int srcHeight = pBmp.Height;
            PixelFormat pixelFormat = pBmp.PixelFormat;

            int bytesPerPixel = Image.GetPixelFormatSize(pixelFormat) / 8;
            bool isIndexed = (pixelFormat & PixelFormat.Indexed) == PixelFormat.Indexed;

            // 복사할 팔레트 미리 추출 (GDI+ 객체 접근 최소화를 위해)
            ColorPalette sharedPalette = null;
            if (isIndexed)
            {
                sharedPalette = pBmp.Palette;
            }

            // 원본 이미지 락 (읽기 전용) - 이 영역의 포인터는 모든 스레드가 안전하게 공유하여 읽습니다.
            BitmapData srcData = pBmp.LockBits(
                new Rectangle(0, 0, srcWidth, srcHeight),
                ImageLockMode.ReadOnly,
                pixelFormat
            );

            Bitmap[] result = new Bitmap[rects.Length];
            bool hasError = false;

            try
            {
                byte* srcStartPtr = (byte*)srcData.Scan0;
                int srcStride = srcData.Stride;

                ParallelOptions options = new ParallelOptions
                {
                    MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 2)
                };

                // 외각 루프를 Parallel.For로 변경하여 멀티코어를 백분 활용합니다.
                Parallel.For(0, rects.Length, options, (i, state) =>
                {
                    try
                    {
                        var rect = rects[i];
                        int destWidth = (int)Math.Round(rect.Width);
                        int destHeight = (int)Math.Round(rect.Height);

                        if (destWidth <= 0 || destHeight <= 0) return;

                        // 1. 결과 비트맵 생성 및 팔레트 복사 (스레드별로 독립 생성되어 안전함)
                        Bitmap destBmp = new Bitmap(destWidth, destHeight, pixelFormat);
                        if (isIndexed && sharedPalette != null)
                        {
                            destBmp.Palette = sharedPalette;
                        }

                        // 2. 결과 비트맵 락 (쓰기 전용)
                        BitmapData destData = destBmp.LockBits(
                            new Rectangle(0, 0, destWidth, destHeight),
                            ImageLockMode.WriteOnly,
                            pixelFormat
                        );

                        byte* destStartPtr = (byte*)destData.Scan0;
                        int destStride = destData.Stride;

                        double angleRad = rect.Angle * Math.PI / 180.0;
                        double cosA = Math.Cos(angleRad);
                        double sinA = Math.Sin(angleRad);

                        // 3. 타겟 이미지의 픽셀을 순회하며 원본 좌표를 역추적
                        for (int y = 0; y < destHeight; y++)
                        {
                            byte* destLine = destStartPtr + (y * destStride);

                            for (int x = 0; x < destWidth; x++)
                            {
                                double xt = x - (destWidth / 2.0);
                                double yt = y - (destHeight / 2.0);

                                double xs = (xt * cosA) - (yt * sinA);
                                double ys = (xt * sinA) + (yt * cosA);

                                double srcX = xs + rect.CenterX;
                                double srcY = ys + rect.CenterY;

                                int x1 = (int)Math.Floor(srcX);
                                int y1 = (int)Math.Floor(srcY);
                                int x2 = x1 + 1;
                                int y2 = y1 + 1;

                                x1 = Math.Max(0, Math.Min(x1, srcWidth - 1));
                                y1 = Math.Max(0, Math.Min(y1, srcHeight - 1));
                                x2 = Math.Max(0, Math.Min(x2, srcWidth - 1));
                                y2 = Math.Max(0, Math.Min(y2, srcHeight - 1));

                                double wx2 = srcX - x1;
                                double wy2 = srcY - y1;
                                double wx1 = 1.0 - wx2;
                                double wy1 = 1.0 - wy2;

                                if (bytesPerPixel == 1) // 8bpp Grayscale
                                {
                                    byte p11 = *(srcStartPtr + (y1 * srcStride) + x1);
                                    byte p21 = *(srcStartPtr + (y1 * srcStride) + x2);
                                    byte p12 = *(srcStartPtr + (y2 * srcStride) + x1);
                                    byte p22 = *(srcStartPtr + (y2 * srcStride) + x2);

                                    destLine[x] = (byte)(
                                        (p11 * wx1 * wy1) +
                                        (p21 * wx2 * wy1) +
                                        (p12 * wx1 * wy2) +
                                        (p22 * wx2 * wy2)
                                    );
                                }
                                else // 24bpp, 32bpp 컬러 포맷
                                {
                                    byte* p11 = srcStartPtr + (y1 * srcStride) + (x1 * bytesPerPixel);
                                    byte* p21 = srcStartPtr + (y1 * srcStride) + (x2 * bytesPerPixel);
                                    byte* p12 = srcStartPtr + (y2 * srcStride) + (x1 * bytesPerPixel);
                                    byte* p22 = srcStartPtr + (y2 * srcStride) + (x2 * bytesPerPixel);

                                    byte* destPixel = destLine + (x * bytesPerPixel);

                                    for (int c = 0; c < bytesPerPixel; c++)
                                    {
                                        destPixel[c] = (byte)(
                                            (p11[c] * wx1 * wy1) +
                                            (p21[c] * wx2 * wy1) +
                                            (p12[c] * wx1 * wy2) +
                                            (p22[c] * wx2 * wy2)
                                        );
                                    }
                                }
                            }
                        }

                        destBmp.UnlockBits(destData);
                        result[i] = destBmp;
                    }
                    catch (Exception)
                    {
                        hasError = true;
                        state.Stop(); // 에러 발생 시 다른 스레드 작업도 중단하도록 유도
                    }
                });

                if (hasError) throw new Exception("Parallel 처리 중 오류가 발생했습니다.");
            }
            catch (Exception)
            {
                // 예외 발생 시 생성되었던 비트맵 리소스 정리
                for (int j = 0; j < result.Length; j++)
                {
                    result[j]?.Dispose();
                }
                return null;
            }
            finally
            {
                pBmp.UnlockBits(srcData);
            }

            return result;
        }

        public unsafe static Bitmap[] CropRotatedRectUnsafe(Bitmap pBmp, RotatedRectInfo[] rects)
        {
            if (pBmp == null || rects == null || rects.Length == 0) return null;

            int srcWidth = pBmp.Width;
            int srcHeight = pBmp.Height;
            PixelFormat pixelFormat = pBmp.PixelFormat;

            // 8bpp 혹은 24bpp/32bpp에 따른 픽셀당 바이트 수 계산
            int bytesPerPixel = Image.GetPixelFormatSize(pixelFormat) / 8;
            bool isIndexed = (pixelFormat & PixelFormat.Indexed) == PixelFormat.Indexed;

            // 원본 이미지 락 (읽기 전용)
            BitmapData srcData = pBmp.LockBits(
                new Rectangle(0, 0, srcWidth, srcHeight),
                ImageLockMode.ReadOnly,
                pixelFormat
            );

            Bitmap[] result = new Bitmap[rects.Length];

            try
            {
                byte* srcStartPtr = (byte*)srcData.Scan0;
                int srcStride = srcData.Stride;

                for (int i = 0; i < rects.Length; i++)
                {
                    var rect = rects[i];
                    int destWidth = (int)Math.Round(rect.Width);
                    int destHeight = (int)Math.Round(rect.Height);

                    if (destWidth <= 0 || destHeight <= 0) continue;

                    // 1. 결과 비트맵 생성 및 팔레트 복사 (인덱스 포맷 완벽 대응)
                    Bitmap destBmp = new Bitmap(destWidth, destHeight, pixelFormat);
                    if (isIndexed)
                    {
                        destBmp.Palette = pBmp.Palette;
                    }

                    // 2. 결과 비트맵 락 (쓰기 전용)
                    BitmapData destData = destBmp.LockBits(
                        new Rectangle(0, 0, destWidth, destHeight),
                        ImageLockMode.WriteOnly,
                        pixelFormat
                    );

                    byte* destStartPtr = (byte*)destData.Scan0;
                    int destStride = destData.Stride;

                    // 회전 각도를 라디안으로 변환 (역변환을 위해 반대 방향 매핑)
                    double angleRad = rect.Angle * Math.PI / 180.0;
                    double cosA = Math.Cos(angleRad);
                    double sinA = Math.Sin(angleRad);

                    // 3. 타겟 이미지의 픽셀을 순회하며 원본 좌표를 역추적(Inverse Mapping)
                    for (int y = 0; y < destHeight; y++)
                    {
                        byte* destLine = destStartPtr + (y * destStride);

                        for (int x = 0; x < destWidth; x++)
                        {
                            // 타겟 중심 기준 상대 좌표 (0,0을 중심으로 이동)
                            double xt = x - (destWidth / 2.0);
                            double yt = y - (destHeight / 2.0);

                            // 회전 변환 적용
                            double xs = (xt * cosA) - (yt * sinA);
                            double ys = (xt * sinA) + (yt * cosA);

                            // 원본 이미지 공간상의 실제 실수(Double) 좌표 구하기
                            double srcX = xs + rect.CenterX;
                            double srcY = ys + rect.CenterY;

                            // 4. 쌍선형 보간법(Bilinear Interpolation) 계산을 위한 주변 4개 점 정수화
                            int x1 = (int)Math.Floor(srcX);
                            int y1 = (int)Math.Floor(srcY);
                            int x2 = x1 + 1;
                            int y2 = y1 + 1;

                            // 이미지 경계선 방어 코드 (벗어나면 가장자리 픽셀 복사하여 검은 여백 방지)
                            x1 = Math.Max(0, Math.Min(x1, srcWidth - 1));
                            y1 = Math.Max(0, Math.Min(y1, srcHeight - 1));
                            x2 = Math.Max(0, Math.Min(x2, srcWidth - 1));
                            y2 = Math.Max(0, Math.Min(y2, srcHeight - 1));

                            // 가중치(Weight) 계산
                            double wx2 = srcX - x1;
                            double wy2 = srcY - y1;
                            double wx1 = 1.0 - wx2;
                            double wy1 = 1.0 - wy2;

                            // 5. 채널별 보간 연산 및 메모리 쓰기
                            if (bytesPerPixel == 1) // 8bpp Indexed (Grayscale)
                            {
                                byte p11 = *(srcStartPtr + (y1 * srcStride) + x1);
                                byte p21 = *(srcStartPtr + (y1 * srcStride) + x2);
                                byte p12 = *(srcStartPtr + (y2 * srcStride) + x1);
                                byte p22 = *(srcStartPtr + (y2 * srcStride) + x2);

                                destLine[x] = (byte)(
                                    (p11 * wx1 * wy1) +
                                    (p21 * wx2 * wy1) +
                                    (p12 * wx1 * wy2) +
                                    (p22 * wx2 * wy2)
                                );
                            }
                            else // 24bpp, 32bpp 컬러 포맷
                            {
                                byte* p11 = srcStartPtr + (y1 * srcStride) + (x1 * bytesPerPixel);
                                byte* p21 = srcStartPtr + (y1 * srcStride) + (x2 * bytesPerPixel);
                                byte* p12 = srcStartPtr + (y2 * srcStride) + (x1 * bytesPerPixel);
                                byte* p22 = srcStartPtr + (y2 * srcStride) + (x2 * bytesPerPixel);

                                byte* destPixel = destLine + (x * bytesPerPixel);

                                for (int c = 0; c < bytesPerPixel; c++)
                                {
                                    destPixel[c] = (byte)(
                                        (p11[c] * wx1 * wy1) +
                                        (p21[c] * wx2 * wy1) +
                                        (p12[c] * wx1 * wy2) +
                                        (p22[c] * wx2 * wy2)
                                    );
                                }
                            }
                        }
                    }

                    destBmp.UnlockBits(destData);
                    result[i] = destBmp;
                }
            }
            catch (Exception)
            {
                for (int j = 0; j < result.Length; j++) result[j]?.Dispose();
                return null;
            }
            finally
            {
                pBmp.UnlockBits(srcData);
            }

            return result;
        }
    }
}
