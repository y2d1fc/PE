using System;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    class ZoomOutTool : ChartToolBase
    {
        public ZoomOutTool(XYChart chart)
            : base(chart)
        {
        }

        public override void PerformActionStartUsing(object[] parameters)
        {
             base.PerformActionStartUsing(parameters);
             //Chart.ZoomOut();
             Chart.ZoomRestore();   //ARS-20120718 change zoom out function into restore zoom   
             Chart.CurrentTool = "pointer";
        }

        public override string ToolName
        {
            get {return "zoomOut"; }
        }

    }
}
