using System;
using System.Collections;
using System.Collections.Generic;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.BO.Wireline;
using RWeb6.FW.Units;
using RWeb6.UI.Windows.Chart;
using System.Windows.Forms;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    ///  The Pressure Depth Series plotter for the chart
    /// </summary>
    public class WirelinePressurePlotter
    {
        #region Private Fields

        //private PressureDepthSeriesType plottingDefaultSeriesType = PressureDepthSeriesType.HydrostaticAfter | PressureDepthSeriesType.FISP | PressureDepthSeriesType.Outlier;
        
        //Add YFC 20140217
        private PressureDepthSeriesType plottingDefaultSeriesType = PressureDepthSeriesType.FISP;
        
        private readonly Dictionary<String, XYChartSeriesPointer> dictSeriesMarkerSettings = new Dictionary<String, XYChartSeriesPointer>();
        private bool resetColor;

        private readonly PressureChart pressureChart;
        private readonly string _sessionKey;
        
        //public event EventHandler RefreshLegendZonePosition;
        private const string RUNTYPELWD = "LWD";
        private const string RUNTYPEWIRELINE = "WR";

        #endregion

        #region Constructor

        public WirelinePressurePlotter(PressureChart chart)
        {
            pressureChart = chart;
            _sessionKey = pressureChart.SessionKey;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Temporary save series marker settings. 
        /// </summary>
        private void saveSeriesMarkerSettings(XYChartSeries xyChartSeries)
        {
            PressureChartSeries pressureSeries = xyChartSeries as PressureChartSeries;

            if (pressureSeries == null)
                return;

            String seriesKey = pressureSeries.PressureDepthSeries.SeriesKey;

            if (dictSeriesMarkerSettings.ContainsKey(seriesKey))
            {
                dictSeriesMarkerSettings[seriesKey] = xyChartSeries.SeriesMarker;
            }
            else
            {
                dictSeriesMarkerSettings.Add(seriesKey, xyChartSeries.SeriesMarker);
            }
        }

        /// <summary>
        /// Format series marker.
        /// </summary>
        private void formatSeriesMarker(PressureChartSeries pressureSeries)
        {
            String seriesKey = pressureSeries.PressureDepthSeries.SeriesKey;

            if (dictSeriesMarkerSettings.ContainsKey(seriesKey))
            {
                XYChartSeriesPointer seriesMarker = dictSeriesMarkerSettings[seriesKey];

                pressureSeries.SeriesMarker.Color = seriesMarker.Color;
                pressureSeries.SeriesMarker.Shape = seriesMarker.Shape;
                pressureSeries.SeriesMarker.Size = seriesMarker.Size;

                //pressureSeries.Key = seriesKey;
            }
        }

        #endregion

        #region public methods

        //Add YFC 20140414 
        //Method AddWirelineRun With PressureData diPasing
        public void Plot(IList  listFpd) //, string typeRun)
        {
            //Plot(wirelineRun, DefaultPlottingSeriesType);
            //IList lstPressureData = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, wirelineRun);

            //IList<string> zoneList = new List<string>();
            foreach (FormationPressureData pressureData in listFpd)
            {
                //YFC 20260428 == Update for get LWD Run
                if (pressureData.WirelineRun.RunType == "LWD")
                {
                    WirelineFacade wirelineFacade = new WirelineFacade();
                    LWDRun lwdrun = wirelineFacade.GetLWDRunByID(_sessionKey, pressureData.WirelineRun.ID);
                    pressureData.LWDRun = lwdrun;
                    pressureData.WirelineRun.LWDRun = lwdrun;
                }
                
                //PlotWithLegendZones(pressureData, zoneList);
                Plot(pressureData);
            }

            //if (typeRun == RUNTYPELWD)
            //{
            //    foreach (FormationLWDPressureData pressureData in listFpd)
            //    {
            //        //PlotWithLegendZones(pressureData, zoneList);
            //        Plot(pressureData);
            //    }
            //}
            //else
            //{
            //    foreach (FormationPressureData pressureData in listFpd)
            //    {
            //        //PlotWithLegendZones(pressureData, zoneList);
            //        Plot(pressureData);
            //    }
            //}
            
        }

        //public void PlotWithLegendZones(FormationPressureData pressureData, IList<string> zoneList)
        //{
        //    //ARS-20120322 add try-catch
        //    try
        //    {
        //        ////pressureChart.Series[2].Title 
        //        foreach (string zone in this.pressureChart.View.ZonesList)
        //        {
        //            zoneList.Add(zone);
        //        }

        //        foreach (PressureDepthSeriesType depthSeriesType in Enum.GetValues(typeof(PressureDepthSeriesType)))
        //        {
        //            if ((DefaultPlottingSeriesType & depthSeriesType) == depthSeriesType)
        //            {
        //                PressureDepthSeries depthSeries = new PressureDepthSeries(pressureData.WirelineRun, depthSeriesType);

        //                if (depthSeries.PlotType == PressureDepthSeriesType.None)
        //                    continue;

        //                PressureChartSeries chartSeries = null;



        //                foreach (PressureChartSeries series in pressureChart.Series)
        //                {
        //                    if (series.PressureDepthSeries == depthSeries)
        //                        chartSeries = series;
        //                }

        //                if (chartSeries == null)
        //                {
        //                    PlotSeries ps = pressureChart.View.AddPlotSeries();

        //                    depthSeries.InitializePlotSeries(ps);

        //                    ps.Zone = pressureData.Zones;

        //                    ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

        //                    chartSeries = pressureChart.AddSeries(ps, depthSeries);

        //                    formatSeriesMarker(chartSeries);
                        
        //                }
                        
        //                new UnitSetter(pressureChart.View.UnitSystem).SetUnits(pressureData);
        //                chartSeries.AddOrUpdate(pressureData);

        //                if (!zoneList.Contains(pressureData.Zones))
        //                    pressureChart.View.ZonesList.Add(pressureData.Zones, CheckState.Checked);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        string errDesc = ex.Message;
        //    }
        //}

        public void Plot(WirelineRun wirelineRun)
        {
            //Plot(wirelineRun, DefaultPlottingSeriesType);
            IList lstPressureData = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, wirelineRun);

            

            foreach (FormationPressureData pressureData in lstPressureData)
            {
                Plot(pressureData);
            }
        }

        //YFC 20260408 == Add Plot For LWD
        public void Plot(LWDRun lwdRun)
        {
            //Plot(wirelineRun, DefaultPlottingSeriesType);
            IList lstPressureData = new FormationPressureFacade().GetFormationPressureDataByLWDRun(_sessionKey, lwdRun);



            foreach (FormationLWDPressureData pressureData in lstPressureData)
            {
                Plot(pressureData);
            }
        }

        public void Plot(WirelineRun wirelineRun, bool useDefaultColor)
        {
            resetColor = useDefaultColor;
            Plot(wirelineRun, DefaultPlottingSeriesType);
        }

        /// <summary>
        /// Plot pressure vs depth series to the chart
        /// </summary>
        /// <param name="pdSeries"></param>
        public void Plot(PressureDepthSeries pdSeries, Hashtable zoneList)
        {
            if (pdSeries.PlotType == PressureDepthSeriesType.None)
                return;

            PressureChartSeries chartSeries = null;

            foreach (PressureChartSeries series in pressureChart.Series)
            {
                if (series.PressureDepthSeries == pdSeries)
                    chartSeries = series;
            }

            if (chartSeries == null)
            {
                PlotSeries ps = pressureChart.View.AddPlotSeries();

                pdSeries.InitializePlotSeries(ps);
                ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

                chartSeries = pressureChart.AddSeries(ps, pdSeries);
                formatSeriesMarker(chartSeries);
            }
            else
            {
                if (resetColor)
                {
                    foreach (PressureChartSeries series in pressureChart.Series)
                    {
                        series.SeriesMarker.Color = PressureDepthSeries.GetColor((PlotSeries)series.PressureViewObject);
                    }

                    resetColor = false;
                }
            }

            UnitSetter unitSetter = new UnitSetter(pressureChart.View.UnitSystem);

            // Populate points
            string zoneName = "";
            RWeb6.FW.Persistence.SessionManager.GetInstance().CloseSession(_sessionKey);
            string sessionNew = Guid.NewGuid().ToString();

            foreach (FormationPressureData data in new FormationPressureFacade().GetFormationPressureDataByWirelineRun(sessionNew, pdSeries.WirelineRun))
            {
                //if (data.Zones != null)
                //{

                if (data.Zones == null)
                    zoneName = "N/A";
                else
                    zoneName = data.Zones;

                
                //pdSeries.Zone = zoneName;

                foreach (DictionaryEntry  pair in zoneList)
                {
                    if (zoneList != null)
                    {
                        if ((CheckState)pair.Value == CheckState.Checked && (string)pair.Key == zoneName)
                        {
                            plotInChart(data, unitSetter, chartSeries);
                        }
                    }
                    else
                    {
                        plotInChart(data, unitSetter, chartSeries);
                    }
                }
                //}
            }
            RWeb6.FW.Persistence.SessionManager.GetInstance().CloseSession(sessionNew);

            //pressureChart.Series.
        }

        private void plotPointSeries(ref PressureChartSeries chartSeries, PressureDepthSeries pdSeries, string selectedZones, bool newSeries)
        {
            PlotSeries ps = pressureChart.View.AddPlotSeries();

            pdSeries.InitializePlotSeries(ps);

            ps.Zone = selectedZones;

            ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

            if (newSeries)
                chartSeries = pressureChart.AddSeries(ps, pdSeries);
            formatSeriesMarker(chartSeries);

            
        }

        //private void getZonesBySeries(PressureDepthSeries pdSeries)
        //{
        //    foreach (FormationPressureData data in new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, pdSeries.WirelineRun))
        //    {

        //    }
        //}

        public void PlotByZones(PressureDepthSeries pdSeries, string selectedZones)
        {
            if (pdSeries.PlotType == PressureDepthSeriesType.None)
                return;

            PressureChartSeries chartSeries = null;

            foreach (PressureChartSeries series in pressureChart.Series)
            {
                if (series.PressureDepthSeries == pdSeries)
                    chartSeries = series;
            }

            if (chartSeries == null)
            {
                PlotSeries ps = pressureChart.View.AddPlotSeries();

                pdSeries.InitializePlotSeries(ps);
                ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

                chartSeries = pressureChart.AddSeries(ps, pdSeries);
                formatSeriesMarker(chartSeries);
            }
            else
            {
                if (resetColor)
                {
                    foreach (PressureChartSeries series in pressureChart.Series)
                    {
                        series.SeriesMarker.Color = PressureDepthSeries.GetColor((PlotSeries)series.PressureViewObject);
                    }

                    resetColor = false;
                }
            }


            UnitSetter unitSetter = new UnitSetter(pressureChart.View.UnitSystem);

            // Populate points
            string zoneName = "";
            foreach (FormationPressureData data in new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, pdSeries.WirelineRun))
            {
                //if (data.Zones != null)
                //{

                if (data.Zones == null)
                    zoneName = "N/A";
                else
                    zoneName = data.Zones;


                //pdSeries.Zone = zoneName;

                foreach (DictionaryEntry pair in pressureChart.View.ZonesList)
                {
                    if (pressureChart.View.ZonesList != null)
                    {
                        if ((CheckState)pair.Value == CheckState.Checked && (string)pair.Key == zoneName)
                        {
                            plotInChart(data, unitSetter, chartSeries);
                        }
                    }
                    else
                    {
                        plotInChart(data, unitSetter, chartSeries);
                    }
                }
                //}
            }

            //UnitSetter unitSetter = new UnitSetter(pressureChart.View.UnitSystem);

            //// Populate points
            ////string zoneName = "";
            //foreach (FormationPressureData data in new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, pdSeries.WirelineRun))
            //{
            //    //if (data.Zones != null)
            //    //{
            //    if (data.Zones == null)
            //        zoneName = "N/A";
            //    else
            //        zoneName = data.Zones;

            //    //pdSeries.Zone = zoneName;

            //    if (zoneName == selectedZones)
            //    {
            //        plotInChart(data, unitSetter, chartSeries);
            //    }
            //    }
            //}
        }

        public void plotInChart(FormationPressureData data, UnitSetter unitSetter, PressureChartSeries chartSeries)
        {
            unitSetter.SetUnits(data);
            chartSeries.AddOrUpdate(data);
        }

        public void Plot(PressureDepthSeries pdSeries)
        {
            Plot(pdSeries, null);
        }

        public void Plot(WirelineRun wirelineRun, PressureDepthSeriesType type, Hashtable zoneList)
        {
            foreach (PressureDepthSeriesType t in Enum.GetValues(typeof(PressureDepthSeriesType)))
            {
                if ((type & t) == t)
                    Plot(new PressureDepthSeries(wirelineRun, t), zoneList );
            }
        }

        public void PlotZones(WirelineRun wirelineRun, PressureDepthSeriesType type, string selectedZones)
        {
            ChartLabel.AdjustPositionGlobal = true;
            foreach (PressureDepthSeriesType t in Enum.GetValues(typeof(PressureDepthSeriesType)))
            {
                if ((type & t) == t)
                    PlotByZones(new PressureDepthSeries(wirelineRun, t), selectedZones);
            }
        }

        public void Plot(WirelineRun wirelineRun, PressureDepthSeriesType type)
        {
            Plot(wirelineRun, type, null);
        }

        /// <summary>
        ///  plot the series of the specific type for all wirelines
        /// </summary>
        /// <param name="type"></param>
        public void Plot(PressureDepthSeriesType type, Hashtable  zoneList)
        {
            foreach (WirelineRun wr in pressureChart.View.WirelineRuns)
                Plot(wr, type, zoneList);
        }

        public void Plot(PressureDepthSeriesType type)
        {
            Plot(type, null);
        }

        public void PlotZones(PressureDepthSeriesType type, string selectedZones)
        {
            foreach (WirelineRun wr in pressureChart.View.WirelineRuns)
                PlotZones(wr, type, selectedZones );
        }

        //YFC 20140411
        //Add Method Plot Zones

        //private void PlotByWirelineRun(PressureChart pressureChart, string zone)
        //{
        //    foreach (WirelineRun wirelineRun in pressureChart.View.WirelineRuns)
        //    {
        //        IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, wirelineRun);
        //        foreach (FormationPressureData pressureData in pressureDataList)
        //        {
        //            if (pressureData.Zones != null && pressureData.Zones == zone)
        //            {
        //                Plot(pressureData);
        //            }
        //        }
        //    }
        //}

        //public void PlotZones(PressureChart pressureChart, string selectedZone)
        //{
        //    PlotByWirelineRun(pressureChart, selectedZone);
        //}

        public void EraseZones(PressureChart pressureChart, string selectedZone)
        {
            bool checkZone;
            string zoneName = "";
            foreach (WirelineRun wirelineRun in pressureChart.View.WirelineRuns)
            {
                
                checkZone = false;
                IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, wirelineRun);

                //Add YFC 20260903 == Add Get Data By LWD or Wireline
                //IList pressureDataList = null;
                //if (wirelineRun.RunType == "LWD")
                //    pressureDataList = new FormationPressureFacade().GetFormationPressureDataByLWDRun(_sessionKey, wirelineRun.LWDRun);
                //else
                //    pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(_sessionKey, wirelineRun);
                
                
                foreach (FormationPressureData pressureData in pressureDataList)
                {
                    if (pressureData.Zones == null)
                        zoneName = "N/A";
                    else
                        zoneName = pressureData.Zones;

                    if (zoneName != null && zoneName == selectedZone)
                    {
                        checkZone = true;
                        break;
                    }
                }

                if (checkZone)
                    Erase(wirelineRun);
            }


            //Plot(


            //foreach (KeyValuePair<string, CheckState> zone in pressureChart.View.ZonesList)
            //{
            //    if (zone.Value == CheckState.Checked)
            //    {
            //        PlotByWirelineRun(pressureChart, zone.Key);
            //    }
            //}
        }

        

        //public void PlotZones(FormationPressureData pressureData)
        //{
 
        //}

        /// <summary>
        /// Plot FormationPressureData to Chart
        /// </summary>
        /// <param name="pressureData"></param>
        public void Plot(FormationPressureData pressureData)
        {
            //ARS-20120322 add try-catch
            try
            {
                ////pressureChart.Series[2].Title 
                //foreach (string zone in this.pressureChart.View.ZonesList)
                //{
                //    zoneList.Add(zone);
                //}

                foreach (PressureDepthSeriesType depthSeriesType in Enum.GetValues(typeof(PressureDepthSeriesType)))
                {
                    if ((DefaultPlottingSeriesType & depthSeriesType) == depthSeriesType)
                    {
                        PressureDepthSeries depthSeries = new PressureDepthSeries(pressureData.WirelineRun, depthSeriesType);

                        if (depthSeries.PlotType == PressureDepthSeriesType.None)
                            continue;

                        PressureChartSeries chartSeries = null;

                        

                        foreach (PressureChartSeries series in pressureChart.Series)
                        {
                            if (series.PressureDepthSeries == depthSeries)
                                chartSeries = series;
                        }

                        if (chartSeries == null)
                        {
                            PlotSeries ps = pressureChart.View.AddPlotSeries();

                            depthSeries.InitializePlotSeries(ps);

                            ps.Zone = pressureData.Zones;

                            ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

                            chartSeries = pressureChart.AddSeries(ps, depthSeries);



                            //if (zonesList.Contains(pressureData.Zones))
                            //    chartSeries.Add(pressureData.Zones);
                            //chartSeries.Zones = 

                            formatSeriesMarker(chartSeries);

                            //if (!zoneList.Contains(pressureData.Zones))
                            //    pressureChart.View.ZonesList.Add(pressureData.Zones, true);

                        }
                        //else
                        //{
                        //    if (chartSeries.Points.Count == 0)
                        //    {
                        //        PlotSeries ps = pressureChart.View.AddPlotSeries();

                        //        depthSeries.InitializePlotSeries(ps);

                        //        ps.Zone = pressureData.Zones;

                        //        ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

                        //        formatSeriesMarker(chartSeries);
                        //    }
                        ////    if (chartSeries.Points.Count == 0)
                        ////        plotPointSeries(ref chartSeries, pdSeries, selectedZones, false);
                        //}

                        new UnitSetter(pressureChart.View.UnitSystem).SetUnits(pressureData);
                        chartSeries.AddOrUpdate(pressureData);
                    }
                }
            }
            catch (Exception ex)
            {
                string errDesc = ex.Message;
            }
        }


        public void Plot(FormationLWDPressureData pressureData)
        {
            //ARS-20120322 add try-catch
            try
            {
                foreach (PressureDepthSeriesType depthSeriesType in Enum.GetValues(typeof(PressureDepthSeriesType)))
                {
                    if ((DefaultPlottingSeriesType & depthSeriesType) == depthSeriesType)
                    {
                        PressureDepthSeries depthSeries = new PressureDepthSeries(pressureData.LWDRun, depthSeriesType);

                        if (depthSeries.PlotType == PressureDepthSeriesType.None)
                            continue;

                        PressureChartSeries chartSeries = null;



                        foreach (PressureChartSeries series in pressureChart.Series)
                        {
                            if (series.PressureDepthSeries == depthSeries)
                                chartSeries = series;
                        }

                        if (chartSeries == null)
                        {
                            PlotSeries ps = pressureChart.View.AddPlotSeries();

                            depthSeries.InitializePlotSeries(ps);

                            //ps.Zone = pressureData.Zones;

                            ps.SeriesShapeColor = PressureChart.ConvertToViewColor(PressureDepthSeries.GetColor(ps));

                            chartSeries = pressureChart.AddSeries(ps, depthSeries);

                            formatSeriesMarker(chartSeries);
                        }

                        new UnitSetter(pressureChart.View.UnitSystem).SetUnits(pressureData);
                        chartSeries.AddOrUpdate(pressureData);
                    }
                }
            }
            catch (Exception ex)
            {
                string errDesc = ex.Message;
            }
        }

        //public void ErasePlotZone()
        //{
        //    for (int i = pressureChart.Series.Count - 1; i >= 0; i--)
        //    {
        //        PressureChartSeries pcs = (PressureChartSeries)pressureChart.Series[i];

        //        saveSeriesMarkerSettings(pcs);
        //        pressureChart.RemoveSeries(pcs);
        //    }
        //}

        //public void ErasePlotZones(WirelineRun wirelineRun)
        //{
        //    foreach (PressureDepthSeriesType t in Enum.GetValues(typeof(PressureDepthSeriesType)))
        //    {
        //        if ((PressureDepthSeriesType.None & t) == t)
        //            Erase(new PressureDepthSeries(wirelineRun, PressureDepthSeriesType.None));
        //    }
        //    //Erase(new PressureDepthSeries(wirelineRun, PressureDepthSeriesType.None));
        //}

        public void Erase(WirelineRun wirelineRun, PressureDepthSeriesType type)
        {
            foreach (PressureDepthSeriesType t in Enum.GetValues(typeof(PressureDepthSeriesType)))
            {
                if ((type & t) == t)
                    Erase(new PressureDepthSeries(wirelineRun, t));
            }
        }

        /// <summary>
        ///  Erase the series from the chart
        /// <remarks> do nothing if the series is not found</remarks>
        /// </summary>
        /// <param name="pdSeries"></param>
        public void Erase(PressureDepthSeries pdSeries)
        {
            if (pdSeries.PlotType == PressureDepthSeriesType.None)
                return;

            for (int i = pressureChart.Series.Count - 1; i >= 0; i--)
            {
                PressureChartSeries pcs = (PressureChartSeries)pressureChart.Series[i];

                if (pcs.PressureDepthSeries == pdSeries)
                {
                    saveSeriesMarkerSettings(pcs);
                    pressureChart.RemoveSeries(pcs);
                }
            }
        }

        /// <summary>
        ///  erase all the series from specific wireline run
        /// </summary>
        /// <param name="wirelineRun"></param>
        public void Erase(WirelineRun wirelineRun)
        {
            foreach (PressureDepthSeriesType type in Enum.GetValues(typeof(PressureDepthSeriesType)))
                Erase(wirelineRun, type);
        }

        /// <summary>
        /// remove the series of the specific type for all wirelines
        /// </summary>
        /// <param name="type"></param>
        public void Erase(PressureDepthSeriesType type)
        {
            foreach (WirelineRun wr in Chart.View.WirelineRuns)
                Erase(wr, type);
        }

        /// <summary>
        ///  Remove series from ChartSeries collection if it contains no point.
        /// </summary>
        public void RemoveSeriesWithoutPoints()
        {
            if (pressureChart.Series.Count > 0)
            {
                for (int counter = Chart.Series.Count - 1; counter >= 0; counter--)
                {
                    if (Chart.Series[counter].Count == 0)
                    {
                        saveSeriesMarkerSettings(Chart.Series[counter]);
                        Chart.RemoveSeries(Chart.Series[counter]);
                    }
                }
            }
        }

        #endregion

        #region properties

        public PressureChart Chart
        {
            get { return pressureChart; }
        }

        /// <summary>
        /// the Default series type to plot on the chart
        /// </summary>
        public PressureDepthSeriesType DefaultPlottingSeriesType
        {
            get { return plottingDefaultSeriesType; }
            internal set { plottingDefaultSeriesType = value; }
        }

        #endregion
    }
}
