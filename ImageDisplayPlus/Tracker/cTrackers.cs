using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;


namespace ImageDisplayPlus
{

    public class cTrackers : List<IShape>
    {
        private List<IShape> mLastTracker = new List<IShape>();

        #region # DEFINDED EVENTS #

        /// <summary>
        ///     트래커가 변형되었을 경우 발생
        /// </summary>
        public delegate void MoveEventHandler(IShape pShape);


        /// <summary>
        ///     RedrawingEvnet
        /// </summary>
        /// <param name="pRectF">새로 그릴 영역. 전체를 다시 그릴경우 Empty</param>
        public delegate void RepaintEventHandler(RectangleF pRectF);


        /// <summary>
        ///     개체가 바뀌어 새로 그려야 할 경우 발생
        /// </summary>
        public event RepaintEventHandler RepaintEvent;

        /// <summary>
        ///     트래커가 변형되었을 경우 발생
        /// </summary>
        public event MoveEventHandler MoveEvent;

        #endregion

        #region # PUBLIC METHODS #

        public void TurnLastTracker()
        {
            base.Clear();
            AddRange(mLastTracker.ToArray());
        }

        public IShape GetLastTracker(int Idx)
        {
            if (mLastTracker.Count > Idx) return mLastTracker[Idx];
            else return null;
            
            
        }

        public new void Clear()
        {
            if (Count > 0)
            {
                mLastTracker.Clear();

                mLastTracker.AddRange(ToArray());
            }
            base.Clear();
            try
            {
                if (RepaintEvent != null) RepaintEvent(RectangleF.Empty);
            }
            catch (Exception)
            {
                // ignored
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="pGrp"></param>
        /// <param name="pImagePoint"></param>
        /// <param name="pScale"></param>
        public void Draw(sPointD pImagePoint, double pScale)
        {
            foreach (var cs in this) cs.Draw(pImagePoint, pScale);
        }

        /// <summary>
        ///     선택된 Shape
        /// </summary>
        public IShape[] GetSelectedShapes()
        {
            var shapes = this.Where(p => p.IsSelected).ToList();

            if (shapes.Count > 0) return shapes.ToArray();
            return null;
        }

        /// <summary>
        ///     선택된 Shape
        /// </summary>
        public IShape GetSelectedShape()
        {
            return this.FirstOrDefault(p => p.IsSelected);
        }


        public int SearchShapeHandleIdx(Point pPoint)
        {
            int Idx = -1;

            this.Where(pCs => pCs.IsVisible).FirstOrDefault(pCs => (Idx = pCs.Contains(pPoint)) != -1);

            return Idx;
        }


        public IShape SearchShape(Point pPoint, bool pSelect = false)
        {
            IShape[] shapes = this.Where(pCs => pCs.IsVisible).Where(pCs => pCs.Contains(pPoint) != -1).ToArray();

                 if (shapes.Length == 0) return null;
            else if (shapes.Length == 1) return shapes[0];
            else
            {
                return shapes[shapes.Length - 1];
            }
        }

        public IShape SearchShape(Point pOint)
        {
            return SearchShape(pOint, true);
        }
        /// <summary>
        ///     모든 Shape 선택 취소
        /// </summary>
        public void UnselectShapeAll()
        {
            foreach (var s in this) s.IsSelected = false;
        }

        /// <summary>
        ///     Shape 선택
        /// </summary>
        /// <param name="pLocation">마우스 위치</param>
        public bool SelectShape(Point pLocation)
        {
            UnselectShapeAll();

            var shape = SearchShape(pLocation);
            if (shape == null) return false;
            shape.IsSelected = true;

            return true;
        }

        public bool TransformTracker(Point pLocation, Point pDragpoint, sPointD pPan, double pScale)
        {
            var shape = GetSelectedShape();

            // 선택된 도형이 있을 때
            if (shape == null) return false;

            shape.Transform(pDragpoint, pLocation, pPan, pScale);
            try
            {
                if (MoveEvent != null) MoveEvent(shape);
            }
            catch (Exception)
            {
                // ignored
            }

            return true;
        }
        #endregion
    }
}
