using System;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents chart with inverted vertical axes.
    /// </summary>
    public partial class DepthChart : XYChart
    {
        #region Constructor

        public DepthChart()
        {            
            InitializeComponent();
            YAxis.Inverted = true;
            YAxis.Title.Text = "True Vertical Depth";
        }

        #endregion
    }
}
