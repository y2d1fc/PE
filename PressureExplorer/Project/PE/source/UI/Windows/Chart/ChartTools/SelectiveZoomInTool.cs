using System;
using System.Windows.Forms;

//ARS-20120121
namespace RWeb6.UI.Windows.Chart.ChartTools
{
    class SelectiveZoomInTool : SelectiveChartTool    //ARS-20111119a
    {
        private double zoomRate = 0.01;


        public SelectiveZoomInTool(XYChart chart)
            : base(chart)
        {
            DefaultCursor = new Cursor(this.GetType(), "cursors.magnify.cur");
        }

        ////ARS-20111119a - added
        //public override void PerformActionStartUsing(object[] parameters)
        //{
        //    base.PerformActionStartUsing(parameters);
        //    Chart.ZoomIn();
        //    Chart.CurrentTool = "pointer";
        //}
        /// <summary>
        /// Gets or sets sthe percentage of magnification when scrolling the mouse wheel, default value is 0.01
        /// </summary>
        public double ZoomRate
        {
            get { return zoomRate; }
            set { zoomRate = value; }

        }


        //void Chart_MouseWheel(object sender, MouseEventArgs e)
        //{
        //    if (Control.ModifierKeys == Keys.Control)
        //    {
        //        if (e.Delta < 0)
        //            Chart.ZoomIn();
        //        else
        //            Chart.ZoomOut();
        //    }

        //    ////// zoom in by the mouse wheel event it's not the current tool
        //    //////if (!IsCurrentTool)
        //    //////    return;

        //    ////double percentage = Math.Abs(e.Delta) * zoomRate;

        //    ////if (e.Delta < 0)
        //    ////    percentage = 1 / percentage;

        //    //////ARS-Task40    - Zoom in
        //    ////    double newPercentage = 0;

        //    ////    if ((percentage * Chart.YAxis.Maximum) > 100000)
        //    ////    {
        //    ////        newPercentage = 100000 / Chart.YAxis.Maximum;
        //    ////        percentage = newPercentage;
        //    ////    }
        //    //////end of ARS-Task40

        //    ////// zoom in or zoom out
        //    ////if (Control.ModifierKeys == Keys.Control)
        //    ////{
        //    ////        Chart.ZoomPercent(percentage);

        //    ////}
        //}

        public override string ToolName
        {
            get { return "selectiveZoomIn"; }
        }


        public override void PerformActionChartMouseUp(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            base.PerformActionChartMouseUp(e, parameters);
            System.Drawing.Rectangle rect = new System.Drawing.Rectangle(
                Math.Min(InitialPos.X, CurrentPos.X),
                Math.Min(InitialPos.Y, CurrentPos.Y),
                Math.Abs(InitialPos.X - CurrentPos.X),
                Math.Abs(InitialPos.Y - CurrentPos.Y));


            Chart.ZoomIn(rect);
            Chart.CurrentTool = "pointer";
        }
    }
}
