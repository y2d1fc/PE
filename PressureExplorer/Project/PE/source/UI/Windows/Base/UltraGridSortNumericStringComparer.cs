using System.Collections;
using Infragistics.Win.UltraWinGrid;
using System;

namespace RWeb6.UI.Windows.Base
{
    /// <summary>
    /// Comparer to sort a numeric string value (Numeric value with string data type) in an UltraGridColumn.
    /// </summary>
    /// <remarks>
    /// Example of usage: ultraGrid.DisplayLayout.Bands[0].Columns["PretestTVDSS"].SortComparer = UltraGridSortNumericStringComparer.Default;
    /// </remarks>
    public sealed class UltraGridSortNumericStringComparer : IComparer
    {
        #region Private Variables

        private static readonly IComparer _default = new UltraGridSortNumericStringComparer();
        private static readonly IComparer _defaultZeroesFirst = new UltraGridSortNumericStringComparer(true);
        private readonly bool zeroesFirst;

        #endregion

        #region Constructors

        private UltraGridSortNumericStringComparer()
        {
        }

        private UltraGridSortNumericStringComparer(bool zeroesFirst)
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
            // Passed in objects are cells. So must typecast them to UltraGridCell objects first. 
            UltraGridCell xCell = (UltraGridCell) x;
            UltraGridCell yCell = (UltraGridCell) y;

            return StringLogicalComparer.Compare(Convert.ToString(xCell.Value), Convert.ToString(yCell.Value), zeroesFirst);
        }

        #endregion
    }
}
