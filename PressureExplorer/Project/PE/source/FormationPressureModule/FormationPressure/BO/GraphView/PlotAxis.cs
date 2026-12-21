using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
    /// <summary>
    /// PlotAxis
    /// </summary>
    public abstract class PlotAxis : BOBaseGuid
    {
        #region Private Members

        private Plot plot;
        private int axisColor;
        private byte axisLineStyle;
        private byte axisTickMark;
        private byte decimals;
        private bool logscale;
        private int minorAxisColor;
        private byte minorAxisLineStyle;
        private byte minoraxistickmark;
        private bool reverseAxis;
        private bool showGridLines;
        private bool showMinorGridLines;
        private bool showScale;
        private Font axisFont;
        protected QtyBase unit;
        protected QtyBase minorUnit;
        protected QtyBase axisMax;
        protected QtyBase axisMin;

        private QtyBase defaultMin;
        private QtyBase defaultMax;


        #endregion

        #region Constructor

        protected PlotAxis()
        {
            //don't clone the parent object
            doNotCloneFields = new string[] { "plot" };

            showGridLines = true;
            showMinorGridLines = true;
            showScale = true;
            minorAxisColor = 0xFFC0C0;
        }

        #endregion

        #region Accessors

        public Plot Plot
        {
            get { return plot; }
            set
            {
                plot = value;

                if (AxisFont != null && plot.View != null)
                {
                    AxisFont.View = plot.View;
                }
            }
        }

        public int AxisColor
        {
            get { return axisColor; }
            set
            {
                axisColor = value;
            }
        }

        public byte AxisLineStyle
        {
            get { return axisLineStyle; }

            set
            {
                axisLineStyle = value;
            }
        }

        public byte AxisTickMark
        {
            get { return axisTickMark; }

            set
            {
                axisTickMark = value;
            }
        }

        public byte Decimals
        {
            get { return decimals; }

            set
            {
                decimals = value;
            }
        }

        public bool LogScale
        {
            get { return logscale; }
            set
            {
                logscale = value;
            }
        }

        public int MinorAxisColor
        {
            get { return minorAxisColor; }
            set
            {
                minorAxisColor = value;
            }
        }

        public byte MinorAxisLineStyle
        {
            get { return minorAxisLineStyle; }

            set
            {
                minorAxisLineStyle = value;
            }
        }

        public byte MinorAxisTickMark
        {
            get { return minoraxistickmark; }

            set
            {
                minoraxistickmark = value;
            }
        }

        public bool ReverseAxis
        {
            get { return reverseAxis; }
            set
            {
                reverseAxis = value;
            }
        }

        public bool ShowGridlines
        {
            get { return showGridLines; }
            set
            {
                showGridLines = value;
            }
        }

        public bool ShowMinorGridlines
        {
            get { return showMinorGridLines; }
            set
            {
                showMinorGridLines = value;
            }
        }

        public bool ShowScale
        {
            get { return showScale; }
            set
            {
                showScale = value;
            }
        }

        public Font AxisFont
        {
            get
            {
                if (axisFont == null && plot != null && plot.View != null)
                {
                    axisFont = plot.View.CreateFont();
                    axisFont.FontBold = true;
                }

                return axisFont;
            }
            set
            {
                axisFont = value;
            }
        }

        public QtyBase Unit
        {
            get { return unit; }
            set { unit = value; }
        }

        public QtyBase MinorUnit
        {
            get { return minorUnit; }
            set { minorUnit = value; }
        }

        public QtyBase AxisMax
        {
            get { return axisMax; }
            set { axisMax = value; }
        }

        public QtyBase AxisMin
        {
            get { return axisMin; }
            set { axisMin = value; }
        }

        public QtyBase DefaultMax // should initialize these two properties in the derived class
        {
            get { return defaultMax; }
            set { defaultMax = value; }
        }

        public QtyBase DefaultMin
        {
            get { return defaultMin; }
            set { defaultMin = value; }
        }

        #endregion

        #region Method

        internal void SetUnit(RWeb6.FW.Units.Unit unit)
        {
            axisMax.Unit = unit;
            axisMin.Unit = unit;
            this.unit.Unit = unit;
            minorUnit.Unit = unit;
            defaultMax.Unit = unit;
            defaultMin.Unit = unit;
        }

        #endregion
    }
}
