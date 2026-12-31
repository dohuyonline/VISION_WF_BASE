using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using D2D1 = SharpDX.Direct2D1;

namespace ImageDisplayPlus
{
    public class cCtrDisplayTracker : cCtrImageDisplayDx
    {
        public enum eChangeSize
        {
            WIncreases,

            WReduction,

            HIncreases,

            HReduction
        }

        public enum eMoveDir
        {
            Left = 0,

            Right = 1,

            Up = 2,

            Down = 3,

            Cw,

            Ccw
        }



        public event EventHandler ChangeTrackerShape;

        private bool mIsTrackerMoving = false;

        protected override bool CanSelectResultOverlay
        {
            get
            {
                // ROI·학습 영역·원점 편집 중에는 기존 트래커 조작을 우선합니다.
                return base.CanSelectResultOverlay && !mIsTrackerMoving && !Tracker.Any(shape => shape.IsVisible);
            }
        }

        private readonly ToolStripItem mChangeShape = new ToolStripMenuItem();

        private readonly List<sPointD> mAnglePoints = new List<sPointD>();

        protected internal cTrackers Tracker = new cTrackers();

        // 외부 화면이 트래커의 변경값을 동기화할 수 있도록 이동 이벤트만 공개합니다.
        public event cTrackers.MoveEventHandler TrackerMoved
        {
            add { Tracker.MoveEvent += value; }
            remove { Tracker.MoveEvent -= value; }
        }

        public bool UseTrackerControlByKeyBoard { get; set; }

        #region # CONSTRUCTOR & DISTRUCTOR #

        public cCtrDisplayTracker()
        {
            //mChangeShape.Click += ChangeShape_Click;
            //mChangeShape.Text = "Change Shape";
            //mChangeShape.Visible = false;
            //ContextMenuStrip.Items.Add(mChangeShape);

            // ContextMenuStrip
        }

        #endregion

        #region # PROTECTED OVERRID KEY DOWN EVENTS #

        protected override void OnPreviewKeyDown(PreviewKeyDownEventArgs p)
        {
            if (UseTrackerControlByKeyBoard == false) return;

            if (p.Control)
            {
                if (p.KeyData == (Keys.Control | Keys.Left)) MoveTracker(eMoveDir.Ccw, 1);
                else if (p.KeyData == (Keys.Control | Keys.Right)) MoveTracker(eMoveDir.Cw, 1);
            }
            else if (p.Shift)
            {
                if (p.KeyData == (Keys.Shift | Keys.Left)) ChangeTrackerSize(eChangeSize.WReduction, 1);
                else if (p.KeyData == (Keys.Shift | Keys.Right)) ChangeTrackerSize(eChangeSize.WIncreases, 1);
                else if (p.KeyData == (Keys.Shift | Keys.Up)) ChangeTrackerSize(eChangeSize.HIncreases, 1);
                else if (p.KeyData == (Keys.Shift | Keys.Down)) ChangeTrackerSize(eChangeSize.HReduction, 1);
            }
            else if (p.KeyData == Keys.Left) MoveTracker(eMoveDir.Left, 1);
            else if (p.KeyData == Keys.Right) MoveTracker(eMoveDir.Right, 1);
            else if (p.KeyData == Keys.Up) MoveTracker(eMoveDir.Up, 1);
            else if (p.KeyData == Keys.Down) MoveTracker(eMoveDir.Down, 1);

            base.OnPreviewKeyDown(p);
        }

        #endregion

        public void AddTracker(IShape pShape)
        {
            if (pShape == null) return;
            pShape.RenderTarget = mDxRenderMain;
            Tracker.Add(pShape);
            if (mDxRenderMain != null)
                pShape.UpdateShape(new sPointD(ImageDrawPoint.X, ImageDrawPoint.Y), DrawScale);
            Rendering();

        }

        public IShape GetTracker(int pIdx)
        {
            if (Tracker.Count > pIdx) return Tracker[pIdx];
            else return null;
        }

        public IShape GetTracker(string pName)
        {
            return Tracker.FirstOrDefault(p => p.Name == pName);
        }
        public void RemoveTracker(string pName)
        {
            IShape target = GetTracker(pName);

            if(target != null)
            {
                Tracker.Remove(target);
                Rendering();
            }
        }

        public IShape GetSelectedTracker()
        {
            return Tracker.FirstOrDefault(p => p.IsSelected);
        }

        public void InvisibleTrackerAll()
        {
            foreach(IShape shape in Tracker) shape.IsVisible = false;
        }
        public void ClearTracker()
        {
            Tracker.Clear();
            Rendering();
        }

        public void ClearTracker(IShape pShape)
        {
            Tracker.Remove(pShape);
            Rendering();
        }

        private void ChangeShape_Click(object pSender, EventArgs p)
        {
            ChangeTrackerShape?.Invoke(this, new EventArgs());
        }

        public void MoveTracker(int pHandle, Point pMove)
        {
            var selectedShape = Tracker.GetSelectedShape();
            if (Tracker.Count <= 0 || selectedShape == null) return;

            if (selectedShape is cShapeBase ShapeBase)
            {
                ShapeBase.SelectedHandleIndex = pHandle;
                selectedShape.Transform(mMouseDownPoint, pMove, new sPointD(ImageDrawPoint.X, ImageDrawPoint.Y), DrawScale);
            }
            Rendering();
        }
        public void MoveTracker(eMoveDir pDir, double pDistance)
        {
            var selectedShape = Tracker.GetSelectedShape();
            if (Tracker.Count <= 0 || selectedShape == null) return;

            try
            {
                if (selectedShape.AvailableCenter)
                {
                    if (pDir == eMoveDir.Left) selectedShape.Center = new sPointD(selectedShape.Center.X - pDistance, selectedShape.Center.Y);
                    else if (pDir == eMoveDir.Right) selectedShape.Center = new sPointD(selectedShape.Center.X + pDistance, selectedShape.Center.Y);
                    else if (pDir == eMoveDir.Up) selectedShape.Center = new sPointD(selectedShape.Center.X, selectedShape.Center.Y - pDistance);
                    else if (pDir == eMoveDir.Down) selectedShape.Center = new sPointD(selectedShape.Center.X, selectedShape.Center.Y + pDistance);
                }
                else
                {
                    if (mMouseDownPoint.IsEmpty) mMouseDownPoint = new Point();

                    Point MovePoint = mMouseDownPoint;

                    if (pDir <= eMoveDir.Right) MovePoint.X = mMouseDownPoint.X + ((pDir == eMoveDir.Left) ? -1 : 1);
                    else MovePoint.Y = mMouseDownPoint.Y + ((pDir == eMoveDir.Up) ? -1 : 1);

                    selectedShape.Transform(mMouseDownPoint, MovePoint, new sPointD(ImageDrawPoint.X, ImageDrawPoint.Y), DrawScale);
                    mMouseDownPoint = MovePoint;
                }

                if (selectedShape.AvailableAngle)
                {
                    if (pDir == eMoveDir.Cw) selectedShape.Angle += pDistance / 10;
                    else if (pDir == eMoveDir.Ccw) selectedShape.Angle -= pDistance / 10;
                }

                Rendering();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        public void ChangeTrackerSize(eChangeSize pCommand, double pDistance)
        {
            IShape selectedShape = Tracker.GetSelectedShape();
            if (Tracker.Count <= 0 || selectedShape == null) return;
            try
            {
                if (pCommand == eChangeSize.HIncreases) selectedShape.Height += pDistance;
                else if (pCommand == eChangeSize.HReduction) selectedShape.Height -= pDistance;
                else if (pCommand == eChangeSize.WIncreases) selectedShape.Width += pDistance;
                else if (pCommand == eChangeSize.WReduction) selectedShape.Width -= pDistance;

                Rendering();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
        }

        #region # PROTECTED OVERRID MOUSE EVENTS #

        protected override void OnMouseMove(MouseEventArgs p)
        {
            UpdateMouseLocation(p);

            if (p.Button == MouseButtons.Left)
            {
                if (mAnglePoints.Count > 0) mAnglePoints.Clear();
                if (mMouseDownPoint.IsEmpty) mMouseDownPoint = p.Location;

                if (Tracker.TransformTracker(p.Location, mMouseDownPoint, new sPointD(ImageDrawPoint.X, ImageDrawPoint.Y), DrawScale))
                {
                    mIsTrackerMoving = true;
                    Rendering();
                    return;
                }
            }
            else if (p.Button == MouseButtons.None)
            {
                Tracker.SearchShape(p.Location, false);
            }
            base.OnMouseMove(p);
        }

        protected override void OnMouseDown(MouseEventArgs p)
        {
            mChangeShape.Visible = false;

            if (p.Button == MouseButtons.Left)
            {
                if (Tracker.SelectShape(p.Location))
                {
                    Tracker.TransformTracker(p.Location, p.Location, new sPointD(ImageDrawPoint.X, ImageDrawPoint.Y), DrawScale);

                    Rendering();
                }
            }
            else
            {
                int idx = Tracker.SearchShapeHandleIdx(p.Location);

                IShape s = Tracker.GetSelectedShape();


                if (s != null && idx != -1 && idx < s.HandleCount)
                {
                    //CanContextMenuStrip = false;

                }
                else
                {
                    mChangeShape.Visible = true;
                    //  CanContextMenuStrip = true;
                    Rendering();
                }
            }
            base.OnMouseDown(p);
        }

        protected override void OnMouseUp(System.Windows.Forms.MouseEventArgs p)
        {
            mIsTrackerMoving = false;
            base.OnMouseUp(p);
        }

        #endregion

        #region # DRAW METHODS #

        protected override void DrawAdditionalContent()
        {
            base.DrawAdditionalContent();
            mDxRenderMain.AntialiasMode = D2D1.AntialiasMode.PerPrimitive;
            // 장치가 복구되면 실행 취소 목록에서 복원된 트래커도 새 렌더링 대상에 연결합니다.
            foreach (var shape in Tracker) shape.RenderTarget = mDxRenderMain;
            Tracker.Draw(new sPointD(ImageDrawPoint.X, ImageDrawPoint.Y), DrawScale);
        }

        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // cCtrDisplayTracker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);

            this.ContextMenuStrip = null;
            this.Name = "cCtrDisplayTracker";
            this.ResumeLayout(false);

        }
    }
}
