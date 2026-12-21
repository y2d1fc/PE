    using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RWeb6.UI.Windows.Chart;
using RWeb6.FW.Help;
using Infragistics.Win.UltraWinToolbars;
using RWeb6.UI.Windows.Base;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Represents an object map viewer for PressureChart.
    /// </summary>
    public partial class PressureChartNavigator : UserControl
    {
        #region Constants for TreeView's nodes

        private const string NodeTextSeries = "Series";
        private const string NodeTextChartText = "Texts";
        private const string NodeTextChartLine = "Gradients";
        private const string NodeTextHorizontalLine = "Horizontal Lines";

        #endregion

        #region Constants for ImageList's Index

        private const int ImageIndexChartLine = 1;
        private const int ImageIndexChartText = 2;
        private const int ImageIndexFolderClosed = 3;
        private const int ImageIndexFolderOpened = 4;
        private const int ImageIndexHLLine = 5;

        #endregion

        #region Variables

        private PressureChart pressureChart;
        private TreeNode contextMenuNode;

        #endregion

        #region TreeView node reference

        private TreeNode textNode;
        private TreeNode gradientNode;
        private TreeNode seriesNode;
        private TreeNode hlNode;

        #endregion

        #region Constructor

        public PressureChartNavigator()
        {
            InitializeComponent();
            ultraToolbarsManager.Toolbars[0].Visible = false;
            if (!DesignMode)
            {
                setHelpSystem();
            }
        }

        #endregion

        #region Public methods

        public void LoadPressureChart(PressureChart c)
        {
            removePressureChartEventHandler();
            // Assign to private member
            pressureChart = c;
            assignPressureChartEventHandler();
            buildTree();
        }

        public override void Refresh()
        {
            buildTree();
            base.Refresh();
        }

        #endregion

        #region PressureChart event handlers

        private void assignPressureChartEventHandler()
        {
            if (pressureChart != null)
            {
                pressureChart.SelectionChanged += pressureChart_SelectionChanged;
                pressureChart.SeriesCreated += pressureChart_SeriesCreated;
                pressureChart.SeriesRemoving += pressureChart_SeriesRemoving;

                // TODO: replace the event handlers above
                pressureChart.ChartControlAdded += pressureChart_ChartControlAdded;
                pressureChart.ChartControlRemoving += pressureChart_ChartControlRemoving;

                pressureChart.PropertyChanged += pressureChart_PropertyChanged;

                //ARS-20120418
                //pressureChart.SeriesPropertyChanged += pressureChart_SeriesPropertyChanged;
            }
        }

        //ARS-20120418
        private void refreshGradientText()
        {
            //refresh chartline caption
            foreach (TreeNode node in gradientNode.Nodes)
            {
                PressureChartTrendLine pctl = node.Tag as PressureChartTrendLine;
                if (pctl != null)
                {
                    node.Text = getLineDescription(pctl);
                }
            }
        }


        //ARS-20120418
        //void pressureChart_SeriesPropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    //if (e.PropertyName == "ShiftX" || e.PropertyName == "ShiftY")
        //    //{
        //    //    refreshGradientText();
        //    //}
        //}

        //ARS-20120418
        void pressureChart_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PotentialMode")
            {
                refreshGradientText();
            }
        }

        private void removePressureChartEventHandler()
        {
            if (pressureChart != null)
            {
                pressureChart.SelectionChanged -= pressureChart_SelectionChanged;
                pressureChart.SeriesCreated -= pressureChart_SeriesCreated;
                pressureChart.SeriesRemoving -= pressureChart_SeriesRemoving;

                // TODO: replace the event handlers above
                pressureChart.ChartControlAdded -= pressureChart_ChartControlAdded;
                pressureChart.ChartControlRemoving -= pressureChart_ChartControlRemoving;

                //ARS-20120418 + //ARS-20120423
                //pressureChart.SeriesPropertyChanged -= pressureChart_SeriesPropertyChanged;
            }
        }

        private void pressureChart_SelectionChanged(object sender, EventArgs e)
        {
            object selection = ((PressureChart)sender).PrimarySelection;
            if (selection is IXYChartComponent)
            {
                TreeNode node = getNodeByObject(selection);
                treeView.SelectedNode = node;
            }
        }

        private void pressureChart_SeriesRemoving(object sender, XYChartSeries series)
        {
            removeSeriesNode(series);
        }

        private void pressureChart_SeriesCreated(object sender, XYChartSeries series)
        {
            createSeriesNode(series);
        }

        private void series_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Title")
            {
                TreeNode node = getNodeByObject(sender);

                if (node != null)
                    node.Text = ((XYChartSeries)sender).Title;
            }

            //ARS-20120423
            if (e.PropertyName == "ShiftX" || e.PropertyName == "ShiftY")
            {
                refreshGradientText();
            }
        }

        private void SeriesMarker_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Color" || e.PropertyName == "Shape")
            {
                XYChartSeries series = ((XYChartSeriesPointer)sender).Series;
                TreeNode node = getNodeByObject(series);
                if (node != null) setNodeImage(node, series.Pointer.Style, series.Color);
            }
        }

        //TODO: show the gradient of the line when dragging.....
        //use new method
        //private void line_DragLine(ChartLine line)
        //{
        //    TreeNode node = getNodeByObject(line);
        //    if (node == null)
        //    {
        //        return;
        //    }
        //    node.Text = line.ToString();
        //}

        private void line_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //TODO: property change event will fire many many times when dragging
            //this line of code slow down the programe
            //make a new property in the line that returns the same string as ToString() method
            //and handle the change of this property only!!!
            TreeNode node = getNodeByObject(sender);
            if (node == null)
            {
                return;
            }

            //node.Text = sender.ToString();    //ARS-20111122
            node.Text = getLineDescription((ChartLine)sender);
        }


        void pressureChart_ChartControlRemoving(object sender, object control)
        {
            if (control is ChartText && !(control is ChartLineText))
            {
                removeChartTextNode((ChartText)control);
            }
            else if (control is ChartLine)
            {
                ChartLine cl = (ChartLine)control;
                removeChartLineNode(cl);
            }
            else if (control is ChartHorizontalLine)
            {
                ChartHorizontalLine hl = (ChartHorizontalLine)control;
                removeHLNode(hl);
            }
        }

        void pressureChart_ChartControlAdded(object sender, object control)
        {
            // don't need to add ChartLineText
            if (control is ChartText && !(control is ChartLineText))
            {
                ChartText ct = (ChartText)control;
                createChartTextNode(ct);
            }
            else if (control is ChartLine)
            {
                ChartLine cl = (ChartLine)control;
                createChartLineNode(cl);
            }
            if (control is ChartHorizontalLine)
            {
                ChartHorizontalLine hl = (ChartHorizontalLine)control;
                createHLNode(hl);
            }
        }

        void hl_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "Label")
                return;

            TreeNode node = getNodeByObject(sender);
            if (node == null)
            {
                return;
            }
            node.Text = ((ChartHorizontalLine)sender).Label;

        }

        void ct_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != "Text")
                return;

            TreeNode node = getNodeByObject(sender);
            if (node == null)
            {
                return;
            }
            
            node.Text = ((ChartText)sender).ShortText;
            // TODO: if invisible, make it ghosted
        }
        #endregion

        #region TreeView event handler

        private void treeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if(treeView.SelectedNode == null)
                return;

            IXYChartComponent component = treeView.SelectedNode.Tag as IXYChartComponent;

            if (component != null)
            {
                selectChartComponent(component);
                locateChartComponent(component);
            }
        }

        private void treeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.ImageIndex == ImageIndexFolderClosed)
            {
                e.Node.ImageIndex = ImageIndexFolderOpened;
                e.Node.SelectedImageIndex = ImageIndexFolderOpened;
            }
        }

        private void treeView_BeforeCollapse(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.ImageIndex == ImageIndexFolderOpened)
            {
                e.Node.ImageIndex = ImageIndexFolderClosed;
                e.Node.SelectedImageIndex = ImageIndexFolderClosed;
            }
        }

        private void treeView_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            IXYChartComponent component = e.Node.Tag as IXYChartComponent;

            if (component != null)
            {
                selectChartComponent(component);
            }
        }

        private void treeView_KeyUp(object sender, KeyEventArgs e)
        {
            TreeNode node = treeView.SelectedNode;
            if (node == null)
            {
                return;
            }

            if (e.KeyCode == Keys.Delete && (node.Tag is ChartLine || node.Tag is ChartText || node.Tag is ChartHorizontalLine))
            {
                pressureChart.DeleteToolObject((IXYChartComponent)node.Tag);
            }
        }

        #endregion

        #region Utilities

        private void buildTree()
        {
            // Clear first
            clearNodes();

            if (pressureChart == null)
            {
                return;
            }

            // Display Root node
            TreeNode root = treeView.Nodes.Add(pressureChart.Title.Text);

            // Display series
            seriesNode = root.Nodes.Add(NodeTextSeries, NodeTextSeries, ImageIndexFolderClosed, ImageIndexFolderClosed);
            foreach (XYChartSeries series in pressureChart.Series)
            {
                createSeriesNode(series);
            }

            // Display texts
            textNode = root.Nodes.Add(NodeTextChartText, NodeTextChartText, ImageIndexFolderClosed, ImageIndexFolderClosed);
            foreach (ChartText t in pressureChart.ChartTexts)
            {
                if (!(t is ChartLineText))
                {
                    createChartTextNode(t);
                }
            }

            // Display gradients
            gradientNode = root.Nodes.Add(NodeTextChartLine, NodeTextChartLine, ImageIndexFolderClosed, ImageIndexFolderClosed);
            foreach (ChartLine l in pressureChart.ChartLines)
            {
                createChartLineNode(l);
            }
          

            //horizontal lines
            hlNode = root.Nodes.Add(NodeTextHorizontalLine, NodeTextHorizontalLine, ImageIndexFolderClosed, ImageIndexFolderClosed);
            foreach (ChartHorizontalLine hl in pressureChart.HorizontalLines)
            {
                createHLNode(hl);
            }

            treeView.ExpandAll();
        }

        private TreeNode createHLNode(ChartHorizontalLine hl)
        {
            TreeNode node = hlNode.Nodes.Add(hl.Label);
            setNodeImage(node, ImageIndexHLLine, ImageIndexHLLine);
            node.Tag = hl;
            node.Text = hl.Label;

            hl.PropertyChanged += hl_PropertyChanged;

            return node;
        }

        private TreeNode createChartTextNode(ChartText text)
        {
            TreeNode node = textNode.Nodes.Add(text.ToString());
            setNodeImage(node, ImageIndexChartText, ImageIndexChartText);
            node.Tag = text;
            node.Text = text.ShortText;
            
            text.PropertyChanged += ct_PropertyChanged;

            return node;
        }

        private static void setNodeImage(TreeNode node, int image, int selectedImage)
        {
            node.ImageIndex = image;
            node.SelectedImageIndex = selectedImage;
        }

        private void setNodeImage(TreeNode node, Steema.TeeChart.Styles.PointerStyles pointStyle, Color color)
        {
            imageListSmall.Images.Add(SeriesPointIconUtil.GetSeriesPointStyleIcon(pointStyle, color));
            node.ImageIndex = imageListSmall.Images.Count - 1;
            node.SelectedImageIndex = imageListSmall.Images.Count - 1;
        }

        private void removeChartTextNode(ChartText text)
        {
            for (int i = 0; i < textNode.Nodes.Count; i++)
            {
                if (textNode.Nodes[i].Tag == text)
                {
                    textNode.Nodes.RemoveAt(i);
                    text.PropertyChanged -= ct_PropertyChanged;
                    break;
                }
            }
        }

        /// <summary>
        /// this function will return Well+Suite+Run information about Line (Regression Line)
        /// If line contains points from single run, then Well+Suite+Run will be returned
        /// but if points are from multiple run, the "Multiple Wells/Run" will be returned as description
        /// </summary>
        /// <param name="line">ChartLine</param>
        /// <returns>Extended Line Description</returns>
        /// <tag>ARS-201122</tag>
        private string getLineDescription(ChartLine line)
        {
            //ARS-20111122
            PressureChartTrendLine pctLine = line as PressureChartTrendLine;
            string lineDescription = string.Empty;
            if (pctLine != null)
            {
                string seriesDescription = string.Empty;
                foreach (XYChartSeriesPoint p in pctLine.Points)
                {
                    PressureChartPoint pPress = p as PressureChartPoint;
                     
                    if (pPress != null)
                    {
                        string[] pInfo = pPress.Info;
                        string pInfoConcat = string.Format("{0}, {1}, {2}", pInfo[0], pInfo[1], pInfo[2]);

                        if (seriesDescription == string.Empty)
                            seriesDescription = pInfoConcat;
                        else
                            if (seriesDescription != pInfoConcat)
                            {
                                //TODO: Maybe changed into Well1, Well2 / Suite1, Suite2 / Run1, Run2 
                                //if points are from multiple Runs
                                seriesDescription = "Multiple Wells / Runs";
                                break;
                            }
                    }
                    
                }

                lineDescription = string.Format("{0} ({1})", line.ToString(), seriesDescription);
            }
            else
                lineDescription = line.ToString();

            return lineDescription;
            //end of ARS-20111122
        }

        private TreeNode createChartLineNode(ChartLine line)
        {
            TreeNode node = gradientNode.Nodes.Add(getLineDescription(line));    //line.ToString()   //ARS-20111122
            setNodeImage(node, ImageIndexChartLine, ImageIndexChartLine);
            node.Tag = line;

            line.PropertyChanged += line_PropertyChanged;

            return node;
        }

        private void removeChartLineNode(ChartLine line)
        {
            for (int i = 0; i < gradientNode.Nodes.Count; i++)
            {
                if (gradientNode.Nodes[i].Tag == line)
                {
                    gradientNode.Nodes.RemoveAt(i);
                    line.PropertyChanged -= line_PropertyChanged;

                    break;
                }
            }
        }

        private void removeHLNode(ChartHorizontalLine hl)
        {
            for (int i = 0; i < hlNode.Nodes.Count; i++)
            {
                if (hlNode.Nodes[i].Tag == hl)
                {
                    hlNode.Nodes.RemoveAt(i);
                    hl.PropertyChanged -= hl_PropertyChanged;
                    break;
                }
            }
        }

        private TreeNode createSeriesNode(XYChartSeries series)
        {
            int seriesIndex = pressureChart.Series.IndexOf(series);

            TreeNode node = seriesIndex < seriesNode.Nodes.Count ? seriesNode.Nodes.Insert(seriesIndex, series.ToString()) : seriesNode.Nodes.Add(series.ToString());

            setNodeImage(node, series.Pointer.Style, series.Color);

            node.Tag = series;

            series.PropertyChanged += series_PropertyChanged;
            series.SeriesMarker.PropertyChanged += SeriesMarker_PropertyChanged;

            return node;
        }

        private void removeSeriesNode(XYChartSeries series)
        {
            for (int i = 0; i < seriesNode.Nodes.Count; i++)
            {
                if (seriesNode.Nodes[i].Tag == series)
                {
                    seriesNode.Nodes.RemoveAt(i);
                    series.PropertyChanged -= series_PropertyChanged;
                    series.SeriesMarker.PropertyChanged -= SeriesMarker_PropertyChanged;
                    break;
                }
            }
        }

        private TreeNode getNodeByObject(object obj)
        {
            // Find series
            TreeNode node = getNodeByObject(seriesNode, obj);
            if (node != null)
            {
                return node;
            }

            // Find text
            node = getNodeByObject(textNode, obj);
            if (node != null)
            {
                return node;
            }

            // Find gradient
            node = getNodeByObject(gradientNode, obj);
            if (node != null)
            {
                return node;
            }

            // Find HL
            node = getNodeByObject(hlNode, obj);
            if(node!= null)
                return node;


            return null;
        }

        private TreeNode getNodeByObject(TreeNode node, object obj)
        {
            for (int i = 0; i < node.Nodes.Count; i++)
            {
                if (node.Nodes[i].Tag == obj)
                {
                    return node.Nodes[i];
                }
            }
            return null;
        }

        private void clearNodes()
        {
            if (!treeView.IsDisposed)
            {
                treeView.Nodes.Clear();

                if (pressureChart == null)
                    return;

                foreach (XYChartSeries series in pressureChart.Series)
                {
                    if (series.Visible)
                    {
                        series.PropertyChanged -= series_PropertyChanged;
                        series.SeriesMarker.PropertyChanged -= SeriesMarker_PropertyChanged;
                    }
                }

                foreach (ChartText text in pressureChart.ChartTexts)
                {
                    if (!(text is ChartLineText))
                    {
                        text.PropertyChanged -= ct_PropertyChanged;
                    }
                }

                foreach (ChartLine line in pressureChart.ChartLines)
                {
                    line.PropertyChanged -= line_PropertyChanged;
                }

                foreach (ChartHorizontalLine hl in pressureChart.HorizontalLines)
                {
                    hl.PropertyChanged -= hl_PropertyChanged;
                }
            }
        }

        private void selectChartComponent(IXYChartComponent component)
        {
            removePressureChartEventHandler();
            pressureChart.SetSelectedComponents(new IXYChartComponent[] { component });
            assignPressureChartEventHandler();
        }

        private void locateChartComponent(IXYChartComponent component)
        {
            if (component.Visible)
            {
                if (component is ChartLine)
                    pressureChart.Locate((ChartLine)component);
                else if (component is ChartText)
                    pressureChart.Locate((ChartText)component);
                else if (component is XYChartSeries)
                    pressureChart.Locate((XYChartSeries)component);
                else if (component is ChartHorizontalLine)
                    pressureChart.Locate((ChartHorizontalLine)component);
            }
            else
            {
                string strMsg = "Object";

                if (component is ChartLine)
                    strMsg = "Gradient";
                else if (component is ChartText)
                    strMsg = "Text";
                else if (component is PressureChartSeries)
                    strMsg = "Series";
                else if (component is ChartHorizontalLine)
                    strMsg = "Line";

                MessageBox.Show(string.Format("Unable to locate because the {0} is not visible.", strMsg), "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void createLocateMenu(ref ToolBase[] chartComponentTools)
        {
            if (!(contextMenuNode.Tag is IXYChartComponent))
                return;

            ToolBase[] tools = new ToolBase[chartComponentTools.Length + 1];
            chartComponentTools.CopyTo(tools, 0);
            chartComponentTools = tools;

            // add additional menu item to locate a chart object
            ToolBase locateTool = new ButtonTool("locate");
            locateTool.SharedProps.Caption = "Locate";

            chartComponentTools[chartComponentTools.Length - 1] = locateTool;

            locateTool.ToolClick += locateTool_ToolClick;
        }

        private void clearComponentContextMenu()
        {
            if (chartComponentTools == null)
                return;

            foreach (ToolBase tool in chartComponentTools)
            {
                if (tool.Key == "locate")
                    tool.ToolClick -= locateTool_ToolClick;

                ContextMenu.Tools.Remove(tool);
                ultraToolbarsManager.Tools.Remove(tool);
            }

            chartComponentTools = null;
        }

        #endregion

        #region UltraToolbar event handler

        protected ToolBase[] chartComponentTools;

        private void ultraToolbarsManager_BeforeToolDropdown(object sender, BeforeToolDropdownEventArgs e)
        {
            Point clientPos = PointToClient(Cursor.Position);
            TreeViewHitTestInfo info = treeView.HitTest(clientPos);
            if (info.Node == null)
            {
                e.Cancel = true;
                return;
            }

            treeView.SelectedNode = info.Node;
            if (!(info.Node.Tag is ChartLine || info.Node.Tag is ChartText ||
                  info.Node.Tag is XYChartSeries || info.Node.Tag is ChartHorizontalLine))
            {
                e.Cancel = true;
                return;
            }
            contextMenuNode = info.Node;

            clearComponentContextMenu();
            IXYChartComponent chartComponent = pressureChart.PrimarySelection as IXYChartComponent;
            
            if (chartComponent != null)
            {
                chartComponentTools = chartComponent.GetContextMenuItems();
                createLocateMenu(ref chartComponentTools);

                if (chartComponentTools.Length > 0)
                {
                    for (int i = chartComponentTools.Length - 1; i >= 0; i--)
                    {
                        ultraToolbarsManager.Tools.Add(chartComponentTools[i]);
                        ContextMenu.Tools.InsertTool(0, chartComponentTools[i].Key);
                    }
                }
            }
        }

        private void locateTool_ToolClick(object sender, ToolClickEventArgs e)
        {
            IXYChartComponent component = contextMenuNode.Tag as IXYChartComponent;

            if (component != null)
            {
                locateChartComponent(component);
            }
        }

        protected new PopupMenuTool ContextMenu
        {
            get
            {
                return ultraToolbarsManager.Tools["ContextMenu"] as PopupMenuTool;
            }
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion

        #region Event Handlers
        
        private void PressureChartNavigator_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                SplashScreen.SetSplashScreenState("Chart Navigator");
            }
        }

        #endregion

    }
}