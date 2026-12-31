using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ControlTreeView
{
    /// <summary>
    /// Implements specific selection logic and DragAndDrop logic.
    /// </summary>
    public class cNodeControl : Drv.Control.cThemedUserControl, INodeControl
    {
        public cTreeNode OwnerNode { get; set; }

        
        private Point mMouseDownPosition;
        private bool mUnselectAfterMouseUp; 
        private bool mUnselectOtherAfterMouseUp; //Flags that indicates what need to do on MouseUp

        /// <summary>
        /// Experimental property for changing control's position relative to lines
        /// </summary>
        public virtual Rectangle Area
        {
            get { return new Rectangle(Point.Empty,Size); }
        }

        public cNodeControl()
        {
            DoubleBuffered = true;
        }


        /// <summary>
        /// Raises the MouseDown event.
        /// </summary>
        /// <param name="e">A MouseEventArgs that contains the event data.</param>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            //Set selected nodes depends on selection mode
            mUnselectAfterMouseUp =mUnselectOtherAfterMouseUp= false;
            if (OwnerNode.OwnerTreeView.SelectionMode != eTreeViewSelectionMode.None)
            {
                if (((Control.ModifierKeys & Keys.Control) == Keys.Control)&&
                    (OwnerNode.OwnerTreeView.SelectionMode == eTreeViewSelectionMode.Multi ||
                    (OwnerNode.OwnerTreeView.SelectionMode == eTreeViewSelectionMode.MultiSameParent &&
                    (OwnerNode.OwnerTreeView.SelectedNodes.Count == 0 || OwnerNode.OwnerTreeView.SelectedNodes[0].ParentNode == OwnerNode.ParentNode))))
                {
                    if (!OwnerNode.IsSelected) OwnerNode.IsSelected = true;
                    else mUnselectAfterMouseUp = true;
                }
                else
                {
                    if (!OwnerNode.IsSelected)
                    {
                        OwnerNode.OwnerTreeView.ClearSelection();
                        OwnerNode.IsSelected = true;
                    }
                    else mUnselectOtherAfterMouseUp = true;
                }
            }
            //Set handlers that handle start or not start dragging
            mMouseDownPosition = OwnerNode.OwnerTreeView.PointToClient(Cursor.Position);//mouseDownPosition = e.Location;
            MouseUp += new MouseEventHandler(NotDragging);
            MouseMove += new MouseEventHandler(StartDragging);

            base.OnMouseDown(e);
        }

        //Start dragging if mouse was moved
        private void StartDragging(object sender, MouseEventArgs e)
        {
            Point movePoint = OwnerNode.OwnerTreeView.PointToClient(Cursor.Position);
            if (Math.Abs(mMouseDownPosition.X - movePoint.X) + Math.Abs(mMouseDownPosition.Y - movePoint.Y) > 5)
            //if (Math.Abs(mouseDownPosition.X - e.Location.X) + Math.Abs(mouseDownPosition.Y - e.Location.Y)>5)
            {
                MouseUp -= NotDragging;
                MouseMove -= StartDragging;

                OwnerNode.Drag();
            }
        }

        //Do not start dragging if mouse was up
        private void NotDragging(object sender, MouseEventArgs e)
        {
            MouseMove -= StartDragging;
            MouseUp -= NotDragging;
            if (mUnselectAfterMouseUp)
            {
                OwnerNode.IsSelected = false;
            }
            if (mUnselectOtherAfterMouseUp)
            {
                List<cTreeNode> nodesToUnselect = new List<cTreeNode>(OwnerNode.OwnerTreeView.SelectedNodes);
                nodesToUnselect.Remove(OwnerNode);
                foreach (cTreeNode node in nodesToUnselect) node.IsSelected = false;
            }
        }

        //private void InitializeComponent()
        //{
        //    this.SuspendLayout();
        //    // 
        //    // NodeControl
        //    // 
        //    this.Name = "NodeControl";
        //    this.ResumeLayout(false);

        //}
    }
}