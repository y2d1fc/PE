using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Drawing;
using Steema.TeeChart.Styles;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents marker's shape for XYChartSeries.
    /// </summary>
    public class XYChartSeriesPointer : Component
    {
        public event PropertyChangedEventHandler PropertyChanged;

        #region This instance's state

        private Color color;
        private int size;

        // the maximun an minimun size of series point
        public const int MAX_SIZE = 5;
        public const int MIN_SIZE = 1;

        #endregion

        #region Variables

        private SeriesPointer seriesPointer;    // Wrapped object

        #endregion

        #region Constructor

        public XYChartSeriesPointer(SeriesPointer sp)
        {
            seriesPointer = sp;
            color = seriesPointer.Brush.Color;
            size = seriesPointer.HorizSize;
        }

        #endregion

        #region Accessors

        [Browsable(true), Category("Appearance")]
        public Color Color
        {
            get { return color; }
            set
            {
                if (value != color)
                {
                    color = value;
                    seriesPointer.Brush.Color = color;
                    seriesPointer.Pen.Color = color;
                    seriesPointer.Color = color;
                    ((XYChartSeries)seriesPointer.Series).SetAllPointsColor(color);
                    OnPropertyChanged("Color");
                }
            }
        }

        [Browsable(true), Category("Appearance")]
        public int Size
        {
            get { return size; }
            set
            {
                if (size != value)
                {
                    // validate the new value for size
                    if (value > MAX_SIZE)
                        value = MAX_SIZE;
                    if (value < MIN_SIZE)
                        value = MIN_SIZE;

                    size = value;
                    seriesPointer.HorizSize = size;
                    seriesPointer.VertSize = size;
                    OnPropertyChanged("Size");
                }
            }
        }

        [Browsable(true)]
        public PointerStyles Shape
        {
            get { return seriesPointer.Style; }
            set
            {
                seriesPointer.Style = value;
                OnPropertyChanged("Shape");
            }
        }

        [Browsable(false)]
        public XYChartSeries Series
        {
            get
            {
                return (XYChartSeries)seriesPointer.Series;
            }
        }

        #endregion

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
