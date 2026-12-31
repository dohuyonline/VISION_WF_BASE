using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeParallelogram : cShapeBase, IShape
    {
        #region # DEFINDED ENUM #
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
            ///     중앙왼쪽핸들
            /// </summary>
            MiddleLeft,

            /// <summary>
            ///     중앙오른쪽핸들
            /// </summary>
            MiddleRight,

            /// <summary>
            ///     바닥왼쪽핸들
            /// </summary>
            BottomLeft,

            /// <summary>
            ///     바닥중앙핸들
            /// </summary>
            BottomCenter,

            /// <summary>
            ///     바닥오른쪽핸들
            /// </summary>
            BottomRight,
            Rotation
        }

        #endregion

        #region # PROPERTIES #
        /// <summary>
        ///     절인부 각도
        /// </summary>
        public double RoundAngle { get; set; }


        #endregion


        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapeParallelogram()
            : this(
                DEFAULT_X, DEFAULT_Y,DEFAULT_WIDTH,DEFAULT_HEIGHT,
                DEFAULT_ANGLE,
                85, DEFAULT_NAME)
        {
        }

        public cShapeParallelogram(int pX, int pY, double pWidth, double pHeight, double pAngle, double pRoundangle)
            : this(pX, pY, pWidth, pHeight, pAngle, pRoundangle, string.Empty)
        {
        }

        public cShapeParallelogram(int pX, int pY, double pWidth, double pHeight, double pAngle, double pRoundangle,
                                   string pName)
        {
            CenterX = pX;
            CenterY = pY;
            Width = pWidth;
            Height = pHeight;
            Angle = pAngle;
            ViewCenterMark = true;
            RoundAngle = cCalculate.GetRadian(pRoundangle);
            Name = pName;
        }


        #endregion

        #region  # OVERRIDE METHODS #

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>
        protected override void Initialize()
        {

            HandleCount = 4;
            RotateHandleIdx = (int)eHandleNames.Rotation;

        }

        protected override sPointD[] CreateHandlePoints()
        {
            double XOffset = Height / Math.Tan(RoundAngle);

            var topLeft = new sPointD(CenterX - Width / 2 + XOffset /2, CenterY - Height /2);
            var topRight = new sPointD(topLeft.X + Width, CenterY - Height / 2);

            var bottomLeft = new sPointD(CenterX - Width / 2 - XOffset /2, CenterY + Height / 2);
            var bottomRight = new sPointD(bottomLeft.X + Width, CenterY + Height / 2);
       
            sPointD[] handlePointD = new sPointD[Enum.GetValues(typeof(eHandleNames)).Length];

            handlePointD[(int)eHandleNames.TopLeft] = new sPointD(topLeft.X, topLeft.Y);
            handlePointD[(int)eHandleNames.TopRight] = new sPointD(topRight.X, topRight.Y);
            handlePointD[(int)eHandleNames.BottomLeft] = new sPointD(bottomLeft.X, bottomLeft.Y);
            handlePointD[(int)eHandleNames.BottomRight] = new sPointD(bottomRight.X, bottomRight.Y);


            handlePointD[(int)eHandleNames.TopCenter] = new sPointD((topLeft.X + (topRight.X - topLeft.X) / 2), (topLeft.Y + (topRight.Y - topLeft.Y) / 2));
            handlePointD[(int)eHandleNames.MiddleLeft] = new sPointD((CenterX - Width / 2), CenterY);
            handlePointD[(int)eHandleNames.MiddleRight] = new sPointD((CenterX + Width / 2), CenterY);
            handlePointD[(int)eHandleNames.BottomCenter] = new sPointD((bottomLeft.X + (bottomRight.X - bottomLeft.X) / 2), (int)(bottomRight.Y + (bottomRight.Y - bottomLeft.Y) / 2));

            handlePointD[(int)eHandleNames.Rotation] = new sPointD(handlePointD[(int)eHandleNames.TopCenter].X, handlePointD[(int)eHandleNames.TopCenter].Y - HandleSize * 2 / mScale);

            return handlePointD;
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.TopLeft    ].X, pHandlePoint[(int)eHandleNames.TopLeft    ].Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.TopRight   ].X, pHandlePoint[(int)eHandleNames.TopRight   ].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.BottomRight].X, pHandlePoint[(int)eHandleNames.BottomRight].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.BottomLeft ].X, pHandlePoint[(int)eHandleNames.BottomLeft ].Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);
            sink.Close();
                
            BorderGeometry = pathG;

            UpdateBorderGraphicsPath(pHandlePoint);
        }
        private void UpdateBorderGraphicsPath(PointF[] pHandlePoint)
        {
            mBorderGraphic = mBorderGraphic ?? new GraphicsPath();
            mBorderGraphic.Reset();
            mBorderGraphic.AddLines(new[]
                                    {
                                        pHandlePoint[(int) eHandleNames.TopLeft], pHandlePoint[(int) eHandleNames.TopRight],
                                        pHandlePoint[(int) eHandleNames.BottomRight], pHandlePoint[(int) eHandleNames.BottomLeft]
                                    });
            mBorderGraphic.CloseFigure();
        }

        /// <summary>
        /// 도형의 변환을 위해 가이드 포인트를 생성하고 위치 이동 각도 Offset을 리턴한다.
        /// </summary>
        /// <returns>위치 이동 각도 Offset</returns>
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
                mGuideAngle = Angle;
            }

            return 0;
            //return AngleOffset;
        }

        /// <summary>
        /// 도형의 크기 변경을 실행한다.
        /// </summary>
        /// <param name="pHandleIndex">선택된 핸들의 IDX</param>
        /// <param name="pDelta">마우스 포인터가 이동한 위치</param>
        protected override void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset)
        {
       
            sPointD deltaT;
            eHandleNames HandleName = (eHandleNames)pHandleIndex;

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
                    

                        Height = HandleName == eHandleNames.TopLeft || HandleName == eHandleNames.TopRight ? mGuideHeight - pDelta.Y : mGuideHeight + pDelta.Y;

                        double A = mGuideHeight / Math.Tan(RoundAngle) - Height / Math.Tan(RoundAngle);
                        Width = HandleName == eHandleNames.TopLeft || HandleName == eHandleNames.BottomLeft ? mGuideWidth - pDelta.X  : mGuideWidth + pDelta.X;


                        Width +=   HandleName == eHandleNames.BottomLeft || HandleName == eHandleNames.TopRight ? A: -A;

                        if (HandleName == eHandleNames.TopLeft) pDelta =  new sPointD(mGuideWidth - Width - A, mGuideHeight - Height);
                        else if (HandleName == eHandleNames.BottomLeft) pDelta =  new sPointD(mGuideWidth - Width + A, Height - mGuideHeight);
                        else if (HandleName == eHandleNames.TopRight) pDelta =  new sPointD(Width - mGuideWidth - A, mGuideHeight - Height);
                        else if (HandleName == eHandleNames.BottomRight) pDelta =  new sPointD(Width - mGuideWidth + A, Height - mGuideHeight);
                        
                        break;
                    }

                case eHandleNames.MiddleLeft:
                case eHandleNames.MiddleRight:

                    Width = HandleName == eHandleNames.MiddleLeft ? mGuideWidth - pDelta.X : mGuideWidth + pDelta.X;
                    pDelta.Y = 0;
                    break;

                case eHandleNames.TopCenter:
                case eHandleNames.BottomCenter:
                    {
   
                        Height = HandleName == eHandleNames.TopCenter ? Height = mGuideHeight - pDelta.Y : Height = mGuideHeight + pDelta.Y;
                        pDelta.X = HandleName == eHandleNames.TopCenter ? Height / Math.Tan(RoundAngle) - mGuideHeight / Math.Tan(RoundAngle)
                            : mGuideHeight / Math.Tan(RoundAngle) - Height / Math.Tan(RoundAngle);
                        break;
                    }
            }

            if (Width < MIN_WIDTH) { Width = MIN_WIDTH; return; }
            if (Height < MIN_HEIGHT) { Height = MIN_HEIGHT; return; }


            if (IsShiftDown == false)
            {

                  deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle), pDelta);
                Center = new sPointD(mGuideX + deltaT.X / 2, mGuideY + deltaT.Y / 2);
            }
        }





        #endregion

    }
}