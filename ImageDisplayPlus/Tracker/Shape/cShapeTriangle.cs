using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeTriangle : cShapeBase, IShape
    {
        #region # DEFINDED ENUM #
        /// <summary>
        ///     도형의 핸들 명
        /// </summary>
        private enum eHandleNames
        {
            /// <summary>
            ///     P1 핸들
            /// </summary>
            P1 = 0,

            ///// <summary>
            /////     P1 각도조정 핸들
            ///// </summary>
            //P1Angle,

            /// <summary>
            ///     P2 핸들
            /// </summary>
            P2,

            ///// <summary>
            /////     P2 각도조정 핸들
            ///// </summary>
            //P2Angle,

            /// <summary>
            ///     P3 핸들
            /// </summary>
            P3,


            /// <summary>
            ///     P1 핸들
            /// </summary>
            P1P2,

            /// <summary>
            ///     P2 핸들
            /// </summary>
            P2P3,

            /// <summary>
            ///     P3 핸들
            /// </summary>
            P3P1,

            Rotation
            ///// <summary>
            /////     P3 각도조정 핸들
            ///// </summary>
            //P3Angle
        }
        #endregion

        #region # PROPERTIES #
        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        public double Len 
        { get { return Width; } set { Width = value; } }

        public new double Height
        {
            get { return Width; }
            set { Width = value; }
        }
        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapeTriangle()
            : this(cShapeBase.DEFAULT_X, cShapeBase.DEFAULT_Y, cShapeBase.DEFAULT_WIDTH, cShapeBase.DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME){}
        

        public cShapeTriangle(int pX, int pY, double pLen, double pAngle) : this(pX, pY, pLen, pAngle, string.Empty) {  }

        public cShapeTriangle(int pX, int pY, double pLen, double pAngle, string pName)
        {
            CenterX = pX;
            CenterY = pY;
            Len = pLen;
            Angle = pAngle;
            Name = pName;
            ViewCenterMark = true;
        }



        #endregion

        #region  # OVERRIDE METHODS #

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>
        protected override void Initialize()
        {

            HandleCount = 3;
            AvailableHeight = false;


            RotateHandleIdx = (int)eHandleNames.Rotation;

        }

        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {
            var leftAngle = cCalculate.GetRadian(150);
            var rightAngle = cCalculate.GetRadian(30);
            var topAngle = cCalculate.GetRadian(270);

            var top = cCalculate.Rotate(topAngle, Len, CenterX, CenterY);
            var left = cCalculate.Rotate(leftAngle, Len, CenterX, CenterY);
            var right = cCalculate.Rotate(rightAngle, Len, CenterX, CenterY);


            sPointD[] handlePointD = new sPointD[Enum.GetValues(typeof(eHandleNames)).Length];

            handlePointD[(int)eHandleNames.P1] = new sPointD(top.X, top.Y);

            handlePointD[(int)eHandleNames.P2] = new sPointD(right.X, right.Y);

            handlePointD[(int)eHandleNames.P3] = new sPointD(left.X, left.Y);

            handlePointD[(int)eHandleNames.Rotation] = new sPointD(handlePointD[(int)eHandleNames.P1].X, (handlePointD[(int)eHandleNames.P1].Y - HandleSize * 2 / mScale));


            handlePointD[(int)eHandleNames.P1P2] = new sPointD((top.X + (right.X - top.X) / 2),
                (top.Y + (right.Y - top.Y) / 2));

            handlePointD[(int)eHandleNames.P2P3] = new sPointD((left.X + (right.X - left.X) / 2),
                (left.Y + (right.Y - left.Y) / 2));

            handlePointD[(int)eHandleNames.P3P1] = new sPointD((left.X + (top.X - left.X) / 2),
                (top.Y + (left.Y - top.Y) / 2));

            return handlePointD;
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P1].X, pHandlePoint[(int)eHandleNames.P1].Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P2].X, pHandlePoint[(int)eHandleNames.P2].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P3].X, pHandlePoint[(int)eHandleNames.P3].Y));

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
                                        pHandlePoint[(int) eHandleNames.P1], pHandlePoint[(int) eHandleNames.P2],
                                        pHandlePoint[(int) eHandleNames.P3]
                                    });
            mBorderGraphic.CloseFigure();
        }

        /// <summary>
        /// 도형의 변환을 위해 가이드 포인트를 생성하고 위치 이동 각도 Offset을 리턴한다.
        /// </summary>
        /// <returns>위치 이동 각도 Offset</returns>
        protected override double SetGuidePoints(int pHandleIndex, PointF pStartPoint, PointF pMovingPoint)
        {
            if (pStartPoint.Equals(mMatchingPoint) == false)
            {
                mMatchingPoint = pStartPoint;
                mGuideX = CenterX;
                mGuideY = CenterY;
                // _guideLen = Len;
                mGuideAngle = Angle;

                //높이를 저장해놈
                //  if (IsShiftDown == false) GuideWidth = Len;
                mGuideWidth = Len + (Len / 2);
                mGuideHeight = Len;

            }

            double AngleOffset = pHandleIndex == (int)eHandleNames.P1 ? 0 : pHandleIndex == (int)eHandleNames.P2 ? 120 : -120;

            if (pHandleIndex > (int)eHandleNames.P3)
                AngleOffset = pHandleIndex == (int)eHandleNames.P1P2 ? 60 : pHandleIndex == (int)eHandleNames.P2P3 ? 180 : -60;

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
            //핸들인덱스에 따른 처리
            switch (pHandleIndex)
            {
                /*크기조절*/
                case (int)eHandleNames.P1:
                case (int)eHandleNames.P2:
                case (int)eHandleNames.P3:
                    {
                        if (IsShiftDown == false)
                        {
                            Len = mGuideWidth - pDelta.Y;
                            Len -= Len / 3;

                            if (Len < MIN_WIDTH) Len = MIN_WIDTH;
                            deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle + pAngleOffset), new sPointD(0, mGuideHeight / 2 - Len / 2));
                            Center = new sPointD(mGuideX + deltaT.X, mGuideY + deltaT.Y);
                        }
                        else
                        {
                            Len = mGuideHeight - pDelta.Y;
                            if (Len < MIN_WIDTH) Len = MIN_WIDTH;
                        }

                        break;
                    }
                case (int)eHandleNames.P1P2:
                case (int)eHandleNames.P2P3:
                case (int)eHandleNames.P3P1:
                    {
                        if (IsShiftDown)
                        {
                            Len = (mGuideHeight / 2 - pDelta.Y) * 2;
                            if (Len < MIN_WIDTH) Len = MIN_WIDTH;
                            return;
                        }
                        else
                        {
                            Len = mGuideWidth - pDelta.Y;
                            Len = Len - Len / 3;
                        }

                        if (Len < MIN_WIDTH) Len = MIN_WIDTH;
                        deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle + pAngleOffset), new sPointD(0, mGuideHeight - Len));
                        Center = new sPointD(mGuideX + deltaT.X, mGuideY + deltaT.Y);

                        break;
                    }
            }
        }





        #endregion


    }
}