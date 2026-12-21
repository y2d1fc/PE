using System;
using System.Drawing;
using System.ComponentModel;
using Steema.TeeChart.Styles;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a point in XYChartSeries.
    /// </summary>
    public class XYChartSeriesPoint :IBindableComponent, INotifyPropertyChanged, IDisposable, ICustomTypeDescriptor
    {
        #region Settings

        private static readonly Color SelectedPointColor = Color.Lime;

        #endregion

        #region Event

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region This instance's states

        private XYChartSeries series;
        private PointerStyles shape;    //ARS-20120121  to override seriesmarker.shape
        private SeriesXYPoint point;
        private bool selected;
        private string key;
        private Color color;
        private double x;
        private double y;

        #endregion

        #region Constructor

        internal protected XYChartSeriesPoint(XYChartSeries series)
        {
            this.series = series;
            databindings = new ControlBindingsCollection(this);
            series.Chart.AfterDraw += XyChart_AfterDraw;

            int index = series.Add(0.0, series.Color);
            point = ((Points)series)[index];
            Color = series.Color;
            shape = series.SeriesMarker.Shape;  //ARS-20120121
        }

        internal protected XYChartSeriesPoint(XYChartSeries series, double x, double y)
            : this(series) // SeriesXYPoint point)
        {
            this.X = x;
            this.Y = y;
        }

        #endregion

        #region Accessors

        //ARS-20120121 try to override parent's-shape
        public PointerStyles Shape
        {
            get { return shape; }
            set
            {
                shape = value;
                OnPropertyChanged("Shape");
            }
        }

        public Color Color
        {
            get { return color; }
            set
            {
                color = value;
                if (!Selected)
                {
                    point.Color = color;
                    series.Pointer.Pen.Color = color;
                    //series.SeriesMarker.Color = color;
                }
            }
        }

        public virtual double X
        {
            get { return x; }
            set
            {
                if (point.X != value)
                {
                    x = value;
                    point.X = value;
                    OnPropertyChanged("X");
                }
            }
        }

        public virtual double Y
        {
            get
            {
                return y;
            }
            set
            {
                if (y != value)
                {
                    y = value;
                    point.Y = value;
                    OnPropertyChanged("Y");
                }
            }
        }

        public XYChartSeries Series
        {
            get { return series; }
        }

        [Browsable(false)]
        public bool Selected
        {
            get { return selected; }
            set
            {
                selected = value;

                // Set point color
                point.Color = selected ? SelectedPointColor : color;
                //series.Pointer.Pen.Color = selected ? SelectedPointColor : color;

                //series.SeriesMarker.Color = selected ? SelectedPointColor : color;
            }
        }

        private void XyChart_AfterDraw(object sender, Steema.TeeChart.Drawing.Graphics3D g)
        {
            if (series.Visible && selected && !IsDisposed && X > Series.Chart.XAxis.Minimum && X < Series.Chart.XAxis.Maximum && Y > Series.Chart.YAxis.Minimum && Y < Series.Chart.YAxis.Maximum)
            {
                Brush b = new SolidBrush(SelectedPointColor);
                g.StartBlending(0);
                g.FillRectangle(b, series.Chart.XAxis.CalcXPosValue(X) - 2,
                    series.Chart.YAxis.CalcYPosValue(Y) - 2,
                    4, 4);
            }
        }

        [Browsable(false)]
        public string Key
        {
            get { return key; }
            set { key = value; }
        }

        [Browsable(false)]
        public Guid DataKey
        {
            get
            {
                if (key == null || key.Length < 2)
                    return Guid.Empty;
                else
                    return new Guid(key.Remove(0, 1));
            }
        }

        internal SeriesXYPoint Point
        {
            get { return point; }
            set { point = value; }
        }

        #endregion

        #region Event broadcast

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion

        #region IDisposable Members

        public event EventHandler Disposed;

        private bool isDisposed;
        public bool IsDisposed
        {
            get { return isDisposed; }
        }
        public void Dispose()
        {
            if (isDisposed)
                return;

            //if (series.Contains(this))
            //    series.Delete(this.key);
            isDisposed = true;

            removeEventHandlers();

            if (Disposed != null)
                Disposed(this, new EventArgs());
        }

        private void removeEventHandlers()
        {
            series.Chart.AfterDraw -= XyChart_AfterDraw;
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
            return TypeDescriptor.GetProperties(this);
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        #region IBindableComponent Members

        private BindingContext bindingContext;
        public BindingContext BindingContext
        {
            get
            {
                if (bindingContext == null)
                    bindingContext = new BindingContext();

                return bindingContext;
            }
            set
            {
                bindingContext = value;
            }
        }

        private ControlBindingsCollection databindings;
        public ControlBindingsCollection DataBindings
        {
            get { return databindings; }
        }

        #endregion

        #region IComponent Members


        public ISite Site
        {
            get
            {
               return  series.Site;
            }
            set
            {
                series.Site = value;
            }
        }

        #endregion
    }
}
