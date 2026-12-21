using System;
using System.ComponentModel;
using Steema.TeeChart;
using System.Drawing;
using RWeb6.UI.Windows.ChartWorkspace;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a wrapper for Steema Axis.
    /// </summary>
    public class ChartAxis : Component, IVerticalAxis //, ICustomTypeDescriptor
    {
        #region This instance's states

        private readonly Axis axis;
        private string unit;
        private readonly ChartTitle title;
        private readonly XYChart xyChart;

        #endregion

        #region Events fired by this class

        public delegate void UnitChangedEventHandler(string oldUnit, string newUnit);
        public event UnitChangedEventHandler UnitChanged;
        public event PropertyChangedEventHandler PropertyChanged;
        public delegate void AxisScrolled(object sender, double offset);
        //public event AxisScrolled Scrolled;

        #endregion

        #region Constructors

        public ChartAxis(Axis a, XYChart chart)
        {
            axis = a;
            axis.Title.Font.Bold = true;
            title = new ChartTitle(axis.Title);
            xyChart = chart;

            ScaleVisible = true;
            Automatic = false;
            Labels.RoundFirstLabel = true;
            Labels.ValueFormat = "#,##0";

            title.PropertyChanged += title_PropertyChanged;
            dataBindings = new System.Windows.Forms.ControlBindingsCollection(this);
        }

        #endregion

        #region Accessors

        #region Ticks //ARS-20120801

        [DisplayName("Tick Font Size")]
        public int TickFontSize
        {
            get
            {
                return axis.Labels.Font.Size;
            }
            set
            {
                axis.Labels.Font.Size = value;
            }
        }

        #endregion

        [Browsable(false)]
        public string Unit
        {
            get { return unit; }
            set
            {
                if (unit != value)
                {
                    if (UnitChanged != null)
                    {
                        UnitChanged(unit, value);
                    }

                    string old = unit;
                    unit = value;
                    updateAxisTitle(old);

                    OnPropertyChanged("Unit");
                }
            }
        }

        public ChartTitle Title
        {
            get { return title; }
        }

        [Browsable(false)]
        public bool Automatic
        {
            get { return axis.Automatic; }
            set
            {
                axis.Automatic = value;
                OnPropertyChanged("Automatic");
            }
        }

        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool Logarithmic
        {
            get { return axis.Logarithmic; }
            set
            {
                axis.Logarithmic = value;
                OnPropertyChanged("Logarithmic");
            }
        }

        public double LogarithmicBase
        {
            get { return axis.LogarithmicBase; }
            set
            {
                axis.LogarithmicBase = value;
                OnPropertyChanged("LogarithmicBase");
            }
        }

        [Browsable(true)]
        //[DisplayName("Minor Grid Lines Count")]
        [DisplayName("Division")]
        public int MinorTickCount
        {
            get
            {
                return axis.MinorTickCount + 1;
            }
            set
            {
                if (axis.MinorTickCount != value - 1)
                {
                    if (value < 1)
                    {
                        value = 1;
                    }
                    axis.MinorTickCount = value - 1;
                    OnPropertyChanged("MinorTickCount");
                }
            }
        }

        [Browsable(false)]
        public bool Inverted
        {
            get { return axis.Inverted; }
            set { axis.Inverted = value; }
        }

        [Browsable(true)]
        [DisplayName("Show Grid Lines")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool ScaleVisible
        {
            get { return axis.Labels.Visible; }
            set
            {
                axis.Labels.Visible = value;
                OnPropertyChanged("ScaleVisible");
            }
        }

        [Browsable(false)]
        public AxisLabels Labels
        {
            get { return axis.Labels; }
        }

        [Browsable(true), Category("Appearance")]
        [DisplayName("Grid Lines Colour")]
        public Color MajorGridLinesColor
        {
            get { return axis.Grid.Color; }
            set
            {
                if (axis.Grid.Color != value)
                {
                    axis.Grid.Color = value;
                    axis.Invalidate();
                    OnPropertyChanged("MajorGridLinesColor");
                }
            }
        }

        [Browsable(true)]
        [DisplayName("Grid Lines Style")]
        public System.Drawing.Drawing2D.DashStyle MajorGridLinesStyle
        {
            get { return axis.Grid.Style; }
            set
            {
                if (axis.Grid.Style != value)
                {
                    axis.Grid.Style = value;
                    axis.Invalidate();
                    OnPropertyChanged("MajorGridLinesStyle");
                }
            }
        }

        [DisplayName("Show Minor Grid")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool MajorGridLinesVisible
        {
            get { return axis.Grid.Visible; }
            set
            {
                if (axis.Grid.Visible != value)
                {
                    axis.Grid.Visible = value;
                    OnPropertyChanged("MajorGridLinesVisible");
                }
            }
        }

        [Browsable(true)]
        [DisplayName("Grid Lines Colour")]
        public Color MinorGridLinesColor
        {
            get { return axis.MinorGrid.Color; }
            set
            {
                if (axis.MinorGrid.Color != value)
                {
                    axis.MinorGrid.Color = value;
                    axis.Invalidate();
                    OnPropertyChanged("MinorGridLinesColor");
                }
            }
        }

        [Browsable(true)]
        [DisplayName("Minor Grid Lines Style")]
        public System.Drawing.Drawing2D.DashStyle MinorGridLinesStyle
        {
            get { return axis.MinorGrid.Style; }
            set
            {
                if (axis.MinorGrid.Style != value)
                {
                    axis.MinorGrid.Style = value;
                    OnPropertyChanged("MinorGridLinesStyle");
                }
            }
        }

        [DisplayName("Show Grid Lines")]
        [Browsable(true)]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool MinorGridLinesVisible
        {
            get { return axis.MinorGrid.Visible; }
            set
            {
                if (axis.MinorGrid.Visible != value)
                {
                    axis.MinorGrid.Visible = value;
                    OnPropertyChanged("MinorGridLinesVisible");
                }
            }
        }

        /// <summary>
        /// the color of the axis
        /// </summary>
        [Browsable(false)]
        public Color AxisColor
        {
            get { return axis.AxisPen.Color; }
            set { axis.AxisPen.Color = value; }
        }

        [Browsable(false)]
        public int AxisWidth
        {
            get { return axis.AxisPen.Width; }
            set { axis.AxisPen.Width = value; }
        }

        public double MaxXValue
        {
            get { return axis.MaxXValue; }
        }

        public double MinXValue
        {
            get { return axis.MinXValue; }
        }

        #endregion

        #region Public methods

        public double CalcPosPoint(int value)
        {
            return axis.CalcPosPoint(value);
        }

        public int CalcXPosValue(double value)
        {
            return axis.CalcXPosValue(value);
        }

        public int CalcYPosValue(double value)
        {
            return axis.CalcYPosValue(value);
        }

        /// <summary>
        ///   Dispaces Axis Minimum and Maximum values.
        /// </summary>
        /// <param name="offset"></param>
        /// <param name="checkLimits"></param>
        public void Scroll(double offset, bool checkLimits)
        {
            //axis.Scroll(offset, checkLimits);

            //OnPropertyChanged("Minimum");
            //OnPropertyChanged("Maximum");

            Maximum += offset;
            Minimum += offset;

        }

        public bool IsAxisTitleClicked(Point point)
        {
            return createTitleHotSpot().Contains(point);
        }

        /// <summary>
        /// Calculates the best display Maximum and Minimum values based on Max and Min values specified.
        ///  The increment value will be ajdusted automatically
        /// </summary>
        /// <param name="minimum">Axis Minimum Value</param>
        /// <param name="maximum">Axis Maximum Value</param>
        public void AdjustMaxMin(double max, double min)
        {
            // Set minimum and maximum  
            if (min < max)
            {
                axis.Minimum = min;
                axis.Maximum = max;
            }
            else
            {
                axis.Maximum = min;
                axis.Minimum = max;
            }

            formatMaxMinValue();

            // Get nice and round unit
            AdjustIncrement();
        }

        /// <summary>
        /// Set a nice round number for axis increment
        /// </summary>
        public void AdjustIncrement()
        {
            double unit = (Maximum - Minimum) / 8;

            double[] baseNumber = { 100000000000000000, 
                200000000000000000, 
                250000000000000000,
                500000000000000000, 
                750000000000000000 };

            for (int i = baseNumber.Length - 1; ; i--)
            {
                if (baseNumber[i] < unit)
                {
                    if (i == baseNumber.Length - 1)
                        unit = baseNumber[0] * 10;
                    else
                        unit = baseNumber[i + 1];
                    break;
                }

                if (i == 0)
                {
                    for (int j = 0; j < baseNumber.Length; j++)
                        baseNumber[j] /= 10;

                    i = baseNumber.Length - 1;
                }
            }

            Increment = unit;
        }

        #endregion

        #region ICustomTypeDescriptor Members

        //public AttributeCollection GetAttributes()
        //{
        //    return TypeDescriptor.GetAttributes(this, true);
        //}

        //public string GetClassName()
        //{
        //    return TypeDescriptor.GetClassName(this, true);
        //}

        //public string GetComponentName()
        //{
        //    return TypeDescriptor.GetComponentName(this, true);
        //}

        //public TypeConverter GetConverter()
        //{
        //    return TypeDescriptor.GetConverter(this, true);
        //}

        //public EventDescriptor GetDefaultEvent()
        //{
        //    return TypeDescriptor.GetDefaultEvent(this, true);
        //}

        //public PropertyDescriptor GetDefaultProperty()
        //{
        //    return TypeDescriptor.GetDefaultProperty(this, true);
        //}

        //public object GetEditor(Type editorBaseType)
        //{
        //    return TypeDescriptor.GetEditor(this, editorBaseType, true);
        //}

        //public EventDescriptorCollection GetEvents(Attribute[] attributes)
        //{   
        //    return TypeDescriptor.GetEvents(this, attributes, true);

        //}

        //public EventDescriptorCollection GetEvents()
        //{
        //    //return TypeDescriptor.GetEvents(this, true);
        //    return TypeDescriptor.GetEvents(this);
        //}

        //public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        //{

        //    return GetProperties();
        //}

        //public virtual PropertyDescriptorCollection GetProperties()
        //{
        //    PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
        //    Type t = GetType();

        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Minimum"), "Minimum"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Maximum"), "Maximum"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Increment"), "Increment"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Title"), "Title"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ScaleVisible"), "Show Grid Lines"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MajorGridLinesColor"), "Grid Lines Colour"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MajorGridLinesStyle"), "Grid Lines Style"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MajorGridLinesVisible"), "Show Grid Lines"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MinorTickCount"), "Minor Grid Lines Count"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MinorGridLinesColor"), "Minor Grid Lines Colour"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MinorGridLinesStyle"), "Minor Grid Lines Style"));
        //    pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("MinorGridLinesVisible"), "Show Minor Grid Lines"));
        //    return pdc;
        //}

        //public object GetPropertyOwner(PropertyDescriptor pd)
        //{
        //    return this;
        //}

        #endregion

        #region Utility

        private void updateAxisTitle(string oldUnit)
        {
            if (unit == null)
                return;

            if (String.IsNullOrEmpty(unit.Trim()))
                return;

            if (oldUnit != null && axis.Title.Text.Contains(oldUnit))
                axis.Title.Text = axis.Title.Text.Replace(oldUnit, unit);
            else
                axis.Title.Text += " (" + unit + ")";
        }

        private Rectangle createTitleHotSpot()
        {
            int x = 0, y = 0, width = 0, height = 0;

            int num1 = 25, num2 = 40;

            int textWidth = (int)xyChart.Chart.Graphics3D.TextWidth(title.Font.ChartFont, title.Text);
            int textHeight = (int)xyChart.Chart.Graphics3D.TextHeight(title.Font.ChartFont, title.Text);

            if (axis == xyChart.Chart.Axes.Bottom)
            {
                x = xyChart.Chart.Graphics3D.XCenter - (textWidth / 2);
                y = xyChart.Chart.Axes.Bottom.Position;
                width = textWidth;
                height = textHeight + num1;
            }
            else if (axis == xyChart.Chart.Axes.Left)
            {
                x = xyChart.Chart.Axes.Left.Position - textHeight - num2;
                y = xyChart.Chart.Graphics3D.YCenter - (textWidth / 2);
                width = textHeight + 40;
                height = textWidth;
            }

            return new Rectangle(x, y, width, height);
        }

        private void formatMaxMinValue()
        {
            double min = 0;
            double max = 0;

            //Calc round number for max & min value 
            if (axis == xyChart.Chart.Axes.Bottom)//For XAxis
            {
                min = Math.Floor(Minimum / 100) * 100;
                max = (Math.Floor(Maximum / 100) + 1) * 100;
            }
            else if (axis == xyChart.Chart.Axes.Left)//For YAxis
            {
                min = Math.Floor(Minimum / 50);
                min = Math.Floor(min / 1.005) * 50;

                max = Math.Floor(Maximum / 50) + 1;
                max = Math.Floor(max * 1.005) * 50;
            }

            //Cacl padding 
            double padding = (Math.Abs(min - Minimum) + Math.Abs(max - Maximum)) / 2;

            Minimum = Math.Floor((Minimum - padding) / 10) * 10;
            Maximum = Math.Ceiling((Maximum + padding) / 10) * 10;
        }

        #endregion

        #region Event broadcast

        void title_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Text")
                OnPropertyChanged("TitleText");
            else if (e.PropertyName == "Font")
                OnPropertyChanged("TitleFont");
            else if (e.PropertyName == "ForeColor")
                OnPropertyChanged("TitleColor");
        }

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region IBindableComponent Members

        private System.Windows.Forms.BindingContext bindingContext;

        [Browsable(false)]
        public System.Windows.Forms.BindingContext BindingContext
        {
            get
            {
                if (bindingContext == null)
                    bindingContext = new System.Windows.Forms.BindingContext();

                return bindingContext;
            }
            set
            {
                bindingContext = value;
            }
        }

        private System.Windows.Forms.ControlBindingsCollection dataBindings;
        [Browsable(false)]
        public System.Windows.Forms.ControlBindingsCollection DataBindings
        {
            get { return dataBindings; }
        }

        #endregion

        #region IVerticalAxis Members

        public double Minimum
        {
            get { return axis.Minimum; }
            set
            {
                if (axis.Minimum != value)
                {
                    axis.Minimum = value;
                    OnPropertyChanged("Minimum");
                }
            }
        }

        public double Maximum
        {
            get { return axis.Maximum; }
            set
            {
                if (axis.Maximum != value)
                {
                    axis.Maximum = value;
                    OnPropertyChanged("Maximum");
                }
            }
        }

        /// <summary>
        /// Minimum step between axis labels.
        /// </summary>
        public double Increment
        {
            get { return axis.Increment; }
            set
            {
                if (axis.Increment != value)
                {
                    axis.Increment = value;
                    OnPropertyChanged("Increment");
                }
            }
        }

        private double? marginLeft = null;
        public void HideAxis()
        {
            this.axis.Title.Visible = false;
            axis.Labels.Visible = false;
            axis.Ticks.Visible = false;
            axis.TickOnLabelsOnly = false;
            axis.TicksInner.Visible = false;
            axis.AxisPen.Visible = false;
            axis.Labels.Visible = false;

            marginLeft = axis.Chart.Panel.MarginLeft;
            axis.Chart.Panel.MarginLeft = 0;
        }

        public void ShowAxis()
        {
            this.axis.Title.Visible = true;
            axis.Labels.Visible = true;
            axis.Ticks.Visible = true;
            axis.TickOnLabelsOnly = true;
            axis.TicksInner.Visible = true;
            axis.AxisPen.Visible = true;
            axis.Labels.Visible = true;

            //restore left margin
            if (marginLeft.HasValue)
                axis.Chart.Panel.MarginLeft = marginLeft.Value;
        }


        public string TitleText
        {
            get
            {
                return this.Title.Text;
            }
            set
            {
                if (this.Title.Text != value)
                {
                    this.Title.Text = value;
                    OnPropertyChanged("TitleText");
                }

            }
        }

        //ARS-Task18
        //this property is a proxy for TitleFont property
        //because we can't true/false into yes/no value for System.Drawing.Font
        XYChartFont cdf;
        [Browsable(true), DisplayName("TitleFont")]
        public XYChartFont TitleFont2
        {
            get
            {
                if (cdf == null)
                {
                    cdf = new XYChartFont(this.title.Font.ChartFont);
                }
                return cdf;
            }
            set
            {
                this.title.Font.FontBold = value.FontBold;
                this.title.Font.FontItalic = value.FontItalic;
                this.title.Font.FontName = value.FontName;
                this.title.Font.FontSize = (int)value.FontSize;
                this.title.Font.FontStrikethru = value.FontStrikethru;
                this.title.Font.FontUnderline = value.FontUnderline;

                cdf.FontBold = value.FontBold;
                cdf.FontItalic = value.FontItalic;
                cdf.FontName = value.FontName;
                cdf.FontSize = (int)value.FontSize;
                cdf.FontStrikethru = value.FontStrikethru;
                cdf.FontUnderline = value.FontUnderline;

                OnPropertyChanged("TitleFont");
            }
        }

        //ARS-Task18
        //this property was set to not-browsable because we don't want to assign this property
        //into propertyGrid directly, so now we use TitleFont2 property as a proxy
        //this property still exist because this class implement IVerticalAxis
        [Browsable(false)]  
        public Font TitleFont
        {
            get
            {
                return this.title.Font.DrawingFont;
            }
            set
            {
                this.title.Font.FontBold = value.Bold;
                this.title.Font.FontItalic = value.Italic;
                this.title.Font.FontName = value.Name;
                this.title.Font.FontSize = (int)value.Size;
                this.title.Font.FontStrikethru = value.Strikeout;
                this.title.Font.FontUnderline = value.Underline;
                OnPropertyChanged("TitleFont");
            }
        }

        public Color TitleColor
        {
            get
            {
                return this.title.ForeColor;

            }
            set
            {
                this.title.ForeColor = value;
                OnPropertyChanged("TitleColor");
            }
        }

        #endregion
    }
}
