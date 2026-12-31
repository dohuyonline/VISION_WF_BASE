using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeWType : cShapeBase, IShape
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

            /// <summary>
            ///     P1 각도조정 핸들
            /// </summary>
            P1P2,
            /// <summary>
            ///     P2 핸들
            /// </summary>
            P2,

            /// <summary>
            ///     P2 각도조정 핸들
            /// </summary>
            P2P3,
            /// <summary>
            ///     P3 핸들
            /// </summary>
            P3,

            /// <summary>
            ///     P3 각도조정 핸들
            /// </summary>
            P3P1,
            Rotation
        }
        #endregion



        #region # PROPERTIES #



        public new double Height
        {
            get { return Width; }
            set { Width = value; }
        }
        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapeWType()
            : this(DEFAULT_X, DEFAULT_Y, DEFAULT_WIDTH, DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME)
        {
           
        }

        public cShapeWType(int pX, int pY, double pLen, double pAngle) : this(pX, pY, pLen, pAngle, string.Empty) { }

        public cShapeWType(int pX, int pY, double pLen, double pAngle, string pName)
        {
            CenterX = pX;
            CenterY = pY;
            Width = pLen;
            ViewCenterMark = true;
            Angle = pAngle;
            Name = pName;
        }



        #endregion

        #region  # OVERRIDE METHODS #

        private double GetSubLen(double Len)
        {
            //var b = Len * Math.Pow(3 / (2 - 2 * Math.Cos(cCalculate.GetRadian(160))), 0.5);
            //return Math.Pow(Math.Pow(Len, 2) + Math.Pow(b, 2) - 2 * Len * b * Math.Cos(cCalculate.GetRadian(40)), 0.5);
            //삼각형 높이
            double a = Len + (Len / 2);

            //밑변의 길이
            double b = a / Math.Tan(cCalculate.GetRadian(60));

            //높이 남은 높이

            double sublen = b * Math.Tan(cCalculate.GetRadian(10));

            return sublen;

        }

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>
        protected override void Initialize()
        {

            HandleCount = 6;
            AvailableHeight = false;

            RotateHandleIdx = (int)eHandleNames.Rotation;

        }


        private sPointD[] GetHandlePoints(double pWidth)
        {
            var leftAngle = cCalculate.GetRadian(150);
            var rightAngle = cCalculate.GetRadian(30);
            var topAngle = cCalculate.GetRadian(270);

            var top = cCalculate.Rotate(topAngle, pWidth, CenterX, CenterY);
            var left = cCalculate.Rotate(leftAngle, pWidth, CenterX, CenterY);
            var right = cCalculate.Rotate(rightAngle, pWidth, CenterX, CenterY);

            double sublen = GetSubLen(pWidth) + pWidth / 2;

            var midTop = cCalculate.Rotate(cCalculate.GetRadian(90), sublen, CenterX, CenterY);
            var midLeft = cCalculate.Rotate(cCalculate.GetRadian(210), sublen, CenterX, CenterY);
            var midRight = cCalculate.Rotate(cCalculate.GetRadian(330), sublen, CenterX, CenterY);

            sPointD[] handlePointD = new sPointD[Enum.GetValues(typeof(eHandleNames)).Length];
            handlePointD[(int)eHandleNames.P1] = new sPointD(top.X, top.Y);
            handlePointD[(int)eHandleNames.P2] = new sPointD(right.X, right.Y);
            handlePointD[(int)eHandleNames.P3] = new sPointD(left.X, left.Y);

            handlePointD[(int)eHandleNames.P1P2] = new sPointD(midRight.X, midRight.Y);
            handlePointD[(int)eHandleNames.P2P3] = new sPointD(midTop.X, midTop.Y);
            handlePointD[(int)eHandleNames.P3P1] = new sPointD(midLeft.X, midLeft.Y);



            handlePointD[(int)eHandleNames.Rotation] = new sPointD(handlePointD[(int)eHandleNames.P1].X, (handlePointD[(int)eHandleNames.P1].Y - HandleSize * 2 / mScale));

            return handlePointD;
        }
        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {

            return GetHandlePoints(Width);
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P1  ].X, pHandlePoint[(int)eHandleNames.P1   ].Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P1P2].X, pHandlePoint[(int)eHandleNames.P1P2 ].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P2  ].X, pHandlePoint[(int)eHandleNames.P2   ].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P2P3].X, pHandlePoint[(int)eHandleNames.P2P3 ].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P3  ].X, pHandlePoint[(int)eHandleNames.P3   ].Y));
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.P3P1].X, pHandlePoint[(int)eHandleNames.P3P1 ].Y));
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
                                        pHandlePoint[(int) eHandleNames.P1], pHandlePoint[(int) eHandleNames.P1P2] ,
                                        pHandlePoint[(int) eHandleNames.P2], pHandlePoint[(int) eHandleNames.P2P3],
                                        pHandlePoint[(int) eHandleNames.P3], pHandlePoint[(int) eHandleNames.P3P1]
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
                mGuideHeight = Width + (Width / 2) + GetSubLen(Width);

                mGuideAngle = Angle;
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

            if (IsShiftDown == false)
            {
                //늘어 났을경우 전체 높이
                double h = mGuideHeight - pDelta.Y;

                //전체 높이 에서 삼각형의 높이로 변환
                h = h * Math.Sin(cCalculate.GetRadian(80));
                h = h / Math.Sin(cCalculate.GetRadian(70));
                h = h * Math.Sin(cCalculate.GetRadian(60));

                //삼각형의 중심점을 구하여 길이로 변환
                Width = (h / 3) * 2;
                if (Width < MIN_WIDTH) Width = MIN_WIDTH;

                pDelta.X = 0;


                pDelta.Y = pHandleIndex <= (int)eHandleNames.P3 ?
                    (mGuideWidth / 2 - Width / 2) + (GetSubLen(mGuideWidth) - GetSubLen(Width)) : mGuideWidth - Width;

                deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle + pAngleOffset), pDelta);
                Center = new sPointD(mGuideX + deltaT.X, mGuideY + deltaT.Y);

            }
            else
            {
                //Width = (GuideWidth / 2 - pDelta.Y) * 2;


                Width = pHandleIndex <= (int)eHandleNames.P3 ? mGuideWidth - pDelta.Y : (mGuideHeight - mGuideWidth) - pDelta.Y;
                if (Width < MIN_WIDTH) Width = MIN_WIDTH;
            }
        }





        #endregion

        #region # OVERRIDE METHODS #


        /// <summary>
        ///     마우스로 형태를 바꿈
        /// </summary>
        /// <param name="pHandleIndex">핸들의 인덱스</param>
        /// <param name="pStartPoint"></param>
        /// <param name="pMovingPoint"></param>
        //protected override void Transform(int pHandleIndex, Point pStartPoint, Point pMovingPoint)
        //{
        //    //sPointD pd;

        //    // 시작점과 도형의 원형을 복사
        //    if (pStartPoint.Equals(MatchingPoint) == false)
        //    {
        //        MatchingPoint = pStartPoint;
        //        GuideX = CenterX;
        //        GuideY = CenterY;
        //        GuideAngle = Angle;
        //    }

        //    // 이동한 위치
        //    var delta = new Size(pMovingPoint.X - pStartPoint.X, pMovingPoint.Y - pStartPoint.Y);

        //    var orgin = new Point((int) CenterX, (int) CenterY);

        //    //핸들인덱스에 따른 처리
        //    switch (pHandleIndex)
        //    {
        //        /*크기조절*/
        //        case (int) HandleNames.P1:
        //        {
        //            // pd = cCalculate.Rotate(-cCalculate.GetRadian(Angle), pMovingPoint, orgin);
        //            Len = (int) cCalculate.Ruler(orgin, pMovingPoint);
        //            if (Len < _minLength) Len = _minLength; // 조절된 크기 위치가 일정영역 반대로 넘어가지 않았는지 확인.
        //            break;
        //        }
        //        case (int) HandleNames.P2:
        //        {
        //            // pd = cCalculate.Rotate(-cCalculate.GetRadian(Angle), pMovingPoint, orgin);
        //            Len = (int) cCalculate.Ruler(orgin, pMovingPoint);
        //            if (Len < _minLength) Len = _minLength; // 조절된 크기 위치가 일정영역 반대로 넘어가지 않았는지 확인.
        //            break;
        //        }
        //        case (int) HandleNames.P3:
        //        {
        //            // pd = cCalculate.Rotate(-cCalculate.GetRadian(Angle), pMovingPoint, orgin);
        //            Len = (int) cCalculate.Ruler(orgin, pMovingPoint);
        //            if (Len < _minLength) Len = _minLength; // 조절된 크기 위치가 일정영역 반대로 넘어가지 않았는지 확인.
        //            break;
        //        }

        //        /*각도조절*/
        //        case (int) HandleNames.P1Angle:
        //            Angle = GuideAngle
        //                    - (cCalculate.GetAngle(new Point(orgin.X, orgin.Y), new Point(pStartPoint.X, pStartPoint.Y))
        //                       - cCalculate.GetAngle(new Point(orgin.X, orgin.Y),
        //                           new Point(pMovingPoint.X, pMovingPoint.Y)));
        //            Angle = Angle%360;
        //            break;

        //        case (int) HandleNames.P2Angle:
        //        {
        //            Angle = GuideAngle
        //                    - (cCalculate.GetAngle(new Point(orgin.X, orgin.Y), new Point(pStartPoint.X, pStartPoint.Y))
        //                       - cCalculate.GetAngle(new Point(orgin.X, orgin.Y),
        //                           new Point(pMovingPoint.X, pMovingPoint.Y)));
        //            Angle = Angle%360;
        //            break;
        //        }
        //        case (int) HandleNames.P3Angle:
        //        {
        //            Angle = GuideAngle
        //                    - (cCalculate.GetAngle(new Point(orgin.X, orgin.Y), new Point(pStartPoint.X, pStartPoint.Y))
        //                       - cCalculate.GetAngle(new Point(orgin.X, orgin.Y),
        //                           new Point(pMovingPoint.X, pMovingPoint.Y)));
        //            Angle = Angle%360;
        //            break;
        //        }
        //        default: //기타
        //        {
        //            if (pHandleIndex == Enum.GetValues(typeof (HandleNames)).Length)
        //            {
        //                CenterX = GuideX + delta.Width;
        //                CenterY = GuideY + delta.Height;
        //            }
        //            break;
        //        }
        //    }
        //}

        #endregion

    }
}