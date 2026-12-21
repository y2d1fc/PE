using System.Collections;
using System;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Base
{
    /// <summary>
    /// Comparer to sort a numeric string value (Numeric value with string data type) in a TreeView.
    /// </summary>
    public sealed class TreeViewSortNumericStringComparer : IComparer
    {
        #region Private Variables

        private static readonly IComparer _default = new TreeViewSortNumericStringComparer();
        private static readonly IComparer _defaultZeroesFirst = new TreeViewSortNumericStringComparer(true);
        private readonly bool zeroesFirst;

        #endregion

        #region Constructors

        private TreeViewSortNumericStringComparer()
        {
        }

        private TreeViewSortNumericStringComparer(bool zeroesFirst)
        {
            this.zeroesFirst = zeroesFirst;
        }

        #endregion

        #region Accessors

        public static IComparer Default
        {
            get { return _default; }
        }

        public static IComparer DefaultZeroesFirst
        {
            get { return _defaultZeroesFirst; }
        }

        #endregion

        #region IComparer Members

        public int Compare(object x, object y)
        {
            TreeNode tx = x as TreeNode;
            TreeNode ty = y as TreeNode;

            return StringLogicalComparer.Compare(tx.Text, ty.Text, zeroesFirst);
        }

        #endregion
    }
}
