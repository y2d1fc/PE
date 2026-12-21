using System;
using System.Drawing;
using System.ComponentModel;
using Steema.TeeChart.Tools;
using Steema.TeeChart.Drawing;
using Infragistics.Win.UltraWinToolbars;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a line.
    /// </summary>
    public class ChartLine : DrawLineItem, ICustomTypeDescriptor, IHasAnnotation, INotifyPropertyChanged, IXYChartComponent
    {
        #region enum
        [Flags]
        public enum DisplayAttributes : short
        {
            None = 0,
            ShowLabelText = 1,
            ShowGradient = 2,
            ShowRSquared = 4,
            ShowEquation = 8,
            //ShowOption = 16
        }

        #endregion

        #region Constants for format string

        protected const string NUMERIC_STRING_FORMAT = "0.###";
        public const int SELECTION_MARK_SIZE = 3;

        #endregion

        #region Events fires by this class

        public delegate void DragLineEventHandler(ChartLine line);
        public event DragLineEventHandler DragLine;
        public event PropertyChangedEventHandler PropertyChanged;
        public event DragLineEventHandler DraggedLine;

        #endregion

        #region Constants (Readonly)

/*
        private static readonly Color SelectedColor = Color.Red;
*/
        private static readonly Color DefaultColor = Color.Black;
        private const int DefaultWidth = 1;

        #endregion

        #region Fields
        
        private bool selected;
        protected bool visible = true;
        protected ChartLineText label;
        protected ChartLineTool lineTool;
        private bool showInLegend;

        protected bool dragging;
        //protected double? slope;
        //protected double? horizontalOffset;

        #endregion

        #region Variables

        private bool chartLineHasDefault;
        private XYChart chart;
        private bool lockGradient = false;
        private bool adjustCalloutPosition = false;

        #endregion

        #region Constructor

        internal protected ChartLine(XYChart chart)
            : base(chart.GetChartLineTool())
        {
            this.chart = chart;
            lineTool = chart.GetChartLineTool();

            // Set default attributes
            Pen.Color = DefaultColor;
            Pen.Width = DefaultWidth;

            //// Add this instance to line collection
            //lineTool.Chart.ChartLines.Add(this);

            // Hook to line's events
            createEventHandler(chart);

            CreateChartLineLabel();
            lineDisplayAttributes = DisplayAttributes.ShowGradient;
        }

        internal protected ChartLine(XYChart chart, PointDouble startPos, PointDouble endPos)
            : this(chart)
        {
            // Set this line position
            StartPos = startPos;
            EndPos = endPos;

            //no need to update them, Slope and HorizontalOffset now are calculated when needed
            //UpdateSlopeAndHorizontalOffset();

            SetChartLineDefault();
        }

        protected void SetChartLineDefault()
        {
            if (!chartLineHasDefault)
            {
                label.SetTextDefaultPosition();
                //label.SetCalloutAnchorPosition();   //ARS-Task22 (default: remarked)

                //label.Redraw();
                RefreshLabelText();

                chartLineHasDefault = true;
            }
        }

        protected virtual void CreateChartLineLabel()
        {
            // Create label
            //label = new ChartLineText(this.lineTool.Chart, this);
            label = Chart.ChartTexts.AddChartLineText(this);
        }

        #endregion

        #region Accessors

        public XYChart Chart
        {
            get { return chart; }
        }

        [Browsable(true), Category("Location")]
        public new virtual PointDouble StartPos
        {
            get { return base.StartPos; }
            set
            {
                base.StartPos = value;
                Annotation.moveAnchorPoint(GetAnnotationAnchorPos());

                //TODO: call the update annotation text method of this class
                RefreshLabelText();
                // Annotation.Redraw();

                //TODO: fire property change event for all properties ...
                // not only initialStartPos and initialEndPos
                OnPropertyChanged("StartPos");
            }
        }


        [Browsable(true), Category("Location")]
        public new virtual PointDouble EndPos
        {
            get { return base.EndPos; }
            set
            {
                base.EndPos = value;
                Annotation.moveAnchorPoint(GetAnnotationAnchorPos());

                RefreshLabelText();
                //Annotation.Redraw();

                //TODO: fire property change event for all properties ...
                // not only initialStartPos and initialEndPos
                OnPropertyChanged("EndPos");
            }
        }

        [Browsable(true), Category("Location")]
        public double StartDepth
        {
            get { return Math.Round(base.StartPos.Y, 1); }
            set
            {
                if (!LockGradient)
                {
                    double? x = CalculateX(value);
                    if (x.HasValue)
                    {
                        //base.StartPos.X = x.Value;
                        StartPos = new PointDouble(x.Value, value);
                    }

                    this.Annotation.moveAnchorPoint(this.GetAnnotationAnchorPos());

                    //TODO: don't record the slope and horizontal offset, calculate them when needed!!!
                    //TODO: remove this later
                    //no need to update them, Slope and HorizontalOffset now are calculated when needed
                    // UpdateSlopeAndHorizontalOffset();

                    //Annotation.Redraw();

                    //TODO: fire property change event for all properties ...
                    // not only initialStartPos and initialEndPos
                    //TODO: the startDepth is for display in property editor only
                    // move this property to BOChartLine and also make property grid point to BO objects no UI objects
                    OnPropertyChanged("StartDepth");
                }

            }
        }

        [Browsable(true), Category("Location")]
        public double EndDepth
        {
            get { return Math.Round(base.EndPos.Y); }
            set
            {
                if (!LockGradient)
                {
                    double? x = CalculateX(value);
                    if (x.HasValue)
                    {
                        //base.EndPos.X = x.Value;
                        EndPos = new PointDouble(x.Value, value);
                    }

                    this.Annotation.moveAnchorPoint(this.GetAnnotationAnchorPos());

                    //TODO: remove this later
                    //no need to update them, Slope and HorizontalOffset now are calculated when needed
                    //UpdateSlopeAndHorizontalOffset();

                    //Annotation.Redraw();

                    //TODO: fire property change event for all properties ...
                    // not only initialStartPos and initialEndPos
                    OnPropertyChanged("EndDepth");
                }
            }
        }

        [Browsable(true), Category("Location")]
        public double StartPressure
        {
            get { return Math.Round(base.StartPos.X, 1); }
            set
            {
                if (!LockGradient)
                {
                    double? y = CalculateY(value);

                    if (y.HasValue)
                    {
                        StartPos = new PointDouble(value, y.Value);

                        Annotation.moveAnchorPoint(GetAnnotationAnchorPos());
                        OnPropertyChanged("StartPressure");
                    }
                }
            }
        }

        [Browsable(true), Category("Location")]
        public double EndPressure
        {
            get { return Math.Round(base.EndPos.X, 1); }
            set
            {
                if (!LockGradient)
                {
                    double? y = CalculateY(value);

                    if (y.HasValue)
                    {
                        EndPos = new PointDouble(value, y.Value);

                        Annotation.moveAnchorPoint(GetAnnotationAnchorPos());
                        OnPropertyChanged("EndPressure");
                    }
                }
            }
        }

        [Browsable(true)]
        public ChartLineText Annotation
        {
            get { return label; }
        }

        [Browsable(true), Category("Appearance")]
        public Color Color
        {
            get
            {
                return Pen.Color;
            }
            set
            {
                Pen.Color = value;
            }
        }

        [Browsable(true), Category("Appearance")]
        public int Width
        {
            get { return Pen.Width; }
            set { Pen.Width = value; }
        }

        [Browsable(true), Category("Appearance")]
        public new System.Drawing.Drawing2D.DashStyle Style
        {
            get { return Pen.Style; }
            set { Pen.Style = value; }
        }

        [Browsable(true), Category("")]
        public double? Slope
        {
            get
            {
                // calculate the slope
                return StartPos.Y != EndPos.Y ? (double?) ((StartPos.X - EndPos.X)/(StartPos.Y - EndPos.Y)) : null;
            }
        }

        [Browsable(false)]
        public double? HorizontalOffset
        {
            get
            {
                double? slope = Slope;
                return slope.HasValue ? (double?) (StartPos.X - slope.Value*StartPos.Y) : null;
            }
        }

        //TODO:
        public virtual double? VerticalOffset
        {
            get
            {
                double? verticalOffset = null;
                if (HorizontalOffset.HasValue && Slope.HasValue && Slope.Value != 0)
                {
                    verticalOffset = -HorizontalOffset.Value / Slope.Value;
                }
                return verticalOffset;
            }
        }

        [Browsable(true)]
        public virtual string Equation
        {
            get
            {
                return GetEquationString(Slope, HorizontalOffset);
            }
        }

        protected string GetEquationString(double? slope, double? horizontalOffset)
        {
            string equation;
            if (slope.HasValue)
            {
                string stringSlope = slope.Value.ToString(NUMERIC_STRING_FORMAT);
                string stringOffset = (horizontalOffset.Value > 0 ? " + " : " - ") +
                    Math.Abs(horizontalOffset.Value).ToString(NUMERIC_STRING_FORMAT);
                equation = "Pressure = " + stringSlope + " x Depth " + stringOffset;
            }
            else
            {
                equation = "Depth = " + StartPos.Y.ToString(NUMERIC_STRING_FORMAT);
            }
            return equation;
        }

        [Browsable(true)]
        public bool ShowInLegend
        {
            get { return showInLegend; }
            set
            {
                showInLegend = value;
                OnPropertyChanged("ShowInLegend");
            }
        }

        [Browsable(true)]
        public bool Visible
        {
            get { return visible; }
            set
            {
                visible = value;
                setVisibility();
                OnPropertyChanged("Visible");
            }
        }

        /// <summary>
        /// Lock The Gradient. If locked it should not be possible to drag or adjust it any more
        /// </summary>
        [Browsable(true)]
        public bool LockGradient
        {
            get { return lockGradient; }
            set 
            { 
                lockGradient = value;
                OnPropertyChanged("LockGradient");
            }
        }

        [Browsable(false)]
        public bool Dragging
        {
            get { return dragging; }
            set { dragging = value; }
        }

        #endregion

        #region Public methods

        public PointDouble GetInterceptPoint(ChartLine line)
        {
            double? otherSlope = line.Slope;
            double? otherIntercept = line.HorizontalOffset;

            if (otherSlope == Slope) // Parallel lines wouldn't have intersection
            {
                return PointDouble.Empty;
            }

            // Calculate y value of the intersection
            double y = 0;
            double x = 0;
            if (Slope.HasValue && line.Slope.HasValue)
            {
                y = (HorizontalOffset.Value - otherIntercept.Value) / (otherSlope.Value - Slope.Value);

                // Calculate x value
                x = CalculateX(y).Value;
            }
            else
            {
                if (Slope.HasValue)
                {
                    y = line.StartPos.Y;
                    x = CalculateX(y).Value;
                }
                else if (line.Slope.HasValue)
                {
                    y = StartPos.Y;
                    x = line.CalculateX(y).Value;
                }
            }



            if (!(IsValueInLineHorizontalRange(x) && line.IsValueInLineHorizontalRange(x)))
            {
                return PointDouble.Empty;
            }

            PointDouble intercept = new PointDouble(x, y);
            return intercept;
        }

        /// <summary>
        /// Get coordinate of the center of this line.
        /// </summary>
        /// <returns></returns>
        public PointDouble GetCenterPoint()
        {
            double x = Math.Min(StartPos.X, EndPos.X) + Math.Abs(StartPos.X - EndPos.X) / 2;
            double y = Math.Min(StartPos.Y, EndPos.Y) + Math.Abs(StartPos.Y - EndPos.Y) / 2;
            PointDouble center = new PointDouble(x, y);
            return center;
        }

        internal protected virtual void Delete()
        {
            //if (lineTool.Selected == this)
            //{
            //    lineTool.Selected = null;
            //}
            //Annotation.Delete();
            Chart.ChartTexts.Remove(Annotation);
            removeEventHandler(lineTool);
            chart.ChartLines.Remove(this);
            try
            {
                lineTool.Lines.Remove(this);
            }
            catch { }
        }

        public bool IsValueInLineHorizontalRange(double x)
        {
            if (StartPos.X <= EndPos.X)
            {
                if (x >= StartPos.X && x <= EndPos.X)
                {
                    return true;
                }
            }
            else
            {
                if (x <= StartPos.X && x >= EndPos.X)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Calculate distance from a point to this line.
        /// </summary>
        public int CalculateScreenDistance(Point point)
        {
            //BUG:
            //TODO: BUG: lose precision narrow converting from double to int, and calling those Atan, cosine methods!!!!
            // when zoomed in 3 or more times, the problem arises
            //PointDouble chartPoint = Chart.GetChartCoordinate(p);
            //double? x = CalculateX(chartPoint.Y);

            //double distance = 0;
            //if (x.HasValue && Slope.HasValue)
            //{
            //    double diff = x.Value - chartPoint.X;
            //    double angle = Math.Atan(Slope.Value);
            //    distance = diff * Math.Cos(angle);
            //}
            //else
            //{
            //    distance = StartPos.Y - chartPoint.Y;
            //}
            // return Math.Abs((int)distance);

            //here is the new algorithm

            Point lineP1 = Chart.GetScreenCoordinate(StartPos);
            Point lineP2 = Chart.GetScreenCoordinate(EndPos);
            if (lineP1.Y == lineP2.Y)
                return Math.Abs(point.Y - lineP1.Y);

            //// A = y2 - y1 
            //// B = x1 - x2 
            //// C = x2y1 - x1y2 
            //distance = |A*x0 + B*y0 + C|/¡Ì(A^2 + B^2) 


            int a = lineP2.Y - lineP1.Y;
            int b = lineP1.X - lineP2.X;
            int c = lineP2.X * lineP1.Y - lineP1.X * lineP2.Y;

            double d = Math.Abs(a * point.X + b * point.Y + c) / Math.Sqrt(a * a + b * b);
            return (int)d;

        }

        public override string ToString()
        {
            string gradientText = string.Empty;

            gradientText = SetGradientText(gradientText);

            return !String.IsNullOrEmpty(LabelText) ? gradientText + " (" + LabelText + ")" : gradientText;
        }

        public virtual System.Windows.Forms.DialogResult ShowPropertiesDialog()
        {
            return ChartLineDialog.ShowDialog(this);
        }

        #endregion

        #region Chart event handler

        /// <summary>
        /// anchor position of annotation would be adjust in this condition
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Chart_ScaleRatioChanged(object sender, EventArgs e)
        {
            Annotation.moveAnchorPoint(GetAnnotationAnchorPos());
            //this.label.Top 
        }

        private void chart_AfterDraw(object sender, Graphics3D g)
        {
            if (selected && visible)
            {
                Color markColor = (LockGradient) ? Color.Red : Color.Black;
                // Draw black or red (if the gradient is locked) points at two end points to indicate this line is selected.
                XYChartUltility.DrawLineSelectionMark(chart, g, markColor, StartPos, SELECTION_MARK_SIZE);
                XYChartUltility.DrawLineSelectionMark(chart, g, markColor, EndPos, SELECTION_MARK_SIZE);
            }

            if (adjustCalloutPosition)
            {
                Annotation.moveAnchorPoint(GetAnnotationAnchorPos());
                Chart.Chart.Invalidate();
                adjustCalloutPosition = false;
            }
        }

        private void chart_SeriesCreated(object sender, XYChartSeries series)
        {
            adjustCalloutPosition = true;
            series.PropertyChanged += series_PropertyChanged;
        }

        private void chart_SeriesRemoving(object sender, XYChartSeries series)
        {
            adjustCalloutPosition = true;
            series.PropertyChanged -= series_PropertyChanged;
        }

        private void series_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Visible")
            {
                adjustCalloutPosition = true;
            }
        }

        private void Title_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            adjustCalloutPosition = true;
        }

        #endregion

        #region Utility

        /// <summary>
        /// Calculate x using formula x = my + c.
        /// </summary>
        /// <param name="y"></param>
        /// <returns></returns>
        public double? CalculateX(double y)
        {
            double? x = null;

            if (Slope.HasValue)
            {
                x = Slope.Value * y + HorizontalOffset.Value; // If slope is not undefined then there is intercept with x axis
            }
            return x;
        }

        public double? CalculateY(double x)
        {
            return Slope.HasValue == false ? StartPos.Y : (Slope.HasValue & Slope.Value != 0 ? (double?) ((x - HorizontalOffset.Value)/Slope.Value) : null);
        }

        private void setVisibility()
        {
            Pen.Transparency = visible ? 0 : 100;
            if(lineDisplayAttributes != DisplayAttributes.None)Annotation.Visible = visible;
        }

        private void createEventHandler(XYChart chart)
        {
            chart.ScaleRatioChanged += Chart_ScaleRatioChanged;
            chart.AfterDraw += chart_AfterDraw;
            chart.SeriesCreated += chart_SeriesCreated;
            chart.SeriesRemoving += chart_SeriesRemoving;
            chart.Title.PropertyChanged +=Title_PropertyChanged;
            
            //ARS-20130501
            chart.RestoreView += new XYChart.RestoreViewEventHandler(chart_RestoreView);

            foreach (XYChartSeries series in chart.Series)
            {
                series.PropertyChanged +=series_PropertyChanged;
            }
        }

        void chart_RestoreView(object sender)
        {   //ARS-20130501
            //Annotation.moveAnchorPoint(GetAnnotationAnchorPos());
            
            double labelLeft = label.Left;
            double labelTop = label.Top;
            double yMin = this.chart.YAxis.Minimum;
            double yMax = this.chart.YAxis.Maximum;
            double xMin = this.chart.XAxis.Minimum;
            double xMax = this.chart.XAxis.Maximum;

            double newLabelLeft = 0;
            double newLabelTop = 0;

            if (labelLeft < xMin)
                newLabelLeft = xMin;
            else if (labelLeft > xMax)
                newLabelLeft = xMax - label.Width;
            else
                newLabelLeft = labelLeft;

            if (labelTop < yMin)
                newLabelTop = yMin;
            else if (labelTop > yMax)
                newLabelTop = yMax - label.Height;
            else
                newLabelTop = labelTop;

            //label.Top = newLabelTop;
            //label.Left = newLabelLeft;
            label.SetTextDefaultPosition();
        }

        private void removeEventHandler(ChartLineTool lineTool)
        {
            lineTool.Chart.ScaleRatioChanged -= Chart_ScaleRatioChanged;
            
            chart.AfterDraw -= chart_AfterDraw;
            chart.SeriesCreated -= chart_SeriesCreated;
            chart.SeriesRemoving -= chart_SeriesCreated;
            chart.Title.PropertyChanged -= Title_PropertyChanged;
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
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            Type t = GetType();

            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Color"), "Line Colour", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Width"), "Width", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Style"), "Line Style", "Appearance"));

            // TODO: create a custom editor for this property
            // pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("LineDisplayAttributes"), "Display Attributes", "Gradient Data"));
            //pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Annotation"), "Annotation", "Appearance"));

            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("StartDepth", typeof(double)), "Start Depth (" + chart.YAxis.Unit + ")", "Gradient Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("EndDepth", typeof(double)), "End Depth (" + chart.YAxis.Unit + ")", "Gradient Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowInLegend"), "Show In Legend", "Behavior", new BooleanTypeConverter()));  //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Visible"), "Visible", "Behavior", new BooleanTypeConverter()));  //ARS-Task18
            return pdc;
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        #region Event broadcasters

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
                PropertyChanged(this, e);
            }
        }

        protected void OnDragLine()
        {
            if (DragLine != null)
            {
                DragLine(this);
            }
        }

        protected void OnDraggedLine()
        {
            if (DraggedLine != null)
            {
                DraggedLine(this);
            }
        }

        #endregion

        #region IHasAnnotation Members

        public virtual double? GetSlope()
        {
            return Slope;
        }

        public virtual double? GetHorizontalOffset()
        {
            return HorizontalOffset;
        }

        public virtual bool HasRSquared
        {
            get { return false; }
        }

        public virtual double GetRSquared()
        {
            return 0;
        }

        /// <summary>
        ///  get the anchor point for its annotation
        /// </summary>
        /// <returns></returns>
        public virtual PointDouble GetAnnotationAnchorPos()
        {
            PointDouble edgeInSight1 = getIntersectionOnChartBoundary(base.StartPos);
            PointDouble edgeInSight2 = getIntersectionOnChartBoundary(base.EndPos);

            return new PointDouble((edgeInSight1.X + edgeInSight2.X) / 2, (edgeInSight1.Y + edgeInSight2.Y) / 2);
        }

        /// <summary>
        /// the original point is returned if the line has no intersection with the boundary in that direction
        /// </summary>
        /// <param name="point">specify the diretion which along the line and towards this point</param>
        /// <returns></returns>
        private PointDouble getIntersectionOnChartBoundary(PointDouble point)
        {
            double chartLeft = Chart.XAxis.Minimum;
            double chartRight = Chart.XAxis.Maximum;
            double chartTop = Chart.YAxis.Minimum;
            double chartBottom = Chart.YAxis.Maximum;

            if (point.X < chartLeft)
            {
                double? y = CalculateY(chartLeft);

                // check if this line is parallel to the x axis or not
                if (y.HasValue)
                {
                    point.X = chartLeft;
                    point.Y = y.Value;
                }
            }

            if (point.X > chartRight)
            {
                double? y = CalculateY(chartRight);
                if (y.HasValue)
                {
                    point.X = chartRight;
                    point.Y = y.Value;
                }
            }

            if (point.Y < chartTop)
            {
                double? x = CalculateX(chartTop);
                if (x.HasValue)
                {
                    point.Y = chartTop;
                    point.X = x.Value;
                }
            }

            if (point.Y > chartBottom)
            {
                double? x = CalculateX(chartBottom);
                if (x.HasValue)
                {
                    point.Y = chartBottom;
                    point.X = x.Value;
                }
            }

            return point;
        }


        public virtual PointDouble GetAnnotationPos()
        {
            return new PointDouble(label.Left, label.Top);
        }

        public virtual string GetEquation()
        {
            return Equation;
        }


        #endregion

        #region IXYChartComponent Members

        public virtual string DisplayName
        {
            get { return "Line"; }
        }

        public bool Selectable
        {
            get { return true; }
        }

        [Browsable(false)]
        public virtual bool Selected
        {
            get { return selected; }
            set
            {
                if (selected != value)
                {
                    selected = value;

                    chart.SetSelectedComponents(new object[] { Annotation }, System.ComponentModel.Design.SelectionTypes.Add);
                }
            }
        }

        public bool Draggable
        {
            get { return true; }
        }

        public double Left
        {
            get
            {
                return StartPos.X;
            }
            set
            {
                StartPos = new PointDouble(value, StartPos.Y);
            }
        }

        public double Top
        {
            get
            {
                return StartPos.Y;
            }
            set
            {
                StartPos = new PointDouble(StartPos.X, value);
            }
        }

        public virtual ToolBase[] GetContextMenuItems()
        {
            // properties menu item
            ButtonTool propertyMenuItem = new ButtonTool("ChartLine_Properties");
            propertyMenuItem.SharedProps.Caption = "Gradient \"" + ToString() + "\" Properties";

            propertyMenuItem.ToolClick += delegate {
                ShowPropertiesDialog();
            };

            ButtonTool deleteTool = new ButtonTool("Delete_ChartLine");
            deleteTool.SharedProps.Caption = "Delete Gradient \"" + ToString() + "\"";
            deleteTool.ToolClick += delegate {
                Chart.DeleteToolObject(this);
            };

            ////============================================================================
            ////YFC 20140309
            ////Add Save Gradient
            ////============================================================================
            //ButtonTool saveTool = new ButtonTool("Save_ChartLine");
            //saveTool.SharedProps.Caption = "Save Gradient \"" + ToString() + "\"";
            //saveTool.ToolClick += delegate
            //{
            //    Chart.SaveToolObject(this);
            //};
            ////============================================================================

            return new ToolBase[] { propertyMenuItem, deleteTool }; //, saveTool};
        }

        #endregion

        #region build string for annotation

        private string labelText;

        [Browsable(true)]
        public string LabelText
        {
            get { return labelText; }
            set 
            { 
                labelText = value;
                OnPropertyChanged("LabelText");
            }
        }

        [Browsable(true)]
        private DisplayAttributes lineDisplayAttributes;

        /// <summary>
        ///  Sets what attribute of the line should be displayed on the label
        /// </summary>
        public DisplayAttributes LineDisplayAttributes
        {
            get { return lineDisplayAttributes; }
            set
            {
                lineDisplayAttributes = value;
                RefreshLabelText();
                OnPropertyChanged("LineDisplayAttributes");
            }
        }

        /// <summary>
        /// Rebuild the text of the ChartLineText
        /// </summary>
        protected void RefreshLabelText()
        {
            if (lineDisplayAttributes == DisplayAttributes.None)
            {
                Annotation.Visible = false;
                return;
            }

            Annotation.Visible = true;
            string labelText = string.Empty;

            if ((lineDisplayAttributes & DisplayAttributes.ShowLabelText) == DisplayAttributes.ShowLabelText)
                labelText += this.labelText;

            if ((lineDisplayAttributes & DisplayAttributes.ShowGradient) == DisplayAttributes.ShowGradient)
            {
                //if the it's not the first character, start a new line
                if (!String.IsNullOrEmpty(labelText))
                {
                    labelText += "\n";
                }
                labelText = SetGradientText(labelText);
            }

            if ((lineDisplayAttributes & DisplayAttributes.ShowRSquared) == DisplayAttributes.ShowRSquared)
            {
                //if the it's not the first character, start a new line
                if (!String.IsNullOrEmpty(labelText))
                    labelText += "\n";

                double? rSquared = GetRSquared();
                if (rSquared.HasValue)
                    labelText += string.Format("R Squared = {0:F4}", rSquared.Value);
                else
                    labelText += "R Squared = N/A";
            }

            if ((lineDisplayAttributes & DisplayAttributes.ShowEquation) == DisplayAttributes.ShowEquation)
            {
                //if the it's not the first character, start a new line
                if (!String.IsNullOrEmpty(labelText))
                    labelText += "\n";

                labelText += GetEquation();
            }

            Annotation.Text = labelText;
        }

        protected virtual string SetGradientText(string gradientText)
        {
            double? gradient = GetSlope();
            if (gradient.HasValue)
                gradientText += gradient.Value.ToString(NUMERIC_STRING_FORMAT) + " " + chart.XAxis.Unit + "/" + chart.YAxis.Unit;
            else
                gradientText += "N/A";
            return gradientText;
        }

        #endregion

        #region refactor commented out

        #region Line event handler

        //private void line_Select(DrawLine sender)
        //{
        //    Selected = sender.Selected == this ? true : false;
        //}

        #endregion

        #region ChartLineTool event handler

        //protected virtual void lineTool_DraggedLine(DrawLine sender)
        //{

        //    if (sender.Selected != this)
        //    {
        //        return;
        //    }

        //    UpdateSlopeAndHorizontalOffset();
        //    dragging = false;
        //}

        //protected virtual void lineTool_DragLine(DrawLine sender)
        //{

        //    if (sender.Selected != this)
        //    {
        //        return;
        //    }

        //    UpdateSlopeAndHorizontalOffset();
        //    Annotation.Redraw();
        //    Annotation.moveAnchorPoint(this.GetAnnotationAnchorPos());

        //    // the property value is changed directly, no need to raise drag line event,
        //    // the Chartline doesn't know somebody is dragging it, it only need to raise event
        //    // to notify others that it's initialStartPos and initialEndPos is changed!!!!
        //    // OnDragLine();

        //    dragging = true;
        //}

        #endregion

        #region Slope and HorizontalOffset

        ////TODO: don't record the slope and horizontal offset, calculate them when needed!!!
        //// this method should be removed later!!!
        //protected void UpdateSlopeAndHorizontalOffset()
        //{
        //    UpdateSlope();
        //    UpdateHorizontalOffset();
        //}

        //private void UpdateSlope()
        //{
        //    if (StartPos.Y != EndPos.Y)
        //    {
        //        slope = (StartPos.X - EndPos.X) / (StartPos.Y - EndPos.Y);
        //    }
        //    else
        //    {
        //        slope = null;
        //    }
        //}

        //private void UpdateHorizontalOffset()
        //{
        //    if (Slope.HasValue)
        //    {
        //        horizontalOffset = StartPos.X - Slope.Value * StartPos.Y;
        //    }
        //    else
        //    {
        //        horizontalOffset = null;
        //    }
        //}


        #endregion

        //// the coordinate lines are drawn by pointer tool!!!
        //// the dragging is handle by pointer tool!
        //private void Chart_AfterDraw(object sender, Graphics3D g)
        //{
        //    //if (dragging)
        //    //{
        //    //    DrawCoordinateLines(StartPos, EndPos);
        //    //}
        //}

        //protected void DrawCoordinateLines(PointDouble start, PointDouble end)
        //{
        //    lineTool.Chart.DrawCoordinateLines(start);
        //    lineTool.Chart.DrawCoordinateLines(end);
        //}


        //deleted event handlers !!

        //lineTool.Select += new DrawLineEventHandler(line_Select);
        //lineTool.DragLine += new DrawLineEventHandler(lineTool_DragLine);
        //lineTool.DraggedLine += new DrawLineEventHandler(lineTool_DraggedLine);
        //lineTool.Chart.Chart.AfterDraw += new Steema.TeeChart.PaintChartEventHandler(Chart_AfterDraw);
        //lineTool.Select -= new DrawLineEventHandler(line_Select);
        //lineTool.DragLine -= new DrawLineEventHandler(lineTool_DragLine);
        //lineTool.DraggedLine -= new DrawLineEventHandler(lineTool_DraggedLine);
        //lineTool.Chart.Chart.AfterDraw -= new Steema.TeeChart.PaintChartEventHandler(Chart_AfterDraw);


        #endregion

    }
}
