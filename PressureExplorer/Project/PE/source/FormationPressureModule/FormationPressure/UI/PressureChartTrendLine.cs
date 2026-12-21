using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.UI.Windows.FormationPressure;
using Steema.TeeChart.Drawing;
using RWeb6.UI.Windows.Chart;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.BO.Wireline;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using log4net;
using BOGradient = RWeb6.BO.FormationPressure.GraphView.Gradient;

namespace RWeb6.FormationPressure.UI
{
    public class PressureChartTrendLine : TrendLine, IPressureViewObject
    {

        #region Logging

        private static ILog logger = LogManager.GetLogger(typeof(PressureChartTrendLine));

        #endregion

        #region Variables

        protected BOGradient gradient;

        /// <remarks>
        /// realSlope and slope value returned by GetSlope() method have equal value. 
        /// realSlope value will have unit preference base on the Axis while slope value returned by GetSlope() method will have unit preference base on unit preference in the DB
        /// </remarks>
        protected double? realSlope;

        protected double? pressureHorizontalOffset;
        protected double pressureRSquared;

        private readonly PressureChart pressureChart;
        private readonly UnitPreference tempGradientUnitPref;

        #endregion

        #region Constructor

        //YFC 20140325 Saat add gradient di view
        internal protected PressureChartTrendLine(PressureChart chart, BOGradient gradient)
            : base(chart)
        {
            pressureChart = chart;
            this.gradient = gradient;

            //this.gradient.View.UnitSystem = chart.View.UnitSystem ;

            tempGradientUnitPref = (UnitPreference)PressureChartLine.GradientUnitPreference.Clone();

            populateGradientPoints();

            //YFC 20140324 gambar gradient 
            DrawRegressionLine();

            setPressureSlopeAndRSquare();

            if (gradient.ID != Guid.Empty)
            {
                PressureChartLine.SetChartLineProperties(this, gradient, false);
            }
            else
            {
                SetViewGradientProperties(gradient, this);
            }

            registerEventHandler();
        }

        #endregion

        #region Constructor's Utility

        private void populateGradientPoints()
        {
            points.Clear();

            foreach (GradientPoint gp in gradient.GradientPoints)
            {
                foreach (XYChartSeries s in lineTool.Chart.Series)
                {
                    XYChartSeriesPoint p = s.GetSeriesPoint(gp.PointID);

                    if (p != null)
                    {
                        // TODO: we may change the FormationPressure property in pressure grid
                        // the property of xychartSeriesPoint will not be changed... we haven't bind it with the GradientPoint
                        // and the gradientPoints are not bound to FormationPressureData -_-

                        if (!isOutlierPoint(p.Key))     //ARS-20130515: exclude outlier point
                        {
                            p.PropertyChanged += point_PropertyChanged;
                            points.Add(p);
                        }
                    }
                }
            }
        }

        
        protected override void RecalculateRegression(bool resetLineLength)
        {
            base.RecalculateRegression(resetLineLength);

            //TODO: the gradient of trendline remain unchanged in potential mode??
            //update the slope and rSquare
            setPressureSlopeAndRSquare();

            // the slope and rSquare are changed, refresh the text from the label
            RefreshLabelText();
        }

        private void setPressureSlopeAndRSquare()
        {
            // In potential mode, we have to calculate "real" slope and offset
            if (((PressureChart)Chart).PotentialMode)
            {
                // Calculate regression values
                PointDouble[] arrPoints = new PointDouble[Points.Count];
                for (int i = 0; i < Points.Count; i++)
                {
                    PressureChartPoint pcp = (PressureChartPoint) Points[i];
                    //arrPoints[i].X = pcp.Pressure;    //ARS-20120215 remarked
                    //arrPoints[i].Y = pcp.Depth;

                    //ARS-20120215
                    double pressureShift = 0, depthShift = 0;
                    foreach (PressureChartSeries ss in this.pressureChart.Series)
                    {
                        if (ss == Points[i].Series)
                        {
                            string x = ss.ToString();
                            pressureShift =  ss.PlotSeries.ShiftPressure.GetValue() != null ? (double) ss.PlotSeries.ShiftPressure.GetValue() : 0;
                            depthShift = ss.PlotSeries.ShiftDepth.GetValue() != null ? (double) ss.PlotSeries.ShiftDepth.GetValue() : 0;
                            break;
                        }
                    }


                    arrPoints[i].X = pcp.Pressure + pressureShift;
                    arrPoints[i].Y = pcp.Depth + depthShift;
                    //end of ARS-20120215
                }

                double slope = 0, offset = 0;
                CalculateRegressions(arrPoints, ref slope, ref offset, ref pressureRSquared);

                realSlope = slope;
                pressureHorizontalOffset = offset;
            }
            else
            {
                realSlope = Slope;
                pressureHorizontalOffset = HorizontalOffset;
                pressureRSquared = RSquared;
            }
        }

        #endregion

        #region Accessors

        public double? PressureSlope
        {
            get
            {
                double? slope = GetSlope();
                if (slope.HasValue)
                {
                    return Math.Round(slope.Value, 3);
                }
                return slope;
            }
        }

        public double? PressureHorizontalOffset
        {
            get { return pressureHorizontalOffset; }
        }

        public double PressureRSquared
        {
            get { return Math.Round(pressureRSquared, 4); }
        }

        public string PressureEquation
        {
            get { return GetEquation(); }
        }

        #endregion

        #region Event handlers

        private bool viewUnitSystemChanging;

        private void View_UnitSystemChanging(UnitSystem oldUnitSystem, UnitSystem newUnitSystem)
        {
            viewUnitSystemChanging = true;
        }

        private void PressureChart_SeriesCreated(object sender, XYChartSeries series)
        {
            ((PressureChartSeries)series).PressureChartPointRemoved += PressureChartTrendLine_PressureChartPointRemoved;
        }

        private void PressureChart_SeriesRemoving(object sender, XYChartSeries series)
        {
            ((PressureChartSeries)series).PressureChartPointRemoved -= PressureChartTrendLine_PressureChartPointRemoved;
        }

        private void PressureChartTrendLine_PressureChartPointRemoved(object sender, PressureChartPoint point)
        {
            DeletePoint(point);
        }

        private void pressureChart_Disposed(object sender, EventArgs e)
        {
            unregisterEventHandler();
        }

        public override void DeletePoint(XYChartSeriesPoint point)
        {
            if (!Points.Contains(point))
                return;

            point.PropertyChanged -= point_PropertyChanged;

            //Remove poin from trendline
            base.DeletePoint(point);

            //Remove point from gradient
            foreach (GradientPoint gp in gradient.GradientPoints)
            {
                if (gp.PointID == point.Key)
                {
                    gradient.RemoveGradientPoint(gp);
                    break;
                }
            }

            setPressureSlopeAndRSquare();
        }

        public override void AddPoint(XYChartSeriesPoint point)
        {
            base.AddPoint(point);
            point.PropertyChanged += point_PropertyChanged;
        }

        private void PressureChartTrendLine_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            PressureChartLine.SetViewGradientProperties(gradient, this, e.PropertyName);
        }

        private void point_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {

            if (!viewUnitSystemChanging && (e.PropertyName == "X" || e.PropertyName == "Y"))
                RecalculateRegression(false);
        }

        private void View_UnitSystemChanged(UnitSystem oldUnitSystem, UnitSystem newUnitSystem)
        {
            PropertyChanged -= PressureChartTrendLine_PropertyChanged;

            RecalculateRegression(false);
            SetChartTrendLineProperties(this, gradient);
            viewUnitSystemChanging = false;

            PropertyChanged += PressureChartTrendLine_PropertyChanged;
        }

        #endregion

        #region IPressureViewObject Members

        public BOBase PressureViewObject
        {
            get { return gradient; }
        }

        public void UpdatePressureViewObject()
        {
            SetViewGradientProperties(gradient, this);
        }

        public void UpdateChartObject()
        {
            SetChartTrendLineProperties(this, gradient);
        }

        #endregion

        #region Static utility

        internal static void SetViewGradientProperties(BOGradient gradient, TrendLine trendLine)
        {
            PressureChartLine.SetViewGradientProperties(gradient, trendLine);
            gradient.IsRegression = true;
            gradient.RSquare = (float)trendLine.RSquared;
        }

        internal static void SetChartTrendLineProperties(TrendLine trendLine, BOGradient gradient)
        {
            trendLine.CheckBoundary = false;
            PressureChartLine.SetChartLineProperties(trendLine, gradient, true);
            trendLine.CheckBoundary = true;
        }

        /// <summary>
        /// Verify Chart Trendline when removing run.
        /// Will display Gradient Confirmation Dialog when  the chart contains a trendline that related to the run being remove.  
        /// If the user click cancel button in the gradient confirmation dialog this method will return false.
        /// </summary>
        /// <param name="pressureChart"></param>
        /// <param name="wirelineRunID">Wirelinerun being remove</param>
        /// <returns></returns>
        public static bool VerifyChartTrendLine(PressureChart pressureChart, Guid wirelineRunID)
        {
            List<PressureChartTrendLine> deletedLines = new List<PressureChartTrendLine>();

            foreach (PressureChartTrendLine trendLine in pressureChart.GetTrendLines())
            {
                List<WirelineRun> trendLineRuns = trendLine.getRuns();

                foreach (WirelineRun run in trendLineRuns)
                {
                    if (run.ID == wirelineRunID)
                    {
                        bool canRecalculate = false;

                        if (trendLineRuns.Count > 2)
                            canRecalculate = true;
                        else if (trendLineRuns.Count == 2)
                        {
                            if ((run == trendLineRuns[0] && trendLine.countPoint(trendLineRuns[1]) > 1) || (run == trendLineRuns[1] && trendLine.countPoint(trendLineRuns[0]) > 1))
                                canRecalculate = true;
                        }

                        DialogResult result = GradientConfirmationDialog.ShowDialog(run, trendLine, canRecalculate);

                        if (result == DialogResult.Cancel)
                            return false;

                        if (result == DialogResult.OK)
                            deletedLines.Add(trendLine);

                        break;
                    }
                }
            }

            foreach (PressureChartTrendLine deletedLine in deletedLines)
            {
                pressureChart.DeleteToolObject(deletedLine, true);
            }

            return true;
        }

        /// <summary>
        /// Verify Chart Trendline when removing PressureDepthSeriesType.
        /// </summary>
        /// <param name="pressureChart"></param>
        /// <param name="plotType">PressureDepthSeriesType being remove</param>
        /// <returns></returns>
        public static bool VerifyChartTrendLine(PressureChart pressureChart, PressureDepthSeriesType plotType)
        {
            List<PressureChartTrendLine> deletedLines = new List<PressureChartTrendLine>();

            foreach (PressureChartTrendLine trendLine in pressureChart.GetTrendLines())
            {
                List<PressureDepthSeriesType> trendLineSeriesTypes = trendLine.getSeriesTypes();

                foreach (PressureDepthSeriesType seriesType in trendLineSeriesTypes)
                {
                    if (seriesType == plotType)
                    {
                        bool canRecalculate = false;

                        if (trendLineSeriesTypes.Count > 2)
                            canRecalculate = true;
                        else if (trendLineSeriesTypes.Count == 2)
                        {
                            if ((plotType == trendLineSeriesTypes[0] && trendLine.countPoint(trendLineSeriesTypes[1]) > 1) || (plotType == trendLineSeriesTypes[1] && trendLine.countPoint(trendLineSeriesTypes[0]) > 1))
                                canRecalculate = true;
                        }

                        DialogResult result = GradientConfirmationDialog.ShowDialog(seriesType, trendLine, canRecalculate);

                        if (result == DialogResult.Cancel)
                            return false;

                        if (result == DialogResult.OK)
                            deletedLines.Add(trendLine);

                        break;
                    }
                }
            }

            foreach (PressureChartTrendLine deletedLine in deletedLines)
            {
                pressureChart.DeleteToolObject(deletedLine, true);
            }

            return true;
        }

        /// <summary>
        /// Verify Chart Trendline when removing FormationPressureData.
        /// </summary>
        /// <param name="pressureChart"></param>
        /// <param name="pressureData">FormationPressureData being remove</param>
        /// <returns></returns>
        public static bool VerifyChartTrendLine(PressureChart pressureChart, FormationPressureData pressureData)
        {
            List<PressureChartTrendLine> deletedLines = new List<PressureChartTrendLine>();

            foreach (PressureChartTrendLine trendLine in pressureChart.GetTrendLines())
            {
                int pointCount = 0;

                for (int i = 0; i < trendLine.Points.Count; i++)
                {
                    if (((PressureChartPoint)trendLine.Points[i]).PressureViewObject as FormationPressureData == pressureData)
                        pointCount++;
                }

                if (pointCount > 0)
                {
                    bool canRecalculate = (trendLine.Points.Count - pointCount != 1);

                    DialogResult result = GradientConfirmationDialog.ShowDialog(pressureData, trendLine, canRecalculate);

                    if (result == DialogResult.Cancel)
                        return false;

                    if (result == DialogResult.OK)
                        deletedLines.Add(trendLine);
                }
            }

            foreach (PressureChartTrendLine deletedLine in deletedLines)
            {
                pressureChart.DeleteToolObject(deletedLine, true);
            }

            return true;
        }

        #endregion

        #region Private Methods

        private void registerEventHandler()
        {
            PropertyChanged += PressureChartTrendLine_PropertyChanged;

            gradient.View.UnitSystemChanging += View_UnitSystemChanging;
            gradient.View.UnitSystemChanged += View_UnitSystemChanged;

            pressureChart.SeriesCreated += PressureChart_SeriesCreated;
            pressureChart.SeriesRemoving += PressureChart_SeriesRemoving;

            pressureChart.Disposed += pressureChart_Disposed;

            for (int i = 0; i < pressureChart.Series.Count; i++)
            {
                if (pressureChart.Series[i] is PressureChartSeries)
                {
                    ((PressureChartSeries)pressureChart.Series[i]).PressureChartPointRemoved += PressureChartTrendLine_PressureChartPointRemoved;
                }
            }
        }


        private void unregisterEventHandler()
        {
            if (gradient.View != null)
            {
                gradient.View.UnitSystemChanging -= View_UnitSystemChanging;
                gradient.View.UnitSystemChanged -= View_UnitSystemChanged;
            }

            if (pressureChart != null)
            {
                pressureChart.SeriesCreated -= PressureChart_SeriesCreated;
                pressureChart.SeriesRemoving -= PressureChart_SeriesRemoving;
                pressureChart.Disposed -= pressureChart_Disposed;
            }

            for (int i = 0; i < points.Count; i++)
            {
                points[i].PropertyChanged -= point_PropertyChanged;
            }
        }

        /// <summary>
        /// Get a collection of PressureChartSeries that related to this trendline
        /// </summary>
        /// <returns></returns>
        private List<PressureChartSeries> getSeries()
        {
            List<PressureChartSeries> trendLineSeries = new List<PressureChartSeries>();

            foreach (PressureChartSeries series in pressureChart.Series)
            {
                foreach (XYChartSeriesPoint point in Points)
                {
                    if (series.Contains(point) && !(trendLineSeries.Contains(series)))
                        trendLineSeries.Add(series);
                }
            }

            return trendLineSeries;
        }

        /// <summary>
        /// Get a collection of WirelineRun that related to this trendline
        /// </summary>
        /// <returns></returns>
        private List<WirelineRun> getRuns()
        {
            List<WirelineRun> runs = new List<WirelineRun>();

            foreach (PressureChartSeries series in getSeries())
            {
                if (!(runs.Contains(series.PressureDepthSeries.WirelineRun)))
                    runs.Add(series.PressureDepthSeries.WirelineRun);
            }

            return runs;
        }

        /// <summary>
        /// Collection of PressureDepthSeriesType that related to this trendline
        /// </summary>
        /// <returns></returns>
        private List<PressureDepthSeriesType> getSeriesTypes()
        {
            List<PressureDepthSeriesType> types = new List<PressureDepthSeriesType>();

            foreach (PressureChartSeries series in getSeries())
            {
                if (!types.Contains(series.PressureDepthSeries.PlotType))
                    types.Add(series.PressureDepthSeries.PlotType);
            }

            return types;
        }

        /// <summary>
        /// Count total point in the trendline that related to the particular wirelinerun
        /// </summary>
        /// <param name="wirelineRun"></param>
        /// <returns></returns>
        private int countPoint(WirelineRun wirelineRun)
        {
            int count = 0;

            foreach (PressureChartSeries series in pressureChart.Series)
            {
                if (series.PressureDepthSeries.WirelineRun == wirelineRun)
                {
                    foreach (XYChartSeriesPoint point in Points)
                    {
                        if (series.Contains(point))
                            count++;
                    }
                }
            }

            return count;
        }

        /// <summary>
        /// Count total point in the trendline that related to the particular PressureDepthSeriesType
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private int countPoint(PressureDepthSeriesType type)
        {
            int count = 0;

            foreach (PressureChartSeries series in pressureChart.Series)
            {
                if (series.PressureDepthSeries.PlotType == type)
                {
                    foreach (XYChartSeriesPoint point in Points)
                    {
                        if (series.Contains(point))
                            count++;
                    }
                }
            }

            return count;
        }

        private bool isOutlierPoint(string key)
        {
            //ARS-20130515
            return (key.StartsWith("O"));
        }

        #endregion

        #region IHasAnnotation overrides

        readonly QtyTVDepth startPressure = new QtyTVDepth();
        readonly QtyPressure startDepth = new QtyPressure();
        readonly QtyPressure intercept = new QtyPressure();

        /// <summary>
        /// Get slope value that have unit base on the unit in unit preference
        /// </summary>
        /// <returns></returns>
        /// <remarks>Slope = (x - intercept) / y</remarks>
        public override double? GetSlope() 
        {
            if (gradient == null)
            {
                return new double();
            }

            //ARS-20120215 - remarked, we use realSlope as returned value
            //ARS-20120416 - unremarked, because of depth/pressure shift now is counted before doing excess pressure calculation
            //               so this function is already returning the correct value

            //YFC 20140324 Hitung gradient slope
            QtyPressureGradient slope = gradient.GradientValue;

            startDepth.SetValue(PressureChartLine.CalculatePressure(pressureChart, StartPos.Y, StartPos.X), pressureChart.XAxisUnit);
            intercept.SetValue(pressureHorizontalOffset, pressureChart.XAxisUnit);
            startPressure.SetValue(StartPos.Y, pressureChart.YAxisUnit);

            slope.SIValue = (startDepth.SIValue - intercept.SIValue) / startPressure.SIValue;

            return slope.GetValue(tempGradientUnitPref.GetUnit(gradient.View.UnitSystem));
        }

        public override double? GetHorizontalOffset()
        {
            return pressureHorizontalOffset;
        }

        public override string GetEquation()
        {
            string equation;
            if (realSlope.HasValue)
            {
                string stringSlope = realSlope.Value.ToString(NUMERIC_STRING_FORMAT);
                string stringOffset = (pressureHorizontalOffset.Value > 0 ? " + " : " - ") + Math.Abs(pressureHorizontalOffset.Value).ToString(NUMERIC_STRING_FORMAT);

                equation = "Pressure = " + stringSlope + " x Depth " + stringOffset;
            }
            else
            {
                equation = "Depth = " + StartPos.Y.ToString(NUMERIC_STRING_FORMAT);
            }
            return equation;
        }

        public override double GetRSquared()
        {
            return pressureRSquared;
        }

        #endregion

        #region ICustomTypeDescriptor override

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = base.GetProperties();
            Type t = GetType();
            string slopeUnit = gradient.GradientValue.Unit.UnitName;
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PressureSlope"), "Slope (" + slopeUnit + ")", "Gradient Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PressureEquation"), "Gradient Equation", "Gradient Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PressureRSquared"), "R-Squared", "Gradient Data", new RSqureToStringConverter()));
            return pdc;
        }

        #region RSqure to string converter

        /// <summary>
        ///  formate the RSqure to 4 decimal places
        /// </summary>
        public class RSqureToStringConverter : TypeConverter
        {
            public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
            {
                if (value is double && destinationType == typeof(string))
                {
                    return string.Format("{0:F4}", (double)value);
                }

                return base.ConvertTo(context, culture, value, destinationType);
            }
        }

        #endregion

        #endregion

        #region Override method

        protected override void Delete()
        {
            unregisterEventHandler();
            base.Delete();
        }

        protected override string SetGradientText(string gradientText)
        {
            if (gradient != null) gradientText = PressureChartLine.FormatGradientText(gradientText, GetSlope(), tempGradientUnitPref.GetUnit(gradient.View.UnitSystem).UnitName);
            return gradientText;
        }

        public override DialogResult ShowPropertiesDialog()
        {
            return PressureChartLineDialog.ShowDialog(this, gradient, tempGradientUnitPref);
        }

        #endregion
    }
}
