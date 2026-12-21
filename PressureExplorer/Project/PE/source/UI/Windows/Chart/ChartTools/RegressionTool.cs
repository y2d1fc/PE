using System;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    class RegressionTool : ChartToolBase
    {
        public RegressionTool(XYChart chart)
            : base(chart)
        {
        }

        public override void PerformActionStartUsing(object[] parameters)
        {
          base.PerformActionStartUsing(parameters);

            //List<XYChartSeriesPoint> selectedPoints = new List<XYChartSeriesPoint>();
            //foreach (XYChartSeries s in Chart.Series)
            //    foreach (XYChartSeriesPoint p in s.Points)
            //    {
            //        if (p.Selected)
            //            selectedPoints.Add(p);
            //    }

            //if (selectedPoints.Count >= 2)
            //    Chart.AddTrendLine(selectedPoints);


            //ARS-20111121 - old code remarked
            //Chart.ChartLines.Add(Chart.GetSelectedPoints());
            //Chart.CurrentTool = "pointer";

            //ARS-20111121 - new code 
            if (Chart.GetType().FullName.Contains("PressureChart")) 
                Chart.ChartLines.Add(Chart.GetSelectedPoints());
           
            Chart.CurrentTool = "pointer";

        }

        public override string ToString()
        {
            return "REGRESSION";
        }


        public override string ToolName
        {
            get {return "regression"; }
        }
    }
}
