using System;
using RWeb6.BO.Wireline;
using System.Reflection;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;
using System.Drawing;
using RWeb6.FW.Persistence;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// the types of series on the chart
    /// </summary>
    [Flags]
    public enum PressureDepthSeriesType
    {
        None = 0,
        FISP = 1,
        HydrostaticAfter = 2,
        HydrostaticBefore = 4,
        ISIP = 8,
        Outlier = 16,
        MinimumPressurePsia = 32
    }

    /// <summary>
    /// represent series in pressure vs depth chart 
    /// the information of how the series points are plotted
    /// </summary>
    public class PressureDepthSeries : IEquatable<PressureDepthSeries>
    {
        #region private fields

        readonly PressureDepthSeriesType plotType;
        readonly WirelineRun wirelineRun;
        readonly LWDRun lwdRun;
        //string zone;

        private static readonly PlotSeriesShape[] shapes = (PlotSeriesShape[])Enum.GetValues(typeof(PlotSeriesShape));
        private static int currentShapeIndex;

        private static readonly PlotSeriesColor[] seriesColors = (PlotSeriesColor[])Enum.GetValues(typeof(PlotSeriesColor));

        #endregion

        public const string HydrostaticAfter = "Hyd After";
        public const string HydrostaticBefore = "Hyd Before";
        public const string ISIP = "ISIP";
        public const string Outlier = "Outlier";
        public const string MinimumPressurePsia = "Min Press PSIA";

        public PressureDepthSeries(WirelineRun wirelineRun, PressureDepthSeriesType plotType) //, string selectedZone)
        {
            this.wirelineRun = wirelineRun;

            // accept only one type, like (FISP | HydrostaticAfter) is not allowed
            checkSingleTypeInEnum(plotType);
            this.plotType = plotType;
            //if (selectedZone != null)
            //    this.zone = selectedZone;
        }

        public PressureDepthSeries(LWDRun lwdRun, PressureDepthSeriesType plotType) //, string selectedZone)
        {
            this.lwdRun = lwdRun;

            // accept only one type, like (FISP | HydrostaticAfter) is not allowed
            checkSingleTypeInEnum(plotType);
            this.plotType = plotType;
        }

        //public PressureDepthSeries(WirelineRun wirelineRun, PressureDepthSeriesType plotType)
        //{
        //    PressureDepthSeries(wirelineRun, plotType, "");
        //}

        #region Properties

        public WirelineRun WirelineRun
        {
            get { return wirelineRun; }
        }

        public PressureDepthSeriesType PlotType
        {
            get { return plotType; }
        }

        //public string Zone
        //{
        //    get { return zone; }
        //    set { zone = value; }
        //}

        public string SeriesLabel
        {
            get
            {
                string wellType = string.Empty;
                string label = string.Empty;

                if (wirelineRun.RunType == "LWD")
                {
                    wellType = wirelineRun.LWDRun.SideTrack.WellType.Trim();
                    label = "L-" + wirelineRun.LWDRun.SideTrack.Well.WellName.Trim() + " " + ((wellType != "Main") ? wellType : string.Empty);
                    label = string.Format("{0}, Run {1}", label.Trim(), wirelineRun.RunNumber);
                }
                else
                {
                    wellType = wirelineRun.WirelineSuite.SideTrack.WellType.Trim();
                    label = "W-" + wirelineRun.WirelineSuite.SideTrack.Well.WellName.Trim() + " " + ((wellType != "Main") ? wellType : string.Empty);
                    label = string.Format("{0}, Suite {1}, Run {2}", label.Trim(), wirelineRun.WirelineSuite.Suite, wirelineRun.RunNumber);
                }
                
                switch (plotType)
                {
                    case PressureDepthSeriesType.None:
                        break;
                    case PressureDepthSeriesType.FISP:
                        break;
                    case PressureDepthSeriesType.HydrostaticAfter:
                        label = HydrostaticAfter + " " + label;
                        break;
                    case PressureDepthSeriesType.HydrostaticBefore:
                        label = HydrostaticBefore + " " + label;
                        break;
                    case PressureDepthSeriesType.ISIP:
                        label = ISIP + " " + label;
                        break;
                    case PressureDepthSeriesType.Outlier:
                        label = Outlier + " " + label;
                        break;
                    case PressureDepthSeriesType.MinimumPressurePsia:
                        label = MinimumPressurePsia + " " + label;
                        break;
                    default:
                        break;
                }

                return label.Trim();
            }
        }

        /// <summary>
        ///  the property of FormationPressureData, which value will be plotted to X axis
        /// </summary>
        internal protected PropertyInfo XProperty
        {
            get
            {
                PropertyInfo xProperty;
                switch (plotType)
                {
                    case PressureDepthSeriesType.None:
                        xProperty = null;
                        break;
                    case PressureDepthSeriesType.FISP:
                        xProperty = typeof(FormationPressureData).GetProperty("FsipPsia");
                        break;
                    case PressureDepthSeriesType.HydrostaticAfter:
                        xProperty = typeof(FormationPressureData).GetProperty("HydrostaticAfterPsia");
                        break;
                    case PressureDepthSeriesType.HydrostaticBefore:
                        xProperty = typeof(FormationPressureData).GetProperty("HydrostaticBeforePsia");
                        break;
                    case PressureDepthSeriesType.ISIP:
                        xProperty = typeof(FormationPressureData).GetProperty("IsipPsia");
                        break;
                    case PressureDepthSeriesType.Outlier:
                        xProperty = typeof(FormationPressureData).GetProperty("FsipPsia");
                        break;
                    case PressureDepthSeriesType.MinimumPressurePsia:
                        xProperty = typeof(FormationPressureData).GetProperty("MinimumPressurePsia");
                        break;
                    default:
                        xProperty = null;
                        break;
                }

                return xProperty;
            }
        }

        internal protected PropertyInfo YProperty
        {
            get { return typeof(FormationPressureData).GetProperty("PretestTVDSS"); }
        }

        /// <summary>
        /// the key of the series is (type + wirelineRun.ID)
        /// </summary>
        public string SeriesKey
        {
            get { return GetSeriesKeySymbolChar(PlotType) + wirelineRun.ID.ToString("B").ToUpper(); }
        }

        #endregion

        #region public methods

        public string GetPointKey(FormationPressureData data)
        {
            return GetSeriesKeySymbolChar(PlotType) + data.ID.ToString("B").ToUpper();
        }

        public string GetPointKey(FormationLWDPressureData data)
        {
            return GetSeriesKeySymbolChar(PlotType) + data.ID.ToString("B").ToUpper();
        }

        public void InitializePlotSeries(PlotSeries ps)
        {
            ps.SeriesID = SeriesKey;
            ps.SeriesLabel = SeriesLabel;
            
            //ps.SeriesShape = (byte)GetNextShape();
            //ps.SeriesShapeColor = PressureChart.ConvertToViewColor(GetNextColor());

            //added by wahyu
            ps.SeriesShape = (byte)GetShape(plotType);
        }

        #endregion

        #region static utilities

        /// <summary>
        /// the Charecter to indicate the type of series in database
        /// consistent with RWeb5 database
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static char GetSeriesKeySymbolChar(PressureDepthSeriesType type)
        {
            // accept only one type, like (FISP | HydrostaticAfter) combination is not allowed
            checkSingleTypeInEnum(type);

            char typeSymbol;
            switch (type)
            {
                case PressureDepthSeriesType.None:
                    typeSymbol = 'N';
                    break;
                case PressureDepthSeriesType.FISP:
                    typeSymbol = 'P';
                    break;
                case PressureDepthSeriesType.HydrostaticAfter:
                    typeSymbol = 'H';
                    break;
                case PressureDepthSeriesType.HydrostaticBefore:
                    typeSymbol = 'B';
                    break;
                case PressureDepthSeriesType.ISIP:
                    typeSymbol = 'I';
                    break;
                case PressureDepthSeriesType.Outlier:
                    typeSymbol = 'O';
                    break;
                case PressureDepthSeriesType.MinimumPressurePsia:
                    typeSymbol = 'M';
                    break;
                default:
                    typeSymbol = 'P';
                    break;
            }

            return typeSymbol;
        }

        public static PressureDepthSeriesType GetSeriesTypeByKeyChar(char keyChar)
        {
            PressureDepthSeriesType type;
            switch (keyChar)
            {
                case 'N':
                    type = PressureDepthSeriesType.None;
                    break;
                case 'P':
                    type = PressureDepthSeriesType.FISP;
                    break;
                case 'H':
                    type = PressureDepthSeriesType.HydrostaticAfter;
                    break;
                case 'B':
                    type = PressureDepthSeriesType.HydrostaticBefore;
                    break;
                case 'O':
                    type = PressureDepthSeriesType.Outlier;
                    break;
                case 'M':
                    type = PressureDepthSeriesType.MinimumPressurePsia;
                    break;
                default:
                    type = PressureDepthSeriesType.None;
                    break;
            }

            return type;
        }

        public static PlotSeriesShape GetNextShape()
        {
            if (currentShapeIndex >= shapes.Length)
            {
                currentShapeIndex = 0;
            }
            return shapes[currentShapeIndex++];
        }

        public static PlotSeriesShape GetShape(PressureDepthSeriesType plotType)
        {
            int shapeIndex = 0;
            switch (plotType)
            {
                case PressureDepthSeriesType.None:
                    shapeIndex = 9;
                    break;
                case PressureDepthSeriesType.FISP:
                    shapeIndex = 0;
                    break;
                case PressureDepthSeriesType.HydrostaticAfter:
                    shapeIndex = 2;
                    break;
                case PressureDepthSeriesType.HydrostaticBefore:
                    shapeIndex = 16;
                    break;
                case PressureDepthSeriesType.ISIP:
                    shapeIndex = 15;
                    break;
                case PressureDepthSeriesType.Outlier:
                    shapeIndex = 8;
                    break;
                case PressureDepthSeriesType.MinimumPressurePsia:
                    shapeIndex = 6;
                    break;
            }
            return shapes[shapeIndex];
        }

        //TODO: think about how to generate the color for series
        //public static Color GetNextColor()
        //{
        //    if (currentColorIndex > totalColors.Length)
        //        currentColorIndex = 0;

        //    Color color =  Color.FromKnownColor(totalColors[currentColorIndex++]);

        //    // skip lime, it's used to mark selected points
        //    if (color == Color.Lime || constrastWithWhite(color) )
        //        color = GetNextColor();

        //    return color;
        //}

        //public static Color GetColor(PlotSeries ps, PressureDepthSeriesType plotType)
        //{
            
        //if (currentColorIndex >= seriesColors.Length - 1)
        //    currentColorIndex = 0;

        //if (plotType == PressureDepthSeriesType.FISP)
        //{
        //    currentColorIndex++;
        //}

        //Color color = PressureChart.ConvertToChartColor((int)seriesColors[currentColorIndex]);

        //return color;

        //    return GetColorForWirelineRun(ps);
            
        //}

        public static Color GetColor(PlotSeries ps)
        {
            Guid wirelineRunId = new Guid(ps.SeriesID.Substring(1, ps.SeriesID.Length - 1));           
            return wirelineRunId == Guid.Empty ? PressureChart.ConvertToChartColor((int)seriesColors[0]) : SeriesColor.GetColor(wirelineRunId);
        }

        public static Color GetColor(WirelineRun run)
        {
            return run.ID == Guid.Empty ? PressureChart.ConvertToChartColor((int)seriesColors[0]) : SeriesColor.GetColor(run.ID);
        }

/*
        private static bool constrastWithWhite(Color color)
        {
            int constrast = Math.Abs(color.A - Color.White.A) + Math.Abs(color.R - Color.White.R)
                            + Math.Abs(color.G - Color.White.G) + Math.Abs(color.B - Color.White.B);

            return constrast < 40;
        }
*/

        private static bool checkSingleTypeInEnum(PressureDepthSeriesType type)
        {
            // accept only one type, like (FISP | HydrostaticAfter) is not allowed
            if (Enum.IsDefined(typeof(PressureDepthSeriesType), type))
                return true;

            throw new ArgumentException("only one type can be specified for a series", "type");
        }

        public static PressureDepthSeries GetPressureDepthSeries(string sessionKey,PlotSeries ps)
        {
            char typeChar = ps.SeriesID[0];
            WirelineRun run = null;
            if (typeChar == 'P')
            {
              Guid wirelineRunId = new Guid(ps.SeriesID.Substring(1, ps.SeriesID.Length - 1));
               run = new WirelineFacade().GetWirelineRunByID(sessionKey, wirelineRunId);

              if (run == null)
              {
                return null;
              }
            }
            else
            {
              //TODO: What to do with type 'O' or 'H'??
              return null;
            }
            return new PressureDepthSeries(run, GetSeriesTypeByKeyChar(typeChar));
        }

        #endregion

        #region operator overloading

        public static bool operator ==(PressureDepthSeries pds1, PressureDepthSeries pds2)
        {
            // return true if they are pointing to the same object
            if (ReferenceEquals(pds1, pds2))
                return true;

            // one of the operands is null, but not both, return false
            if (ReferenceEquals(pds1, null) || ReferenceEquals(pds2, null))
                return false;

            // none of the operands are null
            //TODO: overload the equality operator for wirelineRun, so we don't need to compare there IDs.. 
            return pds1.wirelineRun.ID == pds2.wirelineRun.ID && pds1.PlotType == pds2.PlotType;
        }

        public static bool operator !=(PressureDepthSeries pds1, PressureDepthSeries pds2)
        {
            return !(pds1 == pds2);
        }

        public override int GetHashCode()
        {
            string identity = WirelineRun.ID + plotType.ToString();
            return identity.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return this == obj as PressureDepthSeries;
        }

        #endregion

        #region IEquatable<PressureDepthSeries> Members

        public bool Equals(PressureDepthSeries other)
        {
            return this == other;
        }

        #endregion
    }
}