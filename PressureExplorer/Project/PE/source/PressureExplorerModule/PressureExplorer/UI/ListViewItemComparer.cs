using System;
using System.Collections;
using System.Globalization;
using System.Windows.Forms;

namespace RWeb.PressureExplorer.UI
{
    public class ListViewItemComparer : IComparer
    {
        private readonly int column;
        private readonly bool ascending;

        public ListViewItemComparer(int column, bool ascending)
        {
            this.column = column;
            this.ascending = ascending;
        }

        public int Compare(object x, object y)
        {
            ListViewItem itemX = (ListViewItem)x;
            ListViewItem itemY = (ListViewItem)y;

            string valueX = itemX.SubItems[column].Text;
            string valueY = itemY.SubItems[column].Text;

            int result;

            // Kolom tanggal: indeks 6 dan 7
            if (column == 6 || column == 7)
            {
                DateTime dateX, dateY;

                bool validX = DateTime.TryParseExact(
                    valueX,
                    "dd-MMM-yyyy HH:mm",
                    CultureInfo.GetCultureInfo("en-US"),
                    DateTimeStyles.None,
                    out dateX);

                bool validY = DateTime.TryParseExact(
                    valueY,
                    "dd-MMM-yyyy HH:mm",
                    CultureInfo.GetCultureInfo("en-US"),
                    DateTimeStyles.None,
                    out dateY);

                if (validX && validY)
                    result = dateX.CompareTo(dateY);
                else
                    result = string.Compare(
                        valueX, valueY,
                        StringComparison.CurrentCultureIgnoreCase);
            }
            else
            {
                result = string.Compare(
                    valueX,
                    valueY,
                    StringComparison.CurrentCultureIgnoreCase);
            }

            return ascending ? result : -result;
        }
    }
}