using System;
using System.Windows.Forms;
using Infragistics.Win.UltraWinToolbars;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    /// <summary>
    ///  the abstract base class for all chart tools
    /// <remarks >
    ///  provide an interface to the chart to call the tool to perform proper actions
    ///  and encapsulate the chart tool action logic
    /// </remarks>
    /// </summary>
    public abstract class ChartToolBase //TODO: revise the visibility of these tool classes (protected internal???)
    {
        #region private variables

        private XYChart chart;
        private Cursor defaultCursor = Cursors.Default;
        private bool isCurrentTool = false;

        #endregion

        #region Constructor

        public ChartToolBase(XYChart chart)
        {
            this.chart = chart;
        }

        #endregion

        #region properties

        public XYChart Chart
        {
            get { return chart; }
        }

        /// <summary>
        /// the cursor of mouse when the tool is selected as current tool
        /// </summary>
        protected Cursor DefaultCursor
        {
            get { return defaultCursor; }
            set
            {
                defaultCursor = value;
                if (IsCurrentTool)
                    chart.Chart.Cursor = defaultCursor;
            }
        }

        public abstract string ToolName
        {
            get;
        }

        public bool IsCurrentTool
        {
            get { return isCurrentTool; }
        }

        public virtual Keys Shortcut
        {
            // not all tools have the shortcut
            get { return Keys.None; }
        }

        public virtual Keys ShortcutModifier
        {
            get { return Keys.None; }
        }

        /// <summary>
        ///  keeps the tool as current tool if the use release the shortcut key??
        /// </summary>
        public virtual bool KeepToolAfterKeyUp
        {
            get { return false; }
        }

        #endregion

        #region Parameterless methods

        //these methods simply call the abstract method with an null parameter

        /// <summary>
        /// start to use this tool
        /// </summary>
        public void PerformActionStartUsing()
        {
            PerformActionStartUsing(null);
        }

        /// <summary>
        /// end using this tool
        /// </summary>
        public void PerformActionEndUsing()
        {
            PerformActionEndUsing(null);
        }

        /// <summary>
        /// click on the chart
        /// </summary>
        /// <param name="e"></param>
        public void PerformActionChartMouseDown(MouseEventArgs e)
        {
            PerformActionChartMouseDown(e, null);
        }

        /// <summary>
        /// notify the tool that the mouse button is released
        /// </summary>
        /// <param name="e"></param>
        public void PerformActionChartMouseUp(MouseEventArgs e)
        {
            PerformActionChartMouseUp(e, null);
        }

        /// <summary>
        /// notify the tool that the mouse cursor moved
        /// </summary>
        /// <param name="e"></param>
        public void PerformActionChartMouseMove(MouseEventArgs e)
        {
            PerformActionChartMouseMove(e, null);
        }

        /// <summary>
        /// notify the tool that user key stroke happened
        /// </summary>
        /// <param name="e"></param>
        public void PerformActionChartKeyDown(KeyEventArgs e)
        {
            PerformActionChartKeyDown(e, null);
        }

        /// <summary>
        /// notify the tool that key
        /// </summary>
        /// <param name="e"></param>
        public void PerformActionChartKeyUp(KeyEventArgs e)
        {
            PerformActionChartKeyUp(e, null);
        }



        #endregion

        #region abstract or virtual methods

        public virtual ToolBase[] GetContextMenuItems()
        {
            return new ToolBase[0];
        }
        public virtual void PerformActionStartUsing(object[] parameters)
        {
            isCurrentTool = true;
            chart.Chart.Cursor = defaultCursor;
        }
        public virtual void PerformActionEndUsing(object[] parameters)
        {
            isCurrentTool = false;
            chart.Chart.Cursor = Cursors.Default;
        }
        public virtual void PerformActionChartMouseDown(MouseEventArgs e, object[] parameters) { }
        public virtual void PerformActionChartMouseUp(MouseEventArgs e, object[] parameters) { }
        public virtual void PerformActionChartMouseMove(MouseEventArgs e, object[] parameters) { }
        public virtual void PerformActionChartKeyDown(KeyEventArgs e, object[] parameters) { }
        public virtual void PerformActionChartKeyUp(KeyEventArgs e, object[] parameters) { }
        public virtual void PerformActionChartAfterDraw(Steema.TeeChart.Drawing.Graphics3D g) { }

        #endregion
    }
}
