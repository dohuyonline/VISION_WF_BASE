using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Drv.Control
{
    /// <summary>Recolors an icon while preserving its alpha silhouette.</summary>
    public static class IconTint
    {
        private sealed class TintedImage
        {
            public TintedImage() { }
            public Image Image;
            public Color Color;
            public bool DisposedHooked;
        }

        private static readonly ConditionalWeakTable<System.Windows.Forms.Control, TintedImage> OwnedImages =
            new ConditionalWeakTable<System.Windows.Forms.Control, TintedImage>();

        public static void Apply(Label target, Color color)
        {
            if (target == null || target.IsDisposed) return;
            SetOwnedImage(target, target.Image, color, image => target.Image = image);
        }

        public static void ApplyBackground(PictureBox target, Color color)
        {
            if (target == null || target.IsDisposed) return;
            SetOwnedImage(target, target.BackgroundImage, color, image => target.BackgroundImage = image);
        }

        private static void SetOwnedImage(System.Windows.Forms.Control target, Image source, Color color, Action<Image> assign)
        {
            var state = OwnedImages.GetOrCreateValue(target);
            if (source == state.Image && state.Color == color) return;
            Image next = Create(source, color);
            Image previous = state.Image;
            assign(next);
            state.Image = next;
            state.Color = color;
            // Only generated copies are owned here; resource images stay untouched.
            if (previous != null) previous.Dispose();
            if (!state.DisposedHooked)
            {
                state.DisposedHooked = true;
                target.Disposed += (sender, e) =>
                {
                    if (state.Image != null) state.Image.Dispose();
                    state.Image = null;
                };
            }
        }

        /// <summary>
        /// Creates a same-size, single-color bitmap without modifying source.
        /// Output alpha is source alpha multiplied by color.A / 255.
        /// The caller owns the returned bitmap and must dispose it after use.
        /// Use a transparent-background source; opaque backgrounds are recolored too.
        /// Generate on theme/selection changes, not on every Paint event.
        /// </summary>
        public static Bitmap Create(Image source, Color color)
        {

            if (source == null) return null;

            var result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
            try
            {
                // Preserve physical dimensions for callers that draw using DPI.
                float dpiX = source.HorizontalResolution;
                float dpiY = source.VerticalResolution;
                if (dpiX > 0 && dpiY > 0 && !float.IsInfinity(dpiX) && !float.IsInfinity(dpiY))
                    result.SetResolution(dpiX, dpiY);

                var matrix = new ColorMatrix(new[]
                {
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, 0, 0 },
                    new float[] { 0, 0, 0, color.A / 255f, 0 },
                    new float[] { color.R / 255f, color.G / 255f, color.B / 255f, 0, 1 }
                });

                using (var attributes = new ImageAttributes())
                using (Graphics graphics = Graphics.FromImage(result))
                {
                    attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    graphics.CompositingMode = CompositingMode.SourceCopy;
                    // Pixel units avoid DPI scaling; no resize or resampling is needed.
                    graphics.DrawImage(source, new Rectangle(0, 0, result.Width, result.Height),
                        0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
                }
                return result;
            }
            catch
            {
                result.Dispose();
                throw;
            }
        }
    }
}
