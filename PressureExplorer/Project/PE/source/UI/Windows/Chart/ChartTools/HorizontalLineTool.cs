using System;
using System.Drawing;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    internal class HorizontalLineTool : SelectiveChartTool
    {
        #region private variables

        // the color of the HorizontalLine when drawing it
        private static readonly Color DRAW_LINE_COLOR = Color.Red;

        #endregion

        #region Contructor
        internal protected HorizontalLineTool(XYChart chart)
            : base(chart)
        {
            DrawSelectionRectangle = false;

            // default cursor for horizontal line
            DefaultCursor = Cursors.Cross;

        }
        #endregion

        public override Keys Shortcut
        {
            //shortcut 'H'
            get {return Keys.H; }
        }

        public override void PerformActionChartMouseUp(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            base.PerformActionChartMouseUp(e, parameters);


            // add a horizontal line to the chart after dragging
            if (!DragStartPos.IsEmpty && !DragEndPos.IsEmpty)
            {
                ChartHorizontalLine newHL= Chart.HorizontalLines.Add(DragStartPos.Y, DragStartPos.X, DragEndPos.X);

                newHL.Label = "horizontal line";
                //select the horizontal line
                Chart.SetSelectedComponents(new object[] { newHL });
            }
            // reset the current tool
            Chart.CurrentTool = "Pointer";
        }

        public override void PerformActionChartAfterDraw(Steema.TeeChart.Drawing.Graphics3D g)
        {
            base.PerformActionChartAfterDraw(g);

            // draw a horizontal line when dragging....
            if (Dragging)
            {
                g.Pen.Color = DRAW_LINE_COLOR;
                g.Pen.Style = System.Drawing.Drawing2D.DashStyle.DashDot;
                //g.Line(
                //  Chart.XAxis.CalcXPosValue(InitialPos.X),
                //  Chart.YAxis.CalcYPosValue(InitialPos.Y),
                //  Chart.XAxis.CalcXPosValue(CurrentPos.X),
                //  Chart.YAxis.CalcYPosValue(InitialPos.Y));

                g.Line(
                   InitialPos.X,
                   InitialPos.Y,
                   CurrentPos.X,
                   InitialPos.Y);
            }
        }

        public override string ToolName
        {
            get { return "horizontalLine"; }
        }
    }
}
