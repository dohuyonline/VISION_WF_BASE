using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ControlTreeView
{
    /// <summary>
    /// Represents a node of a CTreeView.
    /// </summary>
    public partial class cTreeNode : INodeContainer
    {
        internal class cNodePlusMinus
        {
            private const int mMinCursorDistance = 3;
            private Rectangle mUnderMouseArea;
            internal Point Location { get; private set; }

            internal cNodePlusMinus(Rectangle plusMinusArea)
            {
                Location = plusMinusArea.Location;
                mUnderMouseArea = plusMinusArea;
                mUnderMouseArea.Inflate(mMinCursorDistance, mMinCursorDistance);
            }

            internal bool IsUnderMouse(Point cursorLocation)
            {
                if (mUnderMouseArea.Contains(cursorLocation)) return true;
                else return false;
            }
        }

        internal struct sLine
        {
            internal sLine(Point p1, Point p2)
            {
                mPoint1 = p1;
                mPoint2 = p2;
            }
            internal Point mPoint1;
            internal Point mPoint2;
        }

        #region # PRIVATE MEMBERS #
        private Control     mControl;
        private cCtrControlTreeView mOwnerCTreeView;
        private Rectangle   mBoundsSubtree; 
        private int         mLevel;
        #endregion

        #region # PROPERTIES #
        /// <summary>
        /// The location of this node.
        /// </summary>
        internal Point Location {get; set; }


        /// <summary>
        /// The size of this node.
        /// </summary>
        internal Size Size
        {
            get
            {
                System.Diagnostics.Debug.WriteLine(Control.Size);
                if (Control is cNodeControl control) return control.Area.Size;
                else return Control.Size;

            }
        }

        /// <summary>
        /// The list of lines for this node.
        /// </summary>
        internal List<sLine> Lines { get; set; }

        /// <summary>
        /// The plus-sign (+) or minus-sign (-) button's area for this node.
        /// </summary>
        internal cNodePlusMinus PlusMinus { get; set; }

        /// <summary>
        /// Gets or sets the user control assigned to the current tree node.
        /// </summary>
        [BrowsableAttribute(false)]
        public Control Control
        {
            get { return mControl; }
            set
            {
                bool notNull = (OwnerTreeView != null);
                if (notNull)
                {
                    OwnerTreeView.Controls.Remove(mControl);
                    OwnerTreeView.Controls.Add(value);
                }
                mControl = value;
                if (value is INodeControl)((INodeControl)mControl).OwnerNode = this;
                if (notNull) OwnerTreeView.Recalculate();
            }
        }

        /// <summary>
        /// Gets the collection of CTreeNode objects assigned to the current tree node.
        /// </summary>
        [BrowsableAttribute(false)]
        public cTreeNodeCollection Nodes { get; private set; }

        /// <summary>
        /// Gets the parent tree node of the current tree node.
        /// </summary>
        [BrowsableAttribute(false)]
        public cTreeNode ParentNode { get; internal set; }

        /// <summary>
        /// Gets the parent INodeContainer of the current tree node.
        /// </summary>
        [BrowsableAttribute(false)]
        public INodeContainer Parent
        {
            get
            {
                if(ParentNode != null) return ParentNode;
                else return OwnerTreeView;
            }
        }

        /// <summary>
        /// Gets or sets the name of the tree node.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the position of the tree node in the tree node collection.
        /// </summary>
        //[BrowsableAttribute(false)]
        public int Index
        {
            get
            {
                if (Parent != null) return Parent.Nodes.IndexOf(this);
                else return -1;
            }
        }

        /// <summary>
        /// Gets the parent tree view that the tree node is assigned to.
        /// </summary>
        [BrowsableAttribute(false)]
        public cCtrControlTreeView OwnerTreeView
        {
            get { return mOwnerCTreeView; }
            internal set
            {
                TraverseNodes(node => { node.mOwnerCTreeView = value; });
            }
        }

        /// <summary>
        /// Gets or sets the object that contains data about the tree node.
        /// </summary>
        public object Tag { get; set; }

        /// <summary>
        /// Gets the next sibling tree node.
        /// </summary>
        [BrowsableAttribute(false)]
        public cTreeNode NextNode
        {
            get
            {
                if (Index >= 0 && Index < Parent.Nodes.Count - 1) return Parent.Nodes[Index + 1];
                else return null;
            }
        }

        /// <summary>
        /// Gets the previous sibling tree node.
        /// </summary>
        [BrowsableAttribute(false)]
        public cTreeNode PrevNode
        {
            get
            {
                if (Index > 0) return Parent.Nodes[Index - 1];
                else return null;
            }
        }

        /// <summary>
        /// Gets the first child tree node in the tree node collection.
        /// </summary>
        /// <value>The first child CTreeNode in the Nodes collection.</value>
        [BrowsableAttribute(false)]
        public cTreeNode FirstNode
        {
            get
            {
                if (Nodes.Count > 0) return Nodes[0];
                else return null;
            }
        }

        /// <summary>
        /// Gets the last child tree node in the tree node collection.
        /// </summary>
        /// <value>A CTreeNode that represents the last child tree node.</value>
        [BrowsableAttribute(false)]
        public cTreeNode LastNode
        {
            get
            {
                if (Nodes.Count > 0) return Nodes[Nodes.Count - 1];
                else return null;
            }
        }

        /// <summary>
        /// Gets the zero-based depth of the tree node in the CTreeView.
        /// </summary>
        //[BrowsableAttribute(false)]
        public int Level
        {
            get { return mLevel; }
            internal set
            {
                mLevel = value;
                Nodes.TraverseNodes(node => { node.mLevel = node.ParentNode.Level + 1; });
            }
        }

        /// <summary>
        /// Gets the path from the root tree node to the current tree node.
        /// </summary>
        /// <value>The path from the root tree node to the current tree node.</value>
        public string FullPath
        {
            get
            {
                if (OwnerTreeView == null) throw new InvalidOperationException("The node is not contained in a CTreeView.");
                if (Level == 0) return Name;
                else return ParentNode.FullPath + OwnerTreeView.PathSeparator + Name;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the tree node is in the expanded state.
        /// </summary>
        //[BrowsableAttribute(false)]
        public bool IsExpanded { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether the tree node is in the selected state.
        /// </summary>
        [BrowsableAttribute(false)]
        public bool IsSelected
        {
            get
            {
                if (OwnerTreeView != null)return OwnerTreeView.SelectedNodes.Contains(this);
                else return false;
            }
            set
            {
                if (OwnerTreeView == null) throw new InvalidOperationException("The node is not contained in a CTreeView.");
                else
                {
                    if (value == true)
                    {
                        OwnerTreeView.mSelectedNodes.Add(this);
                        OwnerTreeView.OnSelectNode(new cTreeViewEventArgs(this));
                    }
                    else
                    {
                        OwnerTreeView.mSelectedNodes.Remove(this);
                        //ParentCTreeView.Invalidate();
                        //ParentCTreeView.Update();
                        OwnerTreeView.Refresh();
                    }
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the tree node is not hidden by its ancestors.
        /// </summary>
        //[BrowsableAttribute(false)]
        public bool Visible { get; internal set; }


        /// <summary>
        /// Gets the bounds of the tree node.
        /// </summary>
        /// <value>The Rectangle that represents the bounds of the node.</value>
        //[BrowsableAttribute(false)]
        public Rectangle Bounds
        {
            get
            {
                if (!Visible) return Rectangle.Empty;
                else return new Rectangle(Location, Size);
            }
        }

        /// <summary>
        /// Gets the bounds of the tree node includes all tree nodes indirectly rooted at this tree node.
        /// </summary>
        /// <value>The Rectangle that represents the bounds of the node's subtree.</value>
        //[BrowsableAttribute(false)]
        public Rectangle BoundsSubtree
        {
            get
            {
                if (!Visible) return Rectangle.Empty;
                else return mBoundsSubtree;
            }
        }

        #endregion

        #region # CONSTRUCTORS #
        /// <summary>
        /// Initializes a new instance of the CTreeNode class with the default control.
        /// </summary>
        public cTreeNode()
            : this("", new Control()) { }

        /// <summary>
        /// Initializes a new instance of the CTreeNode class with the specified CTreeNodeControl.
        /// </summary>
        /// <param name="control">Сontrol that will be assigned to this node.</param>
        public cTreeNode(Control control)
            : this("", control) { }

        /// <summary>
        /// Initializes a new instance of the CTreeNode class with the specified name and control.
        /// </summary>
        /// <param name="name"></param>
        public cTreeNode(string name, Control control)
        {
            Nodes      = new cTreeNodeCollection(this);
            Level      = 0;
            Visible    = true;
            IsExpanded = true;
            Name       = name;
            Control    = control;
        }
        #endregion

        #region # PUBLIC METHODS #

        /// <summary>
        /// Expands the tree node.
        /// </summary>
        public void Expand()
        {
            IsExpanded = true;
            if (OwnerTreeView != null) OwnerTreeView.OnExpandNode(new cTreeViewEventArgs(this));
        }

        /// <summary>
        /// Collapses the tree node.
        /// </summary>
        public void Collapse()
        {
            IsExpanded = false;
            if (OwnerTreeView != null) OwnerTreeView.OnCollapseNode(new cTreeViewEventArgs(this));
        }

        /// <summary>
        /// Expands the CTreeNode and all the child tree nodes.
        /// </summary>
        public void ExpandAll()
        {
            BeginUpdate();
            TraverseNodes(node => { node.Expand(); });
            EndUpdate();
        }

        /// <summary>
        /// Collapses the CTreeNode and all the child tree nodes.
        /// </summary>
        public void CollapseAll()
        {
            BeginUpdate();
            TraverseNodes(node => { node.Collapse(); });
            EndUpdate();
        }

        /// <summary>
        /// Toggles the tree node to either the expanded or collapsed state.
        /// </summary>
        public void Toggle()
        {
            if (IsExpanded) Collapse();
            else Expand();
        }


        public void Drag()
        {
            if (OwnerTreeView.DragAndDropMode != eTreeViewDragAndDropMode.Nothing && IsSelected)
            {
                //Checking that all selected nodes has same parent
                bool checkSameParent = true;
                foreach (cTreeNode selectedNode in OwnerTreeView.SelectedNodes)
                {
                    if (selectedNode.ParentNode != OwnerTreeView.SelectedNodes[0].ParentNode) checkSameParent = false;
                }
                //Prepare and sort the dragged nodes
                if (checkSameParent)
                {
                    List<cTreeNode> draggedNodes = new List<cTreeNode>(OwnerTreeView.SelectedNodes);
                    draggedNodes.Sort(new System.Comparison<cTreeNode>(new Func<cTreeNode, cTreeNode, int>((node1, node2) => node1.Index - node2.Index)));
                    OwnerTreeView.DoDragDrop(draggedNodes, DragDropEffects.All);
                }
            }
        }

        /// <summary>
        /// Returns the number of child tree nodes.
        /// </summary>
        /// <param name="includeSubTrees">true  if the resulting count includes all tree nodes indirectly rooted at this tree node; otherwise, false.</param>
        /// <returns>The number of child tree nodes assigned to the Nodes collection.</returns>
        public int GetNodeCount(bool includeSubTrees)
        {
            if (includeSubTrees)
            {
                int result = 0;
                foreach (cTreeNode child in Nodes) result += child.GetNodeCount(true);
                return result;
            }
            else return Nodes.Count;
        }

        /// <summary>
        /// Apply action to this node and recursively to each child node.
        /// </summary>
        /// <param name="action">Action will be applied to the nodes.</param>
        public void TraverseNodes(Action<cTreeNode> action)
        {
            action(this);
            foreach (cTreeNode childNode in Nodes) childNode.TraverseNodes(action);
        }

        /// <summary>
        /// Apply action to this node and recursively to each child node until the condition is true.
        /// </summary>
        /// <param name="condition">Condition that must be satisfied node.</param>
        /// <param name="action">Action will be applied to the nodes.</param>
        public void TraverseNodes(Func<cTreeNode, bool> condition, Action<cTreeNode> action)
        {
            if (condition(this))
            {
                action(this);
                foreach (cTreeNode childNode in Nodes) childNode.TraverseNodes(condition, action);
            }
        }
        #endregion

        #region # PRIVATE METHODS #

        /// <summary>
        /// Calculate locations of this node and all child nodes for the CTreeViewDrawStyle.LinearTree.
        /// </summary>
        /// <param name="currentLocation"></param>
        /// <returns></returns>
        internal Point NextLocation(Point currentLocation)
        {
            if (Visible || !OwnerTreeView.MinimizeCollapsed)
            {
                Location = currentLocation;
                currentLocation.Offset(OwnerTreeView.IndentDepth, Control.Height + OwnerTreeView.IndentWidth);
                foreach (cTreeNode child in Nodes)
                {
                    currentLocation.Y = child.NextLocation(currentLocation).Y;
                }
            }
            return currentLocation;
        }

        /// <summary>
        /// Calculate locations of this node and all child nodes for the CTreeViewDrawStyle.HorizontalDiagram.
        /// </summary>
        /// <param name="currentX"></param>
        /// <param name="currentYMax"></param>
        /// <returns></returns>
        internal int NextYMax(int currentX, int currentYMax)
        {
            int nextYMax = currentYMax;
            if (Nodes.Count > 0 && (IsExpanded || !OwnerTreeView.MinimizeCollapsed))
            {
                foreach (cTreeNode child in Nodes)
                {
                    nextYMax = child.NextYMax(currentX + Bounds.Width + OwnerTreeView.IndentDepth, nextYMax);
                }
                int minY = FirstNode.Location.Y + FirstNode.Bounds.Height / 2;
                int maxY = LastNode.Location.Y + LastNode.Bounds.Height / 2;
                if (nextYMax - currentYMax - OwnerTreeView.IndentWidth < Bounds.Height)
                {
                    //
                }
                Location = new Point(currentX, (minY + maxY) / 2 - Bounds.Height / 2);
            }
            else
            {
                Location = new Point(currentX, nextYMax);
                nextYMax += Bounds.Height + OwnerTreeView.IndentWidth;
            }
            return nextYMax;
        }

        /// <summary>
        /// Calculate locations of this node and all child nodes for the CTreeViewDrawStyle.VerticalDiagram.
        /// </summary>
        /// <param name="currentXMax"></param>
        /// <param name="currentY"></param>
        /// <returns></returns>
        internal int NextXMax(int currentXMax, int currentY)
        {
            if (Nodes.Count > 0 && (IsExpanded || !OwnerTreeView.MinimizeCollapsed))
            {
                foreach (cTreeNode child in Nodes)
                {
                    currentXMax = child.NextXMax(currentXMax, currentY + Bounds.Height + OwnerTreeView.IndentDepth);
                }
                int minX = FirstNode.Location.X + FirstNode.Bounds.Width / 2;
                int maxX = LastNode.Location.X + LastNode.Bounds.Width / 2;
                Location = new Point((minX + maxX) / 2 - Bounds.Width / 2, currentY);
            }
            else
            {
                Location = new Point(currentXMax, currentY);
                currentXMax += Bounds.Width + OwnerTreeView.IndentWidth;
            }
            return currentXMax;
        }

        /// <summary>
        /// Calculates coordinats for PlusMinus button of this node and all child nodes.
        /// </summary>
        /// <param name="plusMinusCalc"></param>
        /// <param name="needRootPlusMinus"></param>
        internal void CalculatePlusMinus(Func<cTreeNode, Point> plusMinusCalc, bool needRootPlusMinus)
        {
            if (Visible && Nodes.Count > 0)
            {
                if (needRootPlusMinus == true)
                {
                    Point locationPlusMinus = plusMinusCalc(this);
                    locationPlusMinus.Offset(-OwnerTreeView.PlusMinus.Size.Width / 2, -OwnerTreeView.PlusMinus.Size.Width / 2);
                    PlusMinus = new cNodePlusMinus(new Rectangle(locationPlusMinus, OwnerTreeView.PlusMinus.Size));
                }
                else PlusMinus = null;
                foreach (cTreeNode child in Nodes) child.CalculatePlusMinus(plusMinusCalc, true);
            }
        }

        /// <summary>
        /// Calculates coordinats for lines of this node and all child nodes.
        /// </summary>
        /// <param name="parentLineCalc"></param>
        /// <param name="commonLineCalc"></param>
        /// <param name="childLineCalc"></param>
        internal void CalculateLines(Func<cTreeNode, sLine> parentLineCalc, Func<cTreeNodeCollection, sLine> commonLineCalc, Func<cTreeNode, sLine> childLineCalc)
        {
            if (Visible && IsExpanded)
            {
                if (Nodes.Count > 0)
                {
                    Lines = new List<sLine>
                    {
                        parentLineCalc(this)
                    };
                    Lines.AddRange(Nodes.GetLines(commonLineCalc, childLineCalc));
                    foreach (cTreeNode child in Nodes) child.CalculateLines(parentLineCalc, commonLineCalc, childLineCalc);
                }
                else Lines = null;//?
            }
        }

        /// <summary>
        /// Calculates fullBounds of this node and all child nodes.
        /// </summary>
        internal void CalculateBounds()
        {
            mBoundsSubtree = new Rectangle(Location, Size);
            foreach (cTreeNode child in Nodes)
            {
                if (child.Visible)
                {
                    child.CalculateBounds();
                    mBoundsSubtree = Rectangle.Union(child.BoundsSubtree, mBoundsSubtree);
                }
            }
        } 

        private void BeginUpdate()
        {
            if (OwnerTreeView != null) OwnerTreeView.BeginUpdate();
        }

        private void EndUpdate()
        {
            if (OwnerTreeView != null) OwnerTreeView.EndUpdate();
        }
        #endregion
    }
}