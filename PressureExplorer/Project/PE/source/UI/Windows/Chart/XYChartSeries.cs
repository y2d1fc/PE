using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using Steema.TeeChart.Styles;
using Steema.TeeChart.Tools;
using log4net;  //ARS-20120325

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represent a point series for XYChart.
    /// </summary>
    public class XYChartSeries : Points, ICustomTypeDescriptor, IEnumerable<XYChartSeriesPoint>, IXYChartComponent, INotifyPropertyChanged
    {

        #region logger
        private static readonly ILog logger = LogManager.GetLogger(typeof(XYChartSeries));
        #endregion

        #region Constants for default settings

        private const int DefaultMarkerSize = 3;

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Private variables

        // This instance state
        private string key;
        private double shiftX;
        private double shiftY;

        protected IList<XYChartSeriesPoint> points = new List<XYChartSeriesPoint>(); // hold collection of XYChartSeriesPoint
        protected MarksTip toolTip; // Tooltip for this series   
        private bool selected;
        private readonly XYChartSeriesPointer seriesMarker;
        private readonly XYChart chart;

        //Flag for setting offset (ShiftX and ShiftY)
        protected bool SeriesPointShifting = true;

        //private IList<string> zones;

        #endregion

        #region Constructors

        internal protected XYChartSeries(XYChart c)
            : base(c.Chart.Chart)
        {
            XValues.Order = ValueListOrder.None;
            //this.key = key;
            ColorEach = true;
            

            seriesMarker = new XYChartSeriesPointer(Pointer);
            seriesMarker.Size = DefaultMarkerSize;
            seriesMarker.PropertyChanged += seriesMarker_PropertyChanged;

            ShowInLegend = true;
            toolTip = new MarksTip(c.Chart.Chart);
            toolTip.Series = this;
            toolTip.Style = MarksStyles.XY;
            toolTip.GetText += new MarksTipGetTextEventHandler(toolTip_GetText);
            chart = c;
            
        }


        #endregion

        #region Accessor and Indexer
        

        [Browsable(false)]
        public string Key
        {
            get { return key; }
            set { key = value; }
        }

        [Browsable(false)]
        public new XYChartSeriesPoint this[int index]
        {
            get
            {
                return points[index];
            }
        }

        //[Browsable(false)]
        //public new int Count
        //{
        //    get { return points.Count; }
        //}

        [Browsable(false)]
        public XYChartSeriesPoint this[string key]
        {
            get { return GetSeriesPoint(key); }
        }

        [Browsable(true), Category("Behavior")]
        public virtual double ShiftX
        {
            get { return shiftX; }
            set
            {
                if (shiftX != value)
                {
                    shiftPoint(value, shiftX, true);
                    shiftX = value;
                    OnPropertyChanged("ShiftX");

                    //ARS-20120418  //ARS-20120424
                    //chart.OnSeriesPropertyChanged(this, "ShiftX");
               }
            }
        }

        [Browsable(true), Category("Behavior")]
        public virtual double ShiftY
        {
            get { return shiftY; }
            set
            {
                if (shiftY != value)
                {
                    shiftPoint(value, shiftY, false);
                    shiftY = value;
                    OnPropertyChanged("ShiftY");

                    //ARS-20120418
                    //chart.OnSeriesPropertyChanged(this, "ShiftY");
                }
            }
        }

        [Browsable(true), Category("Appearance")]
        const int maxTitleLength = 50;  //ARS-20120310
        public new string Title
        {
            get { return base.Title; }
            set
            {
                if (base.Title != value)
                {
                    string newValue = value.Length > maxTitleLength ? value.Substring(0, maxTitleLength) : value;   //ARS-20120310
                    base.Title = newValue;  // value;
                    OnPropertyChanged("Title");
                }
            }
        }

        [Browsable(true), Category("Appearance")]
        public XYChartSeriesPointer SeriesMarker
        {
            get { return seriesMarker; }
        }

        [Browsable(true), Category("Behavior")]
        public new bool Visible
        {
            get { return base.Visible; }
            set
            {
                if (base.Visible != value)
                {
                    base.Visible = value;

                    if (selected && !Visible)
                        chart.SetSelectedComponents((ICollection)points, SelectionTypes.Remove);

                    //OnPropertyChanged("Visible");
                }
                OnPropertyChanged("Visible");
            }
        }

        [Browsable(true), Category("Behavior")]
        public new bool ShowInLegend
        {
            get { return base.ShowInLegend; }
            set
            {
                if (base.ShowInLegend != value)
                {
                    base.ShowInLegend = value;
                    OnPropertyChanged("ShowInLegend");
                }
            }
        }

        //[Browsable(true), Category("Behavior")]
        //public new bool ShowInLegendZones
        //{
        //    get { return base.ShowInLegendZones; }
        //    set
        //    {
        //        if (base.ShowInLegendZones != value)
        //        {
        //            base.ShowInLegendZones = value;
        //            OnPropertyChanged("ShowInLegendZones");
        //        }
        //    }
        //}

        ////YFC 20140505
        //[Browsable(false)]
        //public IList<string> Zones
        //{
        //    get { return zones; }
        //    set { zones = value; }
        //}

        #endregion

        #region Public methods

        public new virtual XYChartSeriesPoint Add(double x, double y)
        {
            //ARS-20120325
            try
            {
                XYChartSeriesPoint xysp = new XYChartSeriesPoint(this, x, y);
                points.Add(xysp);
                //UpdateReferencePoint();

                xysp.PropertyChanged += xysp_PropertyChanged;   //ARS-20120121

                return xysp;
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
                throw ex;
            }
        }

        //ARS-20120121
        void xysp_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(sender, e);
            }
            
            ;  
        }

        public new void Delete(int index)
        {
            //ARS-20120325
            try
            {
                XYChartSeriesPoint point = points[index];

                point.PropertyChanged -= xysp_PropertyChanged;   //ARS-20120121

                points.RemoveAt(index);
                base.Delete(index);
                point.Dispose();
                UpdateReferencePoints();
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
                throw ex;
            }
        }

        public override void Delete(int index, int count, bool removeGap)
        {
            //ARS-20120325
            try
            {
                base.Delete(index, count, removeGap);
                for (int i = 0; i < count; i++)
                {
                    if (removeGap)
                    {
                        //ARS-20120121
                        XYChartSeriesPoint point = points[i];
                        point.PropertyChanged -= xysp_PropertyChanged;   //ARS-20120121
                        //end of ARS-20120121

                        points.RemoveAt(index);
                    }
                    else
                    {
                        points[i] = null;
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
                throw ex;
            }

        }

        public void Delete(string key)
        {
            //ARS-20120325
            try
            {
                if (points.Count > 0)
                {
                    for (int i = points.Count - 1; i >= 0; i--)
                    {
                        if (points[i].Key.Equals(key, StringComparison.CurrentCultureIgnoreCase)) // Key is not case sensitive
                        {
                            //ARS-20120121
                            XYChartSeriesPoint point = points[i];
                            point.PropertyChanged -= xysp_PropertyChanged;   //ARS-20120121
                            //end of ARS-20120121

                            Delete(i);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
                throw ex;
            }
        }

        public void SelectAllPoints()
        {
            setAllPointsSelectionStatus(true);
        }

        public void ResetSelectedPoints()
        {
            setAllPointsSelectionStatus(false);
        }

        public bool SelectSeriesPoint(string key)
        {
            XYChartSeriesPoint point = GetSeriesPoint(key);
            if (point != null)
            {
                point.Selected = true;
                return true;
            }
            return false;
        }

        public void SetAllPointsColor(Color color)
        {
            for (int i = 0; i < points.Count; i++)
            {
                points[i].Color = color;
            }
        }

        public override string ToString()
        {
            return base.Title;
        }

        public bool Contains(XYChartSeriesPoint point)
        {
            return points.Contains(point);
        }

        #endregion

        #region Event broadcast

        private void seriesMarker_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChangedEventArgs e = new PropertyChangedEventArgs(propertyName);
                PropertyChanged(this, e);
            }
        }

        #endregion

        #region ISelectable Members

        //public void Delete()
        //{            
        //}

        //public void Cut()
        //{            
        //}

        //public void Copy()
        //{
        //}

        [Browsable(false)]
        public bool Selected
        {
            get
            {
                return selected;
            }
            set
            {
                if (value != selected)
                {
                    selected = value;

                    // select all the points from this series
                    if (value)
                        Chart.SetSelectedComponents((ICollection)points, System.ComponentModel.Design.SelectionTypes.Add);
                }
            }
        }

        //public bool HasPropertiesDialog
        //{
        //    get { return true; }
        //}

        public System.Windows.Forms.DialogResult ShowPropertiesDialog()
        {
            return System.Windows.Forms.DialogResult.None;
        }

        //public virtual bool HasDeleteMethod
        //{
        //    get { return false; }
        //}

        public virtual string DisplayName
        {
            get { return "Series"; }
        }

        #endregion

        #region Utility

        /// <summary>
        /// Since indexer of base class is not consistent and the reference to SeriesXYChartPoint can be changed, 
        /// we need to update it everytime a point has been added.
        /// </summary>
        protected void UpdateReferencePoints()
        {
            List<XYChartSeriesPoint> newRefPoints = new List<XYChartSeriesPoint>();

            for (int i = 0; i < Count; i++)
            {
                for (int j = 0; j < points.Count; j++)
                {
                    //what if there is two overlapping points???
                    if (points[j].X == base[i].X && points[j].Y == base[i].Y && !newRefPoints.Contains(points[j]))
                    {
                        points[j].Point = base[i];
                        newRefPoints.Add(points[j]);
                        break;
                    }
                }
            }
            points = newRefPoints;
        }

        private void setAllPointsSelectionStatus(bool selected)
        {
            foreach (XYChartSeriesPoint sp in points)
            {
                sp.Selected = selected;
            }
        }

        private void shiftPoint(double newShiftValue, double oldShiftValue, bool isPressure)
        {
            newShiftValue = newShiftValue - oldShiftValue;

            foreach (XYChartSeriesPoint point in points)
            {
                if (isPressure)
                    point.X = point.X + newShiftValue;    
                else
                    point.Y = point.Y + newShiftValue;    
            }
        }

        /// <summary>
        /// Reset all Shift value to 0
        /// </summary>
        protected virtual void ResetShift()
        {
            //ARS-20120322  
            //shiftX = 0;
            //shiftY = 0;

            //SeriesPointShifting = true;
            //end of ARS-20120322  
            
        }

        /// <summary>
        /// Return a series point for certain key - return null if can't find it.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public XYChartSeriesPoint GetSeriesPoint(string key)
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i].Key.ToUpper() == key.ToUpper())
                {
                    return points[i];
                }
            }
            return null;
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
            Type t = GetType();
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Title"), "Title", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("SeriesMarker"), "Marker", "Appearance"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowInLegend"), "Show In Legend", "Behaviour", new BooleanTypeConverter())); //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Visible"), "Visible", "Behaviour", new BooleanTypeConverter())); //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShiftY"), "Shift Depth", "Behaviour"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("ShiftX"), "Shift Pressure", "Behaviour"));
            return pdc;
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        #endregion

        #region IEnumerable<XYChartSeriesPoint> Members

        public IEnumerator<XYChartSeriesPoint> GetEnumerator()
        {
            return points.GetEnumerator();
        }

        #endregion

        #region IEnumerable Members

        IEnumerator IEnumerable.GetEnumerator()
        {
            return points.GetEnumerator();
        }

        #endregion

        #region commented out

        //protected virtual void getmarkstip(markstip sender, markstipgettexteventargs e)
        //{
        //    string[] text = e.text.split(' ');
        //    //e.text = "x = " + text[0] + ", y = " + text[1];
        //    e.
        //}

        protected virtual void toolTip_GetText(MarksTip sender, MarksTipGetTextEventArgs e)
        {
            try
            {
                string[] text = e.Text.Split(' ');
                string xTitle = Chart.XAxis.TitleText;
                string yTitle = chart.YAxis.TitleText;
                if (!string.IsNullOrEmpty(Chart.XAxis.Unit))
                    xTitle = xTitle.Replace("(" + Chart.XAxis.Unit + ")", string.Empty);
                if (!string.IsNullOrEmpty(Chart.YAxis.Unit))
                    yTitle = yTitle.Replace("(" + Chart.YAxis.Unit + ")", string.Empty);

                string xUnit = Chart.XAxis.Unit;
                string yUnit = Chart.YAxis.Unit;
                xUnit = string.IsNullOrEmpty(xUnit) ? string.Empty : string.Format("({0})", xUnit);
                yUnit = string.IsNullOrEmpty(yUnit) ? string.Empty : string.Format("({0})", yUnit);


                e.Text = string.Format("{0} = {2}{4}, {1} = {3}{5}", xTitle, yTitle, text[0], text[1], xUnit, yUnit);
            }
            catch { }
        }


        #endregion

        #region IXYChartComponent Members


        public bool Selectable
        {
            get { return true; }
        }

        public bool Draggable
        {
            get { return false; }
        }

        public double Left
        {
            get
            {
                return MinXValue();
            }
            set
            {
                throw new NotSupportedException("the position of series cannot be set by Left Property");
            }
        }

        public double Top
        {
            get
            {
                return MinYValue();
            }
            set
            {
                throw new NotSupportedException("the position of series cannot be set by Left Property");
            }
        }


        public virtual Infragistics.Win.UltraWinToolbars.ToolBase[] GetContextMenuItems()
        {
            // no menu items....
            return new Infragistics.Win.UltraWinToolbars.ToolBase[0];
        }

        public new XYChart Chart
        {
            get { return chart; }
        }

        #endregion

    }
}
