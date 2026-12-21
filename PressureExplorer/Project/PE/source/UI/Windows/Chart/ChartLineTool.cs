using System;
using Steema.TeeChart.Tools;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a tool to draw lines.
    /// </summary>
    public class ChartLineTool : DrawLine
    {
        private XYChart chart;

        #region Constructors

        public ChartLineTool()
            : base()
        {
        }

        public ChartLineTool(XYChart c)
            : base(c.Chart.Chart)
        {
            this.chart = c;
        }

        #endregion

        #region Accessor

        public new XYChart Chart
        {
            get { return chart; }
        }

        #endregion
    }
}
