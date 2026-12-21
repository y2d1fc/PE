using System;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Base
{
	/// <summary>
	/// Summary description for TreeNodeGuid.
	/// </summary>
	public class TreeNodeGuid : TreeNode
	{
		private Guid id;
        private bool isDataEmpty = false;

		public TreeNodeGuid(string text)
			:base(text)
		{
		}

		public TreeNodeGuid(string text, Guid id)
			:base(text)
		{
			this.id = id;
		}

		public Guid ID
		{
			get { return id; }
			set { id = value; }
		}

        public bool IsDataEmpty
        {
            get { return isDataEmpty; }
            set { isDataEmpty = value; }
        }

	}
}
