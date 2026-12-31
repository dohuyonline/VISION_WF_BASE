using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ControlTreeView
{
    /// <summary>
    /// Represents a collection of CTreeNode objects.
    /// </summary>
    public partial class cTreeNodeCollection : Collection<cTreeNode>
    {
        private readonly INodeContainer mOwner;

        /// <summary>
        /// Gets the parent CTreeView that this collection is assigned to.
        /// </summary>
        internal cCtrControlTreeView ParentTreeView
        {
            get { return mOwner.OwnerTreeView; }
        }

        /// <summary>
        /// Create a new instanse of CTreeNodeCollection assigned to specified owner.
        /// </summary>
        /// <param name="pOwner">CTreeNode or CTreeView.</param>
        internal cTreeNodeCollection(INodeContainer pOwner)
        {
            mOwner = pOwner;
        }

        /// <summary>
        /// Apply action to each node in CTreeNodeCollection and recursively to child nodes.
        /// </summary>
        /// <param name="action">Action will be applied to the nodes.</param>
        public void TraverseNodes(Action<cTreeNode> action)
        {
            foreach (cTreeNode childNode in this) childNode.TraverseNodes(action);
        }

        /// <summary>
        /// Apply action to each node in CTreeNodeCollection and recursively to child nodes until the condition is true.
        /// </summary>
        /// <param name="condition">Condition that must be satisfied node.</param>
        /// <param name="action">Action will be applied to the nodes.</param>
        public void TraverseNodes(Func<cTreeNode, bool> condition, Action<cTreeNode> action)
        {
            foreach (cTreeNode childNode in this) childNode.TraverseNodes(condition, action);
        }

        /// <summary>
        /// Adds an array of previously created tree nodes to the collection.
        /// </summary>
        /// <param name="nodes">An array of CTreeNode objects representing the tree nodes to add to the collection.</param>
        /// <exception cref="ArgumentNullException">Nodes is null.</exception>
        public virtual void AddRange(cTreeNode[] nodes)
        {
            if (nodes == null) throw new ArgumentNullException("Nodes is null.");
            BeginUpdate();
            foreach (cTreeNode node in nodes) Add(node);
            EndUpdate();
        }

        /// <summary>
        /// Inserts an array of previously created tree nodes to the collection at the specific position.
        /// </summary>
        /// <param name="index">The zero-based index at which nodes should be inserted.</param>
        /// <param name="nodes">An array of CTreeNode objects representing the tree nodes to add to the collection.</param>
        public virtual void InsertRange(int index, cTreeNode[] nodes)
        {
            if (nodes == null) throw new ArgumentNullException("Nodes is null.");
            BeginUpdate();
            foreach (cTreeNode node in nodes) Insert(index++, node);
            EndUpdate();
        }

        //public virtual void RemoveRange(CTreeNode[] nodes)
        //{
        //    if (nodes == null) throw new ArgumentNullException("Nodes is null.");
        //    BeginUpdateCTreeView();
        //    foreach (CTreeNode node in nodes) Remove(node);
        //    EndUpdateCTreeView();
        //}

        /// <summary>
        /// Gets the tree node with the specified key from the collection.
        /// </summary>
        /// <param name="key">The name of the CTreeNode to retrieve from the collection.</param>
        /// <returns>The CTreeNode with the specified key.</returns>
        public virtual cTreeNode this[string key]
        {
            get
            {
                foreach (cTreeNode node in this)
                {
                    if (node.Name == key) return node;
                }
                return null;
            }
        }

        /// <summary>
        /// Finds the tree nodes with specified key, optionally searching subnodes.
        /// </summary>
        /// <param name="key">The name of the tree node to search for.</param>
        /// <param name="searchAllChildren">true  to search child nodes of tree nodes; otherwise, false.</param>
        /// <returns>An array of CTreeNode objects whose Name property matches the specified key.</returns>
        public cTreeNode[] Find(string key, bool searchAllChildren)
        {
            if (key == null || key == "") return new cTreeNode[0];
            List<cTreeNode> foundNodes = new List<cTreeNode>();
            if (searchAllChildren)
            {
                TraverseNodes(node => { if (node.Name == key) foundNodes.Add(node); });
            }
            else
            {
                foreach (cTreeNode node in this) if (node.Name == key) foundNodes.Add(node);
            }
            return foundNodes.ToArray();
        }

        /// <summary>
        /// Removes the tree node with the specified key from the collection.
        /// </summary>
        /// <param name="key">The name of the tree node to remove from the collection.</param>
        public virtual void RemoveByKey(string key)
        {
            foreach (cTreeNode node in Find(key, false)) Remove(node);
            // or
            // Remove(this[key]);
            // ?
        }

        /// <summary>
        /// Returns the index of the first occurrence of a tree node with the specified key.
        /// </summary>
        /// <param name="key">The name of the tree node to search for.</param>
        /// <returns>The zero-based index of the first occurrence of a tree node with the specified key, if found; otherwise, -1.</returns>
        public virtual int IndexOfKey(string key)
        {
            return IndexOf(this[key]);
        }

        /// <summary>
        /// Determines whether the collection contains a tree node with the specified key.
        /// </summary>
        /// <param name="key">The name of the CTreeNode to search for.</param>
        /// <returns>true  to indicate the collection contains a CTreeNode with the specified key; otherwise, false.</returns>
        public virtual bool ContainsKey(string key)
        {
            foreach (cTreeNode node in this)
                {
                    if (node.Name == key) return true;
                }
            return false;
        }

        private void BeginUpdate()
        {
            if (ParentTreeView != null) ParentTreeView.BeginUpdate();
        }

        private void EndUpdate()
        {
            if (ParentTreeView != null) ParentTreeView.EndUpdate();
        }

        /// <summary>
        /// Get the list includes common line and lines for nodes of this CTreeNodeCollection.
        /// </summary>
        /// <param name="commonLineCalc">Function that calculates common line of nodes collection.</param>
        /// <param name="childLineCalc">Function that calculates line of each node in collection.</param>
        /// <returns>List of lines of this nodes collection.</returns>
        internal List<cTreeNode.sLine> GetLines(Func<cTreeNodeCollection, cTreeNode.sLine> commonLineCalc, Func<cTreeNode, cTreeNode.sLine> childLineCalc)
        {
            List<cTreeNode.sLine> lines = new List<cTreeNode.sLine>();
            if (Count > 1) lines.Add(commonLineCalc(this));
            foreach (cTreeNode childNode in this) lines.Add(childLineCalc(childNode));
            return lines;
        }

        /// <summary>
        /// Inserts an element into the Collection at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index at which item should be inserted.</param>
        /// <param name="item">The object to insert. The value can be null for reference types.</param>
        protected override void InsertItem(int index, cTreeNode item)
        {
            if (item.Parent != null)
            {
                throw new ArgumentException("The node is currently assigned to INodeContainer.");//item.OwnerCollection.Remove(item);
            }
            else
            {
                base.InsertItem(index, item);
                //item.OwnerCollection = this;
                if (mOwner is cTreeNode ownerNode)
                {
                    item.ParentNode = ownerNode;
                    item.Level = ownerNode.Level + 1;
                    if (!(ownerNode.IsExpanded && ownerNode.Visible))
                        item.Visible = false;
                }
                if (ParentTreeView != null)
                {
                    item.OwnerTreeView = ParentTreeView;
                    ParentTreeView.SuspendLayout();
                    item.TraverseNodes(node => { ParentTreeView.Controls.Add(node.Control); });
                    ParentTreeView.ResumeLayout(false);
                    ParentTreeView.Recalculate();
                }
            }
        }

        /// <summary>
        /// Removes the element at the specified index of the Collection.
        /// </summary>
        /// <param name="index">The zero-based index of the element to remove.</param>
        protected override void RemoveItem(int index)
        {
            //CTreeNode removedNode = this[index];
            this[index].IsSelected = false;
            this[index].ParentNode = null;
            //this[index].OwnerCollection = null;
            if (ParentTreeView != null)
            {
                ParentTreeView.SuspendLayout();
                this[index].TraverseNodes(eachNode => { ParentTreeView.Controls.Remove(eachNode.Control); });
                ParentTreeView.ResumeLayout(false);
                this[index].OwnerTreeView = null;
            }
            this[index].Level = 0;
            this[index].Visible = true;

            base.RemoveItem(index);
            if (ParentTreeView != null)
            {
                ParentTreeView.Recalculate();
            }
        }

        /// <summary>
        /// Replaces the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element to replace.</param>
        /// <param name="item">The new value for the element at the specified index. The value can be null for reference types.</param>
        protected override void SetItem(int index, cTreeNode item)
        {
            //CTreeView.SuspendLayout();
            BeginUpdate();
            RemoveItem(index);//?
            InsertItem(index, item);//?
            //base.SetItem(index, item);
            EndUpdate();
            //CTreeView.ResumeLayout(false);
        }

        /// <summary>
        /// Removes all elements from the Collection.
        /// </summary>
        protected override void ClearItems()
        {
            BeginUpdate();
            foreach (cTreeNode childNode in this)
            {
                childNode.IsSelected = false;
                childNode.ParentNode = null;
                //childNode.OwnerCollection = null;
                childNode.Level = 0;
                childNode.Visible = true;
            }
            if (ParentTreeView != null)
            {
                ParentTreeView.SuspendLayout();
                foreach (cTreeNode childNode in this)
                {
                    childNode.TraverseNodes(eachNode => { ParentTreeView.Controls.Remove(eachNode.Control); });
                    childNode.OwnerTreeView = null;
                }
                ParentTreeView.ResumeLayout(false);
                ParentTreeView.Recalculate();//?
            }
            base.ClearItems();
            EndUpdate();
        }

    }
}
