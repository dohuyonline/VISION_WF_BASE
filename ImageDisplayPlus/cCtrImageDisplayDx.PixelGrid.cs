using System;
using System.ComponentModel;
using System.Drawing;
using D2D1 = SharpDX.Direct2D1;
using DX = SharpDX;

namespace ImageDisplayPlus
{
    public partial class cCtrImageDisplayDx
    {
        private bool mShowPixelGrid;
        private int mPixelGridMinPixelSize = 8;
        private Color mPixelGridColor = Color.DimGray;

        [Category("ImageDisplay"), DefaultValue(false),
         Description("원본 1픽셀이 화면에서 기준 크기 이상으로 보일 때 픽셀 경계선을 표시합니다.")]
        public bool ShowPixelGrid
        {
            get { return mShowPixelGrid; }
            set
            {
                lock (mLock)
                {
                    if (mShowPixelGrid == value) return;
                    mShowPixelGrid = value;
                }
                Rendering();
            }
        }

        [Category("ImageDisplay"), DefaultValue(8),
         Description("경계선 표시를 위한 원본 1픽셀의 최소 화면 크기입니다. 가로·세로 화면 픽셀 수로 지정합니다(2 이상).")]
        public int PixelGridMinPixelSize
        {
            get { return mPixelGridMinPixelSize; }
            set
            {
                if (value < 2) throw new ArgumentOutOfRangeException(nameof(value), "화면 픽셀 크기는 2 이상이어야 합니다.");
                lock (mLock)
                {
                    if (mPixelGridMinPixelSize == value) return;
                    mPixelGridMinPixelSize = value;
                }
                Rendering();
            }
        }

        [Category("ImageDisplay"), DefaultValue(typeof(Color), "DimGray"),
         Description("픽셀 경계선의 색상입니다. 선 두께는 화면의 1픽셀로 유지됩니다.")]
        public Color PixelGridColor
        {
            get { lock (mLock) return mPixelGridColor; }
            set
            {
                lock (mLock)
                {
                    if (mPixelGridColor == value) return;
                    mPixelGridColor = value;
                }
                Rendering();
            }
        }

        private bool ShouldDrawPixelGrid()
        {
            if (!mShowPixelGrid || mBaseImage == null || mPixelGridColor.A == 0 ||
                mDxRenderMain == null || mDxRenderMain.IsDisposed ||
                DrawScale <= 0 || float.IsNaN(DrawScale) || float.IsInfinity(DrawScale) ||
                float.IsNaN(ImageDrawPoint.X) || float.IsInfinity(ImageDrawPoint.X) ||
                float.IsNaN(ImageDrawPoint.Y) || float.IsInfinity(ImageDrawPoint.Y)) return false;

            // 표시 배율 자체가 아니라 렌더 타깃의 실제 화면 픽셀 크기로 판단합니다.
            var targetSize = mDxRenderMain.Size;
            var pixelSize = mDxRenderMain.PixelSize;
            if (targetSize.Width <= 0 || targetSize.Height <= 0 || pixelSize.Width <= 0 || pixelSize.Height <= 0) return false;
            double pixelWidth = (double)DrawScale * pixelSize.Width / targetSize.Width;
            double pixelHeight = (double)DrawScale * pixelSize.Height / targetSize.Height;
            return pixelWidth >= mPixelGridMinPixelSize && pixelHeight >= mPixelGridMinPixelSize;
        }

        private void DrawPixelGrid()
        {
            if (!ShouldDrawPixelGrid()) return;

            Rectangle visible = VisibleImageRegion(mBaseImage);
            if (visible.Width <= 0 || visible.Height <= 0) return;

            double scale = DrawScale;
            double originX = ImageDrawPoint.X;
            double originY = ImageDrawPoint.Y;
            float left = (float)Math.Max(0, originX * scale);
            float top = (float)Math.Max(0, originY * scale);
            float right = (float)Math.Min(ClientSize.Width, (originX + mBaseImage.Width) * scale);
            float bottom = (float)Math.Min(ClientSize.Height, (originY + mBaseImage.Height) * scale);
            if (right <= left || bottom <= top) return;

            var target = mDxRenderMain;
            var targetSize = target.Size;
            var pixelSize = target.PixelSize;
            float screenPixelWidth = targetSize.Width / pixelSize.Width;
            float screenPixelHeight = targetSize.Height / pixelSize.Height;
            var oldAntialiasMode = target.AntialiasMode;
            target.PushAxisAlignedClip(new DX.RectangleF(left, top, right - left, bottom - top), D2D1.AntialiasMode.Aliased);
            try
            {
                target.AntialiasMode = D2D1.AntialiasMode.Aliased;
                Color color = mPixelGridColor;
                using (var brush = new D2D1.SolidColorBrush(target,
                    new DX.Color4(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f)))
                {
                    // 이미지와 같은 좌표 변환으로 픽셀 경계를 구하고 화면의 1픽셀 폭에 맞춥니다.
                    // 전체 이미지 대신 현재 화면에 걸친 픽셀 경계만 순회합니다.
                    for (int x = visible.Left; x <= visible.Right; x++)
                    {
                        float screenX = (float)((Math.Floor((originX + x) * scale / screenPixelWidth) + 0.5) * screenPixelWidth);
                        target.DrawLine(new DX.Vector2(screenX, top), new DX.Vector2(screenX, bottom), brush, screenPixelWidth);
                    }
                    for (int y = visible.Top; y <= visible.Bottom; y++)
                    {
                        float screenY = (float)((Math.Floor((originY + y) * scale / screenPixelHeight) + 0.5) * screenPixelHeight);
                        target.DrawLine(new DX.Vector2(left, screenY), new DX.Vector2(right, screenY), brush, screenPixelHeight);
                    }
                }
            }
            finally
            {
                target.PopAxisAlignedClip();
                target.AntialiasMode = oldAntialiasMode;
            }
        }
    }
}
