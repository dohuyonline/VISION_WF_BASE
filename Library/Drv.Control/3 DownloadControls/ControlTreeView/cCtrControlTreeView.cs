using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using Drv.Control.Properties;

namespace ControlTreeView
{
    public partial class cCtrControlTreeView : Panel, INodeContainer
    {
        #region # Events #
        /// <summary>
        /// Occurs when the tree node is collapsed.
        /// </summary>
        public event EventHandler<cTreeViewEventArgs> CollapseNode;

        /// <summary>
        /// Occurs when the tree node is expanded.
        /// </summary>
        public event EventHandler<cTreeViewEventArgs> ExpandNode;

        /// <summary>
        /// Occurs when the tree node is selected.
        /// </summary>
        public event EventHandler<cTreeViewEventArgs> SelectNode;
        #endregion

        /// <summary>
        /// Gets the default size of the control.
        /// </summary>
        /// <value>The default Size of the control.</value>
        protected override Size DefaultSize
        {
            get { return new Size(100, 100); }
        }

        internal Pen mSelectionPen;
        internal SolidBrush mSelectionBrush;
        private int mSuspendUpdateCount;
        /// <summary>
        /// The list of lines for the CTreeView.
        /// </summary>
        private List<cTreeNode.sLine> mRootLines;

        #region # PROPERTY MEMBERS #
        internal List<cTreeNode>         mSelectedNodes;
        private eTreeViewDrawStyle       mDrawStyle;
        private eTreeViewSelectionMode   mSelectionMode;
        private eTreeViewDragAndDropMode mDragAndDropMode;
        private sTreeViewPlusMinus       mPlusMinus;
        private bool                     mShowPlusMinus;
        private bool                     mShowLines;
        private bool                     mShowRootLines;
        private int                      mIndentDepth;
        private int                      mIndentWidth;
        private Pen                      mLinesPen;
        #endregion

        #region # PRIVATE PROPERTIES #
        /// <summary>
        /// 
        /// </summary>
        internal bool SuspendUpdate
        {
            get
            {
                if (mSuspendUpdateCount > 0)
                    return true;
                else
                    return false;
            }
        } 
        #endregion

        #region # PUBLIC PROPERTIES #

        [BrowsableAttribute(false)]
        public cCtrControlTreeView OwnerTreeView
        {
            get { return this; }
        }

        /// <summary>
        /// Gets the collection of tree nodes that are assigned to the CTreeView control.
        /// </summary>
        //[EditorAttribute(typeof(CTreeViewEditor), typeof(System.Drawing.Design.UITypeEditor))]
        [BrowsableAttribute(false)]
        public cTreeNodeCollection Nodes { get; private set; }

        /// <summary>
        /// Gets or sets the delimiter string that the tree node path uses.
        /// </summary>
        /// <value>The delimiter string that the tree node CTreeNode.FullPath property uses. The default is the backslash character (\).</value>
        [DefaultValue(@"\")]
        public string PathSeparator { get; set; }

        /// <summary>
        /// Gets the first child tree node in the tree node collection.
        /// </summary>
        /// <value>The first child CTreeNode in the Nodes collection.</value>
        [BrowsableAttribute(false)]
        public cTreeNode FirstNode
        {
            get { return Nodes[0]; }
        }

        /// <summary>
        /// Gets the last child tree node in the tree node collection.
        /// </summary>
        /// <value>A CTreeNode that represents the last child tree node.</value>
        [BrowsableAttribute(false)]
        public cTreeNode LastNode
        {
            get { return Nodes[Nodes.Count - 1]; }
        }

        /// <summary>
        /// 
        /// </summary>
        [Browsable(false)]
        public ReadOnlyCollection<cTreeNode> SelectedNodes
        {
            get { return mSelectedNodes.AsReadOnly(); }
        }

        /// <summary>
        /// Gets or sets way that will draw the CTreeView.
        /// </summary>
        public eTreeViewDrawStyle DrawStyle
        {
            get { return mDrawStyle; }
            set
            {
                if (mDrawStyle != value)
                {
                    mDrawStyle = value;
                    //this.AutoScrollPosition = new Point(0, 0);
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// Gets or sets a bitmaps for plus-sign (+) and minus-sign (-) buttons of this CTreeView.
        /// </summary>
        [Browsable(false)]
        public sTreeViewPlusMinus PlusMinus
        {
            get { return mPlusMinus; }
            set
            {
                    mPlusMinus = value;
                    Refresh();
            }
        }
        /// <summary>
        /// Gets or sets a value indicating whether plus-sign (+) and minus-sign (-) buttons are displayed next to tree nodes that contain child tree nodes.
        /// </summary>
        /// <value>true  if plus sign and minus sign buttons are displayed next to tree nodes that contain child tree nodes; otherwise, false. The default is true.</value>
        [DefaultValue(true)]
        public bool ShowPlusMinus
        {
            get { return mShowPlusMinus; }
            set
            {
                if (mShowPlusMinus != value)
                {
                    mShowPlusMinus = value;
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether lines are drawn between tree nodes.
        /// </summary>
        /// <value>true  if lines are drawn between tree nodes; otherwise, false. The default is true.</value>
        [DefaultValue(true)]
        public bool ShowLines
        {
            get { return mShowLines; }
            set
            {
                if (mShowLines != value)
                {
                    mShowLines = value;
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether lines are drawn for the root nodes of the CTreeView.
        /// </summary>
        /// <value>true  if lines are drawn for the root nodes of the CTreeView; otherwise, false. The default is true.</value>
        [DefaultValue(true)]
        public bool ShowRootLines
        {
            get { return mShowRootLines; }
            set
            {
                if (mShowRootLines != value)
                {
                    mShowRootLines = value;
                    Recalculate();
                }
            }
        }

        private bool mMinimizeCollapsed;
        /// <summary>
        /// Gets or sets a value indicating whether position of nodes recalculated when collapsing for diagram style of this CTreeView.
        /// </summary>
        [DefaultValue(true)]
        public bool MinimizeCollapsed
        {
            get { return mMinimizeCollapsed; }
            set
            {
                if (mMinimizeCollapsed != value)
                {
                    mMinimizeCollapsed = value;
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        [DefaultValue(typeof(eTreeViewSelectionMode), "Multi")]
        public eTreeViewSelectionMode SelectionMode
        {
            get { return mSelectionMode; }
            set
            {
                if (mSelectionMode != value)
                {
                    mSelectionMode = value;
                    ClearSelection();
                }
            }
        }

        [DefaultValue(typeof(eTreeViewDragAndDropMode), "ReplaceReorder")]
        public eTreeViewDragAndDropMode DragAndDropMode
        {
            get { return mDragAndDropMode; }
            set
            {
                if (mDragAndDropMode != value)
                {
                    mDragAndDropMode = value;
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// Gets or sets the distance to indent each child tree node level.
        /// </summary>
        [DefaultValue(30)]
        public int IndentDepth
        {
            get { return mIndentDepth; }
            set
            {
                if (mIndentDepth != value)
                {
                    mIndentDepth = value;
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// Gets or sets the minimal distance between child tree nodes.
        /// </summary>
        [DefaultValue(10)]
        public int IndentWidth
        {
            get { return mIndentWidth; }
            set
            {
                if (mIndentWidth != value)
                {
                    mIndentWidth = value;
                    Recalculate();
                }
            }
        }

        /// <summary>
        /// Gets or sets the Pen for drawing lines of this CTreeView
        /// </summary>
        [Browsable(false)]
        public Pen LinesPen
        {
            get { return mLinesPen; }
            set
            {
                mLinesPen?.Dispose();
                mLinesPen = value;
                Refresh();
            }
        }

        /// <summary>
        /// The union of all child nodes bounds.
        /// </summary>
        [BrowsableAttribute(false)]
        public Rectangle BoundsSubtree { get; internal set; }

        /// <summary>
        /// Contains destination of dragged nodes.
        /// </summary>
        [BrowsableAttribute(false)]
        public sDragTargetPositionClass DragTargetPosition { get; private set; }

        #endregion

        #region # CONSTRUCTORS #
        /// <summary>
        /// Initializes a new instance of the CTreeView class.
        /// </summary>
        public cCtrControlTreeView()
            : base()
        {
            mSuspendUpdateCount = 0;
            BeginUpdate();

            Nodes             = new cTreeNodeCollection(this);
            mSelectedNodes    = new List<cTreeNode>();
            SelectionMode     = eTreeViewSelectionMode.Multi;
            DragAndDropMode   = eTreeViewDragAndDropMode.ReplaceReorder;

            PathSeparator     =@"\";
            ShowPlusMinus     = true;
            ShowLines         = true;
            ShowRootLines     = true;
            MinimizeCollapsed = true;
            DoubleBuffered    = true;
            IndentDepth       = 30;
            IndentWidth       = 10;

            mSelectionBrush = new SolidBrush(SystemColors.Highlight);
            mSelectionPen = new Pen(Color.Black, 1.0F)
            {
                DashStyle = DashStyle.Dot
            };
            LinesPen = new Pen(Color.Black, 1.0F)
            {
                DashStyle = DashStyle.Dot
            };

            GraphicsPath path = new GraphicsPath();
            path.AddLines(new Point[] { new Point(0, 0), new Point(1, 1), new Point(-1, 1), new Point(0, 0) });
            CustomLineCap cap = new CustomLineCap(null, path)
            {
                WidthScale = 1.0f
            };

            mDragDropLinePen = new Pen(Color.Black, 2.0F)
            {
                CustomStartCap = cap,
                CustomEndCap = cap
            };


            Bitmap imagePlus = Resources.plus;
            Bitmap imageMinus = Resources.minus;
            PlusMinus = new sTreeViewPlusMinus(imagePlus, imageMinus);

            mScrollTimer = new Timer();
            mScrollTimer.Tick += new EventHandler(scrollTimer_Tick);
            mScrollTimer.Interval = 1;

            EndUpdate();
        }
        #endregion

        #region # PRIVATE METHODS #
        internal void Recalculate()
        {
            if (!SuspendUpdate)
            {
                Func<cTreeNode, Point> plusMinusCalc = null;
                Func<cTreeNode, cTreeNode.sLine> parentLineCalc = null;
                Func<cTreeNodeCollection, cTreeNode.sLine> commonLineCalc = null;
                Func<cTreeNode, cTreeNode.sLine> childLineCalc = null;
                const int endLineIndent = 2;
                bool showRootPlusMinus = true;

                //Calculate Visible
                foreach (cTreeNode rootNode in Nodes)
                {
                    rootNode.Nodes.TraverseNodes(node => { node.Visible = false; });
                    rootNode.Nodes.TraverseNodes(node => node.ParentNode.IsExpanded, node =>
                    {
                        node.Visible = true;
                    });
                }

                switch (DrawStyle)
                {
                    case eTreeViewDrawStyle.LinearTree:
                        showRootPlusMinus = ShowRootLines;
                        Point startLocation = new Point(Padding.Left + 3, Padding.Top + 3);
                        if (ShowRootLines)
                            startLocation.X += IndentDepth;
                        foreach (cTreeNode node in Nodes)
                            startLocation.Y = node.NextLocation(startLocation).Y;
                        plusMinusCalc = new Func<cTreeNode, Point>(eachNode =>
                            new Point(eachNode.Location.X - IndentDepth + 5, eachNode.Location.Y + eachNode.Bounds.Height / 2));
                        parentLineCalc = new Func<cTreeNode, cTreeNode.sLine>(parent => new cTreeNode.sLine(
                            new Point(parent.Location.X + 5, parent.Location.Y + parent.Bounds.Height + endLineIndent),
                            new Point(parent.Location.X + 5, parent.FirstNode.Location.Y + parent.FirstNode.Bounds.Height / 2)));
                        commonLineCalc = new Func<cTreeNodeCollection, cTreeNode.sLine>(nodes => new cTreeNode.sLine(
                            new Point(nodes[0].Location.X - IndentDepth + 5, nodes[0].Location.Y + nodes[0].Bounds.Height / 2),
                            new Point(nodes[0].Location.X - IndentDepth + 5, nodes[nodes.Count - 1].Location.Y + nodes[nodes.Count - 1].Bounds.Height / 2)));
                        childLineCalc = new Func<cTreeNode, cTreeNode.sLine>(child => new cTreeNode.sLine(
                            new Point(child.Location.X - IndentDepth + 5, child.Location.Y + child.Bounds.Height / 2),
                            new Point(child.Location.X - endLineIndent, child.Location.Y + child.Bounds.Height / 2)));
                        break;

                    case eTreeViewDrawStyle.HorizontalDiagram:
                        int startX = Padding.Left + 3;
                        int startYMax = Padding.Top + 3;
                        if (ShowRootLines)
                            startX += IndentDepth;
                        foreach (cTreeNode node in Nodes)
                            startYMax = node.NextYMax(startX, startYMax);
                        plusMinusCalc = new Func<cTreeNode, Point>(eachNode =>
                            new Point(eachNode.Location.X + eachNode.Bounds.Width + PlusMinus.Size.Width / 2 + 2, eachNode.Location.Y + eachNode.Bounds.Height / 2));
                        parentLineCalc = new Func<cTreeNode, cTreeNode.sLine>(parent => new cTreeNode.sLine(
                            new Point(parent.Location.X + parent.Bounds.Width + endLineIndent, parent.Location.Y + parent.Bounds.Height / 2),
                            new Point(parent.Location.X + parent.Bounds.Width + IndentDepth / 2, parent.Location.Y + parent.Bounds.Height / 2)));
                        commonLineCalc = new Func<cTreeNodeCollection, cTreeNode.sLine>(nodes => new cTreeNode.sLine(
                            new Point(nodes[0].Location.X - IndentDepth / 2, nodes[0].Location.Y + nodes[0].Bounds.Height / 2),
                            new Point(nodes[0].Location.X - IndentDepth / 2, nodes[nodes.Count - 1].Location.Y + nodes[nodes.Count - 1].Bounds.Height / 2)));
                        childLineCalc = new Func<cTreeNode, cTreeNode.sLine>(child => new cTreeNode.sLine(
                            new Point(child.Location.X - IndentDepth / 2, child.Location.Y + child.Bounds.Height / 2),
                            new Point(child.Location.X - endLineIndent, child.Location.Y + child.Bounds.Height / 2)));
                        break;

                    case eTreeViewDrawStyle.VerticalDiagram:
                        int startXMax = Padding.Left + 3;
                        int startY = Padding.Top + 3;
                        if (ShowRootLines)
                            startY += IndentDepth;
                        foreach (cTreeNode node in Nodes)
                            startXMax = node.NextXMax(startXMax, startY);
                        plusMinusCalc = new Func<cTreeNode, Point>(eachNode =>
                            new Point(eachNode.Location.X + eachNode.Bounds.Width / 2, eachNode.Location.Y + eachNode.Bounds.Height + PlusMinus.Size.Width / 2 + 2));
                        parentLineCalc = new Func<cTreeNode, cTreeNode.sLine>(parent => new cTreeNode.sLine(
                            new Point(parent.Location.X + parent.Bounds.Width / 2, parent.Location.Y + parent.Bounds.Height + endLineIndent),
                            new Point(parent.Location.X + parent.Bounds.Width / 2, parent.Location.Y + parent.Bounds.Height + IndentDepth / 2)));
                        commonLineCalc = new Func<cTreeNodeCollection, cTreeNode.sLine>(nodes => new cTreeNode.sLine(
                            new Point(nodes[0].Location.X + nodes[0].Bounds.Width / 2, nodes[0].Location.Y - IndentDepth / 2),
                            new Point(nodes[nodes.Count - 1].Location.X + nodes[nodes.Count - 1].Bounds.Width / 2, nodes[0].Location.Y - IndentDepth / 2)));
                        childLineCalc = new Func<cTreeNode, cTreeNode.sLine>(child => new cTreeNode.sLine(
                            new Point(child.Location.X + child.Bounds.Width / 2, child.Location.Y - IndentDepth / 2),
                            new Point(child.Location.X + child.Bounds.Width / 2, child.Location.Y - endLineIndent)));
                        break;
                }

                //Calculate PlusMinus
                if (ShowPlusMinus)
                {
                    foreach (cTreeNode node in Nodes)
                        node.CalculatePlusMinus(plusMinusCalc, showRootPlusMinus);
                }

                //Calculate Lines
                if (ShowLines)
                {
                    foreach (cTreeNode node in Nodes)
                        node.CalculateLines(parentLineCalc, commonLineCalc, childLineCalc);
                    if (ShowRootLines)
                        mRootLines = Nodes.GetLines(commonLineCalc, childLineCalc);
                    else
                        mRootLines = null;
                }

                //Calculate Bounds
                BoundsSubtree = Rectangle.Empty;
                foreach (cTreeNode node in Nodes)
                {
                    node.CalculateBounds();
                    BoundsSubtree = Rectangle.Union(node.BoundsSubtree, BoundsSubtree);
                }

                //Locate controls
                SuspendLayout();
                Nodes.TraverseNodes(node =>
                {
                    node.Control.Visible = node.Visible;
                    Point controlLocation = node.Location;
                    controlLocation.Offset(AutoScrollPosition);
                    if (node.Control is cNodeControl control)
                        controlLocation.Offset(-control.Area.X, -control.Area.Y);
                    node.Control.Location = controlLocation;
                });
                ResumeLayout(false);

                AutoScrollMinSize = new Size(BoundsSubtree.Width + Padding.Right, BoundsSubtree.Height + Padding.Bottom);
                //Invalidate();
                //Update();
                Refresh();
            }
        } 
        #endregion

        #region # PROTECTED METHODS #
        /// <summary>
        /// Raises the CollapseNode event.
        /// </summary>
        /// <param name="e">A CTreeViewEventArgs that contains the event data.</param>
        protected internal virtual void OnCollapseNode(cTreeViewEventArgs e)
        {
            Recalculate();
            CollapseNode?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the ExpandNode event.
        /// </summary>
        /// <param name="e">A CTreeViewEventArgs that contains the event data</param>
        protected internal virtual void OnExpandNode(cTreeViewEventArgs e)
        {
            Recalculate();
            ExpandNode?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the SelectNode event.
        /// </summary>
        /// <param name="e">A CTreeViewEventArgs that contains the event data</param>
        protected internal virtual void OnSelectNode(cTreeViewEventArgs e)
        {
            //ParentCTreeView.Invalidate();
            //ParentCTreeView.Update();
            OwnerTreeView.Refresh();
            SelectNode?.Invoke(this, e);
        }

        /// <summary>
        /// Raises the DragOver event.
        /// </summary>
        /// <param name="drgevent">A DragEventArgs that contains the event data.</param>
        protected override void OnDragOver(DragEventArgs drgevent)
        {
            if (drgevent.Data.GetDataPresent(typeof(List<cTreeNode>)) /*&& DragAndDropMode != CTreeViewDragAndDropMode.Nothing*/)
            {
                List<cTreeNode> sourceNodes = drgevent.Data.GetData(typeof(List<cTreeNode>)) as List<cTreeNode>;
                Point dragPoint = PointToClient(new Point(drgevent.X, drgevent.Y));
                SetScrollDirections(
                    VScroll && dragPoint.Y < 20,
                    VScroll && dragPoint.Y > ClientSize.Height - 20,
                    HScroll && dragPoint.X > ClientSize.Width - 20,
                    HScroll && dragPoint.X < 20);
                dragPoint.Offset(-AutoScrollPosition.X, -AutoScrollPosition.Y);
                SetDragTargetPosition(dragPoint);
                if (sourceNodes[0].OwnerTreeView == this)
                {
                    if (/*dragDestination.Enabled &&*/ CheckValidDrop(sourceNodes)) drgevent.Effect = DragDropEffects.Move;
                    else drgevent.Effect = DragDropEffects.None;
                }
            }
            base.OnDragOver(drgevent);
        }

        /// <summary>
        /// Raises the DragEnter event.
        /// </summary>
        /// <param name="drgevent">A DragEventArgs that contains the event data.</param>
        protected override void OnDragEnter(DragEventArgs drgevent)
        {
            if (drgevent.Data.GetDataPresent(typeof(List<cTreeNode>)) /*&& DragAndDropMode != CTreeViewDragAndDropMode.Nothing*/)
            {
                List<cTreeNode> sourceNodes = drgevent.Data.GetData(typeof(List<cTreeNode>)) as List<cTreeNode>;
                Point dragPoint = PointToClient(new Point(drgevent.X, drgevent.Y));
                SetScrollDirections(
                    VScroll && dragPoint.Y < 20,
                    VScroll && dragPoint.Y > ClientSize.Height - 20,
                    HScroll && dragPoint.X > ClientSize.Width - 20,
                    HScroll && dragPoint.X < 20);
                dragPoint.Offset(-AutoScrollPosition.X, -AutoScrollPosition.Y);
                SetDragTargetPosition(dragPoint);
                if (sourceNodes[0].OwnerTreeView == this)
                {
                    if (CheckValidDrop(sourceNodes)) drgevent.Effect = DragDropEffects.Move;
                    else drgevent.Effect = DragDropEffects.None;
                }
            }
            base.OnDragEnter(drgevent);
        }

        /// <summary>
        /// Raises the DragLeave event.
        /// </summary>
        /// <param name="e">An EventArgs that contains the event data.</param>
        protected override void OnDragLeave(EventArgs e)
        {
            /*if (DragAndDropMode != CTreeViewDragAndDropMode.Nothing)*/
            ResetDragTargetPosition();
            base.OnDragLeave(e);
        }

        /// <summary>
        /// Raises the DragDrop event.
        /// </summary>
        /// <param name="drgevent">A DragEventArgs that contains the event data.</param>
        protected override void OnDragDrop(DragEventArgs drgevent)
        {
            if (drgevent.Data.GetDataPresent(typeof(List<cTreeNode>)) /*&& DragAndDropMode != CTreeViewDragAndDropMode.Nothing*/)
            {
                List<cTreeNode> sourceNodes = drgevent.Data.GetData(typeof(List<cTreeNode>)) as List<cTreeNode>;
                Point dropPoint = PointToClient(new Point(drgevent.X, drgevent.Y));
                dropPoint.Offset(-AutoScrollPosition.X, -AutoScrollPosition.Y);
                SetDragTargetPosition(dropPoint);

                if (sourceNodes[0].OwnerTreeView == this && CheckValidDrop(sourceNodes))
                {
                    BeginUpdate();

                    foreach (cTreeNode sourceNode in sourceNodes) sourceNode.Parent.Nodes.Remove(sourceNode);
                    if (DragTargetPosition.NodeDirect != null) DragTargetPosition.NodeDirect.Nodes.AddRange(sourceNodes.ToArray());
                    else if (DragTargetPosition.NodeBefore != null && !sourceNodes.Contains(DragTargetPosition.NodeBefore))
                    {
                        int index = DragTargetPosition.NodeBefore.Index + 1;
                        DragTargetPosition.NodeBefore.Parent.Nodes.InsertRange(index, sourceNodes.ToArray());
                        //foreach (CTreeNode sourceNode in sourceNodes) DragTargetPosition.NodeBefore.Parent.Nodes.Insert(index++, sourceNode);
                    }
                    else if (DragTargetPosition.NodeAfter != null && !sourceNodes.Contains(DragTargetPosition.NodeAfter))
                    {
                        int index = DragTargetPosition.NodeAfter.Index;
                        DragTargetPosition.NodeAfter.Parent.Nodes.InsertRange(index, sourceNodes.ToArray());
                        //foreach (CTreeNode sourceNode in sourceNodes) DragTargetPosition.NodeAfter.Parent.Nodes.Insert(index++, sourceNode);
                    }
                    EndUpdate();
                }
                //ResetDragTargetPosition();
            }
            base.OnDragDrop(drgevent);
            ResetDragTargetPosition();
        }

        /// <summary>
        /// Raises the MouseDown event.
        /// </summary>
        /// <param name="e">A MouseEventArgs that contains the event data.</param>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && ShowPlusMinus)
            {
                if (!Focused) Focus();//?
                cTreeNode toggleNode = null;
                Nodes.TraverseNodes(node => node.Visible && node.Nodes.Count > 0, node =>
                {
                    Point cursorLocation = e.Location;
                    cursorLocation.Offset(-AutoScrollPosition.X, -AutoScrollPosition.Y);
                    if (node.PlusMinus != null && node.PlusMinus.IsUnderMouse(cursorLocation))
                    {
                        toggleNode = node;
                    }
                });
                ClearSelection();
                if (toggleNode != null)
                {
                    toggleNode.Toggle();
                    if (SelectionMode != eTreeViewSelectionMode.None) toggleNode.IsSelected = true;
                }
            }

            base.OnMouseDown(e);
        }

        /// <summary>
        /// Raises the Paint event.
        /// </summary>
        /// <param name="e">A PaintEventArgs that contains the event data.</param>
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);

            //Paint lines
            if (ShowLines)
            {
                Nodes.TraverseNodes(node => node.IsExpanded, node =>
                {
                    if (node.Lines != null) foreach (cTreeNode.sLine line in node.Lines) e.Graphics.DrawLine(LinesPen, line.mPoint1, line.mPoint2);
                });
                if (mRootLines != null) foreach (cTreeNode.sLine line in mRootLines) e.Graphics.DrawLine(LinesPen, line.mPoint1, line.mPoint2);
            }

            //Paint drag and drop destination animation.
            if (DragTargetPosition.Enabled)
            {
                if (!mDragDropRectangle.IsEmpty) e.Graphics.FillRectangle(mSelectionBrush, mDragDropRectangle);
                if (!mDragDropLinePoint1.IsEmpty && !mDragDropLinePoint2.IsEmpty) e.Graphics.DrawLine(mDragDropLinePen, mDragDropLinePoint1, mDragDropLinePoint2);
            }

            //Paint selection
            foreach (cTreeNode node in SelectedNodes)
            {
                Rectangle selectionRectangle = node.Bounds;
                selectionRectangle.Inflate(2, 2);
                if (!DragTargetPosition.Enabled) e.Graphics.FillRectangle(mSelectionBrush, selectionRectangle);
                selectionRectangle.Width--; selectionRectangle.Height--;//костыль
                e.Graphics.DrawRectangle(mSelectionPen, selectionRectangle);
            }

            //Paint PlusMinus buttons
            if (ShowPlusMinus)
            {
                Nodes.TraverseNodes(node => node.Visible && node.Nodes.Count > 0, node =>
                {
                    if (node.PlusMinus != null)
                    {
                        if (node.IsExpanded) e.Graphics.DrawImage(PlusMinus.Minus, node.PlusMinus.Location);
                        else e.Graphics.DrawImage(PlusMinus.Plus, node.PlusMinus.Location);
                    }
                });
            }

            ////Test bounds
            //this.Nodes.TraverseNodes(node => node.Visible, node =>
            //{
            //    e.Graphics.DrawRectangle(new Pen(Color.Silver, 1.0F), node.BoundsSubtree);
            //});

            base.OnPaint(e);
        }
        #endregion

        #region # PUBLIC METHODS #

        /// <summary>
        /// Collapses all the tree nodes.
        /// </summary>
        public void CollapseAll()
        {
            BeginUpdate();
            foreach (cTreeNode node in Nodes) node.CollapseAll();
            EndUpdate();
        }

        /// <summary>
        /// Expands all the tree nodes.
        /// </summary>
        public void ExpandAll()
        {
            BeginUpdate();
            foreach (cTreeNode node in Nodes) node.ExpandAll();
            EndUpdate();
        }

        /// <summary>
        /// Retrieves the number of tree nodes, optionally including those in all subtrees, assigned to the CTreeView control.
        /// </summary>
        /// <param name="includeSubTrees">true  to count the CTreeNode items that the subtrees contain; otherwise, false.</param>
        /// <returns>The number of tree nodes, optionally including those in all subtrees, assigned to the CTreeView control.</returns>
        public int GetNodeCount(bool includeSubTrees)
        {
            int result = Nodes.Count;
            if (includeSubTrees)
            {
                foreach (cTreeNode node in Nodes) result += node.GetNodeCount(true);
            }
            return result;
        }

        /// <summary>
        /// Retrieves the tree node that is at the specified point.
        /// </summary>
        /// <param name="pt">The Point to evaluate and retrieve the node from.</param>
        /// <returns>The CTreeNode at the specified point, in client coordinates, or null if there is no node at that location.</returns>
        public cTreeNode GetNodeAt(Point pt)
        {
            bool success = false;
            cTreeNode nodeAtPoint = null;
            Nodes.TraverseNodes(node => node.Visible && !success, node =>
            {
                if (node.Bounds.Contains(pt))
                {
                    nodeAtPoint = node;
                    success = true;
                }
            });
            return nodeAtPoint;
        }

        /// <summary>
        /// Retrieves the tree node at the point with the specified coordinates.
        /// </summary>
        /// <param name="x">The X position to evaluate and retrieve the node from.</param>
        /// <param name="y">The Y position to evaluate and retrieve the node from.</param>
        /// <returns>The CTreeNode at the specified location, in CTreeView (client) coordinates, or null if there is no node at that location.</returns>
        public cTreeNode GetNodeAt(int x, int y)
        {
            return GetNodeAt(new Point(x,y));
        }

        /// <summary>
        /// 
        /// </summary>
        public void ClearSelection()
        {
            mSelectedNodes.Clear();
            //Invalidate();
            //Update();
            Refresh();
        }

        /// <summary>
        /// Disables recalculating of the CTreeView.
        /// </summary>
        public void BeginUpdate()
        {
            SuspendLayout();
            mSuspendUpdateCount++;
        }

        /// <summary>
        /// Enables the recalculating of the CTreeView.
        /// </summary>
        public void EndUpdate()
        {
            ResumeLayout(false);
            if (mSuspendUpdateCount > 0)
            {
                mSuspendUpdateCount--;
                if (mSuspendUpdateCount == 0) Recalculate();
            }
        }
        #endregion

    }
}