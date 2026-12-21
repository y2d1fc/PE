using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Xml.Serialization;
using RWeb6.BO.LogData;
using System.Drawing.Drawing2D;


namespace RWeb6.UI.Windows.LogDataControlLib
{
    [Serializable]
    [XmlType(Namespace = FormatManager.FORMAT_NAMESPACE)]
    public class Format : INotifyPropertyChanged
    {
        private BindingList<CurveFormat> curveFormats;
        //private BindingList<CurveFormat> curveSaveFormats;

        private Guid groupLogId;
        private Color backgroundColor;
        private int verticalGridLines;
        private Color verticalGridLineColor;
        private DashStyle verticalGridLineStyle;

        private static readonly Color[] CURVE_COLORS = new Color[] { Color.Red, Color.Green, Color.Blue };
        private Guid id;
        private AxisTickMark pressureIndicator;

        //AS-20130815
        private bool logarithmic = false;

        #region Contructor

        public Format()
        {

            curveFormats = new BindingList<CurveFormat>();
            //curveSaveFormats = new BindingList<CurveFormat>();

            //initialize the format with default values
            backgroundColor = Color.White;
            verticalGridLines = 4;
            verticalGridLineColor = Color.Gray;
            verticalGridLineStyle = DashStyle.DashDotDot;
            pressureIndicator = new AxisTickMark();
        }

        #endregion

        #region Properties

        // ignore the id since we save format as a file?
        [XmlIgnore()]
        public Guid ID
        {
            get { return id; }
            set { id = value; }
        }

        [XmlArrayItem(ElementName = "Curve", Type = typeof(CurveFormat), IsNullable = true)]
        [XmlArray(ElementName = "CurveFormats")]
        public BindingList<CurveFormat> CurveFormats
        {
            get { return curveFormats; }
            // the setter is for xml deserilization
            set { curveFormats = value; }
        }

        //[XmlArrayItem(ElementName = "Curve", Type = typeof(CurveFormat), IsNullable = true)]
        //[XmlArray(ElementName = "CurveSaveFormats")]
        //public BindingList<CurveFormat> CurveSaveFormats
        //{
        //    get { return curveSaveFormats; }
        //    set { curveSaveFormats = value; }
        //}

        [XmlIgnore]
        public Color BackgroundColor
        {
            get { return backgroundColor; }
            set
            {
                backgroundColor = value;
                OnPropertyChanged("BackgroundColor");
            }
        }

        [XmlAttribute("BackgroundColor")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string BackgroundHTMLColor
        {
            get { return ColorTranslator.ToHtml(BackgroundColor); }
            set { BackgroundColor = ColorTranslator.FromHtml(value); }
        }

        [XmlAttribute]
        public DashStyle VerticalGridLineStyle
        {
            get { return verticalGridLineStyle; }
            set
            {
                verticalGridLineStyle = value;
                OnPropertyChanged("VerticalGridLineStyle");
            }
        }

        [XmlIgnore()]
        public Color VerticalGridLineColor
        {
            get { return verticalGridLineColor; }
            set
            {
                verticalGridLineColor = value;
                OnPropertyChanged("VerticalGridLineColor");
            }
        }

        [XmlAttribute("VerticalGridLineColor")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string VerticalGridLineHTMLColor
        {
            get { return ColorTranslator.ToHtml(VerticalGridLineColor); }
            set { VerticalGridLineColor = ColorTranslator.FromHtml(value); }
        }

        [XmlAttribute]
        public int VerticalGridLines
        {
            get { return verticalGridLines; }
            set
            {
                verticalGridLines = value;
                OnPropertyChanged("VerticalGridLines");
            }
        }

        [XmlAttribute]
        public Guid GroupLogId
        {
            get { return groupLogId; }
            set
            {
                groupLogId = value;
                OnPropertyChanged("GroupLogId");
            }
        }

        [XmlElement("PressureIndicator")]
        public AxisTickMark PresssureIndicator
        {
            get { return pressureIndicator; }
            set
            {
                pressureIndicator = value;
                OnPropertyChanged("PresssureIndicator");
            }
        }

        //AS-20130815
        [XmlAttribute]
        public bool Logarithmic
        {
            get { return logarithmic; }
            set 
            { 
                logarithmic = value;
                OnPropertyChanged("Logarithmic");
            }
        }
	

        #endregion

        #region public methods

        public static Format DefaultFormat
        {
            get
            {
                return new Format();
            }
        }

        public CurveFormat GetCurveFormatByName(string curveName)
        {
            //TODO: how to identify the curve format? by curve name and curve type? 
            foreach (CurveFormat cf in curveFormats)
            {
                if (cf.CurveName  == curveName)
                    return cf;
            }

            return null;
        }

        //public CurveFormat GetCurveFormatByID(Guid curveID)
        //{
        //    //TODO: how to identify the curve format? by curve name and curve type? 
        //    foreach (CurveFormat cf in curveFormats)
        //    {
        //        //if (cf.CurveName == curveName)
        //        //    return cf;

        //        if (cf.CurveID  == curveID)
        //            return cf;
        //    }

        //    return null;
        //}

        public CurveFormat GetCurveFormatByType(string curveType)
        {
            //TODO: how to identify the curve format? by curve name and curve type? 
            foreach (CurveFormat cf in curveFormats)
            {
                if (cf.CurveType == curveType)
                    return cf;
            }

            return null;
        }

        public CurveFormat AddNewCurveFormat(string curveName, Guid curveID)
        {
            CurveFormat newCurveFormat = new CurveFormat();
            newCurveFormat.CurveName = curveName;
            newCurveFormat.CurveColor = CURVE_COLORS[this.CurveFormats.Count % 3];
            newCurveFormat.CurveType = curveName;

            //YFC 20140308, New curve untuk curve id di isi dengan curveid yang dipassing
            newCurveFormat.CurveID = curveID;
            this.CurveFormats.Add(newCurveFormat);
            return newCurveFormat;
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region static methods

        public static void Copy(Format original, Format destination)
        {
            destination.BackgroundColor = original.BackgroundColor;
            destination.VerticalGridLineColor = original.VerticalGridLineColor;
            destination.VerticalGridLines = original.VerticalGridLines;
            destination.VerticalGridLineStyle = original.VerticalGridLineStyle;
            AxisTickMark.Copy(original.PresssureIndicator, destination.PresssureIndicator);
        }

        #endregion
    }
}
