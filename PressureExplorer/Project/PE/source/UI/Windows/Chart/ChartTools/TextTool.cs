using System;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    internal class TextTool : ChartToolBase
    {
        internal TextTool(XYChart chart)
            : base(chart)
        {
            // TODO: the 50% transparent "Text" cursor
            //DefaultCursor = new System.Windows.Forms.Cursor(GetType(), "cursors.text.cur");
        }

        public override string ToString()
        {
            return "TEXT";
        }

        public override void PerformActionChartMouseDown(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                ChartText ct = Chart.ChartTexts.Add(Chart.GetChartCoordinate(e.Location));

                // set the default text
                ct.Text = "Text";
                // select the new created text
                Chart.SetSelectedComponents(new object[] { ct });
            }
        }

        public override void PerformActionChartMouseUp(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            // reset the tool to pointer 
            // TODO: the current tool is not change to Pointer if the Ctrl key is held down
            Chart.CurrentTool = "Pointer";
        }

        public override string ToolName
        {
            get { return "text"; }
        }
    }
}
