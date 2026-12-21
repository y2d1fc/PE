using System;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Chart.ChartTools
{

    /// <summary>
    /// the hand tool to drag the chart
    /// </summary>
    class DragTool : ChartToolBase
    {
        //Cursors
        private Cursor curDrag;
        private Cursor curHand;

        //keep the reference to these objects, otherwise they will be collected
        //private Icon icoHand1;
        //private Icon icoHand2;
        public DragTool(XYChart chart)
            : base(chart)
        {
            //curHand = new Cursor(new MemoryStream(Properties.Resources.hand1));
            //curDrag = new Cursor(new MemoryStream(Properties.Resources.hand2));

            //retrieve the cursor from assembly embedded resource
            curHand = new Cursor(this.GetType(), "cursors.handopen.cur");
            curDrag = new Cursor(this.GetType(), "cursors.handgrab.cur");

            //icoHand1 = new Icon(GetType(), "cursors.hand1.ico");
            //icoHand2 = new Icon(GetType(), "cursors.hand2.ico");

            //curHand = new Cursor(icoHand1.Handle);
            //curDrag = new Cursor(icoHand2.Handle);

            this.DefaultCursor = curHand;
        }


        #region properties
        public override Keys Shortcut
        {
            get
            {
                //return Keys.None;
                return Keys.Space;
            }
        }
        //public override Keys ShortcutModifier
        //{
        //    get { return Keys.Alt; }
        //}
        #endregion

        public override string ToString()
        {
            return "drag tool";
        }

        public override void PerformActionStartUsing(object[] parameters)
        {
            base.PerformActionStartUsing(parameters);
            lastMousePosX = 0;
            lastMousePosY = 0;

        }

        private int lastMousePosX;
        private int lastMousePosY;

        public override void PerformActionChartMouseDown(MouseEventArgs e, object[] parameters)
        {
            System.Diagnostics.Debug.WriteLine("drag tool mouse down");
            base.PerformActionChartMouseDown(e, parameters);
            if (e.Button == MouseButtons.Left)
            {
                lastMousePosY = e.Y;
                lastMousePosX = e.X;
                this.DefaultCursor = curDrag;
            }
        }

        public override void PerformActionChartMouseUp(MouseEventArgs e, object[] parameters)
        {
            this.DefaultCursor = curHand;
        }

        public override void PerformActionChartMouseMove(System.Windows.Forms.MouseEventArgs e, object[] parameters)
        {
            base.PerformActionChartMouseMove(e, parameters);


            if (e.Button == System.Windows.Forms.MouseButtons.Left)//&& lastMousePosX != 0 && lastMousePosY != 0)
            {

                double xDisplacementValue = Chart.XAxis.CalcPosPoint(lastMousePosX) - Chart.XAxis.CalcPosPoint(e.X);
                double yDisplacementValue = Chart.YAxis.CalcPosPoint(lastMousePosY) - Chart.YAxis.CalcPosPoint(e.Y);

                System.Diagnostics.Debug.WriteLine("mouse moved: x offset:" + xDisplacementValue.ToString());
                Chart.XAxis.Scroll(xDisplacementValue, false);
                Chart.YAxis.Scroll(yDisplacementValue, false);

                lastMousePosX = e.X;
                lastMousePosY = e.Y;
            }
        }

        public override string ToolName
        {
            get { return "drag"; }
        }
    }
}
