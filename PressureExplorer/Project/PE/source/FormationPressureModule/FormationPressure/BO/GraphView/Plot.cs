using System.Collections;

using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
    /// <summary>
    /// Represents a Plot.
    /// </summary>
    public class Plot : BOBaseGuid
    {
        #region Private members

        private View view;
        private IList plotsSeries;
        private PlotAxisX xAxis;
        private PlotAxisY yAxis;
        private string chartLabel;
        private bool showChartLabel;
        private Font chartLabelFont;
        private int chartBackground;
        private bool showLegend;
        private Font legendFont;
        private int legendBackground;
        private int legendBorderColor;
        private byte legendHAlign;
        private byte legendVAlign;

        //YFC 20140414
        //Add Zones
        private bool showZones;
        private Font zonesFont;
        private int zonesBackground;
        private int zonesBorderColor;
        private byte zonesHAlign;
        private byte zonesVAlign;

        private bool showInterceptPoints;
        private bool showInterceptDepth;
        private bool showLabel;
        private int labelBackground;
        private int labelBorder;
        private byte labelHAlign;
        private byte labelVAlign;
        private string labelTitle;
        private int labelTitleMask;
        private Font labelTitleFont;
        private string labelSubTitle;
        private int labelSubTitleMask;
        private Font labelSubTitleFont;
        private string labelText;
        private int labelTextMask;
        private Font labelTextFont;
        private QtyPressure legendOffsetX;
        private QtyTVDepth legendOffsetY;
        private QtyPressure labelOffsetX;
        private QtyTVDepth labelOffsetY;

        ////YFC 20140414
        //private QtyPressure zonesOffsetX;
        //private QtyTVDepth zonesOffsetY;

        #endregion

        #region Constructor

        internal Plot()
        {
            //don't clone the parent object
            doNotCloneFields = new string[] { "view" };

            const int DefaultColor = 0xFFFFFF;

            plotsSeries = new ArrayList();
            
            xAxis = new PlotAxisX(this);
            yAxis = new PlotAxisY(this);

            showLegend = true;
            showChartLabel = false; //This for chart title?
            showLabel = true; // This for chart label ?
            chartBackground = DefaultColor;
            legendBackground = DefaultColor;
            labelBackground = DefaultColor;
            zonesBackground = DefaultColor; //YFC 20140414

            showInterceptDepth = true;
            showInterceptPoints = true;
            labelTitleMask = 0x00001F;

            legendOffsetX = new QtyPressure();
            legendOffsetY = new QtyTVDepth();
            labelOffsetX = new QtyPressure();
            labelOffsetY = new QtyTVDepth();

            //zonesOffsetX = new QtyPressure(); //YFC 20140414
            //zonesOffsetY = new QtyTVDepth(); //YFC 20140414
        }

        #endregion

        #region Accessors

        public View View
        {
            get { return view; }
            set
            {
                view = value;
            }
        }

        public IList PlotsSeries
        {
            get { return plotsSeries; }
            set { plotsSeries = value; }
        }

        public PlotAxisX XAxis
        {
            get { return xAxis; }
            set { xAxis = value; }
        }

        public PlotAxisY YAxis
        {
            get { return yAxis; }
            set { yAxis = value; }
        }

        public string ChartLabel
        {
            get { return chartLabel; }
            set 
            {
                chartLabel = StringTruncate(value, 50); 
            }
        }

        public bool ShowChartLabel
        {
            get { return showChartLabel; }
            set { showChartLabel = value; }
        }

        public Font ChartLabelFont
        {
            get
            {
                if (chartLabelFont == null)
                {
                    chartLabelFont = view.CreateFont();
                }
                return chartLabelFont;
            }
            set { chartLabelFont = value; }
        }

        public int ChartBackground
        {
            get { return chartBackground; }
            set { chartBackground = value; }
        }

        public bool ShowLegend
        {
            get { return showLegend; }
            set { showLegend = value; }
        }

        public Font LegendFont
        {
            get
            {
                if (legendFont == null)
                {
                    legendFont = view.CreateFont();
                }
                return legendFont;
            }
            set { legendFont = value; }
        }

        public int LegendBackground
        {
            get { return legendBackground; }
            set { legendBackground = value; }
        }

        public int LegendBorderColor
        {
            get { return legendBorderColor; }
            set { legendBorderColor = value; }
        }

        public byte LegendHAlign
        {
            get { return legendHAlign; }
            set { legendHAlign = value; }
        }

        public byte LegendVAlign
        {
            get { return legendVAlign; }
            set { legendVAlign = value; }
        }

        //YFC 20140414
        public bool ShowZones
        {
            get { return showZones; }
            set { showZones = value; }
        }

        //YFC 20140414
        public Font ZonesFont
        {
            get
            {
                if (zonesFont  == null)
                {
                    zonesFont = view.CreateFont();
                }
                return zonesFont;
            }
            set { zonesFont = value; }
        }

        public int ZonesBackground
        {
            get { return zonesBackground; }
            set { zonesBackground = value; }
        }

        public int ZonesBorderColor
        {
            get { return zonesBorderColor; }
            set { zonesBorderColor = value; }
        }

        public byte ZonesHAlign
        {
            get { return zonesHAlign; }
            set { zonesHAlign = value; }
        }

        public byte ZonesVAlign
        {
            get { return zonesVAlign; }
            set { zonesVAlign = value; }
        }
        //========================================

        public bool ShowInterceptPoints
        {
            get { return showInterceptPoints; }
            set { showInterceptPoints = value; }
        }

        public bool ShowInterceptDepth
        {
            get { return showInterceptDepth; }
            set { showInterceptDepth = value; }
        }

        public bool ShowLabel
        {
            get { return showLabel; }
            set { showLabel = value; }
        }

        public int LabelBackground
        {
            get { return labelBackground; }
            set { labelBackground = value; }
        }

        public int LabelBorder
        {
            get { return labelBorder; }
            set { labelBorder = value; }
        }

        public byte LabelHAlign
        {
            get { return labelHAlign; }
            set { labelHAlign = value; }
        }

        public byte LabelVAlign
        {
            get { return labelVAlign; }
            set { labelVAlign = value; }
        }

        public string LabelTitle
        {
            get { return labelTitle; }
            set 
            { 
                labelTitle = StringTruncate(value, 100); 
            }
        }

        public int LabelTitleMask
        {
            get { return labelTitleMask; }
            set { labelTitleMask = value; }
        }

        public Font LabelTitleFont
        {
            get
            {
                if (labelTitleFont == null)
                {
                    labelTitleFont = view.CreateFont();
                }
                return labelTitleFont;
            }
            set { labelTitleFont = value; }
        }

        public string LabelSubTitle
        {
            get { return labelSubTitle; }
            set 
            {  
                labelSubTitle = StringTruncate(value, 100); 
            }
        }

        public int LabelSubTitleMask
        {
            get { return labelSubTitleMask; }
            set { labelSubTitleMask = value; }
        }

        public Font LabelSubTitleFont
        {
            get
            {
                if (labelSubTitleFont == null)
                {
                    labelSubTitleFont = view.CreateFont();
                }
                return labelSubTitleFont;
            }
            set { labelSubTitleFont = value; }
        }

        public string LabelText
        {
            get { return labelText; }
            set 
            { 
                labelText = StringTruncate(value, 50); 
            }
        }

        public int LabelTextMask
        {
            get { return labelTextMask; }
            set { labelTextMask = value; }
        }

        public Font LabelTextFont
        {
            get
            {
                if (labelTextFont == null)
                {
                    labelTextFont = view.CreateFont();
                }
                return labelTextFont;
            }
            set { labelTextFont = value; }
        }

        public QtyPressure LegendOffsetX
        {
            get { return legendOffsetX; }
            set { legendOffsetX = value; }
        }

        public QtyTVDepth LegendOffsetY
        {
            get { return legendOffsetY; }
            set { legendOffsetY = value; }
        }

        public QtyPressure LabelOffsetX
        {
            get { return labelOffsetX; }
            set { labelOffsetX = value; }
        }

        public QtyTVDepth LabelOffsetY
        {
            get { return labelOffsetY; }
            set { labelOffsetY = value; }
        }

        //YFC 20140414
        //public QtyPressure ZonesOffsetX
        //{
        //    get { return zonesOffsetX; }
        //    set { zonesOffsetX = value; }
        //}

        //public QtyTVDepth ZonesOffsetY
        //{
        //    get { return zonesOffsetY; }
        //    set { zonesOffsetY = value; }
        //}

        #endregion

        public PlotSeries AddPlotSeries()
        {
            PlotSeries ps = new PlotSeries();
            ps.Plot = this;
            plotsSeries.Add(ps);
            return ps;
        }

        #region ICloneable override

        public override object Clone()
        {
            Plot p = base.Clone() as Plot;

            foreach (PlotSeries ps in p.PlotsSeries)
            {
                ps.Plot = p;
            }

            p.XAxis.Plot = p;
            p.YAxis.Plot = p;

            return p;
        }

        #endregion   
    }
}




