using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace ImageDisplayPlus
{
    public partial class cCtrImageDisplayDx
    {
        private static uint PremultipliedPixel(uint argb)
        {
            uint alpha = argb >> 24;
            if (alpha == 255) return argb;
            if (alpha == 0) return 0;
            uint red = (((argb >> 16) & 255) * alpha + 127) / 255;
            uint green = (((argb >> 8) & 255) * alpha + 127) / 255;
            uint blue = ((argb & 255) * alpha + 127) / 255;
            return (alpha << 24) | (red << 16) | (green << 8) | blue;
        }

        // 마스크 편집으로 바뀐 표시 픽셀만 원래 축소 좌표계 그대로 다시 추출합니다.
        private static unsafe bool CopyDisplayMaskRegion(Bitmap image, Rectangle source, Bitmap destination, Rectangle region)
        {
            PixelFormat format = image.PixelFormat;
            bool premultiplied = format == PixelFormat.Format32bppPArgb;
            if (!premultiplied && format != PixelFormat.Format32bppArgb) return false;
            if (region.Width <= 0 || region.Height <= 0) return true;

            int width = destination.Width, height = destination.Height;
            int firstX = (int)(((2L * region.Left + 1) * source.Width) / (2L * width));
            int lastX = (int)(((2L * (region.Right - 1) + 1) * source.Width) / (2L * width));
            int firstY = (int)(((2L * region.Top + 1) * source.Height) / (2L * height));
            int lastY = (int)(((2L * (region.Bottom - 1) + 1) * source.Height) / (2L * height));
            var inputRegion = new Rectangle(source.X + firstX, source.Y + firstY, lastX - firstX + 1, lastY - firstY + 1);
            var offsets = new int[region.Width];
            for (int x = 0; x < offsets.Length; x++)
                offsets[x] = (int)(((2L * (region.Left + x) + 1) * source.Width) / (2L * width)) - firstX;

            BitmapData input = null, output = null;
            try
            {
                input = image.LockBits(inputRegion, ImageLockMode.ReadOnly, format);
                output = destination.LockBits(region, ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                for (int y = 0; y < region.Height; y++)
                {
                    int sy = (int)(((2L * (region.Top + y) + 1) * source.Height) / (2L * height)) - firstY;
                    uint* inputRow = (uint*)((byte*)input.Scan0 + (long)sy * input.Stride);
                    uint* outputRow = (uint*)((byte*)output.Scan0 + (long)y * output.Stride);
                    for (int x = 0; x < region.Width; x++)
                    {
                        uint value = inputRow[offsets[x]];
                        outputRow[x] = premultiplied ? value : PremultipliedPixel(value);
                    }
                }
                return true;
            }
            finally
            {
                if (output != null) destination.UnlockBits(output);
                if (input != null) image.UnlockBits(input);
            }
        }

        // 화면에 필요한 픽셀만 최근접 방식으로 추출하여 표시 크기에 맞춰 처리량을 제한합니다.
        // 카메라 이미지 전체를 변환하지 않고 원래 픽셀 형식으로 메모리에 접근합니다.
        private static unsafe bool CopyDisplayPixels(Bitmap image, Rectangle source, Bitmap destination)
        {
            if (image == null) return false;
            PixelFormat format = image.PixelFormat;
            bool indexed = format == PixelFormat.Format8bppIndexed;
            bool rgb24 = format == PixelFormat.Format24bppRgb;
            bool rgb32 = format == PixelFormat.Format32bppRgb;
            bool argb32 = format == PixelFormat.Format32bppArgb;
            bool pargb32 = format == PixelFormat.Format32bppPArgb;
            if (!indexed && !rgb24 && !rgb32 && !argb32 && !pargb32) return false;
            if (source.Width <= 0 || source.Height <= 0 || source.X < 0 || source.Y < 0 ||
                (long)source.X + source.Width > image.Width || (long)source.Y + source.Height > image.Height)
                throw new ArgumentOutOfRangeException(nameof(source));

            uint[] palette = null;
            if (indexed)
            {
                Color[] colors = image.Palette.Entries;
                palette = new uint[256];
                for (int i = 0; i < colors.Length && i < palette.Length; i++)
                    palette[i] = PremultipliedPixel(unchecked((uint)colors[i].ToArgb()));
            }
            int width = destination.Width;
            int height = destination.Height;
            int bytesPerPixel = indexed ? 1 : (rgb24 ? 3 : 4);
            var xOffsets = new int[width];
            for (int x = 0; x < width; x++)
            {
                int sx = (int)Math.Min(source.Width - 1L, ((2L * x + 1) * source.Width) / (2L * width));
                xOffsets[x] = checked(sx * bytesPerPixel);
            }

            BitmapData input = null;
            BitmapData output = null;
            try
            {
                input = image.LockBits(source, ImageLockMode.ReadOnly, format);
                output = destination.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly,
                    PixelFormat.Format32bppPArgb);
                for (int y = 0; y < height; y++)
                {
                    int sy = (int)Math.Min(source.Height - 1L, ((2L * y + 1) * source.Height) / (2L * height));
                    byte* inputRow = (byte*)input.Scan0 + (long)sy * input.Stride;
                    uint* outputRow = (uint*)((byte*)output.Scan0 + (long)y * output.Stride);
                    if (pargb32 && source.Width == width && source.Height == height)
                    {
                        long rowBytes = (long)width * 4;
                        Buffer.MemoryCopy(inputRow, outputRow, rowBytes, rowBytes);
                        continue;
                    }
                    for (int x = 0; x < width; x++)
                    {
                        byte* pixel = inputRow + xOffsets[x];
                        if (indexed) outputRow[x] = palette[*pixel];
                        else if (rgb24) outputRow[x] = 0xff000000u | ((uint)pixel[2] << 16) | ((uint)pixel[1] << 8) | pixel[0];
                        else
                        {
                            uint value = *(uint*)pixel;
                            outputRow[x] = rgb32 ? value | 0xff000000u : (argb32 ? PremultipliedPixel(value) : value);
                        }
                    }
                }
                return true;
            }
            finally
            {
                if (output != null) destination.UnlockBits(output);
                if (input != null) image.UnlockBits(input);
            }
        }
    }
}
