using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using Steema.TeeChart.Tools;
using Steema.TeeChart.Drawing;
using Infragistics.Win.UltraWinToolbars;
using System.Collections;

namespace RWeb6.UI.Windows.Chart
{

    /// <summary>
    /// Represents a R-Web 5.0 style chart label.
    /// </summary>
    /// <history>
    /// 31 Jan 2008 :   Created by Fani
    /// </history>
    public class ChartLabel : Annotation, ICustomTypeDescriptor, INotifyPropertyChanged, IXYChartComponent
    {
        #region Enumeration

        /// <summary>
        /// Horizontal alignment for ChartLabel control
        /// </summary>
        public enum HAlign : byte
        {
            Left = 1,
            Centre = 2,
            Right = 3
        }

        /// <summary>
        /// Vertical alignment for ChartLabel control
        /// </summary>
        public enum VAlign : byte
        {
            Top = 1,
            Centre = 3,
            Bottom = 2
        }

        #endregion

        #region Variables

        private HAlign hAlign = HAlign.Right;
        private VAlign vAlign = VAlign.Top;

        private double offsetX = 0;
        private double offsetY = 0;

        //anchor point to calculate offset
        private int anchorX = 0;
        private int anchorY = 0;

        private XYChart xyChart;
        private bool isSelected;
        private XYChartFont xyChartFont;

        //First load flag
        protected bool IsLoading = true;

        //Reseting position flag
        protected bool AdjustPosition = true;

        private static bool adjustPositionGlobal;
        //private static bool showLegendZone;

        #endregion

        #region Constructors

        //public ChartLabel(XYChart chart, IList pressureData)
        //    : base(chart.Chart.Chart)
        //{
        //    if (pressureData != null)
        //        this._pressureChart = pressureData;

        //    //Initial Value
        //    xyChart = chart;
        //    Visible = false;//To fix empty circle flicker bug
        //    xyChartFont = new XYChartFont(this.Shape.Font);

        //    this.xyChartFont.PropertyChanged += new PropertyChangedEventHandler(xyChartFont_PropertyChanged);
        //    this.xyChart.ScaleRatioChanged += new EventHandler(xyChart_ScaleRatioChanged);
        //    this.xyChart.Title.PropertyChanged += new PropertyChangedEventHandler(Title_PropertyChanged);
        //    this.xyChart.SeriesCreated += new XYChart.SeriesCreatedEventHandler(xyChart_SeriesCreated);
        //    this.xyChart.SeriesRemoving += new XYChart.SeriesRemovingEventHandler(xyChart_SeriesRemoving);
        //    this.PropertyChanged += new PropertyChangedEventHandler(ChartLabel_PropertyChanged);

        //    this.xyChart.RestoreView += new XYChart.RestoreViewEventHandler(xyChart_RestoreView);
        //}

        public ChartLabel(XYChart chart)
            : base(chart.Chart.Chart)
        {

            //Initial Value
            xyChart = chart;
            Visible = false;//To fix empty circle flicker bug
            xyChartFont = new XYChartFont(this.Shape.Font);

            this.xyChartFont.PropertyChanged += new PropertyChangedEventHandler(xyChartFont_PropertyChanged);
            this.xyChart.ScaleRatioChanged += new EventHandler(xyChart_ScaleRatioChanged);
            this.xyChart.Title.PropertyChanged += new PropertyChangedEventHandler(Title_PropertyChanged);
            this.xyChart.SeriesCreated += new XYChart.SeriesCreatedEventHandler(xyChart_SeriesCreated);
            this.xyChart.SeriesRemoving += new XYChart.SeriesRemovingEventHandler(xyChart_SeriesRemoving);
            this.PropertyChanged += new PropertyChangedEventHandler(ChartLabel_PropertyChanged);

            this.xyChart.RestoreView += new XYChart.RestoreViewEventHandler(xyChart_RestoreView);
        }

        void xyChart_RestoreView(object sender)
        {
            //ARS-20130428
            //move label to default position?
            int anchorX = this.anchorX;
            int anchorY = this.anchorY;
            double yMin = this.Chart.YAxis.MinXValue;
            double yMax = this.Chart.YAxis.MaxXValue;
            double xMin = this.Chart.XAxis.MinXValue;
            double xMax = this.Chart.XAxis.MaxXValue;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Defines the text for the Annotation Tool
        /// </summary>
        [Browsable(true), Category("Appearance")]
        public virtual new string Text
        {
            get { return base.Text; }
            set
            {
                if (base.Text != value)
                {
                    base.Text = value;
                    OnPropertyChanged("Text");
                }
            }
        }

        public static bool AdjustPositionGlobal
        {
            get { return adjustPositionGlobal; }
            set { adjustPositionGlobal = value; }
        }

        //public static bool ShowLegendZone
        //{
        //    get { return showLegendZone ; }
        //    set { showLegendZone = value; }
        //}

        

        /// <summary>
        /// Shows or hide the Shapes
        /// </summary>
        public bool Visible
        {
            get { return Shape.Visible; }
            set
            {
                if (Shape.Visible != value)
                {
                    Shape.Visible = value;
                    OnPropertyChanged("Visible");
                }
            }
        }

        /// <summary>
        /// Horizontal Alignment of the object relative to the chart
        /// </summary>
        [Browsable(true), Category("Location")]
        public HAlign HorizontalAlign
        {
            get
            {
                return hAlign;
            }
            set
            {
                if (hAlign != value)
                {
                    hAlign = value;
                    offsetX = 0;
                    OnPropertyChanged("HorizontalAlign");
                }
            }
        }

        /// <summary>
        /// Vertical Alignment of the object relative to the chart
        /// </summary>
        [Browsable(true), Category("Location")]
        public VAlign VerticalAlign
        {
            get
            {
                return vAlign;
            }
            set
            {
                if (vAlign != value)
                {
                    vAlign = value;
                    offsetY = 0;
                    OnPropertyChanged("VerticalAlign");
                }
            }
        }

        /// <summary>
        /// Adjust the horizontal location of the object
        /// </summary>
        public double OffsetX
        {
            get { return offsetX; }
            set
            {
                if (offsetX != value)
                {
                    offsetX = value;
                    OnPropertyChanged("OffsetX");
                }
            }
        }

        /// <summary>
        /// Adjust the vertical location of the object
        /// </summary>
        public double OffsetY
        {
            get { return offsetY; }
            set
            {
                if (offsetY != value)
                {
                    offsetY = value;
                    OnPropertyChanged("OffsetY");
                }
            }
        }

        /// <summary>
        /// Determines the Background color of the label
        /// </summary>
        [Browsable(true), Category("Appearance")]
        public Color BackColor
        {
            get { return Shape.Brush.Color; }
            set
            {
                if (Shape.Brush.Color != value)
                {
                    Shape.Brush.Color = value;
                    OnPropertyChanged("BackColor");
                }
            }
        }

        /// <summary>
        /// Determines the color of the border
        /// </summary>
        [Browsable(true), Category("Appearance")]
        public Color BorderColor
        {
            get { return Shape.Pen.Color; }
            set
            {
                if (Shape.Pen.Color != value)
                {
                    Shape.Pen.Color = value;
                    OnPropertyChanged("BorderColor");
                }
            }
        }

        [Browsable(true), Category("Appearance"), Description("The font used to display text.")]
        [Bindable(true, BindingDirection.TwoWay)]
        public XYChartFont Font
        {
            get { return xyChartFont;}
            set
            {
                xyChartFont.SetProperties(value);
            }
        }

        //Make some property in the base class as readonly, 
        //coz now using HAlign, VAlign, OffSetX and OffsetY

        /// <summary>
        /// Get default position for Annotation Tool.
        /// </summary>
        public new AnnotationPositions Position
        {
            get { return base.Position; }
        }

        /// <summary>
        /// Get horizontal position of the object from Chart's left edge (pixels)
        /// </summary>
        public int LeftScrPos
        {
            get { return base.Left; }
            private set
            {
                if (base.Left != value)
                {
                    base.Left = value;
                    offsetX = base.Left - anchorX;
                    OnPropertyChanged("LeftScrPos");
                }
            }
        }

        /// <summary>
        /// Get vertical position of the object from Chart's top edge (pixels)
        /// </summary>
        public int TopScrPos
        {
            get { return base.Top; }
            private set
            {
                if (base.Top != value)
                {
                    base.Top = value;
                    offsetY = base.Top - anchorY;
                    OnPropertyChanged("TopScrPos");
                }
            }
        }

        #endregion

        #region Method

        //offset variable to handle mouse down and mouse move event
        private int tempOffsetX;
        private int tempOffsetY;

        /// <summary>
        /// Method to update object position when mouse down and mouse move event occur.
        /// Set offset position if isMouseDown equal to true and update Left and Top position if isMouseDown equal to false.
        /// </summary>
        /// <param name="position"></param>
        /// <param name="isOffset"></param>
        internal void UpdatePosition(Point position, bool isMouseDown)
        {
            if (isMouseDown)
            {
                tempOffsetX = position.X - LeftScrPos;
                tempOffsetY = position.Y - TopScrPos;
            }
            else
            {
                LeftScrPos = position.X - tempOffsetX;
                TopScrPos = position.Y - tempOffsetY;
            }
        }

        /// <summary>
        /// PropertyChanged event invocation
        /// </summary>
        /// <param name="propertyName"></param>
        protected virtual void OnPropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        /// <summary>
        /// To update Left and Top position of the object
        /// </summary>
        /// <param name="updateLeft">Update left position</param>
        /// <param name="updateTop">Update top position</param>
        protected virtual void UpdatePosition(bool updateLeft, bool updateTop)
        {
            if(AdjustPosition)xyChart.Chart.Invalidate();

            if (updateLeft)
            {
                switch (HorizontalAlign)
                {
                    case HAlign.Left:
                        base.Left =  xyChart.XAxis.CalcXPosValue(xyChart.XAxis.Minimum) + 5;
                        break;
                    case HAlign.Right:
                        base.Left = xyChart.XAxis.CalcXPosValue(xyChart.XAxis.Maximum) - (Width + 5);
                        break;
                    case HAlign.Centre:
                        base.Left = xyChart.Chart.Graphics3D.XCenter - (Width / 2);
                        break;
                }

                anchorX = base.Left;

                if (OffsetX != 0)
                    base.Left += (int)OffsetX;
            }

            if (updateTop)
            {
                switch (VerticalAlign)
                {
                    case VAlign.Top:
                        base.Top = xyChart.YAxis.CalcYPosValue(xyChart.YAxis.Minimum) + 5;
                        break;
                    case VAlign.Bottom:
                        base.Top = xyChart.YAxis.CalcYPosValue(xyChart.YAxis.Maximum) - (Height + 5);
                        break;
                    case VAlign.Centre:
                        base.Top = xyChart.Chart.Graphics3D.YCenter - (Height / 2);
                        break;
                }

                anchorY = base.Top;

                if (OffsetY != 0)
                    base.Top += (int)OffsetY;
            }
        }

        protected virtual void SetVisibility() { }

        private void drawSelectionBand(Graphics3D g)
        {
            Rectangle r = new Rectangle(Shape.Left - 2, Shape.Top - 2, Shape.Width + 5, Shape.Height + 5);
            g.Brush.Transparency = 100;
            g.Pen.Color = Color.Gray;
            g.Pen.Width = 1;
            g.Pen.Style = System.Drawing.Drawing2D.DashStyle.Dot;

            g.RoundRectangle(r);
        }

        #endregion

        #region Event Handler Methods

        //no need to register afterdraw event
        //Better overide base class afterdraw event, so can control the flow of the program
        protected override void ChartEvent(EventArgs e)
        {
            if (Visible)
            {
                base.ChartEvent(e);
                if (e is AfterDrawEventArgs)
                {
                    if (Selected)
                        drawSelectionBand(xyChart.Chart.Graphics3D);
                }
            }
        }

        protected virtual void xyChart_ScaleRatioChanged(object sender, EventArgs e)
        {
            AdjustPosition = true;
        }

        protected virtual void ChartLabel_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "HorizontalAlign":
                case "OffsetX":
                    UpdatePosition(true, false);
                    break;
                case "VerticalAlign":
                case "OffsetY":
                    UpdatePosition(false, true);
                    break;
                case "FontName":
                case "FontSize":
                    AdjustPosition = true;
                    break;
            }
        }

        private void xyChartFont_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        private void xyChart_SeriesCreated(object sender, XYChartSeries series)
        {
            AdjustPosition = true;
            series.PropertyChanged += new PropertyChangedEventHandler(series_PropertyChanged);
        }

        private void xyChart_SeriesRemoving(object sender, XYChartSeries series)
        {
            AdjustPosition = true;
            series.PropertyChanged -= new PropertyChangedEventHandler(series_PropertyChanged);
        }

        private void series_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Visible")
            {
                AdjustPosition = true;
            }
        }

        private void Title_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            AdjustPosition = true;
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
                return TypeDescriptor.GetProperties(this);
            }
            else
            {
                PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
                Type t = GetType();
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BackColor"), "Background Color", "Appearance"));
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("BorderColor"), "Border Color", "Appearance"));
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("HorizontalAlign"), "Horizontal Alignment", "Location"));
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("VerticalAlign"), "Vertical Alignment", "Location"));
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("OffsetX"), "Horizontal Offset", "Location"));
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("OffsetY"), "Vertical Offset", "Location"));
                return pdc;
            }
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region IXYChartComponent Members

        public virtual bool Selected
        {
            get { return isSelected; }
            set { isSelected = value; }
        }

        public virtual DialogResult ShowPropertiesDialog()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public virtual string DisplayName
        {
            get { return "Label"; }
        }

        public bool Draggable
        {
            get { return true; }
        }

        public bool Selectable
        {
            get { return true; }
        }

        public ToolBase[] GetContextMenuItems()
        {
            ToolBase chartLabelProperties = new ButtonTool("chart_label_properties");
            chartLabelProperties.SharedProps.Caption = DisplayName + " Properties";

            chartLabelProperties.ToolClick += delegate(object sender, ToolClickEventArgs e)
            {
                this.ShowPropertiesDialog();
            };

            return new ToolBase[] { chartLabelProperties };
        }


        public new XYChart Chart
        {
            get { return xyChart; }
        }

        public new double Left
        {
            get
            {
                return xyChart.XAxis.CalcPosPoint(LeftScrPos);
            }
            set
            {
                this.LeftScrPos = xyChart.XAxis.CalcXPosValue(value);
            }
        }

        public new double Top
        {
            get
            {
                return xyChart.XAxis.CalcPosPoint(TopScrPos);
            }
            set
            {
                this.TopScrPos = xyChart.XAxis.CalcXPosValue(value);
            }
        }

        #endregion

    }
}
