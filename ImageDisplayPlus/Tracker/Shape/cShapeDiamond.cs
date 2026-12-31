using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeDiamond : cShapeBase, IShape
    {
        #region # DEFINDED ENUM #

        /// <summary>
        ///     도형의 핸들 명
        /// </summary>
        private enum eHandleNames
        {
            /// <summary>
            ///     상단핸들
            /// </summary>
            Top = 0,

            /// <summary>
            ///     왼쪽핸들
            /// </summary>
            Left,

            /// <summary>
            ///     오른쪽핸들
            /// </summary>
            Right,

            /// <summary>
            ///     하단핸들
            /// </summary>
            Bottom,

            /// <summary>
            ///     상단오른쪽 각도조절 핸들
            /// </summary>
            TopRightCenter,

            /// <summary>
            ///     하단오른쪽 각도조절 핸들
            /// </summary>
            BottomRightCenter,

            /// <summary>
            ///     하단왼쪽 각도조절 핸들
            /// </summary>
            BottomLeftCenter,

            /// <summary>
            ///     상단왼쪽 각도조절 핸들
            /// </summary>
            TopLeftCenter,

            Rotation
        }

        #endregion

        #region # DEFINDED MEMBERS #
        private double mW;
        private double mH;
        private double mGuideLen;
        #endregion

        #region # PROPERTIES #

        /// <summary>
        ///     절인부 각도
        /// </summary>
        public double RoundAngle { get; set; }






        public new double Height
        {
            get { return Width; }
            set { Width = value; }
        }
        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #


        public cShapeDiamond()
            : this(cShapeBase.DEFAULT_X, cShapeBase.DEFAULT_Y, cShapeBase.DEFAULT_WIDTH, cShapeBase.DEFAULT_ANGLE, 80, cShapeBase.DEFAULT_NAME){}
                

        public cShapeDiamond(double pX, double pY, double pLen, double pAngle, double pRoundAngle)
            : this(pX, pY, pLen, pAngle, pRoundAngle, string.Empty)
        {
        }

        public cShapeDiamond(double pX, double pY, double pLen, double pAngle, double pRoundAngle, string pName = "")
        {
            CenterX = pX;
            CenterY = pY;
            Width = pLen;
            Angle = pAngle;
            RoundAngle = cCalculate.GetRadian(pRoundAngle);
            Name = pName;
            ViewCenterMark = true;

            Initialize();
        }


        #endregion

        #region  # OVERRIDE METHODS #

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>
        protected override void Initialize()
        {
            HandleCount = 4;
            AvailableHeight = false;
            RotateHandleIdx = (int)eHandleNames.Rotation;

            int a = Convert.ToInt32(cCalculate.GetDegree(RoundAngle));

        }

        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {
            double aTop = cCalculate.GetRadian(-90);
            double aLeft = cCalculate.GetRadian(180);
            double aBottom = cCalculate.GetRadian(90);

            //_width = Len * Math.Cos(RoundAngle / 2);
            //_height = Len * Math.Sin(RoundAngle / 2);

            mW = Width * Math.Cos(RoundAngle / 2);
            mH = mW * Math.Tan(RoundAngle / 2);

            sPointD top = cCalculate.Rotate(aTop, mH, CenterX, CenterY);
            sPointD left = cCalculate.Rotate(aLeft, mW, CenterX, CenterY);
            sPointD right = cCalculate.Rotate(0, mW, CenterX, CenterY);
            sPointD bottom = cCalculate.Rotate(aBottom, mH, CenterX, CenterY);
            
            // 핸들 포인트 장입           
            sPointD[] handlePointD = new sPointD[RotateHandleIdx != -1 ? Enum.GetValues(typeof(eHandleNames)).Length : Enum.GetValues(typeof(eHandleNames)).Length - 1];

            handlePointD[(int)eHandleNames.Top] = new sPointD((top.X), (top.Y));
            handlePointD[(int)eHandleNames.Left] = new sPointD(left.X, (left.Y));
            handlePointD[(int)eHandleNames.Right] = new sPointD((right.X), (right.Y));
            handlePointD[(int)eHandleNames.Bottom] = new sPointD((bottom.X), (bottom.Y));

            handlePointD[(int)eHandleNames.TopRightCenter] = new sPointD((top.X + (right.X - top.X) / 2), (top.Y + (right.Y - top.Y) / 2));
            handlePointD[(int)eHandleNames.BottomRightCenter] = new sPointD((bottom.X + (right.X - bottom.X) / 2), (right.Y + (bottom.Y - right.Y) / 2));
            handlePointD[(int)eHandleNames.BottomLeftCenter] = new sPointD((left.X + (bottom.X - left.X) / 2), (left.Y + (bottom.Y - left.Y) / 2));
            handlePointD[(int)eHandleNames.TopLeftCenter] = new sPointD((top.X + (left.X - top.X) / 2), (top.Y + (left.Y - top.Y) / 2));

            if (RotateHandleIdx != -1)
                handlePointD[(int)eHandleNames.Rotation] = new sPointD(handlePointD[(int)eHandleNames.Top].X, handlePointD[(int)eHandleNames.Top].Y - HandleSize * 2 / mScale);

            return handlePointD;
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.Top   ].X, pHandlePoint[(int)eHandleNames.Top   ].Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.Right ].X, pHandlePoint[(int)eHandleNames.Right ].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.Bottom].X, pHandlePoint[(int)eHandleNames.Bottom].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.Left  ].X, pHandlePoint[(int)eHandleNames.Left  ].Y));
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
                        pHandlePoint[(int)eHandleNames.Top],
                        pHandlePoint[(int)eHandleNames.Right],
                        pHandlePoint[(int)eHandleNames.Bottom],
                        pHandlePoint[(int)eHandleNames.Left]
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

                mGuideWidth = mW;
                mGuideHeight = mH;
                mGuideLen = Width * Math.Sin(RoundAngle); ;
                mGuideAngle = Angle;

            }


            double AngleOffset = 0;

            if (pHandleIndex == (int)eHandleNames.TopRightCenter) AngleOffset = -((90 - cCalculate.GetDegree(RoundAngle) / 2) - 90);
            else if (pHandleIndex == (int)eHandleNames.BottomRightCenter) AngleOffset = -(90 - (90 - cCalculate.GetDegree(RoundAngle) / 2) - 180);
            else if (pHandleIndex == (int)eHandleNames.BottomLeftCenter) AngleOffset = -((90 - cCalculate.GetDegree(RoundAngle) / 2) + 90);
            else if (pHandleIndex == (int)eHandleNames.TopLeftCenter) AngleOffset = -(90 - (90 - cCalculate.GetDegree(RoundAngle) / 2));

            return AngleOffset;

        }

        /// <summary>
        /// 도형의 크기 변경을 실행한다.
        /// </summary>
        /// <param name="pHandleIndex">선택된 핸들의 IDX</param>
        /// <param name="pDelta">마우스 포인터가 이동한 위치</param>
        protected override void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset)
        {
            //bool IsShiftDown = Convert.ToBoolean(System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Shift);

            sPointD deltaT;

            if (IsShiftDown == false) pDelta /= 2;

            //핸들인덱스에 따른 처리
            switch (pHandleIndex)
            {
                /*크기조절*/
                case (int)eHandleNames.Top:
                case (int)eHandleNames.Bottom:
                    {
                        mH = pHandleIndex == (int)eHandleNames.Top ? mGuideHeight - pDelta.Y : mGuideHeight + pDelta.Y;
                        Width = mH / Math.Sin(RoundAngle / 2);
                        pDelta.X = 0;


                        break;
                    }

                case (int)eHandleNames.Right:
                case (int)eHandleNames.Left:
                    {
                        mW = pHandleIndex == (int)eHandleNames.Left ? mGuideWidth - pDelta.X : mGuideWidth + pDelta.X;
                        Width = mW / Math.Cos(RoundAngle / 2);
                        pDelta.Y = 0;
                        break;
                    }

                case (int)eHandleNames.TopRightCenter:
                case (int)eHandleNames.BottomRightCenter:
                case (int)eHandleNames.BottomLeftCenter:
                case (int)eHandleNames.TopLeftCenter:
                    {
                        double L = mGuideLen - pDelta.Y * 2;
                        Width = L / Math.Sin(RoundAngle);
                        pDelta.X = 0;

                        break;
                    }
            }

            if (Width < MIN_WIDTH) Width = MIN_WIDTH;
            if (IsShiftDown == false)
            {
                deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle + pAngleOffset), pDelta);
                Center = new sPointD(mGuideX + deltaT.X, mGuideY + deltaT.Y);
            }
        }



        #endregion


    }
}