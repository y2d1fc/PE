using System;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    class LineTool : SelectiveChartTool
    {

        internal LineTool(XYChart chart)
            : base(chart)
        {
            Pen.Color = System.Drawing.Color.Blue;
            Pen.Width = 1;
            Pen.Style = System.Drawing.Drawing2D.DashStyle.DashDot;
            DrawSelectionRectangle = false;
            DefaultCursor = System.Windows.Forms.Cursors.Cross;
        }


        #region override tool action methods

        public override void PerformActionChartMouseUp(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            base.PerformActionChartMouseUp(e, parameters);

            //ARS-20111121 - old code remarked
            //ChartLine newChartLine = Chart.ChartLines.Add(DragStartPos, DragEndPos);

            //// set make the new chartLine selected
            //Chart.SetSelectedComponents(new IXYChartComponent[] { newChartLine });


            //ARS-20111121 - new code 
            if (Chart.GetType().FullName.Contains("PressureChart"))
            {
                ChartLine newChartLine = Chart.ChartLines.Add(DragStartPos, DragEndPos);

                // set make the new chartLine selected
                Chart.SetSelectedComponents(new IXYChartComponent[] { newChartLine });
            }

            Chart.CurrentTool = "pointer";
        }


        public override void PerformActionChartAfterDraw(Graphics3D g)
        {
            //ARS-20111121 - new code 
            //disallow to draw gradient line in chart other than PressureChart
            if (!Chart.GetType().FullName.Contains("PressureChart")) return;
            
            if (Dragging)
            {
                g.Pen = Pen;
                g.Brush = Brush;
                g.Line(InitialPos, CurrentPos);
            }
            base.PerformActionChartAfterDraw(g);
        }

        #endregion


        // TODO: add keyboard shortcut support!!
        #region Keybord shortcuts

        //public override void PerformActionChartKeyDown(System.Windows.Forms.KeyEventArgs e, object[] parameters)
        //{
        //    throw new Exception("The method or operation is not implemented.");
        //}

        //public override void PerformActionChartKeyUp(System.Windows.Forms.KeyEventArgs e, object[] parameters)
        //{
        //    throw new Exception("The method or operation is not implemented.");
        //}

        #endregion


        public override string ToString()
        {
            return "LINE";
        }

        public override string ToolName
        {
            get { return "line"; }
        }
    }
}
