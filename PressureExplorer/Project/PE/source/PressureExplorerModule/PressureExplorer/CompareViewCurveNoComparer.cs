using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using RWeb6.UI.Windows.LogDataControlLib;

namespace RWeb.PressureExplorer
{
    public class CompareViewCurveNoComparer : IComparer
    {
        public int Compare(object x, object y)
        {
            Format a = (Format)x;
            Format b = (Format)y;

            return a.GroupLogId.CompareTo(b.GroupLogId);
        }
    }
}
