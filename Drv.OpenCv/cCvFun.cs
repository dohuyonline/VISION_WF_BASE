using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using ProjectCommon.Points;

namespace Drv.OpenCv
{
    public class cCvFun
    {
        public unsafe static Bitmap ImageRotation(Bitmap pBmp,double pAngle, sPoint2D pCenter )
        {

            if (pBmp == null) return null;

            PointF centerPt = pCenter.ToPointF();
            Point2f center = new Point2f(centerPt.X, centerPt.Y);

            // 기본 회전 행렬은 2행 3열의 double 형식입니다.
            double scale = 1.0;
            // 입력 Bitmap은 호출자가 소유하며, 변환 중 생성한 Mat은 실패하더라도 해제합니다.
            using (Mat src = BitmapConverter.ToMat(pBmp))
            using (var dst = new Mat())
            using (Mat rotationMatrix = Cv2.GetRotationMatrix2D(center, pAngle, scale))
            {

                // 회전 후 잘리지 않는 사각형의 크기를 구합니다.
                double angleRad = pAngle * Math.PI / 180.0;
                double cos = Math.Abs(Math.Cos(angleRad));
                double sin = Math.Abs(Math.Sin(angleRad));

                int newWidth = (int)(src.Width * cos + src.Height * sin);
                int newHeight = (int)(src.Width * sin + src.Height * cos);

                // 기존 회전 중심을 새 이미지의 중심으로 옮깁니다.
                double* pMat = (double*)rotationMatrix.Data;

                double deltaX = (newWidth / 2.0) - center.X;
                double deltaY = (newHeight / 2.0) - center.Y;

                pMat[2] += deltaX;  // 0행 2열의 X축 평행이동 값
                pMat[5] += deltaY;  // 1행 2열의 Y축 평행이동 값

                Cv2.WarpAffine(src, dst, rotationMatrix, new OpenCvSharp.Size(newWidth, newHeight));

                // 반환 Bitmap은 독립 이미지이며 호출자가 해제합니다.
                return BitmapConverter.ToBitmap(dst);
            }
        }

        public unsafe static Bitmap[] CropImageFromCenter(Bitmap pBmp, sPoint2D[] pCenter, System.Drawing.Size pSize)
        {
            if (pBmp == null || pCenter == null || pCenter.Length == 0) return null;

            Bitmap[] result = new Bitmap[pCenter.Length];
            int imgWidth = pBmp.Width;
            int imgHeight = pBmp.Height;
            PixelFormat pixelFormat = pBmp.PixelFormat;

            // 원본 비트맵 락 걸기 (읽기 전용)
            BitmapData srcData = pBmp.LockBits(
                new Rectangle(0, 0, imgWidth, imgHeight),
                ImageLockMode.ReadOnly,
                pixelFormat
            );

            try
            {
                byte* srcStartPtr = (byte*)srcData.Scan0;
                int srcStride = srcData.Stride;

                // 픽셀당 바이트 수 계산 (8bpp는 1바이트, 24bpp는 3바이트, 32bpp는 4바이트 등)
                int bytesPerPixel = Image.GetPixelFormatSize(pixelFormat) / 8;

                for (int i = 0; i < pCenter.Length; i++)
                {
                    // 1. 중심 기준 시작 위치 계산
                    int startX = (int)Math.Round(pCenter[i].X - (pSize.Width / 2.0));
                    int startY = (int)Math.Round(pCenter[i].Y - (pSize.Height / 2.0));

                    // 2. 안전 영역 검사
                    int safeX = Math.Max(0, startX);
                    int safeY = Math.Max(0, startY);
                    int safeWidth = Math.Min(pSize.Width, imgWidth - safeX);
                    int safeHeight = Math.Min(pSize.Height, imgHeight - safeY);

                    if (safeWidth <= 0 || safeHeight <= 0) continue;

                    // 3. 대상 비트맵 생성 및 팔레트 복사 (8bpp 인덱스 포맷 대응)
                    Bitmap croppedBmp = new Bitmap(safeWidth, safeHeight, pixelFormat);
                    // 팔레트 설정이나 LockBits가 실패해도 아래 예외 처리에서 해제할 수 있게 등록합니다.
                    result[i] = croppedBmp;
                    if ((pixelFormat & PixelFormat.Indexed) == PixelFormat.Indexed)
                    {
                        croppedBmp.Palette = pBmp.Palette; // 원본 팔레트 그대로 이식
                    }

                    // 4. 대상 비트맵 락 걸기 (쓰기 전용)
                    BitmapData destData = croppedBmp.LockBits(
                        new Rectangle(0, 0, safeWidth, safeHeight),
                        ImageLockMode.WriteOnly,
                        pixelFormat
                    );

                    try
                    {
                        byte* destStartPtr = (byte*)destData.Scan0;
                        int destStride = destData.Stride;

                        // 한 줄씩 고속 메모리 복사 (Stride 간격이 다를 수 있으므로 루프 처리)
                        int lengthToCopy = safeWidth * bytesPerPixel;
                        for (int y = 0; y < safeHeight; y++)
                        {
                            byte* currentSrcLine = srcStartPtr + ((long)(safeY + y) * srcStride) + ((long)safeX * bytesPerPixel);
                            byte* currentDestLine = destStartPtr + ((long)y * destStride);

                            Buffer.MemoryCopy(currentSrcLine, currentDestLine, lengthToCopy, lengthToCopy);
                        }
                    }
                    finally
                    {
                        croppedBmp.UnlockBits(destData);
                    }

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

        public static Bitmap[] CropImageFromCenterold(Bitmap pBmp, sPoint2D[] pCenter, System.Drawing.Size pSize)
        {
            if (pBmp == null || pCenter == null || pCenter.Length == 0) return null;

            Bitmap[] result = new Bitmap[pCenter.Length];
            int imgWidth = pBmp.Width;
            int imgHeight = pBmp.Height;

            for (int i = 0; i < pCenter.Length; i++)
            {
                // 1. 중심 좌표를 기준으로 좌상단(Left-Top) 시작 위치 계산
                int startX = (int)Math.Round(pCenter[i].X - (pSize.Width / 2.0));
                int startY = (int)Math.Round(pCenter[i].Y - (pSize.Height / 2.0));

                // 2. 안전 영역 검사 (이미지 테두리를 벗어나는지 확인)
                int safeX = Math.Max(0, startX);
                int safeY = Math.Max(0, startY);
                int safeWidth = Math.Min(pSize.Width, imgWidth - safeX);
                int safeHeight = Math.Min(pSize.Height, imgHeight - safeY);

                // 만약 크롭 영역이 유효하지 않으면 패스
                if (safeWidth <= 0 || safeHeight <= 0) continue;

                try
                {
                    // 3. 딱 필요한 크기만큼만 빈 비트맵 생성 (메모리 절약)
                    Bitmap croppedBmp = new Bitmap(safeWidth, safeHeight, pBmp.PixelFormat);

                    // 4. 고속 그래픽 복사 객체 생성
                    using (Graphics g = Graphics.FromImage(croppedBmp))
                    {
                        // 보간법 및 픽셀 오프셋 설정을 통한 고속/고품질 설정
                        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.Low;
                        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighSpeed;

                        // 원본의 특정 영역(srcRect)을 대상 비特맵(destRect)에 그리기 (고속 복사)
                        Rectangle destRect = new Rectangle(0, 0, safeWidth, safeHeight);
                        Rectangle srcRect = new Rectangle(safeX, safeY, safeWidth, safeHeight);

                        g.DrawImage(pBmp, destRect, srcRect, GraphicsUnit.Pixel);
                    }

                    result[i] = croppedBmp;
                }
                catch (Exception ex)
                {
                    // 예외 발생 시 생성 중이던 비트맵 정리
                    for (int j = 0; j <= i; j++) result[j]?.Dispose();
                    return null;
                }
            }

            return result;

            //Mat src = BitmapConverter.ToMat(pBmp);

            //Bitmap[] result = new Bitmap[pCenter.Length];
            //for (int i = 0; i < pCenter.Length; i++)
            //{
            //    // 1. 중심 좌표를 기준으로 좌상단(Left-Top) 시작 위치 계산
            //    int startX = (int)Math.Round(pCenter[i].X - (pSize.Width / 2.0));
            //    int startY = (int)Math.Round(pCenter[i].Y - (pSize.Height / 2.0));

            //    // 2. ★ [중요] 안전 영역 검사 (이미지 테두리를 벗어나는지 확인)
            //    // 좌상단 포인트가 이미지 음수 영역으로 가지 않도록 방어
            //    int safeX = Math.Max(0, startX);
            //    int safeY = Math.Max(0, startY);

            //    // 우하단 영역이 원본 이미지 크기를 초과하지 않도록 폭과 높이 조정
            //    int safeWidth = Math.Min(pSize.Width, src.Width - safeX);
            //    int safeHeight = Math.Min(pSize.Height, src.Height - safeY);

            //    // 3. 관심 영역(ROI) 지정 사각형 객체 생성
            //    Rect roi = new Rect(safeX, safeY, safeWidth, safeHeight);

            //    // 4. 이미지 크롭 (원본 데이터를 참조 복사하므로 .Clone()으로 새 메모리 할당 권장)
            //    try
            //    {
            //        Mat croppedMat = new Mat(src, roi).Clone();
            //        result[i] = BitmapConverter.ToBitmap(croppedMat); ;
            //    }
            //    catch (Exception ex) { return null; }
            //}

            //return result;


            
        }
        public static Bitmap CropImageFromCenter(Bitmap pBmp, double pCenterX, double pCenterY, int pWidth, int pHeight)
        {
            Bitmap[] result = CropImageFromCenter(pBmp, new sPoint2D[] { new sPoint2D(pCenterX, pCenterY) }, new System.Drawing.Size(pWidth, pHeight));
            if (result != null && result.Length > 0) return result[0];
            else return null;


        }

        public static unsafe Bitmap FlipTif(Bitmap pBmp32bpp)
        {
            if (pBmp32bpp == null) return null;
            Bitmap converted = null;
            Bitmap resultBmp = null;
            try
            {
                // 기존 32비트 입력의 픽셀은 그대로 사용하고, 다른 형식만 한 번 변환합니다.
                Bitmap source = pBmp32bpp;
                if (source.PixelFormat != PixelFormat.Format32bppArgb)
                    source = converted = new Bitmap(pBmp32bpp);
                int width = source.Width;
                int height = source.Height;
                resultBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
                BitmapData srcData = null;
                BitmapData destData = null;
                try
                {
                    srcData = source.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                    destData = resultBmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                    // 기존 32비트 단위의 좌우 반전 방식을 유지합니다.
                    using (Mat srcMat = Mat.FromPixelData(height, width, MatType.CV_32FC1, srcData.Scan0, srcData.Stride))
                    using (Mat destMat = Mat.FromPixelData(height, width, MatType.CV_32FC1, destData.Scan0, destData.Stride))
                        Cv2.Flip(srcMat, destMat, FlipMode.Y);
                }
                finally
                {
                    if (destData != null) resultBmp.UnlockBits(destData);
                    if (srcData != null) source.UnlockBits(srcData);
                }
                return resultBmp;
            }
            catch
            {
                resultBmp?.Dispose();
                throw;
            }
            finally { converted?.Dispose(); }
        }

        public static unsafe Bitmap FlipBitmapTo8bpp(Bitmap pBmp)
        {
            if (pBmp == null) return null;

            // 1. 원본 비트맵을 OpenCV Mat으로 변환
            Mat src = BitmapConverter.ToMat(pBmp);
            Mat dst = new Mat();

            // 2. OpenCV의 하드웨어 가속(SIMD) 기반 초고속 좌우 반전
            Cv2.Flip(src, dst, FlipMode.Y); // FlipMode.Y = 좌우 반전

            // 3. 리턴할 빈 8bppIndexed 비트맵 생성 및 크기 지정
            Bitmap resultBmp = new Bitmap(dst.Width, dst.Height, PixelFormat.Format8bppIndexed);

            // 4. 8비트 인덱스 이미지 필수 작업: 흑백 팔레트 매핑
            ColorPalette pal = resultBmp.Palette;
            for (int i = 0; i < 256; i++)
            {
                pal.Entries[i] = Color.FromArgb(i, i, i);
            }
            resultBmp.Palette = pal;

            // 5. LockBits를 뚫어서 반전된 OpenCV 데이터를 비트맵 메모리에 통째로 이식
            BitmapData bmpData = resultBmp.LockBits(
                new Rectangle(0, 0, resultBmp.Width, resultBmp.Height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format8bppIndexed
            );

            try
            {
                byte* srcPtr = (byte*)dst.Data;
                byte* destPtr = (byte*)bmpData.Scan0;

                int srcStride = (int)dst.Step();
                int destStride = bmpData.Stride;
                int bytesToCopyPerRow = dst.Width; // 8bpp 흑백이므로 가로 픽셀 수 = 행당 바이트 수

                // 행(Row) 단위 안전 메모리 카피 (사선 찢어짐 원천 차단)
                for (int y = 0; y < dst.Height; y++)
                {
                    byte* currentSrcRow = srcPtr + (y * srcStride);
                    byte* currentDestRow = destPtr + (y * destStride);

                    Buffer.MemoryCopy(currentSrcRow, currentDestRow, bytesToCopyPerRow, bytesToCopyPerRow);
                }
            }
            finally
            {
                // 비트맵 메모리 락 해제
                resultBmp.UnlockBits(bmpData);
            }

            // 6. 사용한 임시 Mat 자원 즉시 해제 (메모리 누수 방지)
            src.Dispose();
            dst.Dispose();

            return resultBmp;
        }

        public static Bitmap LoadImageGrayScale(string pFilePath)
        {
            Mat image = Cv2.ImRead(pFilePath, ImreadModes.Grayscale);
            return image.ToBitmap();
        }
        public static bool SaveImageGrayScaleBmp(string pFilePath, Bitmap pBmp)
        {
            if (pBmp== null) return false;
            Bitmap _bmp = null;
            lock (pBmp)
            {
                _bmp = new Bitmap(pBmp);
            }
            Mat src = BitmapConverter.ToMat(_bmp);
            return Cv2.ImWrite(pFilePath, src);
            //Bitmap clone = null;

            //try
            //{
            //    lock (pBmp)
            //    {
            //        clone = new Bitmap(pBmp);
            //    }

            //    clone.Save(pFilePath, System.Drawing.Imaging.ImageFormat.Bmp);
            //}
            //finally
            //{
            //    clone?.Dispose();
            //}
        }

        public static bool SaveImageJpg(string pFilePath, Bitmap pBmp, int pCompressionRate )
        {
            
            if (pBmp == null) return false;
            Bitmap _bmp = null;
            lock (pBmp)
            {
                _bmp = new Bitmap(pBmp);
            }
        
            Mat src = BitmapConverter.ToMat(_bmp);
            ImageEncodingParam[] encodeParams = new ImageEncodingParam[]
            {
            new ImageEncodingParam(ImwriteFlags.JpegQuality, pCompressionRate)
            };

            return Cv2.ImWrite(pFilePath, src, encodeParams);
            
        }

        public unsafe static Bitmap LoadImageColor(string pFilePath)
        {
            byte[] fileBytes = File.ReadAllBytes(pFilePath);

            // 2. Unchanged 플래그로 원본 깊이(16비트 등) 그대로 디코딩
            using (Mat src = Cv2.ImDecode(fileBytes, ImreadModes.Unchanged))
            {
                if (src.Empty())
                    throw new Exception("TIF 파일 디코딩에 실패했습니다.");

                // 3. 에러 방지 및 [검은색/흰색 화면 해결 핵심] 로버스트 변환
                using (Mat dest8U = new Mat())
                {
                    // [로버스트 정규화 알고리즘]
                    // 단순 MinMax 대신, 평균(Mean)과 표준편차(StdDev)를 사용하여 아웃라이어를 제거합니다.

                    Cv2.MeanStdDev(src, out Scalar mean, out Scalar stddev);

                    double meanVal = mean.Val0;
                    double stdDevVal = stddev.Val0;

                    // 평균을 중심으로 표준편차의 N배만큼 범위를 잡습니다. 보통 industrial에서는 3.0~5.0배를 사용합니다.
                    double nSigma = 3.0; // contrast를 더 높이려면 nSigma 값을 낮춥니다 (예: 2.0)
                    double vMin = meanVal - (nSigma * stdDevVal);
                    double vMax = meanVal + (nSigma * stdDevVal);

                    // 클램핑 범위를 안전하게 조정 (16비트 범위 내)
                    if (vMin < 0) vMin = 0;
                    if (vMax > 65535) vMax = 65535;

                    // vMax와 vMin의 차이가 거의 없다면(이미지가 실제로 단색) 예외 처리
                    if (vMax - vMin < 1.0) vMax = vMin + 1.0;

                    // OpenCV의 ConvertTo를 사용하여 범위를 클램핑하고 8비트로 변환합니다.
                    // alpha = 255 / (vMax - vMin), beta = -vMin * alpha
                    double alpha = 255.0 / (vMax - vMin);
                    double beta = -vMin * alpha;

                    src.ConvertTo(dest8U, MatType.CV_8UC1, alpha, beta);

                    // 4. 리턴할 빈 8bppIndexed 비트맵 생성 및 크기 지정 (동일)
                    Bitmap bitmap = new Bitmap(dest8U.Width, dest8U.Height, PixelFormat.Format8bppIndexed);

                    // 5. 8비트 인덱스 비트맵에 필수적인 흑백 팔레트 적용 (동일)
                    ColorPalette pal = bitmap.Palette;
                    for (int i = 0; i < 256; i++)
                    {
                        pal.Entries[i] = Color.FromArgb(i, i, i);
                    }
                    bitmap.Palette = pal;

                    // 6. LockBits를 통해 비트맵의 생 메모리 영역에 OpenCV 데이터 통째로 고속 복사 (동일)
                    BitmapData bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.WriteOnly,
                        PixelFormat.Format8bppIndexed
                    );

                    try
                    {
                        byte* srcPtr = (byte*)dest8U.Data;
                        byte* destPtr = (byte*)bmpData.Scan0;

                        int srcStride = (int)dest8U.Step();
                        int destStride = bmpData.Stride;
                        int bytesToCopyPerRow = dest8U.Width;

                        for (int y = 0; y < dest8U.Height; y++)
                        {
                            byte* currentSrcRow = srcPtr + (y * srcStride);
                            byte* currentDestRow = destPtr + (y * destStride);
                            Buffer.MemoryCopy(currentSrcRow, currentDestRow, bytesToCopyPerRow, bytesToCopyPerRow);
                        }
                    }
                    finally
                    {
                        bitmap.UnlockBits(bmpData);
                    }

                    return bitmap;
                }
            }
        }

    }
}
