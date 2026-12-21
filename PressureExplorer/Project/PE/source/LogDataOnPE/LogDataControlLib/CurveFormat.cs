using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Xml.Serialization;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.Serialization;
using RWeb6.FW.Units;

namespace RWeb6.UI.Windows.LogDataControlLib
{
    [Serializable]
    //[XmlType("CurveFormat", Namespace=@"url:\\www.jawasoft.com\RWeb\LogCurveModule\CurveFormat")]
    public class CurveFormat : INotifyPropertyChanged
    {
        private string curveName;
        private string curveType;
        //private Guid groupLogId;

        //Add curveID 
        //YFC 20140307
        private Guid curveID;


        private Color curveColor;
        private bool showLegend;
        private CurveModeEnum curveMode;
        private WrapMode wrapMode;
        private double? xMax = null;
        private double? xMin = null;
        private Unit xAxisUnit;
        private int weight;
        private bool inversed = false;
        private int axisDivision = 2;
        private DashStyle curveLineStyle = DashStyle.Solid;

        //AS-20130815 add new properties
        private double logarithmicBase = 10;

        #region properties

        [XmlAttribute("Name")]
        public string CurveName
        {
            get { return curveName; }
            set
            {
                curveName = value;
                OnPropertyChanged("CurveName");
            }
        }

        [XmlElement("XAxisMinimumValue")]
        public double? XMin
        {
            get { return xMin; }
            set
            {
                xMin = value;
                OnPropertyChanged("XMin");
            }
        }

        [XmlElement("XAxisMaximumValue")]
        public double? XMax
        {
            get { return xMax; }
            set
            {
                xMax = value;
                OnPropertyChanged("XMax");
            }
        }

        [XmlAttribute]
        public DashStyle CurveLineStyle
        {
            get { return curveLineStyle; }
            set
            {
                curveLineStyle = value;
                OnPropertyChanged("CurveLineStyle");
            }
        }

        [XmlIgnore]
        public Unit XAxisUnit
        {
            get { return xAxisUnit; }
            set
            {
                if (xAxisUnit != value)
                {
                    xAxisUnit = value;
                    OnPropertyChanged("XAxisUnit");
                }
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [XmlAttribute("XAxisUnit")]
        public string XAxisUnitUnitName
        {
            get
            {
                if (xAxisUnit != null)
                    return xAxisUnit.UnitName;
                else
                    return string.Empty;
            }
            set
            {
                XAxisUnit = UnitFactory.CreateUnit(value);
            }

        }

        [XmlAttribute]
        public bool ShowLegend
        {
            get { return showLegend; }
            set
            {
                showLegend = value;
                OnPropertyChanged("ShowLegend");
            }
        }

        [XmlIgnore]
        public Color CurveColor
        {
            get { return curveColor; }
            set
            {
                curveColor = value;
                OnPropertyChanged("CurveColor");
            }
        }

        [XmlAttribute("CurveColor")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string CurveHTMLColor
        {
            get { return ColorTranslator.ToHtml(CurveColor); }
            set { CurveColor = ColorTranslator.FromHtml(value); }
        }

        [XmlAttribute]
        public string CurveType
        {
            get { return curveType; }
            set
            {
                curveType = value;
                OnPropertyChanged("CurveType");
            }
        }

        //Add Property Curve ID
        //YFC 20140307
        [XmlAttribute]
        public Guid CurveID
        {
            get { return curveID ; }
            set
            {
                curveID = value;
                OnPropertyChanged("CurveID");
            }
        }

        [XmlAttribute]
        public int Weight
        {
            get { return weight; }
            set
            {
                weight = value;
                OnPropertyChanged("Weight");
            }
        }

        [XmlAttribute]
        public CurveModeEnum CurveMode
        {
            get { return curveMode; }
            set
            {
                curveMode = value;
                OnPropertyChanged("CurveMode");
            }
        }

        [XmlAttribute]
        public WrapMode WrapMode
        {
            get { return wrapMode; }
            set
            {
                wrapMode = value;
                OnPropertyChanged("WrapMode1");
            }
        }

        [XmlAttribute]
        public bool Inversed
        {
            get { return inversed; }
            set
            {
                inversed = value;
                OnPropertyChanged("Inversed");
            }
        }

        [XmlAttribute]
        public int AxisDivision
        {
            get { return axisDivision; }
            set
            {
                axisDivision = value;
                OnPropertyChanged("AxisDivision");

            }
        }

        //AS-20130815
        [XmlAttribute]
        public double LogarithmicBase
        {
            get { return logarithmicBase; }
            set
            {
                logarithmicBase = value;
                OnPropertyChanged("LogarithmicBase");
            }
        }


        //[XmlAttribute]
        //public Guid GroupLogId
        //{
        //    get { return groupLogId; }
        //    set
        //    {
        //        groupLogId = value;
        //        OnPropertyChanged("GroupLogId");
        //    }
        //}


        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        public static void Copy(CurveFormat original, CurveFormat destination)
        {
            destination.CurveName = original.CurveName;
            destination.CurveColor = original.CurveColor;
            destination.CurveLineStyle = original.CurveLineStyle;
            destination.CurveMode = original.CurveMode;
            destination.CurveType = original.CurveType;
            destination.Inversed = original.Inversed;
            destination.ShowLegend = original.ShowLegend;
            destination.Weight = original.Weight;
            destination.WrapMode = original.WrapMode;
            destination.XAxisUnit = original.XAxisUnit;
            destination.AxisDivision = original.AxisDivision;
            destination.XMax = original.XMax;
            destination.XMin = original.XMin;

            //YFC 20140307
            destination.curveID = original.curveID;
        }

    }

    #region Enum

    public enum CurveModeEnum
    {
        Linear, Log
    }

    public enum WrapMode
    {
        None, Backup, Wrap
    }

    #endregion
}
