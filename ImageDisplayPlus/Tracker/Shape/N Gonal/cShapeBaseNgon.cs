using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;

using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    /// <summary>
    ///     팔각형
    /// </summary>
    [Serializable]
    public abstract class cShapeBaseNgon : cShapeBase
    {

        protected abstract double GetStart_Angle();
        protected abstract double GetN_Angle();
        protected abstract double GetAngleOffset(int HandleIdx);

        #region # DEFINDED ENUM #
        public enum eInShape
        {
            /// <summary>
            /// 5각형
            /// </summary>
            Pentagon = 5,
            /// <summary>
            /// 6각형
            /// </summary>
            Hexagon = 6,
            /// <summary>
            /// 8각형
            /// </summary>
            Octagon = 8,
            
        }

        #endregion

        #region # DEFINDED MEMBERS #

        public readonly eInShape InShapeType;
        #endregion

        #region # PROPERTIES #

        public new double Height
        {
            get { return Width; }
            set { Width = value; }
        }
        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapeBaseNgon()
            : this(DEFAULT_X, DEFAULT_Y, DEFAULT_WIDTH, DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME,eInShape.Hexagon){}
        public cShapeBaseNgon( eInShape pInShapeType)
            : this(DEFAULT_X, DEFAULT_Y, DEFAULT_WIDTH, DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME, pInShapeType) { }

        public cShapeBaseNgon(int pX, int pY, double pLen, double pAngle, eInShape pInShapeType) : this(pX, pY, pLen, pAngle, string.Empty, pInShapeType) { }

        public cShapeBaseNgon(int pX, int pY, double pLen, double pAngle, string pName, eInShape pInShapeType)
        {
            InShapeType = pInShapeType;
          
            CenterX = pX;
            CenterY = pY;
            Width = pLen;
            Angle = pAngle;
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
           // CenterAngleOffset = -90;
            HandleCount = (int)InShapeType;
            AvailableHeight = false;
            RotateHandleIdx = HandleCount;
        }

        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {

            sPointD[] handlePointD = new sPointD[HandleCount + 1];

            for (int i = 0; i < HandleCount; i++)
            {
                handlePointD[i] = cCalculate.Rotate(cCalculate.GetRadian(GetStart_Angle() - GetN_Angle() * i), Width, CenterX, CenterY);
            }


            handlePointD[HandleCount] = new sPointD(CenterX, CenterY - Width - HandleSize * 2 / mScale);

            return handlePointD;
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            PointF[] borderPts = new PointF[HandleCount];
            Array.Copy(pHandlePoint, borderPts, HandleCount);

            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(borderPts[0].X, borderPts[0].Y), D2D1.FigureBegin.Filled);
            for(int i = 1; i < borderPts.Length; i++)
            {
                sink.AddLine(new DMath.RawVector2(borderPts[i].X, borderPts[i].Y));
            }
            sink.EndFigure(D2D1.FigureEnd.Closed);
            sink.Close();
                
            BorderGeometry = pathG;

            UpdateBorderGraphicsPath(borderPts);
        }

        protected void UpdateBorderGraphicsPath(PointF[] pHandlePoint)
        {
            mBorderGraphic = mBorderGraphic ?? new GraphicsPath();
            mBorderGraphic.Reset();

            mBorderGraphic.AddLines(pHandlePoint);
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
                mGuideAngle = Angle;

                if (InShapeType == eInShape.Pentagon)
                {
                    mGuideHeight = Width + Math.Cos(cCalculate.GetRadian(72 / 2)) * Width;
                }
            }

            return GetAngleOffset(pHandleIndex);

        }

        /// <summary>
        /// 도형의 크기 변경을 실행한다.
        /// </summary>
        /// <param name="pHandleIndex">선택된 핸들의 IDX</param>
        /// <param name="pDelta">마우스 포인터가 이동한 위치</param>
        protected override void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset)
        {
            //bool IsShiftDown = Convert.ToBoolean(System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Shift);
            pDelta.X = 0;

            if (IsShiftDown == false) pDelta.Y /= 2;
            //짝수 각일경우
            if (HandleCount % 2 != 0)
            {
                //변환 되기 전 전체 높이
               // double Len = GuideWidth + GuideWidth * Math.Cos(cCalculate.GetRadian(GetN_Angle() / 2));
                // 변환 된후 전체 높이
                double Len = mGuideHeight - pDelta.Y *2;
                //증명
                //전체 높이 
              //  Len = Len + Len * Math.Cos(cCalculate.GetRadian(GetN_Angle() / 2));
                
                //밑변의 길이
                double a = Len * Math.Tan(cCalculate.GetRadian(18));

                double h = a * Math.Tan(cCalculate.GetRadian(54));
                //길이로 변환
                Width = Len - h;
            }
            else Width = mGuideWidth - pDelta.Y;

            if (Width < MIN_WIDTH) Width = MIN_WIDTH;

            if (IsShiftDown == false)
            {
                if (HandleCount % 2 != 0)
                {
                    pDelta.Y = Math.Cos(cCalculate.GetRadian(72 / 2)) * (mGuideWidth - Width);
                }

                sPointD deltaT = cCalculate.Rotate(cCalculate.GetRadian(Angle + pAngleOffset), pDelta);
                Center = new sPointD(mGuideX + deltaT.X, mGuideY + deltaT.Y);
            }
        }


        #endregion


    }

}