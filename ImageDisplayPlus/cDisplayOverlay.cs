using System;
using System.Drawing;

namespace ImageDisplayPlus
{
    /// <summary>
    /// 검사 결과 표시용 도형입니다. 원본 이미지 좌표와 색상만 보관하며 픽셀 버퍼를 만들지 않습니다.
    /// 생성 후에는 내용을 변경할 수 없고, 검사 객체나 이미지의 수명에 의존하지 않습니다.
    /// </summary>
    public sealed class cDisplayOverlay
    {
        internal enum ShapeKind { Line, Polygon, Rectangle, Text, Cross }

        internal ShapeKind Kind { get; private set; }
        internal PointF[] Points { get; private set; }
        internal RectangleF Bounds { get; private set; }
        internal Color Color { get; private set; }
        internal float LineWidth { get; private set; }
        internal string Caption { get; private set; }
        internal string FontFamily { get; private set; }
        internal float FontSize { get; private set; }
        internal bool Bold { get; private set; }
        internal bool IsViewportFixed { get; private set; }
        internal Color BackgroundColor { get; private set; }
        internal SizeF ScreenSize { get; private set; }
        internal float RotationRadians { get; private set; }
        internal bool IsScreenSized { get { return ScreenSize.Width > 0 && ScreenSize.Height > 0; } }
        internal string SelectionGroup { get; private set; }
        internal cDisplayOverlay SelectedHeader { get; private set; }
        internal bool IsSelectionHeader { get; private set; }
        internal bool IsSelectionHighlight { get; private set; }

        private cDisplayOverlay() { }

        /// <summary>끝점은 원본 이미지 좌표이며 선 두께는 화면 픽셀 단위입니다.</summary>
        public static cDisplayOverlay Line(PointF start, PointF end, Color color, float width)
        {
            return CreatePath(ShapeKind.Line, new[] { start, end }, color, width);
        }

        /// <summary>연속된 점을 순서대로 연결하고 시작점과 끝점은 자동으로 닫지 않습니다.</summary>
        public static cDisplayOverlay Polyline(PointF[] points, Color color, float width)
        {
            if (points == null || points.Length < 2) throw new ArgumentException("도형에는 두 개 이상의 점이 필요합니다.", nameof(points));
            return CreatePath(ShapeKind.Line, (PointF[])points.Clone(), color, width);
        }

        /// <summary>꼭짓점은 원본 이미지 좌표이며 선 두께는 화면 픽셀 단위입니다.</summary>
        public static cDisplayOverlay Polygon(PointF[] points, Color color, float width)
        {
            if (points == null || points.Length < 2) throw new ArgumentException("도형에는 두 개 이상의 점이 필요합니다.", nameof(points));
            return CreatePath(ShapeKind.Polygon, (PointF[])points.Clone(), color, width);
        }

        /// <summary>같은 검색의 선택 영역과 연결할 상단 정보를 독립된 불변 객체로 만듭니다.</summary>
        public static cDisplayOverlay SelectionHeader(cDisplayOverlay header, string group)
        {
            if (header == null || !header.IsViewportFixed) throw new ArgumentException("화면 고정 상단 정보가 필요합니다.", nameof(header));
            if (string.IsNullOrEmpty(group)) throw new ArgumentException("선택 그룹이 필요합니다.", nameof(group));
            var copy = (cDisplayOverlay)header.MemberwiseClone();
            copy.SelectionGroup = group;
            copy.IsSelectionHeader = true;
            return copy;
        }

        /// <summary>검출 영역의 원본 좌표와 선택 시 표시할 상단 정보만 복사합니다.</summary>
        public static cDisplayOverlay SelectionRegion(PointF[] points, string group, cDisplayOverlay selectedHeader)
        {
            if (points == null || points.Length < 3) throw new ArgumentException("선택 영역에는 세 개 이상의 점이 필요합니다.", nameof(points));
            var region = Polygon(points, Color.Transparent, 1f);
            region.SelectionGroup = group;
            region.SelectedHeader = SelectionHeader(selectedHeader, group);
            return region;
        }

        internal cDisplayOverlay CreateSelectionHighlight()
        {
            var highlight = Polygon(Points, Color.Gold, 3f);
            highlight.SelectionGroup = SelectionGroup;
            highlight.IsSelectionHighlight = true;
            return highlight;
        }

        private static cDisplayOverlay CreatePath(ShapeKind kind, PointF[] points, Color color, float width)
        {
            if (width <= 0 || float.IsNaN(width) || float.IsInfinity(width))
                throw new ArgumentOutOfRangeException(nameof(width));
            float left = points[0].X, right = left, top = points[0].Y, bottom = top;
            foreach (PointF point in points)
            {
                left = Math.Min(left, point.X);
                right = Math.Max(right, point.X);
                top = Math.Min(top, point.Y);
                bottom = Math.Max(bottom, point.Y);
            }
            return new cDisplayOverlay
            {
                Kind = kind, Points = points, Color = color, LineWidth = width,
                Bounds = RectangleF.FromLTRB(left, top, right, bottom)
            };
        }

        public static cDisplayOverlay FillRectangle(RectangleF bounds, Color color)
        {
            return new cDisplayOverlay { Kind = ShapeKind.Rectangle, Bounds = bounds, Color = color };
        }

        /// <summary>중심만 원본 좌표로 보관하고 십자 전체 길이와 두께는 화면 픽셀로 유지합니다.</summary>
        public static cDisplayOverlay Cross(PointF center, float size, Color color, float width,
            float rotationRadians = 0)
        {
            ValidateScreenAnchor(center, new SizeF(size, size));
            if (width <= 0 || float.IsNaN(width) || float.IsInfinity(width))
                throw new ArgumentOutOfRangeException(nameof(width));
            if (float.IsNaN(rotationRadians) || float.IsInfinity(rotationRadians))
                throw new ArgumentOutOfRangeException(nameof(rotationRadians));
            return new cDisplayOverlay
            {
                Kind = ShapeKind.Cross, Points = new[] { center }, Bounds = new RectangleF(center, SizeF.Empty),
                Color = color, LineWidth = width, ScreenSize = new SizeF(size, size), RotationRadians = rotationRadians
            };
        }

        /// <summary>원본 좌표의 중심에 화면 픽셀 크기의 글자와 표시 영역을 배치합니다.</summary>
        public static cDisplayOverlay ScreenText(string text, PointF center, SizeF screenSize,
            Color color, float fontSize, string fontFamily = "굴림", bool bold = true)
        {
            ValidateScreenAnchor(center, screenSize);
            cDisplayOverlay overlay = Text(text, new RectangleF(center, SizeF.Empty), color, fontSize, fontFamily, bold);
            overlay.ScreenSize = screenSize;
            return overlay;
        }

        /// <summary>화면 좌표에 글자를 왼쪽 위부터 표시합니다. 줄바꿈 시 높이를 남은 화면 안에서 확장합니다.</summary>
        public static cDisplayOverlay ViewportText(string text, RectangleF screenBounds,
            Color color, float fontSize, string fontFamily = "맑은 고딕", bool bold = true,
            Color? backgroundColor = null)
        {
            ValidateScreenAnchor(screenBounds.Location, screenBounds.Size);
            if (float.IsNaN(screenBounds.Right) || float.IsInfinity(screenBounds.Right)
                || float.IsNaN(screenBounds.Bottom) || float.IsInfinity(screenBounds.Bottom))
                throw new ArgumentOutOfRangeException(nameof(screenBounds));
            cDisplayOverlay overlay = Text(text, screenBounds, color, fontSize, fontFamily, bold);
            overlay.IsViewportFixed = true;
            overlay.BackgroundColor = backgroundColor ?? Color.Transparent;
            return overlay;
        }

        private static void ValidateScreenAnchor(PointF center, SizeF size)
        {
            if (float.IsNaN(center.X) || float.IsInfinity(center.X) ||
                float.IsNaN(center.Y) || float.IsInfinity(center.Y))
                throw new ArgumentOutOfRangeException(nameof(center));
            if (size.Width <= 0 || size.Height <= 0 || float.IsNaN(size.Width) || float.IsInfinity(size.Width) ||
                float.IsNaN(size.Height) || float.IsInfinity(size.Height))
                throw new ArgumentOutOfRangeException(nameof(size));
        }

        /// <summary>글자 크기는 원본 이미지 좌표의 픽셀 단위입니다.</summary>
        public static cDisplayOverlay Text(string text, RectangleF bounds, Color color, float fontSize,
            string fontFamily = "굴림", bool bold = true)
        {
            if (fontSize <= 0 || float.IsNaN(fontSize) || float.IsInfinity(fontSize))
                throw new ArgumentOutOfRangeException(nameof(fontSize));
            return new cDisplayOverlay
            {
                Kind = ShapeKind.Text, Bounds = bounds, Color = color, Caption = text ?? string.Empty,
                FontSize = fontSize, FontFamily = string.IsNullOrWhiteSpace(fontFamily) ? "굴림" : fontFamily,
                Bold = bold
            };
        }
    }
}
