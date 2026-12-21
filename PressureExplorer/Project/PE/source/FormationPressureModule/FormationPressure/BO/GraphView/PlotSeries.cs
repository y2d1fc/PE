using System;

using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Module;
using RWeb.Wireline.Interface;
using RWeb6.BO.Wireline;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// Represents a series in FormationPressure graph.
	/// </summary>
	public class PlotSeries : BOBaseGuid
	{
		#region Private members

		private Plot plot;
		private string seriesID;
		private byte dataLabelContents;
		private Font dataLabelFont;
		private byte dataLabelHzPos;
		private byte dataLabelVtPos;
		private int lineColor;
		private byte lineSize;
		private byte lineStyle;
		private bool locked;
		private bool markerBorder;
		private int markerBorderColor;
		private double scaleMaxX;
		private double scaleMinX;
		private bool scaleXReverse;
		private string seriesLabel;
		private byte seriesShape;
		private int seriesShapeColor;
		private byte seriesShapeSize;
		private bool showDataLabel;
		private bool showInLegend;
		private bool showLine;
		private bool showMarkers;
		private bool showTrendLine;
		private bool specialSeries;
		private double trendA_X;
		private double trendA_Y;
		private double trendB_X;
		private double trendB_Y;
		private int trendForecastBack;
		private int trendForecastFore;
		private int trendlineColor;
		private string trendlineLabel;
		private byte trendlineSize;
		private byte trendlineStyle;
		private bool visible;
		private bool canShift;
		private QtyTVDepth shiftDepth;
		private QtyPressure shiftPressure;
        private string zone;

		#endregion

		#region Constructor
		
		internal PlotSeries()
		{
            //don't clone the parent
            doNotCloneFields = new string[] { "plot" };

			//dataLabelFont = new Font();
			shiftDepth = new QtyTVDepth();
			shiftPressure = new QtyPressure();
			seriesShapeColor = 0x000080;
            seriesShapeSize = 3;
            showInLegend = true;
            visible = true;
            //zone = string.Empty;
		}

		#endregion

		#region Accessors

		public Plot Plot
		{
			get { return plot; }
			set { plot = value; }
		}

    // SeriesID format is <H/P/O><Hole ID> ((H)ydrostatic, (P)ressure, (O)utlier)
    public string SeriesID              
		{
			get { return seriesID; }
			set { seriesID = value; }
		}

        public string Zone
        {
            get { return zone; }
            set { zone = value; }
        }

		public byte DataLabelContents
		{
			get { return dataLabelContents; }
			set { dataLabelContents = value; }
		}

		public Font DataLabelFont
		{
			get 
			{ 
				if(dataLabelFont == null)
				{
					dataLabelFont = plot.View.CreateFont();
				}
				return dataLabelFont; 
			}
			set { dataLabelFont = value; }
		}

		public byte DataLabelHzPos
		{
			get { return dataLabelHzPos; }
			set { dataLabelHzPos = value; }
		}

		public byte DataLabelVtPos
		{
			get { return dataLabelVtPos; }
			set { dataLabelVtPos = value; }
		}

		public int LineColor
		{
			get { return lineColor; }
			set { lineColor = value; }
		}

		public byte LineSize
		{
			get { return lineSize; }
			set { lineSize = value; }
		}

		public byte LineStyle
		{
			get { return lineStyle; }
			set { lineStyle = value; }
		}

		public bool Locked
		{
			get { return locked; }
			set { locked = value; }
		}

		public bool MarkerBorder
		{
			get { return markerBorder; }
			set { markerBorder = value; }
		}

		public int MarkerBorderColor
		{
			get { return markerBorderColor; }
			set { markerBorderColor = value; }
		}

		public double ScaleMaxX
		{
			get { return scaleMaxX; }
			set { scaleMaxX = value; }
		}

		public double ScaleMinX
		{
			get { return scaleMinX; }
			set { scaleMinX = value; }
		}

		public bool ScaleXReverse
		{
			get { return scaleXReverse; }
			set { scaleXReverse = value; }
		}

		public string SeriesLabel
		{
			get { return seriesLabel; }
			set 
            { 
                seriesLabel = StringTruncate(value, 50); 
            }
		}

		public byte SeriesShape
		{
			get { return seriesShape; }
			set { seriesShape = value; }
		}

		public int SeriesShapeColor
		{
			get { return seriesShapeColor; }
			set 
            { 
                seriesShapeColor = value;
                //OnPropertyChanged("SeriesShapeColor");
            }
		}

		public byte SeriesShapeSize
		{
			get { return seriesShapeSize; }
			set 
            { 
                seriesShapeSize = value;
                //OnPropertyChanged("SeriesShapeSize");
            }
		}

		public bool ShowDataLabel
		{
			get { return showDataLabel; }
			set { showDataLabel = value; }
		}

		public bool ShowInLegend
		{
			get { return showInLegend; }
			set { showInLegend = value; }
		}

		public bool ShowLine
		{
			get { return showLine; }
			set { showLine = value; }
		}

		public bool ShowMarkers
		{
			get { return showMarkers; }
			set { showMarkers = value; }
		}

		public bool ShowTrendLine
		{
			get { return showTrendLine; }
			set { showTrendLine = value; }
		}

		public bool SpecialSeries
		{
			get { return specialSeries; }
			set { specialSeries = value; }
		}

		public double TrendA_X
		{
			get { return trendA_X; }
			set { trendA_X = value; }
		}

		public double TrendA_Y
		{
			get { return trendA_Y; }
			set { trendA_Y = value; }
		}

		public double TrendB_X
		{
			get { return trendB_X; }
			set { trendB_X = value; }
		}

		public double TrendB_Y
		{
			get { return trendB_Y; }
			set { trendB_Y = value; }
		}

		public int TrendForecastBack
		{
			get { return trendForecastBack; }
			set { trendForecastBack = value; }
		}

		public int TrendForecastFore
		{
			get { return trendForecastFore; }
			set { trendForecastFore = value; }
		}

		public int TrendlineColor
		{
			get { return trendlineColor; }
			set { trendlineColor = value; }
		}

		public string TrendlineLabel
		{
			get { return trendlineLabel; }
			set 
            { 
                trendlineLabel = StringTruncate(value, 50); 
            }
		}

		public byte TrendlineSize
		{
			get { return trendlineSize; }
			set { trendlineSize = value; }
		}

		public byte TrendlineStyle
		{
			get { return trendlineStyle; }
			set { trendlineStyle = value; }
		}

		public bool Visible
		{
			get { return visible; }
			set 
            { 
                visible = value;
                //OnPropertyChanged("Visible");
            }
		}

		public bool CanShift
		{
			get { return canShift; }
			set { canShift = value; }
		}

		public QtyTVDepth ShiftDepth
		{
			get { return shiftDepth; }
			set { shiftDepth = value; }
		}

		public QtyPressure ShiftPressure
		{
			get { return shiftPressure; }
			set { shiftPressure = value; }
		}

		#endregion
    }
}
