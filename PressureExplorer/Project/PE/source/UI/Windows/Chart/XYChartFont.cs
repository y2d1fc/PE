using System;
using System.ComponentModel;
using Steema.TeeChart.Drawing;
using System.Drawing;


namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Wrapper class for Steema.TeeChart.Drawing.CharFont
    /// </summary>
    public class XYChartFont:Component,INotifyPropertyChanged
    {
        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Variables

        private ChartFont chartFont;

        #endregion

        #region Constructor

        public XYChartFont(ChartFont chartFont)
        {
            this.chartFont = chartFont;
        }

        #endregion

        #region Accessors

        [DisplayName("Name")]
        [EditorAttribute(typeof(System.Drawing.Design.FontNameEditor), typeof(System.Drawing.Design.UITypeEditor))]
        [TypeConverter(typeof(FontConverter.FontNameConverter)), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FontName
        {
            get { return chartFont.Name; }
            set
            {
                if (chartFont.Name != value)
                {
                    chartFont.Name = value;
                    OnPropertyChanged("FontName");
                }
            }
        }

        [DisplayName("Size")]
        public int FontSize
        {
            get { return chartFont.Size; }
            set
            {
                if (chartFont.Size != value)
                {
                    chartFont.Size = value;
                    OnPropertyChanged("FontSize");
                }
            }
        }

        [DisplayName("Color")]
        public Color FontColor
        {
            get { return chartFont.Color; }
            set
            {
                if (chartFont.Color != value)
                {
                    chartFont.Color = value;
                    OnPropertyChanged("FontColor");
                }
            }
        }

        [DisplayName("Bold")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontBold
        {
            get { return chartFont.Bold; }
            set
            {
                if (chartFont.Bold != value)
                {
                    chartFont.Bold = value;
                    OnPropertyChanged("FontBold");
                }
            }
        }

        [DisplayName("Italic")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontItalic
        {
            get { return chartFont.Italic; }
            set
            {
                if (chartFont.Italic != value)
                {
                    chartFont.Italic = value;
                    OnPropertyChanged("FontItalic");
                }
            }
        }

        [DisplayName("Underline")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontUnderline
        {
            get { return chartFont.Underline; }
            set
            {
                if (chartFont.Underline != value)
                {
                    chartFont.Underline = value;
                    OnPropertyChanged("FontUnderline");
                }
            }
        }

        [DisplayName("Strikeout")]
        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool FontStrikethru
        {
            get { return chartFont.Strikeout; }
            set
            {
                if (chartFont.Strikeout != value)
                {
                    chartFont.Strikeout = value;
                    OnPropertyChanged("FontStrikethru");
                }
            }
        }

        //TODO: Task18
        [Browsable(false)]
        public Font DrawingFont     
        {
            get { return chartFont.DrawingFont; }
        }

        /// <summary>
        /// Set Font sizing as em-size float for text to enable use of Font.Unit
        /// </summary>
        [Browsable(false)]
        public float FontFloatSize
        {
            get { return chartFont.SizeFloat; }
            set { chartFont.SizeFloat = value; }
        }

        /// <summary>
        /// ChartFont reference for this object
        /// </summary>
        [Browsable(false)]
        public ChartFont ChartFont
        {
            get { return chartFont; }
        }
        
        #endregion

        #region Methods

        internal void SetProperties(XYChartFont xyChartFont)
        {
            FontName = xyChartFont.FontName;
            FontSize = xyChartFont.FontSize;
            FontColor = xyChartFont.FontColor;
            FontBold = xyChartFont.FontBold;
            FontItalic = xyChartFont.FontItalic;
            FontUnderline = xyChartFont.FontUnderline;
            FontStrikethru = xyChartFont.FontStrikethru;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
