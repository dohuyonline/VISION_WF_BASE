using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;


using D2D1 = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public class cShapeLineSearch : cShapeBase, IShape
    {
        #region # DEFINDED ENUM #

        public enum eInShape
        {
            Rectangle,
            Square,
            Circle
        }

        /// <summary>
        ///     도형의 핸들 명
        /// </summary>
        private enum eHandleNames
        {
            /// <summary>
            ///     상단왼쪽핸들
            /// </summary>
            TopLeft = 0,


            /// <summary>
            ///     상단중앙핸들
            /// </summary>
            TopCenter,


            /// <summary>
            ///     상단오른쪽핸들
            /// </summary>
            TopRight,
            /// <summary>
            ///     중앙오른쪽핸들
            /// </summary>
            MiddleRight,
            /// <summary>
            ///     바닥오른쪽핸들
            /// </summary>
            BottomRight,

            /// <summary>
            ///     바닥중앙핸들
            /// </summary>
            BottomCenter,
            /// <summary>
            ///     바닥왼쪽핸들
            /// </summary>
            BottomLeft,
            /// <summary>
            ///     중앙왼쪽핸들
            /// </summary>
            MiddleLeft,








            Rotation
        }
        #endregion

        public readonly eInShape InShapeType;

        public int CaliperCount { get; set; } = 6;
        public double CaliperSize { get; set; } = 10;

        public double CaliperAngle { get; set; } = 90;

        /// <summary>
        /// ROI 중심을 지나는 기준 화살표의 전체 길이를 원본 이미지 좌표로 계산합니다.
        /// 화면 확대율이나 화살촉 크기는 실제 검출 길이에 영향을 주지 않습니다.
        /// </summary>
        public static double CalculateCaliperSearchLength(double width, double height, double caliperAngle,
            eInShape shapeType = eInShape.Rectangle)
        {
            if (width <= 0 || height <= 0 || double.IsNaN(width) || double.IsInfinity(width) ||
                double.IsNaN(height) || double.IsInfinity(height) ||
                double.IsNaN(caliperAngle) || double.IsInfinity(caliperAngle)) return 0;

            double angle = cCalculate.GetRadian(caliperAngle % 360);
            double dx = Math.Abs(Math.Cos(angle));
            double dy = Math.Abs(Math.Sin(angle));
            double length;
            if (shapeType == eInShape.Circle)
            {
                double x = dx / width;
                double y = dy / height;
                length = 1 / Math.Sqrt(x * x + y * y);
            }
            else
            {
                double horizontalLength = dx < 0.000000000001 ? double.PositiveInfinity : width / dx;
                double verticalLength = dy < 0.000000000001 ? double.PositiveInfinity : height / dy;
                length = Math.Min(horizontalLength, verticalLength);
            }
            return double.IsNaN(length) || double.IsInfinity(length) ? 0 : length;
        }

        public bool SearchDirectionIsReversing { get; set; }
        #region # CONSTRUCTOR & DISTRUCTOR #



        public cShapeLineSearch()
            : this(
                DEFAULT_X, DEFAULT_Y, DEFAULT_WIDTH,
                DEFAULT_HEIGHT, DEFAULT_ANGLE, DEFAULT_NAME, eInShape.Rectangle)
        {

        }

        public cShapeLineSearch(eInShape pInShapeType)
            : this(
                cShapeRectangle.DEFAULT_X, cShapeRectangle.DEFAULT_Y, cShapeRectangle.DEFAULT_WIDTH,
                cShapeRectangle.DEFAULT_HEIGHT, cShapeRectangle.DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME, pInShapeType)
        {

        }
        public cShapeLineSearch(double pX, double pY, double pWidth, double pHeight, double pAngle, eInShape pInShapeType)
            : this(pX, pY, pWidth, pHeight, pAngle, string.Empty, pInShapeType)
        {
        }

        public cShapeLineSearch(double pX, double pY, double pWidth, double pHeight, double pAngle)
            : this(pX, pY, pWidth, pHeight, pAngle, string.Empty, eInShape.Rectangle)
        {
        }

        public cShapeLineSearch(double pX, double pY, double pWidth, double pHeight, double pAngle, string pName, eInShape pInShapeType)
        {
            InShapeType = pInShapeType;
            Initialize();
            CenterX = pX;
            CenterY = pY;
            Width = pWidth;
            Height = pHeight;
            // 영역 회전과 검색 방향 각도는 각각 독립적으로 적용합니다.
            Angle = pAngle;
            Name = pName;
            //BorderOrigin           = new GraphicsPath();
            ViewCenterMark = true;
        }
        #endregion

        // 기존 크기·회전·이동 핸들과 겹치지 않는 검색 방향 전용 번호입니다.
        private const int SearchDirectionHandleIndex = 1000;
        private const float SearchDirectionHitRadius = 8f;
        [NonSerialized]
        private double mSearchDirectionStartAngle;

        private float GetSearchDirectionMarkerSize()
        {
            // 화살촉과 조절점의 표시 크기만 계산하며 검색 길이에는 적용하지 않습니다.
            return (float)Math.Min(8, Math.Min(Width, Height) * mScale * 0.1);
        }

        private bool GetSearchDirectionArrow(out PointF start, out PointF tip)
        {
            start = PointF.Empty;
            tip = PointF.Empty;
            if (mScale <= 0 || double.IsNaN(mScale) || double.IsInfinity(mScale)) return false;
            double halfLength = CalculateCaliperSearchLength(Width, Height, CaliperAngle, InShapeType) * mScale / 2;
            if (halfLength <= 0 || double.IsInfinity(halfLength)) return false;

            // 실제 검출과 같은 원본 좌표 길이를 화면 배율로만 변환합니다.
            double searchAngle = cCalculate.GetRadian(Angle + CaliperAngle);
            double dx = Math.Cos(searchAngle) * halfLength;
            double dy = Math.Sin(searchAngle) * halfLength;
            double centerX = (CenterX + mImageDrawPoint.X) * mScale;
            double centerY = (CenterY + mImageDrawPoint.Y) * mScale;
            start = new PointF((float)(centerX - dx), (float)(centerY - dy));
            tip = new PointF((float)(centerX + dx), (float)(centerY + dy));
            return true;
        }

        private bool GetCaliperArrow(double position, out PointF start, out PointF tip, out float markerSize)
        {
            start = PointF.Empty;
            tip = PointF.Empty;
            markerSize = 0;
            if (mScale <= 0 || double.IsNaN(mScale) || double.IsInfinity(mScale)) return false;
            double halfLength = CalculateCaliperSearchLength(Width, Height, CaliperAngle, InShapeType) * mScale / 2;
            if (halfLength <= 0 || double.IsInfinity(halfLength)) return false;
            markerSize = GetSearchDirectionMarkerSize();

            double roiAngle = cCalculate.GetRadian(Angle);
            double localCenterX = (position - 0.5) * Width * mScale;
            double centerX = (CenterX + mImageDrawPoint.X) * mScale + Math.Cos(roiAngle) * localCenterX;
            double centerY = (CenterY + mImageDrawPoint.Y) * mScale + Math.Sin(roiAngle) * localCenterX;
            double searchAngle = roiAngle + cCalculate.GetRadian(CaliperAngle);
            double dx = Math.Cos(searchAngle) * halfLength;
            double dy = Math.Sin(searchAngle) * halfLength;
            // 모든 캘리퍼는 주황색 기준 화살표와 같은 길이로 검색합니다.
            start = new PointF((float)(centerX - dx), (float)(centerY - dy));
            tip = new PointF((float)(centerX + dx), (float)(centerY + dy));
            return true;
        }

        [NonSerialized]
        private sPointD[] mCaliperWidthPoints;

        private void AppendCaliperWidth(D2D1.GeometrySink sink, PointF arrowStart, PointF arrowTip)
        {
            if (CaliperSize <= 0 || double.IsNaN(CaliperSize) || double.IsInfinity(CaliperSize)) return;
            double halfSize = CaliperSize * mScale / 2;
            if (double.IsNaN(halfSize) || double.IsInfinity(halfSize)) return;
            // 폭은 SDK의 투영 방향인 ROI 기준선과 평행하게 적용합니다.
            double projectionAngle = cCalculate.GetRadian(Angle);
            double offsetX = Math.Cos(projectionAngle) * halfSize;
            double offsetY = Math.Sin(projectionAngle) * halfSize;

            // 검색 각도가 기울면 공통 검색 길이와 투영 폭으로 평행사변형 영역을 만듭니다.
            mCaliperWidthPoints = mCaliperWidthPoints ?? new sPointD[4];
            mCaliperWidthPoints[0] = new sPointD(arrowStart.X + offsetX, arrowStart.Y + offsetY);
            mCaliperWidthPoints[1] = new sPointD(arrowTip.X + offsetX, arrowTip.Y + offsetY);
            mCaliperWidthPoints[2] = new sPointD(arrowTip.X - offsetX, arrowTip.Y - offsetY);
            mCaliperWidthPoints[3] = new sPointD(arrowStart.X - offsetX, arrowStart.Y - offsetY);
            for (int i = 0; i < 4; i++)
            {
                sPointD point = mCaliperWidthPoints[i];
                DMath.RawVector2 displayPoint = new DMath.RawVector2((float)point.X, (float)point.Y);
                if (i == 0) sink.BeginFigure(displayPoint, D2D1.FigureBegin.Hollow);
                else sink.AddLine(displayPoint);
            }
            sink.EndFigure(D2D1.FigureEnd.Closed);
        }

        public override void Draw(sPointD pImagePoint, double pScale)
        {
            base.Draw(pImagePoint, pScale);
            if (!IsVisible || RenderTarget == null || RenderTarget.IsDisposed ||
                !GetSearchDirectionArrow(out PointF start, out PointF tip)) return;

            float dx = tip.X - start.X;
            float dy = tip.Y - start.Y;
            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length <= 0) return;
            dx /= length;
            dy /= length;
            float inset = GetSearchDirectionMarkerSize();
            float headLength = Math.Min(9f, length * 0.25f);
            float headHalfWidth = Math.Min(6f, Math.Min(inset * 0.75f, headLength * 0.65f));
            float lineWidth = Math.Min(2f, inset * 0.25f);
            PointF center = new PointF((start.X + tip.X) / 2, (start.Y + tip.Y) / 2);
            using (D2D1.SolidColorBrush brush = new D2D1.SolidColorBrush(RenderTarget, SharpDX.Color.Orange))
            {
                RenderTarget.DrawLine(new DMath.RawVector2(start.X, start.Y), new DMath.RawVector2(tip.X, tip.Y), brush, lineWidth);
                RenderTarget.DrawLine(new DMath.RawVector2(tip.X, tip.Y),
                    new DMath.RawVector2(tip.X - dx * headLength - dy * headHalfWidth,
                        tip.Y - dy * headLength + dx * headHalfWidth), brush, lineWidth);
                RenderTarget.DrawLine(new DMath.RawVector2(tip.X, tip.Y),
                    new DMath.RawVector2(tip.X - dx * headLength + dy * headHalfWidth,
                        tip.Y - dy * headLength - dx * headHalfWidth), brush, lineWidth);
                float centerRadius = Math.Min(3f, inset * 0.4f);
                RenderTarget.FillEllipse(new D2D1.Ellipse(new DMath.RawVector2(center.X, center.Y), centerRadius, centerRadius), brush);
                if (IsSelected && UseTranform)
                {
                    float handleRadius = Math.Min(7f, inset * 0.85f);
                    // ROI 테두리의 크기 조절점과 겹치지 않도록 방향 조절 원은 몸통 안쪽에 둡니다.
                    float handleOffset = Math.Min(length * 0.25f, headLength + handleRadius);
                    RenderTarget.DrawEllipse(new D2D1.Ellipse(new DMath.RawVector2(
                        tip.X - dx * handleOffset, tip.Y - dy * handleOffset), handleRadius, handleRadius), brush, lineWidth * 0.75f);
                }
            }
        }

        public override int Contains(Point pPoint, bool pSelect = false)
        {
            // 기존 ROI의 크기 및 회전 핸들은 검색 방향 화살표보다 먼저 선택합니다.
            int roiHandle = base.Contains(pPoint, pSelect);
            if (roiHandle >= 0 && HandleGeometry != null && roiHandle < HandleGeometry.Length)
                return roiHandle;

            if (IsVisible && UseTranform && GetSearchDirectionArrow(out PointF start, out PointF tip))
            {
                float dx = tip.X - start.X;
                float dy = tip.Y - start.Y;
                float lengthSquared = dx * dx + dy * dy;
                float centerX = (start.X + tip.X) / 2;
                float centerY = (start.Y + tip.Y) / 2;
                float centerDistanceX = pPoint.X - centerX;
                float centerDistanceY = pPoint.Y - centerY;
                // 중심점은 ROI 이동용으로 남겨 두어 화살표가 이동 조작을 가리지 않게 합니다.
                if (centerDistanceX * centerDistanceX + centerDistanceY * centerDistanceY < SearchDirectionHitRadius * SearchDirectionHitRadius)
                    return roiHandle;
                if (lengthSquared > 0)
                {
                    float position = ((pPoint.X - start.X) * dx + (pPoint.Y - start.Y) * dy) / lengthSquared;
                    position = Math.Max(0f, Math.Min(1f, position));
                    float distanceX = pPoint.X - (start.X + dx * position);
                    float distanceY = pPoint.Y - (start.Y + dy * position);
                    if (distanceX * distanceX + distanceY * distanceY <= SearchDirectionHitRadius * SearchDirectionHitRadius)
                    {
                        Cursor.Current = Cursors.Hand;
                        if (pSelect) SelectedHandleIndex = SearchDirectionHandleIndex;
                        return SearchDirectionHandleIndex;
                    }
                }
            }
            return roiHandle;
        }

        public override void Transform(Point pLocation, Point pDragpoint, sPointD pImagePoint, double pScale)
        {
            if (SelectedHandleIndex != SearchDirectionHandleIndex)
            {
                base.Transform(pLocation, pDragpoint, pImagePoint, pScale);
                return;
            }
            if (!UseTranform) return;
            if (pLocation == pDragpoint)
            {
                mSearchDirectionStartAngle = CaliperAngle;
                return;
            }

            mImageDrawPoint = pImagePoint;
            mScale = pScale;
            if (!GetSearchDirectionArrow(out PointF start, out PointF tip)) return;
            double centerX = (start.X + tip.X) / 2;
            double centerY = (start.Y + tip.Y) / 2;
            double startX = pLocation.X - centerX;
            double startY = pLocation.Y - centerY;
            double dx = pDragpoint.X - centerX;
            double dy = pDragpoint.Y - centerY;
            if (dx * dx + dy * dy < 9 || startX * startX + startY * startY < 9) return;

            // 잡은 위치의 회전량만 더해 꼬리 쪽을 드래그해도 180도 반전되지 않게 합니다.
            double change = cCalculate.GetDegree(Math.Atan2(dy, dx) - Math.Atan2(startY, startX));
            double searchAngle = mSearchDirectionStartAngle + change;
            CaliperAngle = (searchAngle % 360 + 360) % 360;
        }

        #region  # OVERRIDE METHODS #

        protected override void Initialize()
        {
            // CenterAngleOffset = -90;
            HandleCount = 4;
            if (InShapeType == eInShape.Circle) AvailableAngle = false;
            RotateHandleIdx = (int)eHandleNames.Rotation;
        }
        protected override sPointD[] CreateHandlePoints()
        {
            sPointD[] handlePointD = new sPointD[RotateHandleIdx != -1 ? Enum.GetValues(typeof(eHandleNames)).Length : Enum.GetValues(typeof(eHandleNames)).Length - 1];
            handlePointD[(int)eHandleNames.TopLeft] = new sPointD(CenterX - Width / 2, CenterY - Height / 2);
            handlePointD[(int)eHandleNames.TopCenter] = new sPointD(CenterX, CenterY - Height / 2);
            handlePointD[(int)eHandleNames.TopRight] = new sPointD(CenterX + Width / 2, CenterY - Height / 2);
            handlePointD[(int)eHandleNames.MiddleRight] = new sPointD(CenterX + Width / 2, CenterY);
            handlePointD[(int)eHandleNames.BottomRight] = new sPointD(CenterX + Width / 2, CenterY + Height / 2);
            handlePointD[(int)eHandleNames.BottomCenter] = new sPointD(CenterX, CenterY + Height / 2);
            handlePointD[(int)eHandleNames.BottomLeft] = new sPointD(CenterX - Width / 2, CenterY + Height / 2);
            handlePointD[(int)eHandleNames.MiddleLeft] = new sPointD(CenterX - Width / 2, CenterY);

            if (AvailableAngle)
            {
                handlePointD[(int)eHandleNames.Rotation] = new sPointD(CenterX, (CenterY - Height / 2 - HandleSize * 2 / mScale));
            }

            return handlePointD;
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            BorderGeometry?.Dispose();
            if (InShapeType == eInShape.Circle)
            {
                DMath.RawVector2 center = new DMath.RawVector2((float)CenterX, (float)CenterY);
                D2D1.Ellipse ellipse = new D2D1.Ellipse(center, (float)Width / 2, (float)Height / 2);
                BorderGeometry = new D2D1.EllipseGeometry(RenderTarget.Factory, ellipse);
            }
            else
            {
                D2D1.PathGeometry path = new D2D1.PathGeometry(RenderTarget.Factory);
                try
                {
                    using (D2D1.GeometrySink sink = path.Open())
                    {
                        PointF topLeft = pHandlePoint[(int)eHandleNames.TopLeft];
                        PointF topRight = pHandlePoint[(int)eHandleNames.TopRight];
                        PointF bottomRight = pHandlePoint[(int)eHandleNames.BottomRight];
                        PointF bottomLeft = pHandlePoint[(int)eHandleNames.BottomLeft];
                        sink.BeginFigure(new DMath.RawVector2(topLeft.X, topLeft.Y), D2D1.FigureBegin.Hollow);
                        sink.AddLine(new DMath.RawVector2(topRight.X, topRight.Y));
                        sink.AddLine(new DMath.RawVector2(bottomRight.X, bottomRight.Y));
                        sink.AddLine(new DMath.RawVector2(bottomLeft.X, bottomLeft.Y));
                        sink.EndFigure(D2D1.FigureEnd.Closed);

                        PointF start = pHandlePoint[(int)eHandleNames.MiddleLeft];
                        PointF end = pHandlePoint[(int)eHandleNames.MiddleRight];
                        sink.BeginFigure(new DMath.RawVector2(start.X, start.Y), D2D1.FigureBegin.Hollow);
                        sink.AddLine(new DMath.RawVector2(end.X, end.Y));
                        sink.EndFigure(D2D1.FigureEnd.Open);

                        // 캘리퍼 검색 각도는 회전된 기준선에 대한 상대각도이며 90도는 기준선에 수직입니다.
                        if (CaliperCount > 0 && !double.IsNaN(CaliperAngle) && !double.IsInfinity(CaliperAngle))
                        {
                            double direction = Math.Atan2(end.Y - start.Y, end.X - start.X)
                                + cCalculate.GetRadian(CaliperAngle);
                            float dx = (float)Math.Cos(direction);
                            float dy = (float)Math.Sin(direction);

                            // 각 캘리퍼의 화살표와 폭 사각형에 동일한 공통 검색 길이를 적용합니다.
                            for (int i = 0; i < CaliperCount; i++)
                            {
                                double position = (i + 0.5) / CaliperCount;
                                if (!GetCaliperArrow(position, out PointF arrowStart, out PointF arrowTip, out float inset)) continue;
                                double lengthX = arrowTip.X - arrowStart.X;
                                double lengthY = arrowTip.Y - arrowStart.Y;
                                float length = (float)Math.Sqrt(lengthX * lengthX + lengthY * lengthY);
                                if (length <= 0) continue;
                                AppendCaliperWidth(sink, arrowStart, arrowTip);
                                float headLength = Math.Min(5f, length * 0.25f);
                                float headHalfWidth = Math.Min(4f, Math.Min(inset * 0.75f, headLength * 0.8f));
                                float headX = arrowTip.X - dx * headLength;
                                float headY = arrowTip.Y - dy * headLength;

                                sink.BeginFigure(new DMath.RawVector2(arrowStart.X, arrowStart.Y), D2D1.FigureBegin.Hollow);
                                sink.AddLine(new DMath.RawVector2(arrowTip.X, arrowTip.Y));
                                sink.EndFigure(D2D1.FigureEnd.Open);

                                sink.BeginFigure(new DMath.RawVector2(headX - dy * headHalfWidth, headY + dx * headHalfWidth), D2D1.FigureBegin.Hollow);
                                sink.AddLine(new DMath.RawVector2(arrowTip.X, arrowTip.Y));
                                sink.AddLine(new DMath.RawVector2(headX + dy * headHalfWidth, headY - dx * headHalfWidth));
                                sink.EndFigure(D2D1.FigureEnd.Open);
                            }
                        }
                        sink.Close();
                    }
                    BorderGeometry = path;
                }
                catch
                {
                    path.Dispose();
                    throw;
                }
            }

            UpdateBorderGraphicsPath(pHandlePoint);
        }

        protected void UpdateBorderGraphicsPath(PointF[] pHandlePoint)
        {
            mBorderGraphic = mBorderGraphic ?? new GraphicsPath();
            mBorderGraphic.Reset();
            if (InShapeType == eInShape.Circle)
            {
                mBorderGraphic.AddEllipse(RectangleF.FromLTRB(pHandlePoint[(int)eHandleNames.TopLeft].X, pHandlePoint[(int)eHandleNames.TopLeft].Y,
                                           pHandlePoint[(int)eHandleNames.BottomRight].X, pHandlePoint[(int)eHandleNames.BottomRight].Y));
            }
            else
            {
                mBorderGraphic.AddLines(new[]
                                    {
                                        pHandlePoint[(int) eHandleNames.TopLeft], pHandlePoint[(int) eHandleNames.TopRight],
                                        pHandlePoint[(int) eHandleNames.BottomRight], pHandlePoint[(int) eHandleNames.BottomLeft]
                                    });
            }
            mBorderGraphic.CloseFigure();

        }

        protected override double SetGuidePoints(int pHandleIndex, PointF pStartPoint, PointF pMovingPoint)
        {
            // 시작점과 도형의 원형을 복사
            if (pStartPoint.Equals(mMatchingPoint) == false)
            {
                mMatchingPoint = pStartPoint;
                mGuideX = CenterX;
                mGuideY = CenterY;
                mGuideWidth = Width;
                mGuideHeight = Height;
            }

            return 0;
        }

        /// <summary>
        ///     마우스로 형태를 바꿈
        /// </summary>
        /// <param name="pHandleIndex">핸들의 인덱스</param>
        /// <param name="pStartPoint"></param>
        /// <param name="pMovingPoint"></param>
        protected override void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset)
        {
            //bool IsShiftDown = Convert.ToBoolean(System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Shift);

            eHandleNames HandleName = (eHandleNames)pHandleIndex;

            sPointD deltaT;
            if (IsShiftDown) pDelta *= 2;
            //핸들인덱스에 따른 처리
            switch (HandleName)
            {
                /* 크기 수정 */
                case eHandleNames.TopLeft:
                case eHandleNames.TopRight:
                case eHandleNames.BottomLeft:
                case eHandleNames.BottomRight:
                    {
                        Width = HandleName == eHandleNames.TopLeft || HandleName == eHandleNames.BottomLeft ? mGuideWidth - pDelta.X : mGuideWidth + pDelta.X;

                        Height = HandleName == eHandleNames.TopLeft || HandleName == eHandleNames.TopRight ? Height = mGuideHeight - pDelta.Y : Height = mGuideHeight + pDelta.Y;
                        break;
                    }
                case eHandleNames.MiddleLeft:
                case eHandleNames.MiddleRight:


                    if (InShapeType == eInShape.Circle || InShapeType == eInShape.Square)
                    {
                        Height = MIN_HEIGHT;
                    }
                    Width = HandleName == eHandleNames.MiddleLeft ? mGuideWidth - pDelta.X : mGuideWidth + pDelta.X;
                    pDelta.Y = 0;
                    break;

                case eHandleNames.TopCenter:
                case eHandleNames.BottomCenter:
                    {

                        if (InShapeType == eInShape.Circle || InShapeType == eInShape.Square)
                        {
                            Width = MIN_WIDTH;
                            //  if (IsShiftDown) pDelta.Y *= 2;
                        }
                        Height = HandleName == eHandleNames.TopCenter ? Height = mGuideHeight - pDelta.Y : Height = mGuideHeight + pDelta.Y;
                        pDelta.X = 0;
                        break;
                    }
            }

            if (InShapeType == eInShape.Square || InShapeType == eInShape.Circle)
            {
                Width = Math.Max(Height, Width);
                Height = Width;
            }

            Width = Width >= MIN_WIDTH ? Width : MIN_WIDTH;
            Height = Height >= MIN_HEIGHT ? Height : MIN_HEIGHT;

            if (IsShiftDown == false)
            {
                deltaT = HandleName == eHandleNames.TopLeft ? cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(mGuideWidth - Width, mGuideHeight - Height))
                        : HandleName == eHandleNames.BottomLeft ? cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(mGuideWidth - Width, Height - mGuideHeight))
                        : HandleName == eHandleNames.TopRight ? cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(Width - mGuideWidth, mGuideHeight - Height))
                        : HandleName == eHandleNames.BottomRight ? cCalculate.Rotate(cCalculate.GetRadian(Angle), new sPointD(Width - mGuideWidth, Height - mGuideHeight))
                        : deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle), pDelta);

                Center = new sPointD(mGuideX + deltaT.X / 2, mGuideY + deltaT.Y / 2);
            }
        }

        #endregion

    }
}
