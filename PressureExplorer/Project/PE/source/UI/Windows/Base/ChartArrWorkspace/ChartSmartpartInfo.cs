using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Practices.CompositeUI.SmartParts;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    public class ChartSmartpartInfo : SmartPartInfo
    {
        private int? order;
        private int? width;

        public int? Order
        {
            get { return order; }
            set { order = value; }
        }

        /// <summary>
        /// the with of the IChart
        /// </summary>
        public int? Width
        {
            get { return width; }
            set { width = value; }
        }

    }
}
