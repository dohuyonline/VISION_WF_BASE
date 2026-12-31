using System;
using System.Drawing;
using System.Drawing.Drawing2D;

using D2D1 = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeCross : cShapeBase, IShape
    {
        #region # DEFINDED ENUM #

        /// <summary>
        ///     도형의 핸들 명
        /// </summary>
        private enum eHandleNames
        {

            XLeft = 0,
            XRight = 1,
            YTop,
            YBot,

            //  Rotation
        }
        #endregion

        #region # DEFINDED MEMBERS #

        /// <summary>
        ///     Transform을 위한 도형 형태 값의 복사본
        /// </summary>
        // private int mGuideXLeftX, mGuideXLeftY, mGuideXRightX, mGuideXRightY, mGuideYBotX, mGuideYBotY, mGuideYToptX, mGuideYTopY;


        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        //  private double mXLeftX, mXLeftY, mXRightX, mXRightY, mYBotX, mYBotY, mYToptX, YTopY, mLen;

        //private sPointD mGuideXLeftPt;
        //private sPointD mGuideXRightPt;
        //private sPointD mGuideYTopPt;
        //private sPointD mGuideYBotPt;

        //private sPointD mXLeftPt;
        //private sPointD mXRightPt;
        //private sPointD mYTopPt;
        //private sPointD mYBotPt;

        private double mGuideXLeftLen;
        private double mGuideXRightLen;
        private double mGuideYTopLen;
        private double mGuideYBotLen;

        private double mXLeftLen;
        private double mXRightLen;
        private double mYTopLen;
        private double mYBotLen;

        #endregion

        #region # PROPERTIES #


        public sPointD LeftPt { get { return cCalculate.Rotate(cCalculate.GetRadian(-Angle), new sPointD(CenterX - mXLeftLen, CenterY), Center); } }
        public sPointD RightPt { get { return cCalculate.Rotate(cCalculate.GetRadian(-Angle), new sPointD(CenterX + mXRightLen, CenterY), Center); } }
        public sPointD TopPt { get { return cCalculate.Rotate(cCalculate.GetRadian(-Angle), new sPointD(CenterX, CenterY - mYTopLen), Center); } }
        public sPointD BotPt { get { return cCalculate.Rotate(cCalculate.GetRadian(-Angle), new sPointD(CenterX, CenterY + mYBotLen), Center); } }


        public sPointD LeftPtOrg { get { return new sPointD(CenterX - mXLeftLen, CenterY); } }
        public sPointD RightPtOrg { get { return new sPointD(CenterX + mXRightLen, CenterY); } }
        public sPointD TopPtOrg { get { return new sPointD(CenterX, CenterY - mYTopLen); } }
        public sPointD BotPtOrg { get { return new sPointD(CenterX, CenterY + mYBotLen); } }

        //public sPointD StartPoint
        //{
        //    get { return new sPointD(StartX, StartY); }
        //    set
        //    {
        //        StartX = value.X;
        //        StartY = value.Y;
        //    }
        //}

        //public sPointD EndPoint
        //{
        //    get { return new sPointD(EndX, EndY); }
        //    set
        //    {
        //        EndX = value.X;
        //        EndY = value.Y;
        //    }
        //}

        ///// <summary>
        /////     도형의 형태 값
        ///// </summary>
        //public double StartX { get { return mStartX; } set { mStartX = value; } }

        ///// <summary>
        /////     도형의 형태 값
        ///// </summary>
        //public double StartY { get { return mStartY; } set { mStartY = value; } }

        ///// <summary>
        /////     도형의 형태 값
        ///// </summary>
        //public double EndX { get { return mEndX; } set { mEndX = value; } }

        ///// <summary>
        /////     도형의 형태 값
        ///// </summary>
        //public double EndY { get { return mEndY; } set { mEndY = value; } }

        ///// <summary>
        /////     길이
        ///// </summary>
        //public double Len { get { return mLen; } set { mLen = value; } }


        public new double Height
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public new double Width
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapeCross(double pCenterX, double pCenterY, double pSize = 0)
        {
            if(pSize == 0) pSize = DEFAULT_WIDTH;
            mXLeftLen = pSize;
            mXRightLen = pSize;
            mYTopLen = pSize;
            mYBotLen = pSize;
            CenterX = pCenterX;
            CenterY = pCenterY;
            //mXLeftPt = new sPointD(pCenterX - DEFAULT_WIDTH, pCenterY);
            //mXRightPt = new sPointD(pCenterX + DEFAULT_WIDTH, pCenterY);
            //mYTopPt = new sPointD(pCenterX, pCenterY - DEFAULT_WIDTH);
            //mYBotPt = new sPointD(pCenterX, pCenterY + DEFAULT_WIDTH);

        }

        //public cShapeCross(int pX1, int pY1, int pX2, int pY2) : this(pX1, pY1, pX2, pY2, string.Empty) { }

        //public cShapeCross(int pX1, int pY1, int pX2, int pY2, string pName)
        //{
        //    StartX = pX1;
        //    StartY = pY1;
        //    EndX = pX2;
        //    EndY = pY2;
        //    Name = pName;
        //}


        #endregion

        #region  # OVERRIDE METHODS #

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>
        protected override void Initialize()
        {
            HandleCount = 4;
            AvailableAngle = false;
            AvailableCenter = false;
            AvailableHeight = false;
            AvailableWidth = false;

            mMoveTypeIsOnlyHandle = false;
            RotateHandleIdx = -1;

        }

        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {
            sPointD[] handlePointD = new sPointD[Enum.GetValues(typeof(eHandleNames)).Length];

            //sPointD StartHandlePt = new sPointD(mXLeftPt);
            //sPointD EndHandlePt = new sPointD(mYLeftPt);


            handlePointD[(int)eHandleNames.XLeft] = LeftPtOrg;
            handlePointD[(int)eHandleNames.XRight] = RightPtOrg;
            handlePointD[(int)eHandleNames.YTop] = TopPtOrg;
            handlePointD[(int)eHandleNames.YBot] = BotPtOrg;
            //handlePointD[(int)eHandleNames.Rotation] = new sPointD(TopPtOrg.X, TopPtOrg.Y - 50);


            //Angle = Math.Atan2(mXRightPt.Y - mXLeftPt.Y, mXRightPt.X - mXLeftPt.X);
            //Angle = cCalculate.GetDegree(Angle);

            //sPointD centerPt = new sPointD();
            //cCalculate.GetLineIntersection(mXLeftPt, mXRightPt, mYTopPt, mYBotPt, out centerPt);

            //   CenterX = centerPt.X;
            //  CenterY = centerPt.Y;

            return handlePointD;
        }

        //static Point2d GetLineCenter(LineSegmentPolar line)
        //{
        //    double a = Math.Cos(line.Theta);
        //    double b = Math.Sin(line.Theta);
        //    double x0 = a * line.Rho;
        //    double y0 = b * line.Rho;
        //    return new Point2d(x0, y0);
        //}

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {

            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();

            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.XLeft].X, pHandlePoint[(int)eHandleNames.XLeft].Y), D2D1.FigureBegin.Filled);
            sink.AddLine(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.XRight].X, pHandlePoint[(int)eHandleNames.XRight].Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);


            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.YTop].X, pHandlePoint[(int)eHandleNames.YTop].Y), D2D1.FigureBegin.Filled);
            sink.AddLine(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.YBot].X, pHandlePoint[(int)eHandleNames.YBot].Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);



            sink.Close();

            BorderGeometry = pathG;

            UpdateBorderGraphicsPath(pHandlePoint);
        }

        private void UpdateBorderGraphicsPath(PointF[] pHandlePoint)
        {
            mBorderGraphic = mBorderGraphic ?? new GraphicsPath();

            int size = 4;
            mBorderGraphic.Reset();

            sPointD center = new PointF(
                Convert.ToSingle(Center.X * mScale + mImageDrawPoint.X * mScale),
                Convert.ToSingle(Center.Y * mScale + mImageDrawPoint.Y * mScale));

            PointF ptX1 = cCalculate.Rotate(cCalculate.GetRadian(-Angle), pHandlePoint[(int)eHandleNames.XLeft], center).ToPointF();
            PointF ptX2 = cCalculate.Rotate(cCalculate.GetRadian(-Angle), pHandlePoint[(int)eHandleNames.XRight], center).ToPointF();
            PointF ptY1 = cCalculate.Rotate(cCalculate.GetRadian(-Angle), pHandlePoint[(int)eHandleNames.YTop], center).ToPointF();
            PointF ptY2 = cCalculate.Rotate(cCalculate.GetRadian(-Angle), pHandlePoint[(int)eHandleNames.YBot], center).ToPointF();

            mBorderGraphic.AddRectangle(RectangleF.FromLTRB(
                ptX1.X + 10,
                ptX1.Y - size,
                ptX2.X - 10,
                ptX2.Y + size));
            mBorderGraphic.CloseFigure();

            mBorderGraphic.AddRectangle(RectangleF.FromLTRB(
                ptY1.X - size,
                ptY1.Y + 10,
                ptY2.X + size,
                ptY2.Y - 10));
            mBorderGraphic.CloseFigure();

            Matrix matrix = new Matrix();
            matrix.RotateAt(Convert.ToSingle(Angle), center.ToPointF());
            mBorderGraphic.Transform(matrix);

        }


        /// <summary>
        /// 도형의 변환을 위해 가이드 포인트를 생성하고 위치 이동 각도 Offset을 리턴한다.
        /// </summary>
        /// <returns>위치 이동 각도 Offset</returns>
        protected override double SetGuidePoints(int pHandleIndex, PointF pStartPoint, PointF pMovingPoint)
        {

            if (pStartPoint.Equals(mMatchingPoint) == false)
            {
                // RotateHandleIdx = pHandleIndex;
                mGuideX = CenterX;
                mGuideY = CenterY;

                mMatchingPoint = pStartPoint;


                mGuideXLeftLen = mXLeftLen;
                mGuideXRightLen = mXRightLen;
                mGuideYTopLen = mYTopLen;
                mGuideYBotLen = mYBotLen;

            }

            return 0;
        }

        /// <summary>
        /// 도형의 크기 변경을 실행한다.
        /// </summary>
        /// <param name="pHandleIndex">선택된 핸들의 IDX</param>
        /// <param name="pDelta">마우스 포인터가 이동한 위치</param>
        protected override void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset)
        {
            if(UseTranform == false) return;
            double len = cCalculate.Ruler(Center, mMovingPoint);
            double handleAngle = 0;
            switch (pHandleIndex)
            {
                /* 크기 수정 */
                case (int)eHandleNames.XLeft:
                    //mXLeftLen = mGuideXLeftLen - pDelta.X;

                    mXLeftLen = len;
                    if (mXLeftLen < 10) mXLeftLen = 10;
                    handleAngle = 180;
                    break;

                case (int)eHandleNames.XRight:
                    // mXRightLen = mGuideXRightLen + pDelta.X;
                    mXRightLen = len;
                    if (mXRightLen < 10) mXRightLen = 10;
                    break;

                case (int)eHandleNames.YTop:
                    //mYTopLen = mGuideYTopLen - pDelta.Y;
                    mYTopLen = len;
                    if (mYTopLen < 10) mYTopLen = 10;
                    handleAngle = 270;
                    break;
                case (int)eHandleNames.YBot:
                    //mYBotLen = mGuideYBotLen + pDelta.Y;
                    mYBotLen = len;
                    if (mYBotLen < 10) mYBotLen = 10;
                    handleAngle = 90;
                    break;


                /* 기타 */
                default: return;

            }
            double rotationX = mMovingPoint.X - mGuideX;
            double rotationY = mMovingPoint.Y - mGuideY;
            // 중심점에서는 회전 방향을 정할 수 없으므로 기존 각도를 유지합니다.
            if (rotationX == 0 && rotationY == 0) return;

            // 사분면을 구분하여 수직 방향을 지날 때 각도가 180도씩 튀지 않게 합니다.
            double pointerAngle = cCalculate.GetDegree(Math.Atan2(rotationY, rotationX));
            Angle = ((pointerAngle - handleAngle) % 360 + 360) % 360;


        }

        #endregion
    }
}
