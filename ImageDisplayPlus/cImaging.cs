using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;


namespace ImageDisplayPlus
{
    public class cImaging
    {
        private static ColorPalette mGrayscalePalette;

        /// <summary>
        ///     Bitmap에 GrayScale팔레트를 적용
        /// </summary>
        /// <param name="pImage"></param>
        public static void SetGrayscalePalette(Bitmap pImage)
        {
            if (pImage == null) throw new NullReferenceException(" pImage는 null일수 없습니다.");
            if (pImage.PixelFormat != PixelFormat.Format8bppIndexed) return;
            cImaging.mGrayscalePalette = pImage.Palette;

            for (var i = 0; i < 256; i++) cImaging.mGrayscalePalette.Entries[i] = Color.FromArgb(i, i, i);

            pImage.Palette = cImaging.mGrayscalePalette;
        }

        public static unsafe Bitmap CopyGrayImage(Bitmap pSrcImage, int pOffX, int pOffY, int pSizeWidth,
                                                  int pSizeHeight)
        //사용안함?
        {
            var desImage = new Bitmap(pSizeWidth, pSizeHeight, PixelFormat.Format8bppIndexed);
            var desImageData = desImage.LockBits(new Rectangle(Point.Empty, desImage.Size), ImageLockMode.WriteOnly,
                PixelFormat.Format8bppIndexed);
            try
            {
                var srcImageData = pSrcImage.LockBits(new Rectangle(Point.Empty, pSrcImage.Size), ImageLockMode.ReadOnly,
                    PixelFormat.Format8bppIndexed);
                try
                {
                    var desPtr = (byte*)desImageData.Scan0.ToPointer();
                    var srcPtr = (byte*)srcImageData.Scan0.ToPointer();

                    for (var y = 0; y < pSizeHeight; y++)
                        for (var x = 0; x < pSizeWidth; x++)
                            *(desPtr + (y * pSizeWidth + x)) =
                                *(srcPtr + (pSrcImage.Width * pOffY + pOffX + y * pSrcImage.Width + x));
                }
                finally
                {
                    pSrcImage.UnlockBits(srcImageData);
                }
            }
            finally
            {
                desImage.UnlockBits(desImageData);
            }

            cImaging.SetGrayscalePalette(desImage);

            return (Bitmap)desImage.Clone();
        }

        public static unsafe Bitmap GetMaskImage_Converting(Bitmap pSrcImage)
        {
            if(pSrcImage == null) return null;
            int width = pSrcImage.Width, height = pSrcImage.Height;
            var destImage = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
            try
            {
                BitmapData srcImageData = null;
                BitmapData destImageData = null;
                try
                {
                    srcImageData = pSrcImage.LockBits(new Rectangle(Point.Empty, pSrcImage.Size), ImageLockMode.ReadOnly,
                        PixelFormat.Format32bppArgb);
                    destImageData = destImage.LockBits(new Rectangle(Point.Empty, destImage.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format8bppIndexed);
                    // 원본은 읽기만 하며, 투명도에서 학습용 8비트 마스크를 바로 만듭니다.
                    for (int y = 0; y < height; y++)
                    {
                        byte* srcRow = (byte*)srcImageData.Scan0 + (long)y * srcImageData.Stride;
                        byte* destRow = (byte*)destImageData.Scan0 + (long)y * destImageData.Stride;
                        for (int x = 0; x < width; x++)
                        {
                            byte alpha = srcRow[(long)x * 4 + 3];
                            destRow[x] = alpha == 0 ? (byte)255 : (byte)0;
                        }
                    }
                }
                finally
                {
                    if (destImageData != null) destImage.UnlockBits(destImageData);
                    if (srcImageData != null) pSrcImage.UnlockBits(srcImageData);
                }
                SetGrayscalePalette(destImage);
                // 이미 독립된 결과이므로 다시 복제하지 않고 소유권을 호출자에게 넘깁니다.
                return destImage;
            }
            catch
            {
                destImage.Dispose();
                throw;
            }
        }
        public static void Transparentize(Image pImage, Color pColor)
        {
            Transparentize(pImage, new Color[] { pColor });
        }
        /// <summary>
        ///     해당 색상을 이미지에서 투명으로 처리
        /// </summary>
        /// <param name="pImage"></param>
        /// <param name="pColor"></param>
        public static unsafe void Transparentize(Image pImage, Color[] pColor)
        {
            if (pImage == null) throw new NullReferenceException(" pImage는 null일수 없습니다.");
            var srcImage = pImage as Bitmap;
            if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
            BitmapData srcData = null;

            uint[] argb = new uint[pColor.Length];

            for (int i = 0; i < argb.Length; i++)
                argb[i] = (uint)(pColor[i].A << 24 | pColor[i].R << 16 | pColor[i].G << 8 | pColor[i].B);

            try
            {
                srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadWrite,
                    PixelFormat.Format32bppArgb);
                if (srcData == null) return;
                var srcPtr = (uint*)srcData.Scan0.ToPointer();

                for (var i = 0; i < srcData.Stride * srcData.Height / 4; i++)
                {
                    for (int j = 0; j < argb.Length; j++)
                    {
                        if ((*(srcPtr + i) ^ argb[j]) == 0) { *(srcPtr + i) &= 0x00FFFFFF; break; }

                    }

                }
            }
            finally
            {
                if (srcData != null) srcImage.UnlockBits(srcData);
            }
        }

        /// <summary>
        ///     해당 색상을 이미지에서 투명으로 처리
        /// </summary>
        /// <param name="pImage"></param>
        /// <param name="pColor"></param>
        /// <param name="pColor2"></param>
        public static unsafe void ChangeColor(Image pImage, Color pColor, Color pColor2)
        {
            if (pImage == null) throw new NullReferenceException(" pImage는 null일수 없습니다.");
            var srcImage = pImage as Bitmap;
            if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
            BitmapData srcData = null;
            var argb = (uint)(pColor.A << 24 | pColor.R << 16 | pColor.G << 8 | pColor.B);

            var argb2 = (uint)pColor2.ToArgb();
            try
            {
                srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadWrite,
                    PixelFormat.Format32bppArgb);
                var srcPtr = (uint*)srcData.Scan0.ToPointer();

                for (var i = 0; i < srcData.Stride * srcData.Height / 4; i++) if ((*(srcPtr + i) ^ argb) == 0) *(srcPtr + i) &= argb2; // 0x00FFFFFF;
            }
            finally
            {
                if (srcData != null) srcImage.UnlockBits(srcData);
            }
        }

        public static void SaveImage(Image pImg, string pPath)
        {
            if (pImg == null) throw new NullReferenceException(" pImage는 null일수 없습니다.");
            try
            {
                using (var ms = new MemoryStream())
                {
                    pImg.Save(ms, ImageFormat.Bmp);

                    using (var fs = new FileStream(pPath, FileMode.Create)) ms.WriteTo(fs);
                }
            }
            catch
            {
                // ignored
            }
        }

        public static unsafe Bitmap ReadBitmap(string pFilePath)
        {
            try
            {
                if (!File.Exists(pFilePath))
                    return null;

                using (FileStream fs = new FileStream(pFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Bitmap srcBmp = new Bitmap(fs))
                {
                    // 파일 전체의 메모리 복사를 생략하고 원래 픽셀 형식으로 독립 이미지를 만듭니다.
                    Bitmap pureBmp = new Bitmap(srcBmp.Width, srcBmp.Height, srcBmp.PixelFormat);
                    try
                    {
                        if ((srcBmp.PixelFormat & PixelFormat.Indexed) == PixelFormat.Indexed)
                            pureBmp.Palette = srcBmp.Palette;
                        BitmapData sourceData = null;
                        BitmapData destinationData = null;
                        try
                        {
                            var bounds = new Rectangle(Point.Empty, srcBmp.Size);
                            sourceData = srcBmp.LockBits(bounds, ImageLockMode.ReadOnly, srcBmp.PixelFormat);
                            destinationData = pureBmp.LockBits(bounds, ImageLockMode.WriteOnly, pureBmp.PixelFormat);
                            long rowBytes = ((long)srcBmp.Width * Image.GetPixelFormatSize(srcBmp.PixelFormat) + 7) / 8;
                            if (rowBytes <= 0 || rowBytes > Math.Abs((long)sourceData.Stride) ||
                                rowBytes > Math.Abs((long)destinationData.Stride))
                                throw new InvalidOperationException("이미지의 픽셀 형식 또는 행 크기가 올바르지 않습니다.");
                            // 인덱스 이미지에는 Graphics를 만들 수 없으므로 팔레트와 픽셀을 직접 복사합니다.
                            for (int y = 0; y < srcBmp.Height; y++)
                                Buffer.MemoryCopy((byte*)sourceData.Scan0 + (long)y * sourceData.Stride,
                                    (byte*)destinationData.Scan0 + (long)y * destinationData.Stride, rowBytes, rowBytes);
                        }
                        finally
                        {
                            if (destinationData != null) pureBmp.UnlockBits(destinationData);
                            if (sourceData != null) srcBmp.UnlockBits(sourceData);
                        }
                        return pureBmp;
                    }
                    catch
                    {
                        pureBmp.Dispose();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                // 실무에서는 로그를 남겨두는 것이 디버깅에 매우 유리합니다.
                System.Diagnostics.Debug.WriteLine($"이미지 로드 중 예외 발생: {ex.Message}");
                return null;
            }
        }

        public static unsafe void DrawCrossBar(Image pImg, int pOffsetX = 0, int pOffsetY = 0)
        {
            if (pImg == null) throw new NullReferenceException(" pImage는 null일수 없습니다.");
            int width = pImg.Width, height = pImg.Height;

            if (pImg.PixelFormat == PixelFormat.Format8bppIndexed)
            {
                var src = pImg as Bitmap;
                if (src == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                BitmapData data = null;

                try
                {
                    data = src.LockBits(new Rectangle(Point.Empty, src.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format8bppIndexed);
                    var pointer = (byte*)data.Scan0.ToPointer();

                    for (var x = 0; x < width; x++)
                    {
                        *(pointer + data.Stride * (height / 2 + pOffsetY - 1) + x) = 255;
                        *(pointer + data.Stride * (height / 2 + pOffsetY + 1) + x) = 255;
                    }
                    for (var y = 0; y < height; y++)
                    {
                        *(pointer + y * data.Stride + (width / 2 + pOffsetX - 1)) = 255;
                        *(pointer + y * data.Stride + (width / 2 + pOffsetX + 1)) = 255;
                    }

                    for (var x = 0; x < width; x++) *(pointer + data.Stride * (height / 2 + pOffsetY + 0) + x) = 0;
                    for (var y = 0; y < height; y++) *(pointer + y * data.Stride + (width / 2 + pOffsetX + 0)) = 0;
                }
                finally
                {
                    if (data != null) src.UnlockBits(data);
                }
            }
            else
                using (var g = Graphics.FromImage(pImg))
                using (var pen = new Pen(Color.Red, 1))
                {
                    //가로선
                    g.DrawLine(pen, new Point(0, height / 2 + pOffsetY), new Point(width, height / 2 + pOffsetY));

                    //세로 선
                    g.DrawLine(pen, new Point(width / 2 + pOffsetX, 0), new Point(width / 2 + pOffsetX, height));
                }
        }


        public static Image Merge(params Image[] pLayer)
        {
            if (pLayer[0] == null) return null;// throw new NullReferenceException(" pLayer[0]는 null일수 없습니다.");

            var output = new Bitmap(pLayer[0].Width, pLayer[0].Height, PixelFormat.Format32bppArgb);

            using (var grp = Graphics.FromImage(output))
            {
                for (int i = 0; i < pLayer.Length; i++)
                {
                    if (pLayer[i] != null)
                    {
                        //if(pLayer[i].PixelFormat != PixelFormat.Format32bppArgb)
                        //    pLayer[i] = dotnetSL.cImaging.ConvertPixelformat(pLayer[i], System.Drawing.Imaging.PixelFormat.Format32bppArgb);
                        grp.DrawImage(pLayer[i], Point.Empty);
                    }
                }

            }

            return output;
        }


        /// <summary>
        /// 
        ///     두개의 이미지를 병합
        ///     Layer1의 위에 Layer2를 병합.
        /// </summary>
        /// <param name="pLayer1"></param>
        /// <param name="pLayer2"></param>
        /// <returns></returns>
        public static Image Merge(Image pLayer1, Image pLayer2)
        {
            if (pLayer1 == null) throw new NullReferenceException(" pLayer1는 null일수 없습니다.");
            if (pLayer2 == null) throw new NullReferenceException(" pLayer2는 null일수 없습니다.");
            var output = new Bitmap(pLayer1.Width, pLayer1.Height, PixelFormat.Format32bppArgb);

            using (var grp = Graphics.FromImage(output))
            {
                grp.DrawImage(pLayer1, Point.Empty);
                grp.DrawImage(pLayer2, Point.Empty);
            }

            return output;
        }

        public static Image Copy(Image pImg)
        {
            if (pImg == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");
            if (pImg.PixelFormat == PixelFormat.Format8bppIndexed)
            {
                var srcImage = pImg as Bitmap;
                if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                Bitmap dstImage = null;
                BitmapData srcData = null;
                BitmapData dstData = null;
                byte[] buff;

                //to byte
                try
                {
                    srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadOnly,
                        PixelFormat.Format8bppIndexed);
                    buff = new byte[srcData.Width * srcData.Height];
                    var src = srcData.Scan0;

                    Marshal.Copy(src, buff, 0, buff.Length);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    srcImage.UnlockBits(srcData);
                }

                //to DestImage
                try
                {
                    dstImage = new Bitmap(srcImage.Width, srcImage.Height, srcImage.PixelFormat);
                    dstData = dstImage.LockBits(new Rectangle(Point.Empty, dstImage.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format8bppIndexed);
                    var dst = dstData.Scan0;

                    Marshal.Copy(buff, 0, dst, buff.Length);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    if (dstImage != null) dstImage.UnlockBits(dstData);
                }
                cImaging.SetGrayscalePalette(dstImage);
                return dstImage;
            }
            else
            {
                var srcImage = pImg as Bitmap;
                if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                Bitmap dstImage = null;
                BitmapData srcData = null;
                BitmapData dstData = null;
                byte[] buff;

                //to byte
                try
                {
                    srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadOnly,
                        PixelFormat.Format32bppArgb);
                    buff = new byte[srcData.Width * srcData.Height * 4];
                    var src = srcData.Scan0;

                    Marshal.Copy(src, buff, 0, buff.Length);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    srcImage.UnlockBits(srcData);
                }

                //to DestImage
                try
                {
                    dstImage = new Bitmap(srcImage.Width, srcImage.Height, srcImage.PixelFormat);
                    dstData = dstImage.LockBits(new Rectangle(Point.Empty, dstImage.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format32bppArgb);
                    var dst = dstData.Scan0;

                    Marshal.Copy(buff, 0, dst, buff.Length);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    if (dstImage != null) dstImage.UnlockBits(dstData);
                }

                return dstImage;
            }
        }

        /// <summary>
        ///     이미지의 Pixelformat을 변환
        /// </summary>
        /// <param name="pImg"></param>
        /// <param name="pToFormat"></param>
        /// <returns></returns>
        public static unsafe Image ConvertPixelformat(Image pImg, PixelFormat pToFormat)
        {
            if (pImg == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");

            if (pImg.PixelFormat == pToFormat) return pImg;

            if (pImg.PixelFormat == PixelFormat.Format8bppIndexed)
            {
                var srcImage = pImg as Bitmap;
                if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                Bitmap dstImage = null;
                BitmapData srcData = null;
                BitmapData dstData = null;
                byte[] buff;

                // to buff
                try
                {
                    srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadOnly,
                        srcImage.PixelFormat);
                    buff = new byte[srcData.Width * srcData.Height];

                    for (var h = 0; h < srcData.Height; h++)
                    {
                        var pInt = IntPtr.Add(srcData.Scan0, srcData.Stride * h);
                        Marshal.Copy(pInt, buff, srcData.Width * h, srcData.Width);
                    }
                }
                catch
                {
                    throw;
                }
                finally
                {
                    srcImage.UnlockBits(srcData);
                }

                // to Image(32bit)
                try
                {
                    dstImage = cImaging.CreateBitmap(pImg.Size, true);
                    dstData = dstImage.LockBits(new Rectangle(Point.Empty, dstImage.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format32bppArgb);

                    var dst = (uint*)dstData.Scan0.ToPointer();
                    for (var l = 0; l < buff.Length; l++) *(dst + l) = (uint)(0xff << 24 | buff[l] << 16 | buff[l] << 8 | buff[l]);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    if (dstImage != null) dstImage.UnlockBits(dstData);
                }

                return dstImage;
            }
            if (pToFormat == PixelFormat.Format32bppArgb)
            {
                var srcImage = pImg as Bitmap;
                if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                Bitmap dstImage = null;
                BitmapData srcData = null;
                BitmapData dstData = null;
                byte[] buff;

                //to byte
                try
                {
                    srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadOnly,
                        PixelFormat.Format32bppArgb);
                    buff = new byte[srcData.Width * srcData.Height * 4];
                    var src = srcData.Scan0;

                    Marshal.Copy(src, buff, 0, buff.Length);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    srcImage.UnlockBits(srcData);
                }

                //to DestImage
                try
                {
                    dstImage = cImaging.CreateBitmap(srcImage.Size, true);
                    dstData = dstImage.LockBits(new Rectangle(Point.Empty, dstImage.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format32bppArgb);
                    var dst = dstData.Scan0;

                    Marshal.Copy(buff, 0, dst, buff.Length);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    if (dstImage != null) dstImage.UnlockBits(dstData);
                }

                return dstImage;
            }
            if (pToFormat != PixelFormat.Format8bppIndexed) throw new Exception("처리할 수 없는 포멧의 이미지가 입력됨.");

            {
                var srcImage = pImg as Bitmap;
                if (srcImage == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");
                Bitmap dstImage = null;
                BitmapData srcData = null;
                BitmapData dstData = null;
                byte[] buff;


                //to byte
                try
                {
                    srcData = srcImage.LockBits(new Rectangle(Point.Empty, srcImage.Size), ImageLockMode.ReadOnly,
                        PixelFormat.Format32bppArgb);
                    buff = new byte[srcData.Width * srcData.Height];
                    var src = (uint*)srcData.Scan0.ToPointer();

                    for (var l = 0; l < buff.Length; l++)
                    {
                        var a = (byte)(*(src + l) >> 24);
                        var r = (byte)(*(src + l) >> 16);
                        var g = (byte)(*(src + l) >> 8);
                        var b = (byte)*(src + l);

                        buff[l] = Convert.ToByte((r + g + b) / 3 * (a / 255));
                    }
                }
                catch
                {
                    throw;
                }
                finally
                {
                    srcImage.UnlockBits(srcData);
                }

                // to bitmap
                try
                {
                    dstImage = cImaging.CreateBitmap(pImg.Size, false);
                    dstData = dstImage.LockBits(new Rectangle(Point.Empty, dstImage.Size), ImageLockMode.WriteOnly,
                        PixelFormat.Format8bppIndexed);

                    for (var h = 0; h < dstData.Height; h++)
                    {
                        var pint = IntPtr.Add(dstData.Scan0, dstData.Stride * h);
                        Marshal.Copy(buff, dstData.Width * h, pint, dstData.Width);
                    }
                }
                catch
                {
                    throw;
                }
                finally
                {
                    if (dstImage != null) dstImage.UnlockBits(dstData);
                }

                return dstImage;
            }
        }

        /// <summary>
        ///     Bitmap Image를 생성
        /// </summary>
        public static Bitmap CreateBitmap(int pWidth, int pHeight, bool pColor)
        {
            var bitmap = new Bitmap(pWidth, pHeight,
                pColor ? PixelFormat.Format32bppArgb : PixelFormat.Format8bppIndexed);

            if (bitmap.PixelFormat == PixelFormat.Format8bppIndexed) cImaging.SetGrayscalePalette(bitmap);

            return bitmap;
        }

        /// <summary>
        ///     Bitmap Image를 생성
        /// </summary>
        public static Bitmap CreateBitmap(Size pSize, bool pColor)
        {
            return cImaging.CreateBitmap(pSize.Width, pSize.Height, pColor);
        }

        /// <summary>
        ///     이미지를 Anchor 중심으로 Angle만큼 회전
        /// </summary>
        /// <param name="pSrc"></param>
        /// <param name="pAngle"></param>
        /// <param name="pAnchor"></param>
        /// <returns></returns>
        public static Bitmap RotateImage(Bitmap pSrc, float pAngle, PointF pAnchor)
        //쓰는건가?
        {
            if (pSrc == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");
            var dst = new Bitmap(pSrc.Width, pSrc.Height, PixelFormat.Format32bppArgb);
            dst.SetResolution(pSrc.HorizontalResolution, pSrc.VerticalResolution);

            //float Centerx= src.Width/2 ,
            //      Centery=src.Height/2;

            using (var g = Graphics.FromImage(dst))
            {
                g.Clear(Color.White);
                g.TranslateTransform(pAnchor.X, pAnchor.Y);
                g.RotateTransform(pAngle);
                g.TranslateTransform(-pAnchor.X, -pAnchor.Y);
                g.DrawImage(pSrc, Point.Empty);
            }

            return dst;
        }


        /// <summary>
        ///     이미지를 Angle 만큼 회전 후 영역만큼 자른 이미지 반환
        /// </summary>
        /// <param name="pSrc"></param>
        /// <param name="pCorner1"></param>
        /// <param name="pCorner2"></param>
        /// <returns></returns>
        public static Bitmap RotateImage(Bitmap pSrc, sPointD pCorner1, sPointD pCorner2)
        {
            if (pSrc == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");

            var dst = new Bitmap(pSrc.Width, pSrc.Height, PixelFormat.Format32bppArgb);
            dst.SetResolution(pSrc.HorizontalResolution, pSrc.VerticalResolution);

            var hieght = pCorner2.Y - pCorner1.Y;
            var width = pCorner2.X - pCorner1.X;
            var angle = Math.Atan(hieght / width);

            double rotateangle;
            if (width >= 0) rotateangle = -cCalculate.GetDegree(angle);
            else rotateangle = -cCalculate.GetDegree(angle) - 180;


            var length =
                Math.Pow(
                    (pCorner2.X - pCorner1.X) * (pCorner2.X - pCorner1.X)
                    + (pCorner2.Y - pCorner1.Y) * (pCorner2.Y - pCorner1.Y), 0.5);

            var cutimg = new Bitmap((int)length, 200, PixelFormat.Format32bppArgb);

            cutimg.SetResolution(pSrc.HorizontalResolution, pSrc.VerticalResolution);

            using (var g = Graphics.FromImage(dst))
            {
                g.Clear(Color.White);

                using (var mat = new Matrix())
                {
                    mat.Translate(0, 100);
                    mat.RotateAt((float)rotateangle, new PointF(0, 0));
                    mat.Translate((float)-pCorner1.X, (float)-pCorner1.Y);
                    g.Transform = mat;
                }
                g.DrawImage(pSrc, new Point(0, 0));
            }

            using (var g2 = Graphics.FromImage(cutimg)) g2.DrawImage(dst, Point.Empty);
            //dst.Save("rotate.bmp");
            //cutimg.Save("cut.bmp");
            dst.Dispose();
            return cutimg;
        }


        public static Image DrawPoint(Bitmap pSrc, Point[] pOints)
        {
            if (pSrc == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");
            var isrc = cImaging.ConvertPixelformat(pSrc, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(isrc)) foreach (var t in pOints) g.DrawEllipse(new Pen(Color.White, 1), new Rectangle(t.X - 1, t.Y - 1, 2, 2));

            return isrc;
        }

        /// <summary>
        ///     GraphicPath를 채움
        /// </summary>
        /// <param name="pImg"></param>
        /// <param name="pGraphicPath"></param>
        /// <param name="pBrsh"></param>
        /// <param name="p">내부를 채우려면 false, 외부를 채우려면 true</param>
        public static void FillPath(ref Image pImg, GraphicsPath pGraphicPath, Brush pBrsh, bool p = false)
        {
            if (pImg == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");
            //Image mask = CreateBitmap(img.Size, true);
            var srcFormat = pImg.PixelFormat;

            //using (Graphics grp = Graphics.FromImage(mask))
            //{
            //    grp.FillRectangle(brsh, 0, 0, img.Width, img.Height);
            //    grp.FillPath(Brushes.Transparent, GraphicPath);
            //}

            if (srcFormat == PixelFormat.Format8bppIndexed) pImg = cImaging.ConvertPixelformat(pImg, PixelFormat.Format32bppArgb);

            using (var grp = Graphics.FromImage(pImg))
                if (p)
                {
                    grp.ExcludeClip(new Region(pGraphicPath));
                    grp.FillRectangle(pBrsh, 0, 0, pImg.Width, pImg.Height);
                    //grp.DrawImage(mask, Point.Empty);
                }
                else grp.FillPath(pBrsh, pGraphicPath);


            if (srcFormat == PixelFormat.Format8bppIndexed) pImg = cImaging.ConvertPixelformat(pImg, PixelFormat.Format8bppIndexed);

            //using (Graphics MaskGraphics = Graphics.FromImage(MaskImage))
            //{
            //    MaskGraphics.Clear(Color.Transparent);
            //    MaskGraphics.ExcludeClip(new Region(GraphicPath));
            //    MaskGraphics.FillRectangle(new SolidBrush(Color.Black), 0, 0, MaskImage.Width, MaskImage.Height);
            //    MaskGraphics.DrawImage(MaskImage, 0, 0);
            //}
        }
        public static void FillRectangle(Image pSrc, Rectangle pRect, Color pColor)
        {


            if (pSrc == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");

            if (pSrc.PixelFormat == PixelFormat.Format8bppIndexed)
            {
                Bitmap srcBit = pSrc as Bitmap;
                if (srcBit == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");

                BitmapData data = srcBit.LockBits(new Rectangle(Point.Empty, srcBit.Size), ImageLockMode.ReadWrite, PixelFormat.Format8bppIndexed);

                uint argb = (uint)pColor.ToArgb();

                try
                {
                    unsafe
                    {
                        var pointer = (uint*)data.Scan0.ToPointer();


                        for (int y = pRect.Y; y < pRect.Bottom; y++)
                        {
                            for (int x = pRect.X; x < pRect.Right; x++)
                            {
                                int i = ((y * data.Stride) + x) / 4;

                                if (i < data.Stride * data.Height) *(pointer + i) = argb;

                            }
                        }
                    }
                }
                finally
                {
                    if (data != null) srcBit.UnlockBits(data);
                }
            }
        }

        /// <summary>
        ///     이미지를 크기에 맞춰 잘라냄
        /// </summary>
        /// <param name="pSrc">원본이미지</param>
        /// <param name="pRect">원본이미지에서 잘라낼 이미지의 영역</param>
        /// <returns>잘라낸 이미지</returns>
        public static Image DrawImage(Image pSrc, Rectangle pRect)
        {
            if (pSrc == null) throw new NullReferenceException(" pImg는 null일수 없습니다.");
            Bitmap dst;

            if (pSrc.PixelFormat == PixelFormat.Format8bppIndexed)
            {
                var srcBit = pSrc as Bitmap;
                if (srcBit == null) throw new NullReferenceException("as Bitmap 결과는 null일수 없습니다.");

                BitmapData srcData = null;
                BitmapData dstData = null;
                dst = cImaging.CreateBitmap(pRect.Size, false);
                byte[] buff;

                //src -> buff
                try
                {
                    srcData = srcBit.LockBits(new Rectangle(Point.Empty, pSrc.Size), ImageLockMode.ReadOnly,
                        pSrc.PixelFormat);
                    buff = new byte[pRect.Width * pRect.Height];

                    for (var h = 0; h < pRect.Height; h++)
                    {
                        //윗부분 + h 크기 + 시작 x
                        var pInt = IntPtr.Add(srcData.Scan0, srcData.Stride * pRect.Y + srcData.Stride * h + pRect.X);
                        Marshal.Copy(pInt, buff, h * pRect.Width, pRect.Width);
                    }
                }
                finally
                {
                    if (srcData != null) srcBit.UnlockBits(srcData);
                }

                //buff -> dest
                try
                {
                    dstData = dst.LockBits(new Rectangle(Point.Empty, dst.Size), ImageLockMode.WriteOnly,
                        dst.PixelFormat);

                    for (var h = 0; h < pRect.Height; h++)
                    {
                        var pInt = IntPtr.Add(dstData.Scan0, dstData.Stride * h);
                        Marshal.Copy(buff, dstData.Width * h, pInt, dstData.Width);
                    }
                }
                finally
                {
                    if (dstData != null) dst.UnlockBits(dstData);
                }

                return dst;
            }

            dst = cImaging.CreateBitmap(pRect.Size, true);

            using (var g = Graphics.FromImage(dst)) g.DrawImage(pSrc, new Point(-pRect.X, -pRect.Y));

            return dst;
        }
    }
}
