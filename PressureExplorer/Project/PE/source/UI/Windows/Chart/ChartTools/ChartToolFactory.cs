using System;
using System.Collections;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    //TODO: rename to ChartToolManager???
    /// <summary>
    ///  the factory for generating chart tools, and manage them properly 
    /// </summary>
    public class ChartToolFactory
    {
        // cache tools
        private Hashtable tools = new Hashtable();
        private XYChart chart;
        private bool enableToolShortcut = true;
        private ChartToolBase previousTool;
        private ChartToolBase toolSetByShortcut;
        private KeyEventArgs previousKeyEvent;

        #region Constructor

        public ChartToolFactory(XYChart chart) : this(chart, true) { }

        public ChartToolFactory(XYChart chart, bool enableShortCut)
        {
            this.chart = chart;
            this.enableToolShortcut = enableShortCut;

            // populate the known tools
            populateTools();

            //TODO: raise the Control event to the XYChart
            chart.Chart.KeyDown += new System.Windows.Forms.KeyEventHandler(chart_KeyDown);
            chart.Chart.KeyUp += new System.Windows.Forms.KeyEventHandler(chart_KeyUp);
        }

        private void chart_KeyUp(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (!enableToolShortcut)
                return;

            if (toolSetByShortcut != null && isToolShortcut(toolSetByShortcut, e.KeyCode, e.Modifiers))
            {
                // make sure that Chart.CurrentTool is not changed by the tool itself
                if (GetTool(chart.CurrentTool) == toolSetByShortcut)
                {
                    if (!toolSetByShortcut.KeepToolAfterKeyUp)
                    {
                        if (previousTool != null)
                            chart.CurrentTool = previousTool.ToolName;
                        else
                            chart.CurrentTool = "pointer";
                    }
                }

                // restore to the initial state anyway
                previousTool = null;
                toolSetByShortcut = null;
                previousKeyEvent = null;
            }
        }

        private void chart_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (!enableToolShortcut)
                return;

            if (previousKeyEvent != null && previousKeyEvent.KeyValue == e.KeyValue)
                return;

            if (previousKeyEvent != null)
                System.Diagnostics.Debug.WriteLine("key down", e.KeyValue.ToString() + " " + previousKeyEvent.KeyValue.ToString());

            previousTool = GetTool(chart.CurrentTool);
            foreach (ChartToolBase tool in tools.Values)
            {
                if (isToolShortcut(tool, e.KeyCode, e.Modifiers))
                {
                    toolSetByShortcut = tool;
                    break;
                }
            }

            if (toolSetByShortcut != null)
            {
                chart.CurrentTool = GetToolName(toolSetByShortcut);
                previousKeyEvent = e;
            }
        }

        private bool isToolShortcut(ChartToolBase tool, Keys shortcut, Keys modifier)
        {
            return shortcut == tool.Shortcut && tool.ShortcutModifier == modifier;
        }

        private void populateTools()
        {
            GetTool("HORIZONTALLINE");
            GetTool("Pointer");
            GetTool("TEXT");
            GetTool("LINE");
            GetTool("ZOOMIN");
            GetTool("ZOOMOUT");
            GetTool("SERIESSELECTION");
            GetTool("REGRESSION");
            GetTool("DRAG");

        }

        /// <summary>
        /// Enable or disable the shortcut for the tools
        /// </summary>
        public bool EnableToolShortcut
        {
            get { return enableToolShortcut; }
            set { enableToolShortcut = value; }
        }

        #endregion

        #region Accessors
        public XYChart Chart
        {
            get { return chart; }
        }

        #endregion

        internal ChartToolBase GetTool(string toolName)
        {
            string toolNameUpper = toolName.ToUpper();
            if (tools[toolNameUpper] != null)
                return (ChartToolBase)tools[toolNameUpper];
            else
            {
                // TODO: get the tool by it's name?? 
                // Add a property Name to the toolBase???
                ChartToolBase newTool = null;
                if (toolNameUpper == "HORIZONTALLINE")
                    newTool = new HorizontalLineTool(chart);
                else if (toolNameUpper == "POINTER")
                    newTool = new PointerTool(chart);
                else if (toolNameUpper == "TEXT")
                    newTool = new TextTool(chart);
                else if (toolNameUpper == "LINE")
                    newTool = new LineTool(chart);
                else if (toolNameUpper == "ZOOMIN")
                    newTool = new ZoomInTool(chart);
                else if (toolNameUpper == "ZOOMOUT")
                    newTool = new ZoomOutTool(chart);
                else if (toolNameUpper == "SELECTIVEZOOMIN")    //ARS-20120121
                    newTool = new SelectiveZoomInTool(chart);
                else if (toolNameUpper == "SERIESSELECTION")
                    newTool = new SeriesSelectionTool(chart);
                else if (toolNameUpper == "REGRESSION")
                    newTool = new RegressionTool(chart);
                else if (toolNameUpper == "DRAG")
                    newTool = new DragTool(chart);
                else
                    throw new ChartToolNotFoundException(toolName);

                tools.Add(toolNameUpper, newTool);

                return newTool;
            }
        }

        internal string GetToolName(ChartToolBase tool)
        {
            foreach (string key in tools.Keys)
            {
                if (tools[key] == tool)
                    return key;
            }

            // the tool is not found!
            throw new Exception("Chart tool " + tool.ToolName + " is belong to the toolFactory!");
        }
    }

}
