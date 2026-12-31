using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using D2D1 = SharpDX.Direct2D1;
using DirectWrite = SharpDX.DirectWrite;
using DX = SharpDX;

namespace ImageDisplayPlus
{
    public partial class cCtrImageDisplayDx
    {
        private cDisplayOverlay[] mVectorOverlay;
        private cDisplayOverlay[] mOverlayClickSnapshot;
        private Point mOverlayClickStart;
        private long mOverlayClickStartedAt;

        /// <summary>편집 도구가 표시된 하위 컨트롤에서는 결과 선택을 막습니다.</summary>
        protected virtual bool CanSelectResultOverlay { get { return true; } }

        private void BeginResultOverlayClick(Point location)
        {
            mOverlayClickSnapshot = null;
            if (!CanSelectResultOverlay) return;
            if (ShowMenu && Enum.GetValues(typeof(eSizeMenu)).Cast<eSizeMenu>()
                .Any(menu => GetMenuRegoin(menu).Contains(location))) return;
            lock (mLock)
            {
                if (mDxDisposed || mVectorOverlay == null || !mVectorOverlay.Any(shape => shape != null && shape.SelectedHeader != null)) return;
                // 상단 정보 자체를 누른 경우에는 그 아래에 가려진 결과를 선택하지 않습니다.
                if (mVectorOverlay.Any(shape => shape != null && shape.IsViewportFixed && shape.Bounds.Contains(location))) return;
                mOverlayClickSnapshot = mVectorOverlay;
                mOverlayClickStart = location;
                mOverlayClickStartedAt = System.Diagnostics.Stopwatch.GetTimestamp();
            }
        }

        private void UpdateResultOverlayClick(Point location)
        {
            if (mOverlayClickSnapshot == null) return;
            long dx = location.X - mOverlayClickStart.X;
            long dy = location.Y - mOverlayClickStart.Y;
            if (dx * dx + dy * dy > 16) mOverlayClickSnapshot = null;
        }

        private void CompleteResultOverlayClick(Point location)
        {
            UpdateResultOverlayClick(location);
            cDisplayOverlay[] clickedSnapshot = mOverlayClickSnapshot;
            mOverlayClickSnapshot = null;
            if (clickedSnapshot == null || !CanSelectResultOverlay || !ClientRectangle.Contains(location)) return;
            double heldMilliseconds = (System.Diagnostics.Stopwatch.GetTimestamp() - mOverlayClickStartedAt)
                * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            if (heldMilliseconds > 600) return;
            lock (mLock)
            {
                // 누르는 동안 새 검색이나 영상 교체가 일어나면 이전 결과 선택을 취소합니다.
                if (mDxDisposed || !ReferenceEquals(clickedSnapshot, mVectorOverlay)
                    || DrawScale <= 0 || float.IsNaN(DrawScale) || float.IsInfinity(DrawScale)) return;
                var point = new PointF(location.X / DrawScale - ImageDrawPoint.X,
                    location.Y / DrawScale - ImageDrawPoint.Y);
                float tolerance = 5f / DrawScale;
                var hits = mVectorOverlay.Where(shape => shape != null && shape.SelectedHeader != null
                        && ContainsSelectionPoint(shape, point, tolerance))
                    .OrderBy(shape => SelectionCenterDistance(shape, point)).ToArray();
                if (hits.Length == 0) return;
                int current = Array.FindIndex(hits, region => mVectorOverlay.Contains(region.SelectedHeader));
                // 겹친 검출 영역에서는 같은 위치를 다시 눌러 다음 결과를 선택할 수 있습니다.
                cDisplayOverlay selected = hits[current >= 0 ? (current + 1) % hits.Length : 0];
                var updated = mVectorOverlay.Where(shape => shape == null || shape.SelectionGroup != selected.SelectionGroup
                    || (!shape.IsSelectionHeader && !shape.IsSelectionHighlight)).ToList();
                updated.Add(selected.CreateSelectionHighlight());
                updated.Add(selected.SelectedHeader);
                mVectorOverlay = updated.ToArray();
                Rendering();
            }
        }

        private static double SelectionCenterDistance(cDisplayOverlay shape, PointF point)
        {
            double dx = shape.Bounds.Left + shape.Bounds.Width / 2.0 - point.X;
            double dy = shape.Bounds.Top + shape.Bounds.Height / 2.0 - point.Y;
            return dx * dx + dy * dy;
        }

        private static bool ContainsSelectionPoint(cDisplayOverlay shape, PointF point, float tolerance)
        {
            if (shape.Points == null || shape.Points.Length < 3 || !IsFiniteOverlayBounds(shape.Bounds)) return false;
            RectangleF bounds = shape.Bounds;
            bounds.Inflate(tolerance, tolerance);
            if (!bounds.Contains(point)) return false;
            bool inside = false;
            for (int i = 0, j = shape.Points.Length - 1; i < shape.Points.Length; j = i++)
            {
                PointF a = shape.Points[j], b = shape.Points[i];
                double dx = b.X - a.X, dy = b.Y - a.Y;
                double lengthSquared = dx * dx + dy * dy;
                double along = lengthSquared <= 0 ? 0 : Math.Max(0, Math.Min(1,
                    ((point.X - a.X) * dx + (point.Y - a.Y) * dy) / lengthSquared));
                double px = point.X - (a.X + along * dx), py = point.Y - (a.Y + along * dy);
                if (px * px + py * py <= tolerance * tolerance) return true;
                if ((a.Y > point.Y) != (b.Y > point.Y)
                    && point.X < (b.X - a.X) * (point.Y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
            }
            return inside;
        }

        /// <summary>원본 좌표의 표시용 도형을 설정하고 이전 비트맵 오버레이를 해제합니다.</summary>
        public void SetVectorOverlay(IEnumerable<cDisplayOverlay> shapes)
        {
            cDisplayOverlay[] snapshot = shapes == null ? null : shapes.ToArray();
            lock (mLock)
            {
                if (mDxDisposed) return;
                mOverlayImage?.Dispose();
                mOverlayImage = null;
                mOverlayDisplay.InvalidateContent();
                mOverlayClickSnapshot = null;
                mVectorOverlay = snapshot;
                Rendering();
            }
        }

        /// <summary>도형은 불변 객체이며, 호출자가 목록을 편집할 수 있도록 배열만 복사합니다.</summary>
        public cDisplayOverlay[] GetVectorOverlay()
        {
            lock (mLock)
                return mVectorOverlay == null ? new cDisplayOverlay[0] : (cDisplayOverlay[])mVectorOverlay.Clone();
        }

        /// <summary>
        /// 마스크 편집에 필요한 원본 영역의 오버레이만 대상 Graphics에 합성합니다.
        /// 전체 크기 오버레이 비트맵을 만들지 않으며 기존 비트맵 오버레이도 함께 처리합니다.
        /// </summary>
        public void DrawOverlayRegion(Graphics graphics, RectangleF source, RectangleF destination)
        {
            if (graphics == null) throw new ArgumentNullException(nameof(graphics));
            if (!IsFiniteOverlayBounds(source) || !IsFiniteOverlayBounds(destination) ||
                source.Width <= 0 || source.Height <= 0 || destination.Width <= 0 || destination.Height <= 0) return;
            lock (mLock)
            {
                if (mDxDisposed) return;
                GraphicsState state = graphics.Save();
                try
                {
                    graphics.SetClip(destination, CombineMode.Intersect);
                    float scaleX = destination.Width / source.Width;
                    float scaleY = destination.Height / source.Height;
                    graphics.CompositingMode = CompositingMode.SourceOver;
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    if (mOverlayImage != null)
                    {
                        GraphicsState imageState = graphics.Save();
                        try
                        {
                            using (var transform = new Matrix(scaleX, 0, 0, scaleY,
                                destination.X - source.X * scaleX, destination.Y - source.Y * scaleY))
                                graphics.MultiplyTransform(transform, MatrixOrder.Prepend);
                            var imageBounds = new Rectangle(0, 0, mOverlayImage.Width, mOverlayImage.Height);
                            graphics.DrawImage(mOverlayImage, imageBounds, imageBounds, GraphicsUnit.Pixel);
                        }
                        finally { graphics.Restore(imageState); }
                    }
                    if (mVectorOverlay == null) return;
                    foreach (cDisplayOverlay shape in mVectorOverlay)
                    {
                        if (shape == null || shape.IsViewportFixed || shape.Color.A == 0 || !IsFiniteOverlayBounds(shape.Bounds)) continue;
                        // 도형 좌표만 대상 영역으로 변환하여 선과 마커 두께가 함께 축소되지 않게 합니다.
                        RectangleF bounds = OverlayDrawBounds(shape, new RectangleF(
                            destination.X + (shape.Bounds.X - source.X) * scaleX,
                            destination.Y + (shape.Bounds.Y - source.Y) * scaleY,
                            shape.Bounds.Width * scaleX, shape.Bounds.Height * scaleY));
                        if (!IsFiniteOverlayBounds(bounds)) continue;
                        RectangleF visibleBounds = bounds;
                        visibleBounds.Inflate(shape.LineWidth + 1, shape.LineWidth + 1);
                        if (!destination.IntersectsWith(visibleBounds)) continue;
                        switch (shape.Kind)
                        {
                            case cDisplayOverlay.ShapeKind.Line:
                            case cDisplayOverlay.ShapeKind.Polygon:
                                var points = new PointF[shape.Points.Length];
                                for (int i = 0; i < points.Length; i++)
                                    points[i] = new PointF(destination.X + (shape.Points[i].X - source.X) * scaleX,
                                        destination.Y + (shape.Points[i].Y - source.Y) * scaleY);
                                using (var pen = new Pen(shape.Color, shape.LineWidth))
                                {
                                    graphics.DrawLines(pen, points);
                                    if (shape.Kind == cDisplayOverlay.ShapeKind.Polygon)
                                        graphics.DrawLine(pen, points[points.Length - 1], points[0]);
                                }
                                break;
                            case cDisplayOverlay.ShapeKind.Cross:
                                float centerX = bounds.X + bounds.Width / 2;
                                float centerY = bounds.Y + bounds.Height / 2;
                                GetOverlayCrossOffset(shape, out float dx, out float dy);
                                using (var pen = new Pen(shape.Color, shape.LineWidth))
                                {
                                    graphics.DrawLine(pen, centerX - dx, centerY - dy, centerX + dx, centerY + dy);
                                    graphics.DrawLine(pen, centerX + dy, centerY - dx, centerX - dy, centerY + dx);
                                }
                                break;
                            case cDisplayOverlay.ShapeKind.Rectangle:
                                using (var brush = new SolidBrush(shape.Color))
                                    graphics.FillRectangle(brush, bounds);
                                break;
                            case cDisplayOverlay.ShapeKind.Text:
                                using (var brush = new SolidBrush(shape.Color))
                                using (var font = new Font(shape.FontFamily,
                                    shape.IsScreenSized ? shape.FontSize : Math.Max(0.5f, shape.FontSize * scaleY),
                                    shape.Bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel))
                                using (var format = new StringFormat
                                {
                                    Alignment = StringAlignment.Center,
                                    LineAlignment = StringAlignment.Center
                                })
                                    graphics.DrawString(shape.Caption, font, brush, bounds, format);
                                break;
                        }
                    }
                    if (ShowImageAnnotations) DrawViewportOverlayRegion(graphics, destination);
                }
                finally { graphics.Restore(state); }
            }
        }

        private DX.Vector2 OverlayScreenPoint(PointF point)
        {
            return new DX.Vector2((point.X + ImageDrawPoint.X) * DrawScale,
                (point.Y + ImageDrawPoint.Y) * DrawScale);
        }

        private RectangleF OverlayScreenBounds(RectangleF bounds)
        {
            return new RectangleF((bounds.X + ImageDrawPoint.X) * DrawScale,
                (bounds.Y + ImageDrawPoint.Y) * DrawScale, bounds.Width * DrawScale, bounds.Height * DrawScale);
        }

        private static RectangleF OverlayDrawBounds(cDisplayOverlay shape, RectangleF imageBounds)
        {
            if (!shape.IsScreenSized) return imageBounds;
            float centerX = imageBounds.X + imageBounds.Width / 2;
            float centerY = imageBounds.Y + imageBounds.Height / 2;
            return new RectangleF(centerX - shape.ScreenSize.Width / 2, centerY - shape.ScreenSize.Height / 2,
                shape.ScreenSize.Width, shape.ScreenSize.Height);
        }

        private static void GetOverlayCrossOffset(cDisplayOverlay shape, out float dx, out float dy)
        {
            // 회전값은 라디안이며 중심 위치에만 이미지 배율을 적용합니다.
            float radius = shape.ScreenSize.Width / 2;
            dx = (float)Math.Cos(shape.RotationRadians) * radius;
            dy = (float)Math.Sin(shape.RotationRadians) * radius;
        }

        private static bool IsFiniteOverlayBounds(RectangleF bounds)
        {
            return !float.IsNaN(bounds.Left) && !float.IsInfinity(bounds.Left) &&
                !float.IsNaN(bounds.Top) && !float.IsInfinity(bounds.Top) &&
                !float.IsNaN(bounds.Right) && !float.IsInfinity(bounds.Right) &&
                !float.IsNaN(bounds.Bottom) && !float.IsInfinity(bounds.Bottom);
        }

        private static RectangleF ViewportOverlayBounds(cDisplayOverlay shape, RectangleF viewport)
        {
            // 좁은 화면에서는 오른쪽 여유 폭으로 줄바꿈하고 화면 밖은 그리지 않습니다.
            var requested = new RectangleF(viewport.X + shape.Bounds.X, viewport.Y + shape.Bounds.Y,
                shape.Bounds.Width, shape.Bounds.Height);
            return RectangleF.Intersect(viewport, requested);
        }

        private void DrawViewportOverlayRegion(Graphics graphics, RectangleF viewport)
        {
            if (mVectorOverlay == null) return;
            foreach (cDisplayOverlay shape in mVectorOverlay)
            {
                if (shape == null || !shape.IsViewportFixed || !IsFiniteOverlayBounds(shape.Bounds)) continue;
                RectangleF bounds = ViewportOverlayBounds(shape, viewport);
                if (!IsFiniteOverlayBounds(bounds) || bounds.Width <= 0 || bounds.Height <= 0) continue;
                using (var font = new Font(shape.FontFamily, shape.FontSize,
                    shape.Bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel))
                using (var format = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near
                })
                {
                    float availableHeight = viewport.Bottom - bounds.Top;
                    SizeF measured = graphics.MeasureString(shape.Caption, font,
                        new SizeF(bounds.Width, availableHeight), format);
                    bounds.Height = Math.Min(availableHeight, Math.Max(bounds.Height, measured.Height + 2));
                    if (shape.BackgroundColor.A > 0)
                    {
                        using (var background = new SolidBrush(shape.BackgroundColor))
                            graphics.FillRectangle(background, bounds);
                    }
                    if (shape.Color.A == 0 || string.IsNullOrEmpty(shape.Caption)) continue;
                    using (var brush = new SolidBrush(shape.Color))
                        graphics.DrawString(shape.Caption, font, brush, bounds, format);
                }
            }
        }

        /// <summary>원본 영상의 보이는 영역과 무관하게 화면 고정 글자를 마지막에 그립니다.</summary>
        private void DrawViewportOverlay()
        {
            if (mVectorOverlay == null || mVectorOverlay.Length == 0 || mDxRenderMain == null) return;
            RectangleF viewport = new RectangleF(0, 0, ClientSize.Width, ClientSize.Height);
            if (viewport.Width <= 0 || viewport.Height <= 0) return;
            var target = mDxRenderMain;
            target.PushAxisAlignedClip(new DX.RectangleF(viewport.X, viewport.Y, viewport.Width, viewport.Height),
                D2D1.AntialiasMode.Aliased);
            try
            {
                using (var brush = new D2D1.SolidColorBrush(target, DX.Color.Black))
                {
                    foreach (cDisplayOverlay shape in mVectorOverlay)
                    {
                        if (shape == null || !shape.IsViewportFixed || !IsFiniteOverlayBounds(shape.Bounds)) continue;
                        RectangleF bounds = ViewportOverlayBounds(shape, viewport);
                        if (!IsFiniteOverlayBounds(bounds) || bounds.Width <= 0 || bounds.Height <= 0) continue;
                        using (var textFormat = new DirectWrite.TextFormat(mWriteFactory, shape.FontFamily,
                            shape.Bold ? DirectWrite.FontWeight.Bold : DirectWrite.FontWeight.Normal,
                            DirectWrite.FontStyle.Normal, shape.FontSize))
                        {
                            textFormat.TextAlignment = DirectWrite.TextAlignment.Leading;
                            textFormat.ParagraphAlignment = DirectWrite.ParagraphAlignment.Near;
                            textFormat.WordWrapping = DirectWrite.WordWrapping.Wrap;
                            float availableHeight = viewport.Bottom - bounds.Top;
                            using (var textLayout = new DirectWrite.TextLayout(mWriteFactory, shape.Caption,
                                textFormat, bounds.Width, availableHeight))
                            {
                                // Org/Score/Time처럼 여러 줄인 요약은 좁은 화면에서 높이를 늘려 유지합니다.
                                bounds.Height = Math.Min(availableHeight,
                                    Math.Max(bounds.Height, textLayout.Metrics.Height + 2));
                                if (shape.BackgroundColor.A > 0)
                                {
                                    Color background = shape.BackgroundColor;
                                    brush.Color = new DX.Color4(background.R / 255f, background.G / 255f,
                                        background.B / 255f, background.A / 255f);
                                    target.FillRectangle(new DX.RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), brush);
                                }
                                if (shape.Color.A == 0 || string.IsNullOrEmpty(shape.Caption)) continue;
                                Color color = shape.Color;
                                brush.Color = new DX.Color4(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
                                target.DrawTextLayout(new DX.Vector2(bounds.X, bounds.Y), textLayout, brush, D2D1.DrawTextOptions.Clip);
                            }
                        }
                    }
                }
            }
            finally { target.PopAxisAlignedClip(); }
        }

        private void DrawVectorOverlay()
        {
            DrawVectorOverlay(mVectorOverlay);
        }

        /// <summary>현재 원본 영상 좌표의 도형을 그립니다. 렌더링 잠금과 프레임이 열린 구간에서만 호출합니다.</summary>
        protected void DrawVectorOverlay(cDisplayOverlay[] shapes)
        {
            if (mBaseImage == null || shapes == null || shapes.Length == 0) return;

            // 비트맵과 같은 원본 좌표를 사용하고, 현재 화면과 원본 이미지가 겹치는 영역만 그립니다.
            RectangleF clip = RectangleF.Intersect(new RectangleF(0, 0, ClientSize.Width, ClientSize.Height),
                OverlayScreenBounds(new RectangleF(0, 0, mBaseImage.Width, mBaseImage.Height)));
            if (!IsFiniteOverlayBounds(clip) || clip.Width <= 0 || clip.Height <= 0) return;

            var target = mDxRenderMain;
            DirectWrite.TextFormat textFormat = null;
            string fontFamily = null;
            float fontSize = 0;
            bool bold = false;
            var oldAntialiasMode = target.AntialiasMode;
            target.PushAxisAlignedClip(new DX.RectangleF(clip.X, clip.Y, clip.Width, clip.Height), D2D1.AntialiasMode.Aliased);
            try
            {
                target.AntialiasMode = D2D1.AntialiasMode.PerPrimitive;
                using (var brush = new D2D1.SolidColorBrush(target, DX.Color.Black))
                {
                    foreach (cDisplayOverlay shape in shapes)
                    {
                        if (shape == null || shape.IsViewportFixed || shape.Color.A == 0) continue;
                        RectangleF bounds = OverlayDrawBounds(shape, OverlayScreenBounds(shape.Bounds));
                        if (!IsFiniteOverlayBounds(bounds)) continue;
                        // 검출 윤곽선의 두께는 원본 해상도와 확대 배율에 관계없이 유지합니다.
                        float stroke = Math.Max(1f, shape.LineWidth);
                        RectangleF visibleBounds = bounds;
                        visibleBounds.Inflate(stroke + 1, stroke + 1);
                        if (!clip.IntersectsWith(visibleBounds)) continue;

                        Color color = shape.Color;
                        brush.Color = new DX.Color4(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
                        switch (shape.Kind)
                        {
                            case cDisplayOverlay.ShapeKind.Line:
                            case cDisplayOverlay.ShapeKind.Polygon:
                                for (int i = 1; i < shape.Points.Length; i++)
                                    target.DrawLine(OverlayScreenPoint(shape.Points[i - 1]),
                                        OverlayScreenPoint(shape.Points[i]), brush, stroke);
                                if (shape.Kind == cDisplayOverlay.ShapeKind.Polygon)
                                    target.DrawLine(OverlayScreenPoint(shape.Points[shape.Points.Length - 1]),
                                        OverlayScreenPoint(shape.Points[0]), brush, stroke);
                                break;

                            case cDisplayOverlay.ShapeKind.Cross:
                                float centerX = bounds.X + bounds.Width / 2;
                                float centerY = bounds.Y + bounds.Height / 2;
                                GetOverlayCrossOffset(shape, out float dx, out float dy);
                                target.DrawLine(new DX.Vector2(centerX - dx, centerY - dy),
                                    new DX.Vector2(centerX + dx, centerY + dy), brush, stroke);
                                target.DrawLine(new DX.Vector2(centerX + dy, centerY - dx),
                                    new DX.Vector2(centerX - dy, centerY + dx), brush, stroke);
                                break;

                            case cDisplayOverlay.ShapeKind.Rectangle:
                                if (bounds.Width > 0 && bounds.Height > 0)
                                    target.FillRectangle(new DX.RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), brush);
                                break;

                            case cDisplayOverlay.ShapeKind.Text:
                                if (bounds.Width <= 0 || bounds.Height <= 0 || shape.Caption.Length == 0) break;
                                float screenFontSize = shape.IsScreenSized
                                    ? shape.FontSize : Math.Max(0.5f, shape.FontSize * DrawScale);
                                if (textFormat == null || fontFamily != shape.FontFamily ||
                                    fontSize != screenFontSize || bold != shape.Bold)
                                {
                                    textFormat?.Dispose();
                                    textFormat = null;
                                    textFormat = new DirectWrite.TextFormat(mWriteFactory, shape.FontFamily,
                                        shape.Bold ? DirectWrite.FontWeight.Bold : DirectWrite.FontWeight.Normal,
                                        DirectWrite.FontStyle.Normal, screenFontSize);
                                    textFormat.TextAlignment = DirectWrite.TextAlignment.Center;
                                    textFormat.ParagraphAlignment = DirectWrite.ParagraphAlignment.Center;
                                    textFormat.WordWrapping = DirectWrite.WordWrapping.Wrap;
                                    fontFamily = shape.FontFamily;
                                    fontSize = screenFontSize;
                                    bold = shape.Bold;
                                }
                                target.DrawText(shape.Caption, textFormat,
                                    new DX.RectangleF(bounds.X, bounds.Y, bounds.Width, bounds.Height), brush, D2D1.DrawTextOptions.Clip);
                                break;
                        }
                    }
                }
            }
            finally
            {
                textFormat?.Dispose();
                target.AntialiasMode = oldAntialiasMode;
                target.PopAxisAlignedClip();
            }
        }
    }
}
