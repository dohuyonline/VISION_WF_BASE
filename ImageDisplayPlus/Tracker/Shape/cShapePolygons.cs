using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using System.Collections.Generic;
using D2D1  = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
[Serializable]
    public sealed class cShapePolygons : cShapeBase, IShape
    {
        #region # PROPERTIES #

        public new double Angle
        {

            get { return  mCenterAngleOffset; }
            set 
            {  
                sPointD ct = Center;
                for (int i = 0; i < mPointArray.Count; i++)
                {
                    mPointArray[i] = cCalculate.Rotate(cCalculate.GetRadian(value - mCenterAngleOffset), mPointArray[i], Center);
                }
                mAnglePoint = cCalculate.Rotate(cCalculate.GetRadian(value - mCenterAngleOffset), mAnglePoint, Center);
            }
        }

        public new double Height
        {
            get { return Width; }
            set { Width = value; }
        }

        public new sPointD Center
        {
            get { return base.Center; }
            set
            {
                sPointD delta = base.Center - value;

                for (int i = 0; i < mPointArray.Count; i++)
                {
                    mPointArray[i] = mPointArray[i] - delta;
                }
                mAnglePoint -= delta;
                base.Center = value;
            }
        }
        #endregion

        
        private List<sPointD> mPointArray = new List<sPointD>();

        private List<sPointD> mPointArrayTemp = new List<sPointD>();

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cShapePolygons()
            : this(DEFAULT_X, DEFAULT_Y, DEFAULT_WIDTH, DEFAULT_ANGLE, cShapeBase.DEFAULT_NAME)
        {
           
        }

        public cShapePolygons(int pX, int pY, double pLen, double pAngle) : this(pX, pY, pLen, pAngle, string.Empty) { }

        public cShapePolygons(int pX, int pY, double pLen, double pAngle, string pName)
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

        /// <summary>
        /// 데이터 초기화를 실행 (최초 1회)
        /// </summary>]
        protected override void Initialize()
        {
            mUseLineSelect = true;
            mUseCenterAngleOffset = true;

           // _handleBrush = new SolidBrush(Color.FromArgb(150, Color.Lime));
            HandleCount = 3;
            AvailableAngle = false;
            AvailableCenter = false;
            AvailableHeight = false;
            RotateHandleIdx = -1;

        }


        /// <summary>
        /// 핸들의 위치를 재 설정 하고 위치 값을 가져온다.
        /// </summary>
        /// <returns>핸들의 위치값</returns>
        protected override sPointD[] CreateHandlePoints()
        {
            if (mPointArray.Count == 0)
            {
                var leftAngle = cCalculate.GetRadian(150);
                var rightAngle = cCalculate.GetRadian(30);
                var topAngle = cCalculate.GetRadian(270);

                var top = cCalculate.Rotate(topAngle, Width, CenterX, CenterY);
                var left = cCalculate.Rotate(leftAngle, Width, CenterX, CenterY);
                var right = cCalculate.Rotate(rightAngle, Width, CenterX, CenterY);


                sPointD[] handlePointD = new sPointD[3];
                handlePointD[0] = new sPointD(top.X, top.Y);
                handlePointD[1] = new sPointD(right.X, right.Y);
                handlePointD[2] = new sPointD(left.X, left.Y);
                mAnglePoint = new sPointD(top.X, top.Y - HandleSize * 2 / mScale).ToPointF();
                mPointArray.AddRange(handlePointD);
            }

            return mPointArray.ToArray();
            
        }

        protected override void UpdateBorder(PointF[] pHandlePoint)
        {
            D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
            D2D1.GeometrySink sink = pathG.Open();
            sink.BeginFigure(new DMath.RawVector2(pHandlePoint[0].X, pHandlePoint[0].Y), D2D1.FigureBegin.Filled);
            for(int i = 1; i < pHandlePoint.Length; i++)
            {
                sink.AddLine(new DMath.RawVector2(pHandlePoint[i].X, pHandlePoint[i].Y));
            }
            sink.EndFigure(D2D1.FigureEnd.Closed);
            sink.Close();
                
            BorderGeometry = pathG;

            UpdateBorderGraphicsPath(pHandlePoint);
        }

        private void UpdateBorderGraphicsPath(PointF[] pHandlePoint)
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
            if (pHandleIndex >= mPointArray.Count)
            {
                if (pStartPoint.Equals(mMatchingPoint) == false)
                {
                    if (System.Windows.Forms.Cursor.Current == System.Windows.Forms.Cursors.Hand)
                    {
                        Point pt = new Point(Convert.ToInt32((pStartPoint.X + mImageDrawPoint.X) * mScale), Convert.ToInt32((pStartPoint.Y + mImageDrawPoint.Y) * mScale));

                        for (int i = 0; i < HandlePoints.Length; i++)
                        {
                            int idxA = i;
                            int idxB = i + 1;

                            if (idxB == mPointArray.Count)
                            {
                                idxB = 0;
                            }

                            if (LineContains(HandlePoints[idxA], HandlePoints[idxB], pt))
                            {
                                mPointArray.Insert(idxB, pStartPoint);
                                UpdateShape(mImageDrawPoint, mScale);
                                HandleCount = mPointArray.Count;
                                mGuideWidth = pStartPoint.X;
                                mGuideHeight = pStartPoint.Y;
                                SelectedHandleIndex = idxB;
                                break;
                            }
                        }
                    }

                    mGuideAnglePoint = mAnglePoint;
                    mMatchingPoint = pStartPoint;
                    mPointArrayTemp.Clear();
                    mPointArrayTemp.AddRange(mPointArray.ToArray());
                }

            }
            else
            {
                sPointD Pt = mPointArray[pHandleIndex];

                // 시작점과 도형의 원형을 복사
                if (pStartPoint.Equals(mMatchingPoint) == false)
                {
                    Center = cCalculate. GetMidpointOfPoints(mPointArray.ToArray());
                    mGuideAnglePoint = mAnglePoint;
                    mMatchingPoint = pStartPoint;
                    mGuideWidth = Pt.X;
                    mGuideHeight = Pt.Y;

                    mGuideX = CenterX;
                    mGuideY = CenterY;
                    mPointArrayTemp.Clear();
                    mPointArrayTemp.AddRange(mPointArray.ToArray());

                }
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
            //bool IsShiftDown = Convert.ToBoolean(System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Shift);

            bool IsControlDown = Convert.ToBoolean(System.Windows.Forms.Control.ModifierKeys & System.Windows.Forms.Keys.Control);

            if (pHandleIndex < mPointArray.Count)
            {
                if (mPointArray.Count > 3 && IsControlDown)
                {
                    mPointArray.RemoveAt(pHandleIndex);
                    UpdateShape(new Point(), mScale);
                    SelectedHandleIndex = -1;
                    mMatchingPoint = Point.Empty;
                }
                else
                {


                    if (!IsShiftDown)
                    {
                        //변환전 중심으로 부터의 점의 길이
                        double Len = cCalculate.Ruler(new sPointD(mGuideX,mGuideY), mPointArrayTemp[pHandleIndex]);
                        //늘어난 길이
                        Len =  cCalculate.Ruler(new sPointD(mGuideX,mGuideY), mMovingPoint) - Len;

                        //sPointD Pt = new sPointD();
                        // 시작점과 도형의 원형을 복사

                        for (int i = 0; i < mPointArray.Count; i++)
                        {
                            //변환전 점의 각도
                            double ang = cCalculate.GetAngle(new sPointD(mGuideX,mGuideY), mPointArrayTemp[i]);

                            double CenterToPointLen = cCalculate.Ruler(new sPointD(mGuideX,mGuideY), mPointArrayTemp[i]) + Len;

                            mPointArray[i] = cCalculate.Rotate(cCalculate.GetRadian(ang), CenterToPointLen, mGuideX, mGuideY);
                        }

                    }
                    else
                    {
                        sPointD Pt = mPointArray[pHandleIndex];
                        Pt.X = mGuideWidth + pDelta.X;
                        Pt.Y = mGuideHeight + pDelta.Y;
                        mPointArray[pHandleIndex] = Pt;
                    }
                }
            }
              //전체 위치 이동
            else
            {


                sPointD Pt = mPointArray[0];
                // 시작점과 도형의 원형을 복사

                for (int i = 0; i < mPointArray.Count; i++)
                {
                    Pt.X = mPointArrayTemp[i].X + pDelta.X;
                    Pt.Y = mPointArrayTemp[i].Y + pDelta.Y;

                    mPointArray[i] = Pt;
                }
            }


            base.Center = cCalculate.GetMidpointOfPoints(mPointArray.ToArray());
        }





        #endregion



    }
}