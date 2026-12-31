using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

using D2D1 = SharpDX.Direct2D1;
using DMath = SharpDX.Mathematics.Interop;

namespace ImageDisplayPlus
{
    [Serializable]
    public abstract class cShapeBase
    {

        protected static readonly string DEFAULT_NAME = string.Empty;
        protected static readonly int DEFAULT_X = 200;
        protected static readonly int DEFAULT_Y = 200;
        protected static readonly int DEFAULT_WIDTH = 150;
        protected static readonly int DEFAULT_HEIGHT = 150;
        protected static readonly int DEFAULT_ANGLE = 0;
        protected readonly double MIN_WIDTH = 10;
        protected readonly double MIN_HEIGHT = 10;
        protected readonly int HandleSize = 10;


        #region # MEMBERS #
        [NonSerialized]
        private Cursor mTrackerCursor = null;

        [NonSerialized]
        protected GraphicsPath mBorderGraphic;

        private double mWidth = 0;
        private double mHeight = 0;
        private double mAngle = 0;
        private PointF[] mHandlePoints = null;

        protected double mGuideX = 0;
        protected double mGuideY = 0;
        protected double mGuideAngle = 0;
        protected double mGuideWidth = 0;
        protected double mGuideHeight = 0;
        protected sPointD mImageDrawPoint = new sPointD();
        protected sPointD mMovingPoint = new sPointD();
        protected sPointD mAnglePoint = new sPointD();
        protected sPointD mGuideAnglePoint = new sPointD();
        protected PointF mMatchingPoint = Point.Empty;

        protected double mScale;
        protected bool mMoveTypeIsOnlyHandle = false;
        protected double mCenterAngleOffset = 0;
        protected bool mUseCenterAngleOffset = false;
        protected bool mUseLineSelect = false;

        #endregion

        #region # PROPERTIES #

        #region # Shape Option #

        public bool ViewCenterMark { get; set; }

        public bool AvailableAngle { get; set; }

        public bool AvailableCenter { get; protected set; }

        public bool AvailableWidth { get; protected set; }

        public bool AvailableHeight { get; protected set; }
        #endregion

        #region # Position#

        public double CenterX { get; set; }
        public double CenterY { get; set; }
        public double Width { get { return mWidth; } set { if (!double.IsNaN(value) && !double.IsInfinity(value)) { if (AvailableHeight == false) mHeight = value; mWidth = value; } } }
        public double Height { get { return mHeight; } set { if (!double.IsNaN(value) && !double.IsInfinity(value)) { if (AvailableHeight == false) Width = value; mHeight = value; } } }
        public double Angle { get { return mAngle % 360; } set { if (!double.IsNaN(value) && !double.IsInfinity(value)) mAngle = value; } }
        public sPointD Center { get { return new sPointD(CenterX, CenterY); } set { CenterX = value.X; CenterY = value.Y; } }
        #endregion

        public string Name { get; set; }
        public int HandleCount { get; protected set; }
        public PointF[] HandlePoints { get { return mHandlePoints ?? mHandlePoints.Clone() as PointF[]; } }

        public Color BorderColor { get; set; } = Color.Red;
        public Color HandleColor { get; set; } = Color.Lime;

        public int SelectedHandleIndex { get; set; }
        public int RotateHandleIdx { get; set; }
        public virtual bool IsSelected { get; set; }
        public bool IsVisible { get; set; }


        public bool UseTranform {get; set;} = true;
        public bool UseTranformMoving { get; set; } = true;
        protected bool IsShiftDown { get { return Convert.ToBoolean(Control.ModifierKeys & Keys.Shift); } }


        protected D2D1.Geometry[] HandleGeometry { get; set; }
        public D2D1.Geometry BorderGeometry { get; set; }
        public D2D1.Geometry CenterMarkGeometry { get; set; }

        public D2D1.WindowRenderTarget RenderTarget { get; set; }
        #endregion

        #region # CONSTRUCTOR & DISTRUCTOR #
        protected internal cShapeBase()
            : this(string.Empty)
        {
            ViewCenterMark = true;
            AvailableAngle = true;
            AvailableCenter = true;
            AvailableWidth = true;
            AvailableHeight = true;

            Initialize();
        }

        protected internal cShapeBase(string pName)
        {
            Name = pName;
            IsVisible = true;
            IsSelected = false;
            Initialize();
        }

        #endregion

        #region # ABSTRACT METHODS #
        protected abstract sPointD[] CreateHandlePoints();

        //protected abstract void UpdateBorderGraphicsPath(PointF[] pHandlePoint);

        protected abstract void UpdateBorder(PointF[] handle);

        protected abstract void Transform(int pHandleIndex, sPointD pDelta, double pAngleOffset);

        protected abstract double SetGuidePoints(int pHandleIndex, PointF pStartPoint, PointF pMovingPoint);

        protected abstract void Initialize();

        #endregion

        #region # PRIVATE METHODS #

        private sPointD GetCenterOfRectangle(RectangleF pRect)
        {
            sPointD CenterPt = new sPointD(pRect.X + pRect.Width / 2, pRect.Y + pRect.Height / 2);
            return CenterPt;
        }

        private sPointD GetCenterOfRectangle(DMath.RawRectangleF pRect)
        {
            double width = pRect.Right - pRect.Left;
            double height = pRect.Bottom - pRect.Top;

            sPointD CenterPt = new sPointD(pRect.Left + width / 2, pRect.Top + height / 2);
            return CenterPt;
        }

        #endregion

        #region # PUBLIC METHODS #

        private int ToAbgr(Color pColor)
        {
            int abgrColor = pColor.A | (pColor.B << 8) | (pColor.G << 16) | (pColor.R << 24);
            return abgrColor;

        }

        public virtual void Draw(sPointD pImagePoint, double pScale)
        {
            if (IsVisible == false) return;

            var bBrush = new D2D1.SolidColorBrush(RenderTarget, SharpDX.Color.FromAbgr(ToAbgr(BorderColor)));
            var hBrush = new D2D1.SolidColorBrush(RenderTarget, SharpDX.Color.FromAbgr(ToAbgr(HandleColor)));

            try
            {
                UpdateShape(pImagePoint, pScale);

                RenderTarget.AntialiasMode = D2D1.AntialiasMode.Aliased;
                RenderTarget.DrawGeometry(BorderGeometry, bBrush);
                if (ViewCenterMark)
                {
                    RenderTarget.DrawGeometry(CenterMarkGeometry, bBrush);
                }

                if (IsSelected == false) return;

                for (int i = 0; i < HandleGeometry.Length; i++)
                {
                    //if (i == RotateHandleIdx)
                    //{ //??? 회전 모양으로 바꾸기!
                    //    if (AvailableAngle)
                    //    {
                    //        using (Pen p = new Pen(HandleBrush, 3f))
                    //        {
                    //            DMath.RawRectangleF rotHandleRect = HandleGeometry.GetBounds();

                    //            var style = new D2D1.StrokeStyleProperties
                    //            {
                    //                LineJoin = D2D1.LineJoin.Round,
                    //                StartCap = D2D1.CapStyle.Round,
                    //                EndCap  = D2D1.CapStyle.Triangle
                    //            };

                    //            var stroke = new D2D1.StrokeStyle(RenderTarget.Factory, style);

                    //            p.EndCap = System.Drawing.Drawing2D.LineCap.Custom;

                    //            p.CustomEndCap = new AdjustableArrowCap(4f, 4f);
                    //            rotHandleRect.Inflate(4, 4);
                    //            pGrp.DrawArc(p, rotHandleRect, 100, 320);
                    //        }
                    //    }
                    //}
                    //else
                    {

                        if (i == RotateHandleIdx && AvailableAngle == false) continue;
                        if(UseTranform == false) continue;

                        RenderTarget.DrawGeometry(HandleGeometry[i], hBrush);
                        if (i == SelectedHandleIndex) RenderTarget.FillGeometry(HandleGeometry[i], hBrush);
                    }
                }
            }
            catch { }
            finally
            {
                bBrush?.Dispose();
                hBrush?.Dispose();
            }

        }

        public void Draw(Graphics pGrp, sPointD pPoint, double pScale)
        {
            //mImageDrawPoint = pPoint;
            //mScale     = pScale;

            //try
            //{
            //    pGrp.SmoothingMode = SmoothingMode.AntiAlias;

            //    UpdateShape(pPoint, pScale);

            //    float Scalef = (float)pScale;
            //    pGrp.DrawPath(BorderPen, mBorderGraphic);

            //    if (mCenterGraphic != null)
            //    {
            //        using (Pen p = new Pen(BorderPen.Color, 2f))
            //        {

            //            if (!mUseCenterAngleOffset)
            //            {
            //                p.EndCap = System.Drawing.Drawing2D.LineCap.Custom;

            //                float ArrowSize = mCenterGraphic.GetBounds().Width * 0.1f;
            //                p.CustomEndCap = new AdjustableArrowCap(ArrowSize, ArrowSize);

            //            }
            //            else if (IsSelected) p.Color = Color.FromArgb(230, Color.Lime);

            //            pGrp.DrawPath(p, mCenterGraphic);
            //        }
            //    }

            //    if (!IsSelected) return;

            //    if (mUseCenterAngleOffset)
            //    {
            //        using (Pen p = new Pen(HandleBrush, 2f))
            //        {
            //            p.CustomEndCap = new AdjustableArrowCap(HandleSize * 0.5f, HandleSize * 0.5f);

            //            PointF pt1 = ToPointF((Center + pPoint) * pScale);
            //            PointF pt2 = ToPointF((mAnglePoint + pPoint) * pScale);
            //            pGrp.DrawLine(p, pt1, pt2);
            //        }
            //    }

            //    for (int i = 0; i < mHandleGraphics.Length; i++)
            //    {

            //        GraphicsPath gp = mHandleGraphics[i];

            //        if (gp == null) continue;
            //        if (i == RotateHandleIdx)
            //        {
            //            if (AvailableAngle)
            //            {
            //                using (Pen p = new Pen(HandleBrush, 3f))
            //                {
            //                    RectangleF RotHandleRect = gp.GetBounds();

            //                    p.EndCap = System.Drawing.Drawing2D.LineCap.Custom;

            //                    p.CustomEndCap = new AdjustableArrowCap(4f, 4f);
            //                    RotHandleRect.Inflate(4, 4);
            //                    pGrp.DrawArc(p, RotHandleRect, 100, 320);
            //                }
            //            }
            //        }
            //        else
            //        {
            //            if (i == SelectedHandleIndex)
            //            {
            //                using (Pen p = new Pen(HandleBrush, 1f))
            //                {
            //                    pGrp.DrawPath(p, gp);
            //                }
            //            }
            //            else
            //            {
            //                pGrp.FillPath(HandleBrush, gp);
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message + ex.StackTrace); }
        }

        protected PointF[] ToPointF(sPointD[] pts)
        {
            PointF[] ptfs = new PointF[pts.Length];
            for (int i = 0; i < pts.Length; i++) ptfs[i] = pts[i].ToPointF();
            return ptfs;
        }


        private Cursor GetHandleCursor(int pHandleIdx)
        {
            mTrackerCursor?.Dispose();
            if (pHandleIdx > mHandlePoints.Length)
            {
                return Cursors.Default;
            }

            using (Bitmap bt = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bt))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    bool isLotateHandle = pHandleIdx == RotateHandleIdx;

                    if (isLotateHandle)
                    {
                        if (AvailableAngle)
                        {
                            using (Pen p = new Pen(BorderColor, 2f))
                            {
                                p.EndCap = LineCap.Custom;
                                p.CustomEndCap = new AdjustableArrowCap(4, 4);
                                float cursorSize = bt.Width * 0.5f;
                                g.DrawArc(p, new RectangleF((bt.Width - cursorSize) / 2, (bt.Height - cursorSize) / 2, cursorSize, cursorSize), 100, 350);
                            }
                        }
                    }
                    else
                    {
                        using (Pen p = new Pen(BorderColor, 2))
                        {
                            float arrowSize = 4;
                            p.EndCap = LineCap.Custom;
                            p.StartCap = LineCap.Custom;


                            sPointD centerPt = GetCenterOfRectangle(CenterMarkGeometry.GetBounds());

                            double dy = mHandlePoints[pHandleIdx].Y - centerPt.Y;
                            double dx = mHandlePoints[pHandleIdx].X - centerPt.X;

                            double angle = Math.Atan(dy / dx) * (180.0 / Math.PI);

                            if (angle.Equals(double.NaN)) return Cursors.Default;

                            p.CustomEndCap = new AdjustableArrowCap(arrowSize, arrowSize);
                            p.CustomStartCap = new AdjustableArrowCap(arrowSize, arrowSize);


                            PointF Pt1 = cCalculate.Rotate(cCalculate.GetRadian(angle), new PointF(2, bt.Height / 2), new PointF(bt.Width / 2, bt.Height / 2)).ToPointF();
                            PointF Pt2 = cCalculate.Rotate(cCalculate.GetRadian(angle), new PointF(bt.Width - 2, bt.Height / 2), new PointF(bt.Width / 2, bt.Height / 2)).ToPointF();

                            g.DrawLine(p, Pt1, Pt2);

                        }
                    }
                }

                mTrackerCursor = cCursorUtil.CreateCursor(bt);
                return mTrackerCursor;
            }


        }

        public bool LineContains(sPointD A, sPointD B, Point pt)
        {

            double angle = cCalculate.GetAngle(A.X, A.Y, B.X, B.Y);
            float len = Convert.ToSingle(cCalculate.Ruler(A.X, A.Y, B.X, B.Y));

            float RecSize = 5;
            sPointD[] Rec = new sPointD[]{
                new sPointD(A.X + RecSize * 2 ,A.Y - RecSize),
                new sPointD(A.X + RecSize * 2, A.Y +  RecSize),
                new sPointD(A.X + len -  RecSize * 2,A.Y + RecSize),
                new sPointD(A.X + len -  RecSize * 2,A.Y - RecSize)};


            for (int i = 0; i < Rec.Length; i++)
            {
                Rec[i] = cCalculate.Rotate(cCalculate.GetRadian(angle), new sPointD(Rec[i].X, Rec[i].Y), new sPointD(A.X, A.Y));
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(ToPointF(Rec));
                return path.IsVisible(pt);
            }
        }

        public int Contains(Point pPoint)
        {
            return Contains(pPoint, true);
        }

        private bool CheckVisible(RectangleF pBounds, PointF pPoint)
        {
            if (pPoint.X < pBounds.Left) return false;
            if (pPoint.X > pBounds.Right) return false;
            if (pPoint.Y < pBounds.Top) return false;
            if (pPoint.Y > pBounds.Bottom) return false;

            return true;
        }

        private bool CheckVisible(DMath.RawRectangleF pBounds, PointF pPoint)
        {
            if (pPoint.X < pBounds.Left) return false;
            if (pPoint.X > pBounds.Right) return false;
            if (pPoint.Y < pBounds.Top) return false;
            if (pPoint.Y > pBounds.Bottom) return false;

            return true;
        }

        public virtual int Contains(Point pPoint, bool pSelect = false)
        {
            if (IsVisible == false || HandleGeometry == null) return -1;

            //if(IsSelected)
            {
                for (var i = 0; i < HandleGeometry.Length; i++)                                                                         //핸들 위치 검색
                {
                    if (CheckVisible(HandleGeometry[i].GetBounds(), pPoint))
                    {
                        if (AvailableAngle == false && i == RotateHandleIdx) continue;
                        if(UseTranform)
                        {
                            Cursor.Current = GetHandleCursor(i);
                            if (pSelect) SelectedHandleIndex = i;
                            return i;
                        }
                        else if(UseTranformMoving)
                        {
                            Cursor.Current = Cursors.SizeAll;
                            if (pSelect) SelectedHandleIndex = HandlePoints.Length;
                            return HandlePoints.Length;
                        }
                    }
                }

                if (mUseLineSelect)
                {
                    //for (int i = 0; i < mHandlePoints.Length; i++)
                    //{
                    //    int idxA = i;
                    //    int idxB = i + 1;
                    //    if (idxB == mHandlePoints.Length) idxB = 0;

                    //    if (LineContains(mHandlePoints[idxA], mHandlePoints[idxB], pPoint))
                    //    {
                    //        Cursor.Current = Cursors.Hand;
                    //        if (pSelect) SelectedHandleIndex = mHandleGraphics.Length;
                    //        return mHandleGraphics.Length;
                    //    }
                    //}
                }

                if (mUseCenterAngleOffset == true)
                {
                    //PointF pt = ((mAnglePoint + mImageDrawPoint) * mScale).ToPointF();
                    //if (new Region(new RectangleF(pt.X - HandleSize, pt.Y - HandleSize, HandleSize * 2, HandleSize * 2)).IsVisible(pPoint))
                    //{
                    //    if (pSelect) SelectedHandleIndex = mHandleGraphics.Length + 1;
                    //    Cursor.Current = Cursors.UpArrow;
                    //    return mHandleGraphics.Length + 1;
                    //}
                }
            }

            if (mBorderGraphic != null && mBorderGraphic.IsVisible(pPoint) && UseTranformMoving)
            {
                Cursor.Current = Cursors.SizeAll;
                if (pSelect) SelectedHandleIndex = HandlePoints.Length;


                return HandlePoints.Length;
            }

            if (pSelect) SelectedHandleIndex = -1;
            return -1;
        }


        //public double GetHandleAngle(int HandleIdx)
        //{
        //    sPointD[] HandlePointArray = GetHandlePoints();
        //    // int HandleIdx = SelectedHandle;
        //    if (RotateHandleIdx != -1)
        //    {
        //        sPointD[] temp = new sPointD[HandlePointArray.Length - 1];

        //        for (int i = 0, idx = 0; i < HandlePointArray.Length; i++)
        //        {
        //            if (RotateHandleIdx == i) continue;

        //            temp[idx++] = HandlePointArray[i];
        //        }

        //        HandlePointArray = temp;
        //    }

        //    if (HandleIdx == -1 || HandleIdx >= HandlePointArray.Length) return 0;
        //    sPointD ptA = HandlePointArray[HandleIdx];
        //    sPointD ptB = (HandleIdx + 1 < HandlePointArray.Length) ? HandlePointArray[HandleIdx + 1] : HandlePointArray[0];
        //    sPointD ptC = (HandleIdx - 1 >= 0) ? HandlePointArray[HandleIdx - 1] : HandlePointArray[HandlePointArray.Length - 1];

        //    return cTriangle.GetAngleBy3Point(ptA, ptB, ptC)[1];
        //}


        public virtual void Transform(Point pLocation, Point pDragpoint, sPointD pImagePoint, double pScale)
        {
           

            mImageDrawPoint = pImagePoint;
            mScale = pScale;

            var startPoint = GetImagePointByDisplay(pLocation, pImagePoint, pScale);
            var movingPoint = GetImagePointByDisplay(pDragpoint, pImagePoint, pScale);

            mMovingPoint = movingPoint;
            try
            {

                double AngleOffset = SetGuidePoints(SelectedHandleIndex, startPoint, movingPoint);


                // 이동한 위치
                sPointD orgin = new sPointD(mGuideX, mGuideY);

                sPointD Pt2 = cCalculate.Rotate(-cCalculate.GetRadian(Angle + AngleOffset), startPoint, orgin);
                sPointD Pt1 = cCalculate.Rotate(-cCalculate.GetRadian(Angle + AngleOffset), movingPoint, orgin);

                //  sPointD Pt2 = pStartPoint;
                sPointD delta = new sPointD(Pt1.X - Pt2.X, Pt1.Y - Pt2.Y);

                sPointD deltaOrg = new sPointD(mMovingPoint.X - startPoint.X, movingPoint.Y - startPoint.Y);

                if (RotateHandleIdx == SelectedHandleIndex)
                {
                    if (UseTranform == false) return;
                    double rotationX = movingPoint.X - orgin.X;
                    double rotationY = movingPoint.Y - orgin.Y;
                    // 중심에서는 회전 방향을 정할 수 없으므로 이전 각도를 유지합니다.
                    if (rotationX == 0 && rotationY == 0) return;

                    // 사분면을 구분하여 회전 핸들이 경계를 지날 때 180도씩 튀지 않게 합니다.
                    double handleAngle = cCalculate.GetDegree(Math.Atan2(rotationY, rotationX));
                    // 위쪽 회전 핸들의 기준각 270도를 빼고 0도 이상 360도 미만으로 맞춥니다.
                    Angle = ((handleAngle - 270) % 360 + 360) % 360;
                }
                else if (RotateHandleIdx != -1 && RotateHandleIdx + 1 == SelectedHandleIndex)
                {
                    if (UseTranformMoving == false) return;
                    CenterX = mGuideX + deltaOrg.X;
                    CenterY = mGuideY + deltaOrg.Y;
                }
                else if (SelectedHandleIndex == HandleCount)
                {
                    if (UseTranformMoving == false) return;
                    CenterX = mGuideX + deltaOrg.X;
                    CenterY = mGuideY + deltaOrg.Y;
                }
                else
                {
                    if (UseTranform == false) return;
                    if (SelectedHandleIndex >= HandlePoints.Length && mUseCenterAngleOffset)
                    {
                        //if (CheckVisible(HandleGeometry[SelectedHandleIndex].GetBounds(), pDragpoint) == false)
                        //    return;

                        //// int idx = -1;
                        //GraphicsPath path = mHandleGraphics.FirstOrDefault(p => p != null && p.IsVisible(pDragpoint));

                        //if (path != null)
                        //{
                        //    sPointD pt = GetCenterOfRectangle(path.GetBounds());
                        //    mAnglePoint = new sPointD(pt.X / pScale - pImagePoint.X, pt.Y / pScale - pImagePoint.Y);
                        //}
                        //else
                        //{
                        //    mAnglePoint.X = mGuideAnglePoint.X + deltaOrg.X;
                        //    mAnglePoint.Y = mGuideAnglePoint.Y + deltaOrg.Y;
                        //}

                        //mCenterAngleOffset = cCalculate.GetAngle(Center, mAnglePoint);

                        ////System.Diagnostics.Debug.WriteLine(CenterAngleOffset);
                        //if (mHandleGraphics.Length + 1 == SelectedHandleIndex)
                        //    return;
                    }

                    Transform(SelectedHandleIndex, delta, AngleOffset);
                }
            }
            catch
            {
            }
        }

        private void UpdateHandle()
        {
           
            if (this is cShapeCross == false)
            {
                if (AvailableAngle == false) Angle = 0;
            }

            sPointD[] handlePointsOrg = CreateHandlePoints();
            PointF[] handlePointsTransformation = new PointF[handlePointsOrg.Length];
            D2D1.Geometry[] handleGeometry = new D2D1.Geometry[handlePointsOrg.Length];

            double angleRadian = cCalculate.GetRadian(Angle);

            D2D1.Geometry CreateHandleGeometry(RectangleF pRect)
            {
                sPointD center = new sPointD(pRect.X + pRect.Width / 2, pRect.Y + pRect.Height / 2);

                PointF[] handleEdgePts = new PointF[4];
                handleEdgePts[0] = cCalculate.Rotate(angleRadian, new sPointD(pRect.Left, pRect.Top), center).ToPointF();
                handleEdgePts[1] = cCalculate.Rotate(angleRadian, new sPointD(pRect.Right, pRect.Top), center).ToPointF();
                handleEdgePts[2] = cCalculate.Rotate(angleRadian, new sPointD(pRect.Right, pRect.Bottom), center).ToPointF();
                handleEdgePts[3] = cCalculate.Rotate(angleRadian, new sPointD(pRect.Left, pRect.Bottom), center).ToPointF();

                D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
                D2D1.GeometrySink sink = pathG.Open();
                sink.BeginFigure(new DMath.RawVector2(handleEdgePts[0].X, handleEdgePts[0].Y), D2D1.FigureBegin.Filled);
                sink.AddLine(new DMath.RawVector2(handleEdgePts[1].X, handleEdgePts[1].Y));
                sink.AddLine(new DMath.RawVector2(handleEdgePts[2].X, handleEdgePts[2].Y));
                sink.AddLine(new DMath.RawVector2(handleEdgePts[3].X, handleEdgePts[3].Y));
                sink.EndFigure(D2D1.FigureEnd.Closed);
                sink.Close();


                return pathG;
            }

            for (int i = 0; i < handlePointsOrg.Length; i++)
            {
                sPointD pD;

                if (this is cShapeRuler || this is cShapeHorizontal)
                {
                    pD = handlePointsOrg[i];
                }
                else
                {
                    pD = cCalculate.Rotate(angleRadian, handlePointsOrg[i], Center);
                }
                PointF pF = new PointF(Convert.ToSingle(pD.X * mScale + mImageDrawPoint.X * mScale), Convert.ToSingle(pD.Y * mScale + mImageDrawPoint.Y * mScale));
                handlePointsTransformation[i] = pF;
                handleGeometry[i] = CreateHandleGeometry(new RectangleF(pF.X - HandleSize / 2, pF.Y - HandleSize / 2, HandleSize, HandleSize));
            }
            mHandlePoints = handlePointsTransformation;

            if (HandleGeometry != null) for (int i = 0; i < HandleGeometry.Length; i++) HandleGeometry[i]?.Dispose();

            HandleGeometry = handleGeometry;
        }


        private void UpdateCenterMarkPath()
        {
            CenterMarkGeometry?.Dispose();

            //if (AvailableHeight == false && AvailableWidth == false)
            {
                //    ViewCenterMark = false;
            }
            //else
            {
                if (AvailableHeight == false) Height = Width;

                double angleRadian = cCalculate.GetRadian(Angle);
                float len = (float)Math.Min(Width, Height) * 0.2f;

                PointF pt1 = cCalculate.Rotate(angleRadian, new sPointD(Center.X, Center.Y + len / 2), Center).ToPointF();
                PointF pt2 = cCalculate.Rotate(angleRadian, new sPointD(Center.X, Center.Y - len / 2), Center).ToPointF();
                PointF pt3 = cCalculate.Rotate(angleRadian, new sPointD(Center.X - len / 2, Center.Y), Center).ToPointF();
                PointF pt4 = cCalculate.Rotate(angleRadian, new sPointD(Center.X + len / 2, Center.Y), Center).ToPointF();


                pt1 = new PointF(Convert.ToSingle(pt1.X * mScale + mImageDrawPoint.X * mScale), Convert.ToSingle(pt1.Y * mScale + mImageDrawPoint.Y * mScale));
                pt2 = new PointF(Convert.ToSingle(pt2.X * mScale + mImageDrawPoint.X * mScale), Convert.ToSingle(pt2.Y * mScale + mImageDrawPoint.Y * mScale));
                pt3 = new PointF(Convert.ToSingle(pt3.X * mScale + mImageDrawPoint.X * mScale), Convert.ToSingle(pt3.Y * mScale + mImageDrawPoint.Y * mScale));
                pt4 = new PointF(Convert.ToSingle(pt4.X * mScale + mImageDrawPoint.X * mScale), Convert.ToSingle(pt4.Y * mScale + mImageDrawPoint.Y * mScale));

                D2D1.PathGeometry pathG = new D2D1.PathGeometry(RenderTarget.Factory);
                D2D1.GeometrySink sink = pathG.Open();
                sink.BeginFigure(new DMath.RawVector2(pt1.X, pt1.Y), D2D1.FigureBegin.Filled);
                sink.AddLine(new DMath.RawVector2(pt2.X, pt2.Y));
                sink.EndFigure(D2D1.FigureEnd.Closed);

                sink.BeginFigure(new DMath.RawVector2(pt3.X, pt3.Y), D2D1.FigureBegin.Filled);
                sink.AddLine(new DMath.RawVector2(pt4.X, pt4.Y));
                sink.EndFigure(D2D1.FigureEnd.Closed);

                sink.Close();
                CenterMarkGeometry = pathG;
            }
        }


        public void UpdateShape()
        {
            // 처음 화면을 그리기 전이나 장치 복구 중에도 ROI 갱신 요청이 들어올 수 있습니다.
            if (RenderTarget == null || RenderTarget.IsDisposed) return;
            BorderGeometry = BorderGeometry ?? new D2D1.PathGeometry(RenderTarget.Factory);
            UpdateHandle();
            UpdateBorder(mHandlePoints);
            UpdateCenterMarkPath();
        }
        public void UpdateShape(sPointD pPoint, double pScale)
        {
            mImageDrawPoint = pPoint;
            mScale = pScale;
            UpdateShape();

            // mHandleGraphics = mHandleGraphics ?? new GraphicsPath[handlePoints.Length];

            //// mBorderGraphic = BorderOrigin.Clone() as GraphicsPath;

            // D2D1.Geometry g = new D2D1.Geometry(BorderOrigin.NativePointer);

            // // 디스플레이 비율과 위치값 적용
            // using (var mat = new Matrix())
            // {
            //     mat.Scale((float)pScale, (float)pScale);
            //     mat.Translate((float)pPoint.X, (float)pPoint.Y);
            //     mat.TransformPoints(handlePoints);
            //     if (mBorderGraphic != null) mBorderGraphic.Transform(mat);
            //     if (mCenterGraphic != null) mCenterGraphic.Transform(mat);
            // }

            // lock (mHandleGraphics)
            // {
            //     if (mHandleGraphics.Length != handlePoints.Length)
            //     {
            //         for (var i = 0; i < mHandleGraphics.Length; i++) if (mHandleGraphics[i] != null) mHandleGraphics[i].Dispose();

            //         mHandleGraphics = new GraphicsPath[handlePoints.Length];
            //     }

            //     for (var i = 0; i < handlePoints.Length; i++)
            //     {

            //         if (mHandleGraphics[i] == null) mHandleGraphics[i] = new GraphicsPath();
            //         mHandleGraphics[i].Reset();
            //         mHandleGraphics[i].AddRectangle(new RectangleF(handlePoints[i].X - HandleSize / 2, handlePoints[i].Y - HandleSize / 2, HandleSize, HandleSize));
            //         mHandleGraphics[i].CloseFigure();
            //     }
            // }
        }

        /// <summary>
        ///     도형의 최외곽 사각 영역을 반환
        /// </summary>
        /// <returns></returns>
        public RectangleF GetBound()
        {
            DMath.RawRectangleF rawRect = BorderGeometry.GetBounds();
            RectangleF rect = new RectangleF(rawRect.Left, rawRect.Top, rawRect.Right - rawRect.Left, rawRect.Bottom - rawRect.Top);

            rect = GetImageRectByDisplay(rect, mImageDrawPoint, mScale);

            return rect;
        }
        #endregion


        #region  # 배율계산 #

        /// <summary>
        ///     1배율 이미지의 포인트위치에 배율과 이동값을 적용하여 반환
        /// </summary>
        public static void GetDisplayPointByImage(ref Point pOint, sPointD pPan, double pScale)
        {
            pOint.X = Convert.ToInt32((pOint.X + pPan.X) * pScale);
            pOint.Y = Convert.ToInt32((pOint.Y + pPan.Y) * pScale);
        }

        public static Point GetDisplayPointByImage(Point pOint, sPointD pPan, double pScale)
        {
            GetDisplayPointByImage(ref pOint, pPan, pScale);
            return pOint;
        }

        /// <summary>
        ///     1배율 이미지의 포인트위치에 배율과 이동값을 적용하여 반환
        /// </summary>
        public static void GetDisplayPointByImage(ref double pPointX, ref double pPointY, sPointD pPan, double pScale)
        {
            pPointX = (pPointX + pPan.X) * pScale;
            pPointY = (pPointY + pPan.Y) * pScale;
        }

        /// <summary>
        ///     1배율 이미지의 크기에 배율과 이동값을 적용하여 반환
        /// </summary>
        public static void GetDisplaySizeByImage(ref Size pSize, sPointD pPan, double pScale)
        {
            pSize.Width = Convert.ToInt32(pSize.Width * pScale);
            pSize.Height = Convert.ToInt32(pSize.Height * pScale);
        }

        public static Size GetDisplaySizeByImage(Size pSize, sPointD pPan, double pScale)
        {
            GetDisplaySizeByImage(ref pSize, pPan, pScale);
            return pSize;
        }

        /// <summary>
        ///     1배율 이미지의 크기에 배율과 이동값을 적용하여 반환
        /// </summary>
        public static void GetDisplaySizeByImage(ref double pWidth, ref double pHeight, sPointD pPan, double pScale)
        {
            pWidth = pWidth * pScale;
            pHeight = pHeight * pScale;
        }

        /// <summary>
        ///     1배율 이미지의 크기에 배율과 이동값을 적용하여 반환
        /// </summary>
        public static Rectangle GetDisplayRectByImage(Rectangle pRect, sPointD pPan, double pScale)
        {
            return new Rectangle(GetDisplayPointByImage(pRect.Location, pPan, pScale),
                GetDisplaySizeByImage(pRect.Size, pPan, pScale));
        }

        /// <summary>
        ///     배율이 적용되어 있는 포인트 위치를 1배율 위치를 가져옴
        /// </summary>
        public static void GetImagePointByDisplay(ref PointF pOint, sPointD pPan, double pScale)
        {
            pOint.X = Convert.ToSingle(pOint.X / pScale - pPan.X);
            pOint.Y = Convert.ToSingle(pOint.Y / pScale - pPan.Y);
        }

        public static PointF GetImagePointByDisplay(PointF pOint, sPointD pPan, double pScale)
        {
            cShapeBase.GetImagePointByDisplay(ref pOint, pPan, pScale);
            return pOint;
        }

        public static void GetImagePointByDisplay(ref double pPointX, ref double pPointY, sPointD pPan, double pScale)
        {
            pPointX = Convert.ToInt32(pPointX / pScale - pPan.X);
            pPointY = Convert.ToInt32(pPointY / pScale - pPan.Y);
        }

        /// <summary>
        ///     배율이 적용되어 있는 크기를 1배울 크기로 가져옴
        /// </summary>
        public static void GetImageSizeByDisplay(ref SizeF pSize, sPointD pPan, double pScale)
        {
            pSize.Width = Convert.ToSingle(pSize.Width / pScale);
            pSize.Height = Convert.ToSingle(pSize.Height / pScale);
        }

        public static SizeF GetImageSizeByDisplay(SizeF pSize, sPointD pPan, double pScale)
        {
            GetImageSizeByDisplay(ref pSize, pPan, pScale);
            return pSize;
        }

        /// <summary>
        ///     배율이 적용되어 있는 크기를 1배울 크기로 가져옴
        /// </summary>
        public static void GetImageSizeByDisplay(ref double pWidth, ref double pHeight, sPointD pPan, double pScale)
        {
            pWidth /= pScale;
            pHeight /= pScale;
        }

        /// <summary>
        ///     배율이 적용되어 있는 크기를 1배울 크기로 가져옴
        /// </summary>
        public static RectangleF GetImageRectByDisplay(RectangleF pRect, sPointD pPan, double pScale)
        {
            PointF Pt = GetImagePointByDisplay(pRect.Location, pPan, pScale);
            return new RectangleF(Pt, GetImageSizeByDisplay(pRect.Size, pPan, pScale));
        }

        #endregion
    }
}
