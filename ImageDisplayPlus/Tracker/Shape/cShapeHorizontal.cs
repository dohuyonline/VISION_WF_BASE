using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public sealed class cShapeHorizontal : cShapeBase, IShape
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

            CenterPoint = 1,
            /// <summary>
            ///     끝 포인트 핸들
            /// </summary>
            EndPoint = 2,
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
        private PointF mCenterPt1;
        private PointF mCenterPt2;
        private PointF mEndPt1;
        private PointF mEndPt2;

        #endregion

        #region # PROPERTIES #
        public override bool IsSelected { get => true; set => base.IsSelected=value; }


        /// <summary>
        ///     도형의 형태 값
        /// </summary>
        public double StartY { get { return mStartY; } set { mStartY = value; } }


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


        private float mHLineWidth;
        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapeHorizontal(int pHLineWidth)
            : this(100,300, cShapeBase.DEFAULT_NAME)
                
        {
            mHLineWidth = pHLineWidth;
        }

        public cShapeHorizontal(int pY1, int pY2) : this(pY1, pY2, string.Empty) { }

        public cShapeHorizontal(int pY1, int pY2, string pName)
        {
            StartY = pY1;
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

            sPointD StartHandlePt = new sPointD(5, StartY);
            sPointD EndHandlePt   = new sPointD(5  , EndY  );

            handlePointD[(int)eHandleNames.StartPoint] = StartHandlePt;
            handlePointD[(int)eHandleNames.EndPoint  ] = EndHandlePt;
            
            Angle = Math.Atan2(EndY - StartY, 5 - 5);
            Angle = cCalculate.GetDegree(Angle);

            CenterX = StartHandlePt.X + (EndHandlePt.X - StartHandlePt.X) / 2;
            CenterY = StartHandlePt.Y + (EndHandlePt.Y - StartHandlePt.Y) / 2;
            handlePointD[(int)eHandleNames.CenterPoint  ] = new sPointD(CenterX,CenterY);

            return handlePointD;
        }



        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();

            PointF StartHandlePt = pHandlePoint[(int)eHandleNames.StartPoint];
            PointF CenterHandlePt = pHandlePoint[(int)eHandleNames.CenterPoint];
            PointF EndHandlePt   = pHandlePoint[(int)eHandleNames.EndPoint];


            mStartPt1 = new PointF(0, StartHandlePt.Y);
            mStartPt2 = new PointF(mHLineWidth, StartHandlePt.Y);

            mCenterPt1 = new PointF(0, CenterHandlePt.Y);
            mCenterPt2 = new PointF(mHLineWidth, CenterHandlePt.Y);

            mEndPt1 = new PointF(0, EndHandlePt.Y);
            mEndPt2 = new PointF(mHLineWidth, EndHandlePt.Y);

            sink.BeginFigure(new DMath.RawVector2(mStartPt1.X, mStartPt1.Y), D2D1.FigureBegin.Filled);
            sink.AddLine(new DMath.RawVector2(mStartPt2.X, mStartPt2.Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);

            sink.BeginFigure(new DMath.RawVector2(mCenterPt1.X, mCenterPt1.Y), D2D1.FigureBegin.Filled);
            sink.AddLine(new DMath.RawVector2(mCenterPt2.X, mCenterPt2.Y));
            sink.EndFigure(D2D1.FigureEnd.Closed);

            sink.BeginFigure(new DMath.RawVector2(mEndPt1.X, mEndPt1.Y), D2D1.FigureBegin.Filled);
            sink.AddLine(new DMath.RawVector2(mEndPt2.X, mEndPt2.Y));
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
            if (pStartPoint.IsEmpty || pStartPoint.Equals(mMatchingPoint) == false)
            {
                mMatchingPoint = pStartPoint;

                mGuideY1 = Convert.ToInt32(StartY);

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
            switch (pHandleIndex)
            {
                case (int)eHandleNames.StartPoint:
                    StartY = mGuideY1 + pDelta.Y;
                    EndY   = mGuideY2 - pDelta.Y;
                    break;

                case (int)eHandleNames.EndPoint:
                    StartY = mGuideY1 - pDelta.Y;
                    EndY   = mGuideY2 + pDelta.Y;
                    break;

                case (int)eHandleNames.CenterPoint:
                    StartY = mGuideY1 + pDelta.Y;
                    EndY   = mGuideY2 + pDelta.Y;
                    break;

                default: return;
            }

            CenterY = StartY + (EndY - StartY) / 2;
        }

        #endregion
    }
}