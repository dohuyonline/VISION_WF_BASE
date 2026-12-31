using System;
using System.Drawing;
using System.Drawing.Drawing2D;


using D2D1 = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public class cShapeBaseQuadrangle : cShapeBase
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

        #region # CONSTRUCTOR & DISTRUCTOR #



        public cShapeBaseQuadrangle()
            : this(
                DEFAULT_X, DEFAULT_Y, DEFAULT_WIDTH,
                DEFAULT_HEIGHT, DEFAULT_ANGLE, DEFAULT_NAME, eInShape.Rectangle)
        {

        }

        public cShapeBaseQuadrangle(eInShape pInShapeType)
            : this(
                cShapeRectangle.DEFAULT_X, cShapeRectangle.DEFAULT_Y, cShapeRectangle.DEFAULT_WIDTH,
                cShapeRectangle.DEFAULT_HEIGHT, cShapeRectangle.DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME, pInShapeType)
        {

        }
        public cShapeBaseQuadrangle(double pX, double pY, double pWidth, double pHeight, double pAngle, eInShape pInShapeType)
            : this(pX, pY, pWidth, pHeight, pAngle, string.Empty, pInShapeType)
        {
        }

        public cShapeBaseQuadrangle(double pX, double pY, double pWidth, double pHeight, double pAngle, string pName, eInShape pInShapeType)
        {
            InShapeType = pInShapeType;
            Initialize();
            CenterX = pX;
            CenterY = pY;
            Width = pWidth;
            Height = pHeight;
            Angle = pAngle;
            Name = pName;
            //BorderOrigin           = new GraphicsPath();
            ViewCenterMark = true;
        }
        #endregion

        #region  # OVERRIDE METHODS #

        protected override void Initialize()
        {
            // CenterAngleOffset = -90;
            HandleCount = 8;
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


            if (InShapeType == eInShape.Circle)
            {
                DMath.RawVector2 center = new DMath.RawVector2((float)CenterX, (float)CenterY);

                D2D1.Ellipse ellipse = new D2D1.Ellipse(center, (float)Width / 2, (float)Height / 2);
                D2D1.EllipseGeometry eGeometry = new D2D1.EllipseGeometry(RenderTarget.Factory, ellipse);
                BorderGeometry = eGeometry;
            }
            else
            {
                D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
                D2D1.GeometrySink sink = pathG.Open();
                sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.TopLeft].X, pHandlePoint[(int)eHandleNames.TopLeft].Y), D2D1.FigureBegin.Filled);
                sink.AddLine(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.TopRight].X, pHandlePoint[(int)eHandleNames.TopRight].Y));
                sink.AddLine(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.BottomRight].X, pHandlePoint[(int)eHandleNames.BottomRight].Y));
                sink.AddLine(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.BottomLeft].X, pHandlePoint[(int)eHandleNames.BottomLeft].Y));
                sink.EndFigure(D2D1.FigureEnd.Closed);
                sink.Close();

                BorderGeometry = pathG;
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
