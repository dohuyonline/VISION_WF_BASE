using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeRuler : cShapeBase, IShape
    {
        #region # DEFINDED ENUM #

        /// <summary>
        ///     도형의 핸들 명
        /// </summary>
        private enum eHandleNames
        {
            /// <summary>
            ///     시작 포인트 핸들
            /// </summary>
            StartPoint = 0,

            /// <summary>
            ///     끝 포인트 핸들
            /// </summary>
            EndPoint = 1,
        }
        #endregion

        #region # DEFINDED MEMBERS #

        /// <summary>
        ///     Transform을 위한 도형 형태 값의 복사본
        /// </summary>
        private int mGuideX1, mGuideY1, mGuideX2, mGuideY2;


        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        private double mStartX, mStartY, mEndX, mEndY, mLen;


        private PointF mStartPt1;
        private PointF mStartPt2;
        private PointF mEndPt1;
        private PointF mEndPt2;

        #endregion

        #region # PROPERTIES #
        public sPointD StartPoint
        {
            get { return new sPointD(StartX, StartY); }
            set
            {
                StartX = value.X;
                StartY = value.Y;
            }
        }

        public sPointD EndPoint
        {
            get { return new sPointD(EndX, EndY); }
            set
            {
                EndX = value.X;
                EndY = value.Y;
            }
        }

        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        public double StartX { get { return mStartX; } set { mStartX = value; } }

        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        public double StartY { get { return mStartY; } set { mStartY = value; } }

        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        public double EndX { get { return mEndX; } set { mEndX = value; } }

        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        public double EndY { get { return mEndY; } set { mEndY = value; } }

        /// <summary>
        ///     길이
        /// </summary>
        public double Len { get { return mLen; } set { mLen = value; } }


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

        public cShapeRuler()
            : this(
                DEFAULT_X, DEFAULT_Y, DEFAULT_X + DEFAULT_WIDTH, DEFAULT_Y, cShapeBase.DEFAULT_NAME)
        {

        }

        public cShapeRuler(int pX1, int pY1, int pX2, int pY2) : this(pX1, pY1, pX2, pY2, string.Empty) { }

        public cShapeRuler(int pX1, int pY1, int pX2, int pY2, string pName)
        {
            StartX = pX1;
            StartY = pY1;
            EndX = pX2;
            EndY = pY2;
            Name = pName;
        }


        #endregion

        #region  # OVERRIDE METHODS #

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>
        protected override void Initialize()
        {

            HandleCount = 3;
            AvailableAngle = false;
            AvailableCenter = false;
            AvailableHeight = false;
            AvailableWidth = false;

            mMoveTypeIsOnlyHandle = true;
            RotateHandleIdx = -1;

        }

        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {
            sPointD[] handlePointD = new sPointD[Enum.GetValues(typeof(eHandleNames)).Length];

            sPointD StartHandlePt = new sPointD(StartX, StartY);
            sPointD EndHandlePt   = new sPointD(EndX  , EndY  );

            handlePointD[(int)eHandleNames.StartPoint] = StartHandlePt;
            handlePointD[(int)eHandleNames.EndPoint  ] = EndHandlePt;

            Angle = Math.Atan2(EndY - StartY, EndX - StartX);
            Angle = cCalculate.GetDegree(Angle);

            CenterX = StartHandlePt.X + (EndHandlePt.X - StartHandlePt.X) / 2;
            CenterY = StartHandlePt.Y + (EndHandlePt.Y - StartHandlePt.Y) / 2;

            return handlePointD;
        }



        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[(int)eHandleNames.StartPoint    ].X, pHandlePoint[(int)eHandleNames.StartPoint    ].Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(pHandlePoint[(int)eHandleNames.EndPoint   ].X, pHandlePoint[(int)eHandleNames.EndPoint   ].Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);

            PointF StartHandlePt = pHandlePoint[(int)eHandleNames.StartPoint];
            PointF EndHandlePt   = pHandlePoint[(int)eHandleNames.EndPoint];

            float s = HandleSize * 2;
            mStartPt1 = new PointF(StartHandlePt.X, StartHandlePt.Y - s);
            var tempPt = cCalculate.Rotate(cCalculate.GetRadian(Angle), mStartPt1, StartHandlePt);
            mStartPt1 = new PointF(Convert.ToSingle(tempPt.X), Convert.ToSingle(tempPt.Y));

            mStartPt2 = new PointF(StartHandlePt.X,StartHandlePt.Y + s);
            tempPt = cCalculate.Rotate(cCalculate.GetRadian(Angle), mStartPt2, StartHandlePt);
            mStartPt2 = new PointF(Convert.ToSingle(tempPt.X), Convert.ToSingle(tempPt.Y));

            mEndPt1 = new PointF(EndHandlePt.X, EndHandlePt.Y - s);
            tempPt = cCalculate.Rotate(cCalculate.GetRadian(Angle), mEndPt1, EndHandlePt);
            mEndPt1 = new PointF(Convert.ToSingle(tempPt.X), Convert.ToSingle(tempPt.Y));

            mEndPt2 = new PointF(EndHandlePt.X, EndHandlePt.Y + s);
            tempPt = cCalculate.Rotate(cCalculate.GetRadian(Angle), mEndPt2, EndHandlePt);
            mEndPt2 = new PointF(Convert.ToSingle(tempPt.X), Convert.ToSingle(tempPt.Y));

            sink.BeginFigure(new DMath.RawVector2(mStartPt1.X, mStartPt1.Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(mStartPt2.X, mStartPt2.Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);

            sink.BeginFigure(new DMath.RawVector2(mEndPt1.X, mEndPt1.Y), D2D1.FigureBegin.Filled);
            sink.AddLine    (new DMath.RawVector2(mEndPt2.X, mEndPt2.Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);

            sink.Close();
                
            BorderGeometry = pathG;

            UpdateBorderGraphicsPath(pHandlePoint);
        }

        private void UpdateBorderGraphicsPath(PointF[] pHandlePoint)
        {
            mBorderGraphic = mBorderGraphic ?? new GraphicsPath();

            mBorderGraphic.Reset();
            mBorderGraphic.AddLines(new[] { pHandlePoint[(int)eHandleNames.StartPoint], pHandlePoint[(int)eHandleNames.EndPoint] });
            mBorderGraphic.CloseFigure();

            
            mBorderGraphic.AddLines(new[] { mStartPt1, mStartPt2 });
            mBorderGraphic.CloseFigure();

            mBorderGraphic.AddLines(new[] { mEndPt1, mEndPt2 });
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
                mGuideX1 = Convert.ToInt32(StartX);
                mGuideY1 = Convert.ToInt32(StartY);
                mGuideX2 = Convert.ToInt32(EndX);
                mGuideY2 = Convert.ToInt32(EndY);
            }

            return -Angle;
        }

        /// <summary>
        /// 도형의 크기 변경을 실행한다.
        /// </summary>
        /// <param name="pHandleIndex">선택된 핸들의 IDX</param>
        /// <param name="pDelta">마우스 포인터가 이동한 위치</param>
        protected override void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset)
        {

            // 이동한 위치
            //  var delta = new Size(pMovingPoint.X - pStartPoint.X, pMovingPoint.Y - pStartPoint.Y);


            //핸들인덱스에 따른 처리
            switch (pHandleIndex)
            {
                /* 크기 수정 */
                case (int)eHandleNames.StartPoint:
                    StartX = mGuideX1 + pDelta.X;
                    StartY = mGuideY1 + pDelta.Y;
                    break;

                case (int)eHandleNames.EndPoint:
                    EndX = mGuideX2 + pDelta.X;
                    EndY = mGuideY2 + pDelta.Y;
                    break;


                /* 기타 */
                default: return;

            }

            CenterX = StartX + (EndX - StartX) / 2;
            CenterY = StartY + (EndY - StartY) / 2;
            Angle = Math.Atan2(EndY - StartY, EndX - StartX);
            Angle = cCalculate.GetDegree(Angle);

        }

        #endregion
    }
}