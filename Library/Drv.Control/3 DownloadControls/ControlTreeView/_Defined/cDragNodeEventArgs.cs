using System;
using System.Collections.Generic;

namespace ControlTreeView
{
    public class cDragNodesEventArgs: EventArgs
    {
        /// <summary>
        /// Initializes a new instance of the DragNodeEventArgs class.
        /// </summary>
        /// <param name="nodes">The tree nodes that the event is responding to.</param>
        public cDragNodesEventArgs(List<cTreeNode> nodes)
        {
            Nodes=nodes;
        }

        /// <summary>
        /// Gets the tree nodes that have been dragged.
        /// </summary>
        public List<cTreeNode> Nodes { get; private set; }
    }
}
