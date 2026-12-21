using System;
using System.Drawing;
using Steema.TeeChart.Drawing;


namespace RWeb6.UI.Windows.Chart.ChartTools
{
    abstract class SelectiveChartTool : ChartToolBase
    {
        // record the position when dragging
        private Point initialPos;
        private Point currentPos;

        // where we start and finish dragging
        private PointDouble dragStartPos;
        private PointDouble dragEndPos;
        private bool dragging;
        private bool drawSelectionRectangle = true;

        private ChartPen pen;
        private ChartBrush brush;

        internal SelectiveChartTool(XYChart chart)
            : base(chart)
        {
            // initilize pen
            pen = new ChartPen(chart.Chart.Chart);
            pen.Color = Color.Blue;
            pen.Width = 1;
            pen.Style = System.Drawing.Drawing2D.DashStyle.DashDot;

            //initilize brush
            brush = new ChartBrush(chart.Chart.Chart);
            brush.Color = Color.Transparent;
        }

        #region protected properties
        protected Point InitialPos
        {
            get { return initialPos; }
            //set { initialPos = value; }
        }
        protected Point CurrentPos
        {
            get { return currentPos; }
            //set { currentPos = value; }
        }

        protected PointDouble DragStartPos
        {
            get { return dragStartPos; }
            //set { dragStartPos = value; }
        }
        protected PointDouble DragEndPos
        {
            get { return dragEndPos; }
            //set { dragEndPos = value; }
        }
        protected bool Dragging
        {
            get { return dragging; }
            //set { dragging = value; }
        }

        /// <summary>
        /// the brush used to render the selection rectangle
        /// </summary>
        protected ChartBrush Brush
        {
            get { return brush; }
            set { brush = value; }
        }
        protected ChartPen Pen
        {
            get { return pen; }
            set { pen = value; }
        }
        protected bool DrawSelectionRectangle
        {
            get { return drawSelectionRectangle; }
            set { drawSelectionRectangle = value; }
        }

        #endregion

        public override void  PerformActionChartMouseDown(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            initialPos = e.Location;
            currentPos = e.Location;
            dragStartPos = new PointDouble(Chart.XAxis.CalcPosPoint(e.X), Chart.YAxis.CalcPosPoint(e.Y));
        }

        public override  void PerformActionChartMouseUp(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            //// finish dragging, reset the values of properties that record dragging state
            //initialPos = Point.Empty;
            //currentPos = Point.Empty;
            dragEndPos = new PointDouble(Chart.XAxis.CalcPosPoint(e.X), Chart.YAxis.CalcPosPoint(e.Y));
            dragging = false;
            // clear the selection rectangle
            Chart.Chart.Invalidate();

        }

        public override void PerformActionChartMouseMove(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            // dragging with mouse button right down
            if (e.Button == System.Windows.Forms.MouseButtons.Left || e.Button == System.Windows.Forms.MouseButtons.Right)
            dragging = true;
            currentPos = e.Location;


            // TODO: is it expansive to call invalidate??? 
            // get the graphic object by calling chart.CreateGraphics and then draw selection rectangle on it???
            // draw selection rectangle if needed
            if (dragging)
                Chart.Chart.Invalidate(); //must invalidate the Chart.Chart??
            //Chart.Invalidate();

        }

        public override void PerformActionChartAfterDraw(Steema.TeeChart.Drawing.Graphics3D g)
        {
            if (dragging && DrawSelectionRectangle)
            {
                g.Pen = pen;
                g.Brush = brush;
                g.Rectangle(initialPos.X, initialPos.Y, currentPos.X, currentPos.Y);
            }
        }

        /// <summary>
        /// release the unmanaged resource
        /// </summary>
        ~SelectiveChartTool()
        {
            pen.Dispose();
            brush.Dispose();
        }
    }
}
