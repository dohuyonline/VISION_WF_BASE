using System;

namespace ControlTreeView
{
    public class cTreeViewEventArgs : EventArgs
    {
        /// <summary>
        /// Initializes a new instance of the CTreeViewEventArgs class for the specified tree node.
        /// </summary>
        /// <param name="node">The CTreeNode that the event is responding to.</param>
        public cTreeViewEventArgs(cTreeNode node)
        {
            Node = node;
        }

        /// <summary>
        /// Gets the tree node that has been expanded, collapsed, or selected.
        /// </summary>
        public cTreeNode Node { get; private set; }
    }
}
