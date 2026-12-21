using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;
using Steema.TeeChart;
using Steema.TeeChart.Styles;
using Steema.TeeChart.Tools;
using Steema.TeeChart.Drawing;
using RWeb6.UI.Windows.Chart.ChartTools;
using Infragistics.Win.UltraWinToolbars;
using RWeb6.UI.Windows.ChartWorkspace;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a two axes chart.
    /// </summary>
    [ToolboxItem(typeof(XYChart))]
    public partial class XYChart : UserControl, ISelectionService, ICustomTypeDescriptor, RWeb6.UI.Windows.ChartWorkspace.IChart, INotifyPropertyChanged
    {
        #region Constants for toolbar

        private const string ToolKeyChartContextMenu = "ChartContextMenu";
        private const string ToolKeyChartProperties = "Chart Properties";
        private const string ToolKeyCopyScalableChartToClipboard = "Copy Scalable Chart to Clipboard";
        private const string ToolKeyCopyChartToClipboard = "Copy Chart to Clipboard";        

        #endregion

        #region Event fires by this control

        public delegate void ZoomEventHandler(object sender, Rectangle zoomArea);
        public event ZoomEventHandler Zooming;
        public event ZoomEventHandler Zoomed;
        public delegate void ChartLineCreatedEventHandler(object sender, ChartLine line);

        public delegate void ChartTextCreatedEventHandler(object sender, ChartText text);
        public delegate void RestoreViewEventHandler(object sender);
        public event RestoreViewEventHandler RestoreView;
        public delegate void ChartLineRemovingEventHandler(object sender, ChartLine line);
        public delegate void ChartTextRemovingEventHandler(object sender, ChartText text);

        public delegate void CurrentToolChangedEventHandler(object sender, string oldTool, string newTool);
        public event CurrentToolChangedEventHandler CurrentToolChanged;

        public delegate void SeriesCreatedEventHandler(object sender, XYChartSeries series);
        public event SeriesCreatedEventHandler SeriesCreated;
        public delegate void SeriesRemovingEventHandler(object sender, XYChartSeries series);
        public event SeriesRemovingEventHandler SeriesRemoving;
        //public event PropertyChangedEventHandler SeriesPropertyChanged; //ARS-20120418    //ARS-20120424

        public delegate void LineContextMenuEventHandler(ChartLine sender);
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler IsDirtyChanged;
        public event EventHandler ScaleRatioChanged;
        public event PaintChartEventHandler AfterDraw;

        public delegate void ControlEventHandler(object sender, object control);
        public event ControlEventHandler ChartControlAdded;
        public event ControlEventHandler ChartControlRemoving;
        public event MouseEventHandler ClickedBackground;
        public event TChart.SeriesEventHandler ClickedSeries;
        public event EventHandler CopyBitmapToClipBoardMenuItemClicked;
        public event EventHandler CopyEMFToClipBoardMenuItemClicked;
        public event MouseEventHandler DoubleClickedBackground;

        #endregion

        #region Private variables

        // This instance's states
        private readonly IList<XYChartSeries> seriesList = new List<XYChartSeries>();
        private readonly ChartToolFactory toolFactory;

        private HorizontalLineCollection horizontalLines;
        private ChartLineCollection chartLines;
        private ChartTextCollection chartText;

        private ChartLabel chartLabel;
        private ChartLabel chartLegend;
        private ChartLabel chartZones; //YFC 20140414


        private bool showIntercept = true;
        private bool showInterceptDepth = true;
        private readonly ChartAxis xAxis;
        private readonly ChartAxis yAxis;
        private readonly ChartTitle title;

        // For restoring view
        private readonly ArrayList zoomedRects = new ArrayList();

        // For state changed
        private bool isDirty;
        protected bool isLoading = true;

        //ARS-Test for select/unselect chart item
        private Dictionary<Guid, bool> lastSelectedComponentsId = new Dictionary<Guid, bool>();   //ARS
        private Dictionary<Guid, bool> newSelectedComponentsId = new Dictionary<Guid, bool>();
        private readonly ArrayList selectingComponents;
        #endregion

        #region Constructor

        public XYChart()
        {
            InitializeComponent();

            // Defaults
            Chart.Zoom.Allow = false;   // No need automatic zoom - will be handled manually  
            Chart.AutoRepaint = true;
            Chart.Chart.AutoRepaint = true;
            Chart.Chart.Axes.DrawBehind = true;
            populateChartTools();
            toolFactory = new ChartToolFactory(this);
            CurrentTool = "HORIZONTALLINE";

            title = new ChartTitle(Chart.Header);
            title.PropertyChanged += title_PropertyChanged;
            chartLabel = new ChartLabel(this);
            chartLegend = new ChartLabel(this);
            chartZones = new ChartLabel(this); // YFC 20140414
            

            xAxis = new ChartAxis(Chart.Axes.Bottom, this);
            yAxis = new ChartAxis(Chart.Axes.Left, this);

            selectedComponents = new ArrayList();
            selectingComponents = new ArrayList();

            RegisterChartItemPropertyChangedEvent(title);

            Chart.MouseDown += tChart1_MouseDown;
            Chart.MouseMove += tChart1_MouseMove;
            Chart.AfterDraw += tChart1_AfterDraw;
            Chart.ClickBackground += Chart_ClickBackground;
            Chart.ClickSeries += tChart1_ClickSeries;
            Chart.MouseUp += tChart1_MouseUp;

            Chart.SizeChanged += Chart_SizeChanged;
            XAxis.PropertyChanged += Axis_PropertyChanged;
            YAxis.PropertyChanged += Axis_PropertyChanged;
            Zoomed += XYChart_Zoomed;
            RestoreView += XYChart_RestoreView;

            ShortcutsMapping.ResourceManager.IgnoreCase = true;
            horizontalLines = new HorizontalLineCollection(this);
            chartLines = new ChartLineCollection(this);
            chartText = new ChartTextCollection(this);
            SetDefaultContextMenuVisibility(true);
        }


        #endregion

        #region Accessors

        

        //ARS-Test
        [Browsable(false)]
        internal ICollection NewSelectedComponents
        {
            set
            {
                newSelectedComponentsId.Clear();

                foreach (object obj in value)
                {
                    XYChartSeriesPoint p = obj as XYChartSeriesPoint;
                    if (p != null)
                    {
                        if (!newSelectedComponentsId.ContainsKey(p.DataKey))
                            newSelectedComponentsId.Add(p.DataKey, p.Selected);
                    }
                }
            }
        }

        [Browsable(false)]
        public TChart Chart
        {
            get { return tChart1; }
        }

        [Browsable(true)]
        public IList<XYChartSeries> Series
        {
            get { return seriesList; }
        }

        [Browsable(true), Category("Axes")]
        public ChartAxis XAxis
        {
            get { return xAxis; }
        }

        [Browsable(true), Category("Axes")]
        public ChartAxis YAxis
        {
            get { return yAxis; }
        }

        private ChartToolBase currentTool;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [DefaultValue("pointer")]
        public string CurrentTool
        {
            get { return currentTool.ToolName; }
            set
            {
                ChartToolBase oldTool = currentTool;
                ChartToolBase newTool = toolFactory.GetTool(value);
                if (oldTool != null)
                    oldTool.PerformActionEndUsing();
                currentTool = newTool;
                currentTool.PerformActionStartUsing();

                OnCurrentToolChanged(oldTool == null ? string.Empty : oldTool.ToolName, newTool.ToolName);
            }
        }

        [Browsable(true), Category("Appearance")]
        public new Color BackColor
        {
            get { return Chart.Chart.Panel.Brush.Color; }
            set { Chart.Chart.Panel.Brush.Color = value; }
        }

        [Browsable(true), Category("Appearance")]
        public ChartTitle Title
        {
            get { return title; }
        }

        [Browsable(true), Category("Appearance")]
        //[TypeConverter(typeof(BooleanTypeConverter))]
        public bool ShowIntercept
        {
            get { return showIntercept; }
            set
            {
                if (value != showIntercept)
                {
                    showIntercept = value;
                    foreach (LineIntersectPoint p in intersectPoints)
                    {
                        p.Visible = value;
                    }
                }
            }
        }

        [Browsable(true), Category("Appearance")]
        //[TypeConverter(typeof(BooleanTypeConverter))]
        public bool ShowInterceptDepth
        {
            get { return showInterceptDepth; }
            set
            {
                if (showInterceptDepth != value)
                {
                    showInterceptDepth = value;
                    foreach (LineIntersectPoint p in intersectPoints)
                    {
                        p.ShowDepthLabel = value;
                    }
                }

            }
        }

        public UltraToolbarsManager UltraToolbarsManager
        {
            get { return ultraToolbarsManager; }
            set { ultraToolbarsManager = value; }
        }

        public ChartLabel Label
        {
            get { return chartLabel; }
            set { chartLabel = value; }
        }

        public ChartLabel Legend
        {
            get { return chartLegend; }
            set { chartLegend = value; }
        }

        //YFC 20140414
        public ChartLabel Zones
        {
            get { return chartZones; }
            set { chartZones = value; }
        }

        [Browsable(false)]
        public virtual ChartLineCollection ChartLines
        {
            get { return chartLines; }
            protected set { chartLines = value; }
        }

        [Browsable(false)]
        public virtual ChartTextCollection ChartTexts
        {
            get { return chartText; }
            protected set { chartText = value; }
        }

        [Browsable(false)]
        public virtual HorizontalLineCollection HorizontalLines
        {
            get { return horizontalLines; }
            protected set { horizontalLines = value; }
        }

        /// <summary>
        /// Indicate whether chart has been changed or not
        /// </summary>
        [Browsable(false)]
        public bool IsDirty
        {
            get { return isDirty; }
            protected set
            {
                if (isDirty != value)
                {
                    if (!isLoading)
                    {
                        isDirty = value;
                        if (IsDirtyChanged != null)
                            IsDirtyChanged(this, new EventArgs());
                    }
                }
            }
        }

        private bool showDefaultContextMenu;
        public void SetDefaultContextMenuVisibility(bool val)
        {
            showDefaultContextMenu = val;
            ultraToolbarsManager.Tools[ToolKeyChartProperties].SharedProps.Visible = val;
            ultraToolbarsManager.Tools[ToolKeyCopyChartToClipboard].SharedProps.Visible = val;
            ultraToolbarsManager.Tools[ToolKeyCopyScalableChartToClipboard].SharedProps.Visible = val;
        }

        #endregion

        #region Series related public methods

        public XYChartSeries AddSeries(string key)
        {
            XYChartSeries series = new XYChartSeries(this);
            series.HorizAxis = HorizontalAxis.Bottom;
            series.VertAxis = VerticalAxis.Left;
            series.ColorEach = true;
            series.Key = key;

            seriesList.Add(series);

            OnSeriesCreated(series);
            return series;
        }


        public XYChartSeries AddSeries(string key, string title)
        {
            XYChartSeries series = AddSeries(key);
            series.Title = title;
            return series;
        }

        public XYChartSeries AddSeries(string key, string title, Color color)
        {
            XYChartSeries series = AddSeries(key, title);
            series.Color = color;
            series.Pointer.Color = color;
            series.Pointer.Brush.Color = color;
            series.Pointer.Pen.Color = color;
            return series;
        }

        public virtual void RemoveSeries(XYChartSeries s)
        {
            if (s != null)
            {
                OnSeriesRemoving(s);
                seriesList.Remove(s);
                s.Clear();
                Chart.Series.Remove(s);
            }
        }

        #endregion

        #region Public utilities

        public void CopyEMFToClipboard()
        {
            if (CopyEMFToClipBoardMenuItemClicked != null)
                CopyEMFToClipBoardMenuItemClicked(this, new EventArgs());
        }

        public void CopyBitmapToClipboard()
        {
            if (CopyBitmapToClipBoardMenuItemClicked != null)
                CopyBitmapToClipBoardMenuItemClicked(this, new EventArgs());
        }

        public void PrintPreview()
        {
            Chart.Printer.Preview();
        }

        public void Print()
        {
            Chart.Printer.Print();
        }

        public void PrintSelection(Rectangle r)
        {
            Chart.Printer.Print(r);
        }

        public void ClearAll()
        {
            ChartTexts.Clear();
            ChartLines.Clear();

            ClearAllSeries();
        }

        /// <summary>
        /// Clear all series from chart.
        /// </summary>
        public void ClearAllSeries()
        {
            for (int i = Series.Count - 1; i >= 0; i--)
            {
                if (Series[i] != null)
                {
                    RemoveSeries(Series[i]);
                }
            }
        }

        /// <summary>
        /// Convert a screen point to chart coordinate.
        /// </summary>
        public PointDouble GetChartCoordinate(Point screenCoordinate)
        {
            double x = XAxis.CalcPosPoint(screenCoordinate.X);
            double y = YAxis.CalcPosPoint(screenCoordinate.Y);
            PointDouble chartPoint = new PointDouble(x, y);
            return chartPoint;
        }

        /// <summary>
        /// Convert a coordinate to screen point.
        /// </summary>
        public Point GetScreenCoordinate(PointDouble chartCoordinate)
        {
            int x = XAxis.CalcXPosValue(chartCoordinate.X);
            int y = YAxis.CalcYPosValue(chartCoordinate.Y);
            Point screenPoint = new Point(x, y);
            return screenPoint;
        }

        /// <summary>
        /// Manually calculated coordinate because of bug in XAxis.CalcXPosValue and YAxis.CalcYPosValue
        /// </summary>
        /// <param name="chartCoordinate"></param>
        /// <returns></returns>
        public Point GetScreenCoordinate2(PointDouble chartCoordinate)
        {
            // Get drawing width
            int width = Chart.Width - Chart.Axes.Left.Position - Chart.Axes.Left.MaximumOffset;
            int height = Chart.Height - Chart.Axes.Bottom.Position - Chart.Axes.Bottom.MaximumOffset;
            int x = (int)(chartCoordinate.X * width / (Chart.Axes.Bottom.Maximum - Chart.Axes.Bottom.Minimum)) + Chart.Axes.Left.Position;
            int y = (int)(chartCoordinate.Y * height / (Chart.Axes.Left.Maximum - Chart.Axes.Left.Minimum)) + Chart.Axes.Bottom.MaximumOffset;
            Point pos = new Point(x, y);
            return pos;
        }

        public double MinXValue()
        {
            return Chart.Chart.MinXValue(Chart.Axes.Bottom);
        }

        public double MaxXValue()
        {
            return Chart.Chart.MaxXValue(Chart.Axes.Bottom);
        }

        public double MinYValue()
        {
            return Chart.Chart.MinYValue(Chart.Axes.Left);
        }

        public double MaxYValue()
        {
            return Chart.Chart.MaxYValue(Chart.Axes.Left);
        }

        /// <summary>
        /// Draw a horizontal line from a point to Y Axis.
        /// </summary>
        /// <param name="point"></param>
        public void DrawCoordinateLines(PointDouble point)
        {
            // Only draw in chart area
            if (point.Y > YAxis.Maximum || point.Y < YAxis.Minimum)
            {
                return;
            }

            // Convert point to screen coordinate and calculate center of the coordinate
            Point clientPoint = GetScreenCoordinate(point);
            PointDouble center = new PointDouble(XAxis.Minimum, YAxis.Minimum);
            Point clientCenter = GetScreenCoordinate(center);

            // Get reference to graphic
            Graphics3D g = Chart.Graphics3D;

            // Draw hint line 
            if (point.X > XAxis.Minimum)
            {
                g.Pen.Color = Color.Green;
                g.Pen.Style = System.Drawing.Drawing2D.DashStyle.Solid;
                g.Line(clientCenter.X, clientPoint.Y, clientPoint.X, clientPoint.Y);
            }

            // Show depth hint                        
            string depth = point.Y.ToString("#,#");

            int textWidth = (int)g.TextWidth(depth);
            int textHeight = (int)g.TextHeight(depth);
            Point position = new Point(clientCenter.X - textWidth - 10, clientPoint.Y - textHeight / 2);
            ChartFont font = createChartFont(true, 8, Color.White);
            drawText(font, position, depth, Color.Green);

        }

        public bool CanBeSeen(PointDouble p)
        {
            return (p.X >= XAxis.Minimum && p.X <= XAxis.Maximum) && (p.Y >= YAxis.Minimum && p.Y <= YAxis.Maximum);
        }

        public override string ToString()
        {
            return title.Text;
        }

        /// <summary>
        /// selective zoom: zoom in the chart area in rectangle
        /// </summary>
        /// <param name="rect"></param>
        public void ZoomIn(Rectangle rect)
        {
            if (rect.Width == 0 && rect.Height == 0)
            {
                return;
            }

            OnZooming(rect);

            Chart.Zoom.Animated = false;
            Chart.Zoom.ZoomRect(rect);

            //double yMin = yAxis.CalcPosPoint(rect.Bottom);
            //double yMax = yAxis.CalcPosPoint(rect.Top);

            //double xMax = xAxis.CalcPosPoint(rect.Right);
            //double xMin = xAxis.CalcPosPoint(rect.Left);

            //yAxis.Minimum = yMin;
            //yAxis.Maximum = yMax;
            //xAxis.Minimum = xMin;
            //xAxis.Maximum = xMax;

            OnZoomed(rect);
        }

        public void ZoomPercent(double percentZoom)
        {
            OnZooming(Rectangle.Empty);

            //Chart.Zoom.ZoomPercent(percentZoom);

            double xMiddle = (xAxis.Maximum + xAxis.Minimum) / 2;
            double yMiddle = (yAxis.Maximum + yAxis.Minimum) / 2;

            xAxis.Minimum = (xAxis.Minimum - xMiddle) * percentZoom + xMiddle;
            xAxis.Maximum = (xAxis.Maximum - xMiddle) * percentZoom + xMiddle;

            yAxis.Minimum = (yAxis.Minimum - yMiddle) * percentZoom + yMiddle;
            yAxis.Maximum = (yAxis.Maximum - yMiddle) * percentZoom + yMiddle;

            OnZoomed(Rectangle.Empty);
        }


        //ARS-20111119a
        //ARS-20120718
        public void ZoomRestore()
        {
            Chart.Zoom.Undo();

            Chart.Focus();

            if (RestoreView != null)
            {
                RestoreView(this);
            }
        }

        //ARS-20111119a
        //delta value is based on mouse scroll delta amount
        //default delta amount is 120
        //if delta is negative it means Zoom In
        //if delta is positive it means Zoom Out
        private const double zoomDeltaDefault = 120;
        //zoomOutLimit is to avoid user to zoom chart to very2 small
        private const double zoomOutLimit = 100000;

        //ARS-20111119a
        private void zoom(double delta)
        {
            
            //--this code below is moved from ZoomInTool class, because now this function will be used by ZoomOutTool class too
            double zoomRate = 0.01;
            double zoomDelta = delta;   // 120;

            double percentage = Math.Abs(zoomDelta) * zoomRate;

            if (zoomDelta < 0)
                percentage = 1 / percentage;

            //ARS-Task40    - Zoom in
            double newPercentage = 0;

            if ((percentage * this.YAxis.Maximum) > zoomOutLimit)
            {
                newPercentage = zoomOutLimit / this.YAxis.Maximum;
                percentage = newPercentage;
            }
            //end of ARS-Task40

            this.ZoomPercent(percentage);
        }

        //ARS-20111119a
        public void ZoomIn()
        {
            this.zoom(-1 * zoomDeltaDefault);
        }

        public void ZoomOut() 
        {
            //ARS-20111119a
            this.zoom(zoomDeltaDefault);
                    

            ////ARS-20111119a
            ////--remarked 
            //Chart.Zoom.Undo();
            //Chart.Focus();

            //if (RestoreView != null)
            //{
            //    RestoreView(this);
            //}
            ////--end of remarked

        }

        ////=============================================================================================
        ////YFC 20140309
        ////=============================================================================================
        ///// <summary>
        ///// Save Tool Object from the chart.
        ///// There will be no save confirmation dialog if paramater 'isConfirmed' equal to true
        ///// </summary>
        ///// <param name="item"></param>
        ///// <param name="isConfirmed"></param>
        //public void SaveToolObject(IXYChartComponent item, bool isConfirmed)
        //{
        //    if (isConfirmed)
        //    {
        //        MessageBox.Show("Save Gradient");
        //    }
        //}
        ////=============================================================================================

        /// <summary>
        /// Delete Tool Object from the chart.
        /// There will be no delete confirmation dialog if paramater 'isConfirmed' equal to true
        /// </summary>
        /// <param name="item"></param>
        /// <param name="isConfirmed"></param>
        public void DeleteToolObject(IXYChartComponent item, bool isConfirmed)
        {
            if (isConfirmed || confirmDelete(item))
            {
                ChartLine chartLine = item as ChartLine;
                if (chartLine != null)
                {
                    chartLine.Delete();
                    return;
                }

                ChartText chartText = item as ChartText;
                if (chartText != null)
                {
                    chartText.Delete();
                    return;
                }

                ChartHorizontalLine chartHorizontalLine = item as ChartHorizontalLine;
                if (chartHorizontalLine != null)
                {
                    chartHorizontalLine.Delete();
                }
            }
        }

        /// <summary>
        /// Delete Tool Object from the chart
        /// </summary>
        /// <param name="item"></param>
        public void DeleteToolObject(IXYChartComponent item)
        {
            DeleteToolObject(item, false);
        }


        ////=======================================================
        ////Add YFC 20140309
        ////=======================================================
        ///// <summary>
        ///// Save Tool Object from the chart
        ///// </summary>
        ///// <param name="item"></param>
        //public void SaveToolObject(IXYChartComponent item)
        //{
        //    SaveToolObject(item, false);
        //}
        ////=======================================================

        private DrawLine horizontalLineTool;
        internal protected DrawLine HorizontalTool
        {
            get { return horizontalLineTool; }
        }

        public void Centralize(PointDouble point)
        {
            Centralize(point.X, point.Y);
        }

        public void Centralize(double x, double y)
        {
            double xOffset = x - ((XAxis.Maximum + XAxis.Minimum) / 2);
            double yOffset = y - ((YAxis.Maximum + YAxis.Minimum) / 2);

            XAxis.Scroll(xOffset, false);
            YAxis.Scroll(yOffset, false);
        }

        public void Locate(ChartLine line)
        {
            //Centralize(line.GetCenterPoint());

            double xMin = line.StartPos.X < line.EndPos.X ? line.StartPos.X : line.EndPos.X;
            double xMax = line.StartPos.X < line.EndPos.X ? line.EndPos.X : line.StartPos.X;
            XAxis.AdjustMaxMin(xMax, xMin);

            double yMin = line.StartPos.Y < line.EndPos.Y ? line.StartPos.Y : line.EndPos.Y;
            double yMax = line.StartPos.Y < line.EndPos.Y ? line.EndPos.Y : line.StartPos.Y;
            YAxis.AdjustMaxMin(yMax, yMin);
        }

        public void Locate(ChartText chartText)
        {
            Centralize(chartText.Left, chartText.Top);
        }

        public void Locate(ChartHorizontalLine horizontalLine)
        {
            XAxis.AdjustMaxMin(horizontalLine.X1, horizontalLine.X2);
            YAxis.AdjustMaxMin(horizontalLine.Depth, horizontalLine.Depth);
        }

        public void Locate(XYChartSeries series)
        {
            XAxis.AdjustMaxMin(series.MaxXValue(), series.MinXValue());
            YAxis.AdjustMaxMin(series.MaxYValue(), series.MinYValue());
        }

        #endregion

        #region Steema's TeeChart event handler

        private void tChart1_MouseDown(object sender, MouseEventArgs e)
        {
            currentTool.PerformActionChartMouseDown(e);

            //ARS-Task10, force to execute this function for gradient contextmenu in mobilityView
            if (this.GetType().ToString().ToLower().Contains(("DepthChart").ToLower()))
                ultraToolbarsManager_BeforeToolDropdown(sender, null);  
            //end of ARS-Task10
        }

        /// <summary>
        /// Update mouse position if left button pressed so MouseUp event can use it to draw selection rectangle.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tChart1_MouseMove(object sender, MouseEventArgs e)
        {
            currentTool.PerformActionChartMouseMove(e);
        }

        /// <summary>
        /// Perform action based on selection or show context menu if left button is clicked.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tChart1_MouseUp(object sender, MouseEventArgs e)
        {
            currentTool.PerformActionChartMouseUp(e);
        }

        protected bool refreshTextAndCalloutPosition;

        private void tChart1_AfterDraw(object sender, Graphics3D g)
        {
            currentTool.PerformActionChartAfterDraw(g);

            if (DesignMode)
                return;

            if (refreshTextAndCalloutPosition)
            {
                refreshTextAndCalloutPosition = false;
            }

            if (this.AfterDraw != null)
                this.AfterDraw(this, g);

            if (isLoading) isLoading = false;
        }

        bool isDbClick;//Workaround to fix accidental Double Click bug

        protected virtual void Chart_ClickBackground(object sender, MouseEventArgs e)
        {
            //broadcast double click event
            if (e.Clicks == 2 && CurrentTool == "pointer" && e.Button == MouseButtons.Left)
            {
                isDbClick = !isDbClick;

                if (!isDbClick)
                    return;

                if (DoubleClickedBackground != null)
                    DoubleClickedBackground(this, e);
            }

            //broadcast click event
            if (ClickedBackground != null)
                ClickedBackground(this, e);
        }

        private void tChart1_ClickSeries(object sender, Series s, int valueIndex, MouseEventArgs e)
        {
            if (ClickedSeries != null)
                ClickedSeries(this, s, valueIndex, e);
        }

        #endregion

        #region UltraToolbar event handler

        private void ultraToolbarsManager_ToolClick(object sender, ToolClickEventArgs e)
        {
            if (e.Tool.Key == ToolKeyCopyChartToClipboard)
                CopyBitmapToClipboard();
            else if (e.Tool.Key == ToolKeyCopyScalableChartToClipboard)
                CopyEMFToClipboard();
            else if (e.Tool.Key == ToolKeyChartProperties)
                ShowPropertiesDialog();

        }


        private ToolBase[] toolContextMenuItems;

        /// <summary>
        /// Perform some preprocessing before showing context menu.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ultraToolbarsManager_BeforeToolDropdown(object sender, BeforeToolDropdownEventArgs e)
        {
            // remove the tool menu items created by previous chart tool
            removeToolMenuItems();

            // add the context menu items of chart tool
            toolContextMenuItems = currentTool.GetContextMenuItems();
            ultraToolbarsManager.Tools.AddRange(toolContextMenuItems);
            PopupMenuTool contextMenu = getContextMenu();

            for (int i = toolContextMenuItems.Length - 1; i >= 0; i--)
            {
                contextMenu.Tools.InsertTool(0, toolContextMenuItems[i].Key);
            }

            //added by wahyu 
            try
            {
                //ARS-Task10
                if (showDefaultContextMenu)
                {
                    //if (contextMenu.Tools.Contains(contextMenu.Tools["chart_label_properties"]))
                    if (contextMenu.Tools.Exists("chart_label_properties"))
                        contextMenu.Tools["Chart Properties"].SharedProps.Enabled = false;
                    else
                        contextMenu.Tools["Chart Properties"].SharedProps.Enabled = true;

                    ultraToolbarsManager.SetContextMenuUltra(this, ToolKeyChartContextMenu);

                }
                else if (contextMenu != null && contextMenu.CaptionResolved.Length > 0)
                {
                    ultraToolbarsManager.SetContextMenuUltra(this, contextMenu.CaptionResolved);    //this
                }
                else if (toolContextMenuItems.Length == 0)
                    ultraToolbarsManager.SetContextMenuUltra(this, null);
                else
                    ultraToolbarsManager.SetContextMenuUltra(this, ToolKeyChartContextMenu);

            }
            catch { }   // no chart_label_properties

            if (contextMenu != null)
            {
                contextMenu.SharedProps.Visible = contextMenu.Tools.Count != 0;
            }
        }

        /// <summary>
        /// remove the context menu items return from the current tool
        /// </summary>
        private void removeToolMenuItems()
        {
            if (toolContextMenuItems == null)
                return;

            PopupMenuTool contextMenu = getContextMenu();
            foreach (ToolBase usedContextMenu in toolContextMenuItems)
            {
                contextMenu.Tools.Remove(usedContextMenu);
                ultraToolbarsManager.Tools.Remove(usedContextMenu);
            }
        }

        private PopupMenuTool getContextMenu()
        {
            //return (PopupMenuTool)ultraToolbarsManager.Tools[ToolKeyChartContextMenu];
            return (PopupMenuTool)ultraToolbarsManager.Tools[0];
        }

        public PopupMenuTool GetContextMenu()
        {
            return (PopupMenuTool)ultraToolbarsManager.Tools[ToolKeyChartContextMenu];
        }

        private static bool confirmDelete(IXYChartComponent item)
        {
            string msg = "Delete {0}?";

            if (item is ChartText)
            {
                msg = string.Format(msg, "Text \"" + ((ChartText)item).Text + "\"");
            }
            else if (item is ChartLine)
            {
                msg = string.Format(msg, "Gradient \"" + item + "\"");
            }
            else
            {
                msg = string.Format(msg, item.DisplayName);
            }

            if (MessageBox.Show(msg, "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            {
                return false;
            }

            return true;
        }

        #endregion

        #region Chart item event handler

        private void ChartItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //ARS-20120121
            XYChartSeriesPoint point = sender as XYChartSeriesPoint;
            if (point != null)
            {
                if (e.PropertyName == "Shape")
                {
                    //TODO:
                    //how to change shape individually??
                }
                return;
            }
            //end of PropertyChanged 

            if (e.PropertyName != "AnchorPoint")
            {
                IsDirty = true;

            }

            //ARS-Task11 Cek lagi disini
            if (e.PropertyName == "Color")
            {
                string chartName = this.GetType().Name;
                OnPropertyChanged(e.PropertyName);
            }
        }

        #endregion

        #region ISelectionService Members

        public event EventHandler SelectionChanged;
        public event EventHandler SelectionChanging;
        private readonly ArrayList selectedComponents;
        private object primarySelection;

        //Gets a value indicating whether the specified component is currently selected.
        public bool GetComponentSelected(object component)
        {
            //if (component is ISelectable)
            //{
            //    return ((ISelectable)component).Selected;
            //}
            //return false;
            return selectedComponents.Contains(component);
        }

        
        public ICollection GetSelectingComponents()
        {
            //return only the newest selected only
            return selectingComponents;
        }

        public ICollection GetSelectedComponents()
        {
            return selectedComponents;
        }

        [Browsable(false)]
        public object PrimarySelection
        {
            get
            {
                if (primarySelection == null)
                    primarySelection = this;

                return primarySelection;
            }
        }

        [Browsable(false)]
        public int SelectionCount
        {
            get { return selectedComponents.Count; }
        }

        public void SetSelectedComponents(ICollection components, object sender)
        {
            SetSelectedComponents(components, SelectionTypes.Auto, sender);
        }

        public void SetSelectedComponents(ICollection components)
        {
            SetSelectedComponents(components, SelectionTypes.Auto, null);
        }

        public void SetSelectedComponents(ICollection components, SelectionTypes selectionType, object sender)
        {
            
            if (recursionCount == 0)
            {
                //ARS-Save 
                selectingComponents.Clear();
                selectingComponents.AddRange(components);
            }

            recursionCount++;
            if (recursionCount == 1)
                OnSelectionChanging();

            setSelectedComponents(components, selectionType, sender);

            if (recursionCount == 1)   
                OnSelectionChanged();           //--- listened by PressureChart_SelectionChanged, MobilityViewPresenter

            recursionCount--;
            
        }

        private int recursionCount = 0;
        public void SetSelectedComponents(ICollection components, SelectionTypes selectionType) //original function
        {
            SetSelectedComponents(components, selectionType, null);
        }

        private void setSelectedComponents(ICollection components, SelectionTypes selectionType)
        {
            setSelectedComponents(components, selectionType, null);
        }

        private void setSelectedComponents(ICollection components, SelectionTypes selectionType, object sender)
        {

            switch (selectionType)
            {
                case SelectionTypes.Add:
                    foreach (object comp in components)
                    {
                        if (selectedComponents.Contains(comp))
                        {
                            continue;
                        }

                        IXYChartComponent chart = comp as IXYChartComponent;
                        if (chart != null)
                        {
                            chart.Selected = true;
                        }

                        // XYChartSeriesPoint does not implement ISelectable??????
                        XYChartSeriesPoint seriesPoint = comp as XYChartSeriesPoint;
                        if (seriesPoint != null)
                        {
                            if (!seriesPoint.Series.Visible)
                                continue;

                            seriesPoint.Selected = true;
                            //addSelectedComponentId(seriesPoint.DataKey); //ARS
                        }

                        selectedComponents.Add(comp);
                    }

                    if (primarySelection == null)
                    {
                        setPrimarySelectionFromFirstElementOfCollection(components);
                    }
                    break;
                case SelectionTypes.Auto:
                    //Obsolete. Identifies the valid selection types as Normal, Replace, MouseDown, MouseUp, or Click
                    //Sorry, everything commented: Normal, MouseDown, MouseUp, Click are obsolete. Replace already handled elsewhere.
                    //So this case is no longer possible?
                    //case SelectionTypes.Valid:
                    Keys keys = ModifierKeys;
                    if (keys == Keys.Control || keys == Keys.ControlKey)
                        setSelectedComponents(components, SelectionTypes.Toggle, sender);
                    else
                        setSelectedComponents(components, SelectionTypes.Replace);
                    break;
                //No longer supported. Deprecated
                //case SelectionTypes.MouseDown:
                //No longer supported. Deprecated
                //case SelectionTypes.MouseUp:
                case SelectionTypes.Primary:
                    if (components.Count > 0)
                        setPrimarySelectionFromFirstElementOfCollection(components);

                    setSelectedComponents(components, SelectionTypes.Add);
                    break;

                case SelectionTypes.Remove:
                    foreach (object comp in components)
                    {
                        if (!selectedComponents.Contains(comp))
                        {
                            continue;
                        }
                        selectedComponents.Remove(comp);

                        IXYChartComponent chartComp = comp as IXYChartComponent;
                        if (chartComp != null)
                        {
                            chartComp.Selected = false;
                            if (primarySelection == chartComp)
                            {
                                primarySelection = null;
                            }
                        }

                        XYChartSeriesPoint point = comp as XYChartSeriesPoint;
                        if (point != null)
                        {
                            point.Selected = false;
                            //removeSelectedComponentId(point.DataKey); //ARS
                        }
                    }
                    break;
                case SelectionTypes.Replace:
                    setPrimarySelectionFromFirstElementOfCollection(components);

                    //could not remove itself, create a new collection instance from the selectedComponents
                    setSelectedComponents(new ArrayList(selectedComponents), SelectionTypes.Remove);
                    setSelectedComponents(components, SelectionTypes.Add);

                    break;
                case SelectionTypes.Toggle:
                    foreach (object comp in components)
                    {
                        IXYChartComponent chartComp = comp as IXYChartComponent;
                        if (chartComp != null)
                        {
                            if (chartComp.Selected)
                            {
                                setSelectedComponents(new object[] { chartComp }, SelectionTypes.Remove);
                            }
                            else
                            {
                                setSelectedComponents(new object[] { chartComp }, SelectionTypes.Add);
                                primarySelection = comp;
                            }
                            continue;
                        }

                        XYChartSeriesPoint point = comp as XYChartSeriesPoint;
                        if (point != null)
                        {
                            ////ARS- original code - remarked
                            if (point.Selected)
                            {
                                setSelectedComponents(new object[] { point }, SelectionTypes.Remove);
                            }
                            else
                            {
                                setSelectedComponents(new object[] { point }, SelectionTypes.Add);
                            }

                        }
                    }
                    break;
                default:
                    break;
            }

        }

        private void setPrimarySelectionFromFirstElementOfCollection(ICollection collection)
        {
            if (collection.Count > 0)
            {
                // set the primary selection to the first item of the collection
                IEnumerator enumerator = collection.GetEnumerator();
                enumerator.MoveNext();

                //XYChartSeriesPoint can not become the primary selected object
                if (!(enumerator.Current is XYChartSeriesPoint))
                    primarySelection = enumerator.Current;
            }
            else
                primarySelection = null;
        }

        #endregion

        #region Utility

        /// <summary>
        /// Get collection of selected points from all series.
        /// </summary>
        /// <returns></returns>
        protected internal IList<XYChartSeriesPoint> GetSelectedPoints()
        {
            // Define collection to hold points
            IList<XYChartSeriesPoint> points = new List<XYChartSeriesPoint>();

            // Populate collection with selected points
            for (int i = 0; i < seriesList.Count; i++)
            {
                XYChartSeries s = seriesList[i];
                for (int j = 0; j < s.Count; j++)
                {
                    if (s[j] != null && !s[j].IsDisposed)
                    {
                        if (s[j].Selected)
                        {
                            points.Add(s[j]);
                        }
                    }
                }
            }

            return points;
        }

        /// <summary>
        /// Populate chart tool collection
        /// </summary>
        private void populateChartTools()
        {
            ChartLineTool dl = createChartLineTool();

            horizontalLineTool = new DrawLine(tChart1.Chart);

            // we don't use the drawLine tool to select or draw 
            // the line 
            horizontalLineTool.EnableDraw = false;
            horizontalLineTool.EnableSelect = false;

            Chart.Tools.Add(dl);
            Chart.Tools.Add(horizontalLineTool);
        }

        internal protected ChartLineTool GetChartLineTool()
        {
            ChartLineTool dl = (ChartLineTool)getTool(typeof(ChartLineTool));
            dl.Active = true; // Ensure it is active
            return dl;
        }

        private ChartLineTool createChartLineTool()
        {
            ChartLineTool tool = new ChartLineTool(this);

            tool.EnableDraw = false;
            tool.EnableSelect = false;
            tool.Active = true;
            return tool;
        }

        /// <summary>
        /// Get tool of certain type.
        /// </summary>
        /// <param name="toolType"></param>
        /// <returns></returns>
        private Tool getTool(Type toolType)
        {
            foreach (Tool t in Chart.Tools)
            {
                if (t.GetType() == toolType)
                {
                    return t;
                }
            }
            return null;
        }

        /// <summary>
        /// Register to PropertyChanged event of the object
        /// </summary>
        /// <remarks>Only use this method for object that implement INotifyPropertyChanged</remarks>
        /// <param name="obj"></param>
        protected void RegisterChartItemPropertyChangedEvent(Object obj)
        {
            INotifyPropertyChanged control = obj as INotifyPropertyChanged;

            if (control != null)
            {
                control.PropertyChanged += ChartItem_PropertyChanged;
                IsDirty = true;
            }
        }

        /// <summary>
        /// Unregister to PropertyChanged event of the object
        /// </summary>
        /// <remarks>Only use this method for object that implement INotifyPropertyChanged</remarks>
        /// <param name="obj"></param>
        protected void UnregisterChartItemPropertyChangedEvent(Object obj)
        {
            INotifyPropertyChanged control = obj as INotifyPropertyChanged;

            if (control != null)
            {
                control.PropertyChanged -= ChartItem_PropertyChanged;
                IsDirty = true;
            }
        }



        #endregion

        #region Graphics utility

        internal ChartFont createChartFont(bool bold, int size, Color color)
        {
            ChartFont font = new ChartFont(Chart.Chart);
            font.Name = "Arial";
            font.Bold = bold;
            font.Size = size;
            font.Color = color;
            return font;
        }

        internal ChartFont createChartFont(bool bold, bool italic, bool underline, bool strikeout, int size, Color color)
        {
            ChartFont font = createChartFont(bold, size, color);
            font.Italic = italic;
            font.Underline = underline;
            font.Strikeout = strikeout;
            return font;
        }

        private void drawText(ChartFont font, Point position, string text, Color backColor)
        {
            Graphics3D g = Chart.Graphics3D;
            g.Font.Bold = font.Bold;
            g.Font.Size = font.Size;
            ChartBrush brush = new ChartBrush(Chart.Chart, backColor);
            brush.Transparency = backColor == Color.Transparent ? 100 : 0;
            int textWidth = (int)g.TextWidth(text);
            int textHeight = (int)g.TextHeight(text);
            Rectangle rect = new Rectangle(position.X, position.Y, textWidth, textHeight);
            g.Rectangle(brush.DrawingBrush, rect);
            g.TextOut(font, position.X, position.Y, text);
        }

        #endregion

        #region Event broadcasters

        protected void OnZooming(Rectangle rect)
        {
            RectangleF zoomedRect = new RectangleF();
            zoomedRect.Location = new PointF((float)XAxis.Minimum, (float)YAxis.Minimum);
            zoomedRect.Width = (float)XAxis.Maximum - zoomedRect.Location.X;
            zoomedRect.Height = (float)YAxis.Maximum - zoomedRect.Location.Y;

            zoomedRects.Add(zoomedRect);

            if (Zooming != null)
            {
                Zooming(this, rect);
            }
        }

        protected void OnZoomed(Rectangle rect)
        {

            if (Zoomed != null)
            {
                Zoomed(this, rect);
            }
        }

        protected void OnCurrentToolChanged(string oldTool, string newTool)
        {
            if (CurrentToolChanged != null)
            {
                CurrentToolChanged(this, oldTool, newTool);
            }
        }

        protected void OnSeriesCreated(XYChartSeries series)
        {
            if (SeriesCreated != null)
            {
                RegisterChartItemPropertyChangedEvent(series);
                SeriesCreated(this, series);
            }
        }

        protected void OnSeriesRemoving(XYChartSeries series)
        {
            if (SeriesRemoving != null)
            {
                UnregisterChartItemPropertyChangedEvent(series);
                SeriesRemoving(this, series);
            }
        }

        //ARS-20120418  //ARS-20120424
        //internal protected void OnSeriesPropertyChanged(object sender, string propertyName)
        //{
        //    if (SeriesPropertyChanged != null)
        //    {
        //        SeriesPropertyChanged(sender, new PropertyChangedEventArgs(propertyName));
        //    }
        //}

        protected void OnSelectionChanged()
        {
            if (SelectionChanged != null)
            {
                SelectionChanged(this, new EventArgs());
            }
        }

        protected virtual void OnSelectionChanging()
        {
            if (SelectionChanging != null)
                SelectionChanging(this, new EventArgs());
        }

        protected void OnPropertyChanged(string propertyName)
        {

            if (propertyName == "Color")
            {
                ;
                //XYChartSeries series = (XYChartSeries)this.primarySelection;  //ARS??
                
            }

            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }

        }

        protected void OnScaleRatioChanged()
        {
            if (ScaleRatioChanged != null)
                ScaleRatioChanged(this, new EventArgs());
        }


        protected void OnChartControlAdded(object newChartControl)
        {
            if (ChartControlAdded != null)
            {
                RegisterChartItemPropertyChangedEvent(newChartControl);
                ChartControlAdded(this, newChartControl);
            }
        }

        protected void OnChartControlRemoving(object removedChartControl)
        {
            if (ChartControlRemoving != null)
            {
                UnregisterChartItemPropertyChangedEvent(removedChartControl);
                ChartControlRemoving(this, removedChartControl);
            }
        }

        #endregion

        #region ICustomTypeDescriptor Members

        public AttributeCollection GetAttributes()
        {
            return TypeDescriptor.GetAttributes(this, true);
        }

        public string GetClassName()
        {
            return TypeDescriptor.GetClassName(this, true);
        }

        public string GetComponentName()
        {
            return TypeDescriptor.GetComponentName(this, true);
        }

        public TypeConverter GetConverter()
        {
            return TypeDescriptor.GetConverter(this, true);
        }

        public EventDescriptor GetDefaultEvent()
        {
            return TypeDescriptor.GetDefaultEvent(this, true);
        }

        public PropertyDescriptor GetDefaultProperty()
        {
            return TypeDescriptor.GetDefaultProperty(this, true);
        }

        public object GetEditor(Type editorBaseType)
        {
            return TypeDescriptor.GetEditor(this, editorBaseType, true);
        }

        public EventDescriptorCollection GetEvents(Attribute[] attributes)
        {
            return TypeDescriptor.GetEvents(this, attributes, true);
        }

        public EventDescriptorCollection GetEvents()
        {
            return TypeDescriptor.GetEvents(this, true);
        }

        public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {
            return GetProperties();
        }

        public virtual PropertyDescriptorCollection GetProperties()
        {
            if (DesignMode)
            {
                return TypeDescriptor.GetProperties(GetType());
            }

            Type t = GetType();
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Title"), "Title", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowIntercept"), "Show Intercept", "Appearance", new BooleanTypeConverter()));   //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowInterceptDepth"), "Show Intercept Depth", "Appearance", new BooleanTypeConverter()));    //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BackColor"), "Background Colour", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("XAxis"), "X-Axis", "Axes"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("YAxis"), "Y-Axis", "Axes"));
            return pdc;
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        public static void SetChartFont(ChartFont cf, Font f)
        {
            cf.Name = f.Name;
            cf.Size = (int)f.SizeInPoints;
            cf.Bold = f.Bold;
            cf.Italic = f.Italic;
            cf.Underline = f.Underline;
            cf.Strikeout = f.Strikeout;
        }

        public virtual void ShowPropertiesDialog()
        {
            ChartDialog.ShowDialog(this);
        }

        #region about scale ratio

        private void Chart_SizeChanged(object sender, EventArgs e)
        {
            // update Chart axes scale ratio
            OnScaleRatioChanged();
        }

        private void Axis_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            IsDirty = true;
            string[] interestedEvents = new string[] { "Automatic", "Maximum", "Minimum", "Inverted" };

            foreach (String ev in interestedEvents)
            {
                if (e.PropertyName == ev)
                {
                    OnScaleRatioChanged();
                    return;
                }
            }

            //ARS-Task19
            if (e.PropertyName == "Unit")
                OnSelectionChanged();
        }

        private void XYChart_Zoomed(object sender, Rectangle zoomArea)
        {
            OnScaleRatioChanged();
        }

        private void XYChart_RestoreView(object sender)
        {
            OnScaleRatioChanged();
        }

        #endregion

        #region chart keyboard shortcuts

        private void tChart1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && (PrimarySelection is ChartLine || primarySelection is ChartText || primarySelection is ChartHorizontalLine))
            {
                DeleteToolObject((IXYChartComponent)PrimarySelection);
            }
        }

        #endregion

        #region IChart Members


        private void title_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Visible")
                OnPropertyChanged("ShowTitle");
            else if (e.PropertyName == "FontSize")
                OnPropertyChanged("TitleFontSize");
            else if (e.PropertyName == "FontBold")
                OnPropertyChanged("TitleFontBold");
        }

        double RWeb6.UI.Windows.ChartWorkspace.IChart.TopMargin
        {
            get
            {
                return tChart1.Panel.MarginTop;
            }
            set
            {
                tChart1.Panel.MarginTop = value;
            }
        }

        double RWeb6.UI.Windows.ChartWorkspace.IChart.BottomMargin
        {
            get
            {
                return tChart1.Panel.MarginBottom;
            }
            set
            {
                tChart1.Panel.MarginBottom = value;
            }
        }

        double RWeb6.UI.Windows.ChartWorkspace.IChart.LeftMargin
        {
            get
            {
                return tChart1.Panel.MarginLeft;
            }
            set
            {
                tChart1.Panel.MarginLeft = value;
            }
        }

        double RWeb6.UI.Windows.ChartWorkspace.IChart.RightMargin
        {
            get
            {
                return tChart1.Panel.MarginRight;
            }
            set
            {
                tChart1.Panel.MarginRight = value;
            }
        }

        IVerticalAxis RWeb6.UI.Windows.ChartWorkspace.IChart.YAxis
        {
            get { return yAxis; }
        }

        public bool ShowTitle
        {
            get
            {
                return Title.Visible;
            }
            set
            {
                Title.Visible = value;
            }
        }

        public int TitleFontSize
        {
            get
            {
                return Title.Font.FontSize;

            }
            set
            {
                Title.Font.FontSize = value;
            }
        }

        public bool TitleFontBold
        {
            get
            {
                return Title.Font.FontBold;
            }
            set
            {
                Title.Font.FontBold = value;
            }
        }

        public int TotalCustomHorizontalAxes
        {
            get
            {
                int i = 0;

                foreach (Axis axis in Chart.Axes.Custom)
                {
                    if (axis.Horizontal)
                    {
                        i += 1;
                    }
                }

                return i;
            }
        }

        #endregion
    }
}


