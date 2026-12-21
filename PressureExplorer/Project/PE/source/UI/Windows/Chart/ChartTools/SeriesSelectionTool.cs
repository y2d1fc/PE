using System;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    public class SeriesSelectionTool : ChartToolBase
    {
        public SeriesSelectionTool(XYChart chart)
            : base(chart)
        {
            Chart.ClickedSeries += new Steema.TeeChart.TChart.SeriesEventHandler(Chart_ClickedSeries);
        }

        void Chart_ClickedSeries(object sender, Steema.TeeChart.Styles.Series s, int valueIndex, System.Windows.Forms.MouseEventArgs e)
        {
            if (!IsCurrentTool)
            {
                return;
            }

            XYChartSeries series = s as XYChartSeries;
            if (series == null)
            {
                return;
            }
            
            Chart.SetSelectedComponents(new IXYChartComponent[] { series });            
        }

        public override string ToString()
        {
            return "series selection tool for chart" + Chart.ToString();
        }

        public override string ToolName
        {
            get { return "seriesSelection"; }
        }
    }
}
