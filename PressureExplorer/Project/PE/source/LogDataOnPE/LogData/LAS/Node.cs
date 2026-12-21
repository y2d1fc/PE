using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{

    interface Node
    {
        /// <summary>
        /// This method is called after the node has been made the current node.  
        /// It indicates that child nodes can now be added to it
        /// </summary>
        void Open();

        /// <summary>
        ///  This method is called after all the child nodes have been added.
        /// </summary>
        void Close();

        IList<Node> GetChildren();
        Node GetParent();
    }
}
