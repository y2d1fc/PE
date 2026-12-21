using System;
using System.ComponentModel;
using System.Drawing;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart
{
    /// <summary>
    /// Represents a wrapper for Steema's TextShape
    /// </summary>
    public class ChartTitle : Component, INotifyPropertyChanged
    {
        #region Variables
        private TextShape textShape;
        private XYChartFont xyChartFont;
        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Constructor
        public ChartTitle(TextShape ts)
        {
            this.textShape = ts;
            this.xyChartFont = new XYChartFont(textShape.Font);

            this.xyChartFont.PropertyChanged += new PropertyChangedEventHandler(xyChartFont_PropertyChanged);
        }
        #endregion

        #region Accessors
        public string Text
        {
            get { return textShape.Text; }
            set 
            {
                if (textShape.Text != value)
                {
                    textShape.Text = value;
                    OnPropertyChanged("Text");
                }
            }
        }

        [TypeConverter(typeof(BooleanTypeConverter))]   //ARS-Task18
        public bool Visible
        {
            get { return textShape.Visible; }
            set 
            {
                if (textShape.Visible != value)
                {
                    textShape.Visible = value;
                    OnPropertyChanged("Visible");
                }
            }
        }

        public Color ForeColor
        {
            get { return textShape.Font.Color; }
            set 
            {
                if (textShape.Font.Color != value)
                {
                    textShape.Font.Color = value;
                    OnPropertyChanged("ForeColor");
                }
            }
        }
        
        public XYChartFont Font
        {
            get { return xyChartFont; }
            set
            {
                xyChartFont.SetProperties(value);
            }
        }
        #endregion

        #region Event Handler & Event Broadcast
        private void xyChartFont_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
