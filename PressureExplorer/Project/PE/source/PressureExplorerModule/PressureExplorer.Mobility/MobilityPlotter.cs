using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.UI.Windows.Chart;
using RWeb.Wireline.Interface;
using System.Drawing;
using RWeb6.BO.FormationPressure;
using System.Windows.Forms;
using RWeb6.FW.Persistence;

namespace RWeb.PressureExplorer.Mobility
{
    public class MobilityPlotter
    {
        private object @object;
        private XYChart chart;
        private string[] xProperties;
        private string yProperty;
        const string MOBILITY_SERIES_KEY = "MoblitySeries";

        public XYChart Chart
        {
            get { return chart; }
        }


        public void Plot(IWirelineRun wirelinerun)
        {
            string key = getSeriesKey(wirelinerun);
            XYChartSeries s = getSeriesByKey(key);
            if (s == null)
                s = createSeries(wirelinerun);

            foreach (FormationPressureData fpd in wirelinerun.FormationPressureData)
            {
                XYChartSeriesPoint p = s.Add(fpd.Mobility.GetValue().Value, fpd.PretestTVDSS.GetValue().Value);
            }
        }

        private string getSeriesKey(IWirelineRun run)
        {
           return "Mobility" + run.ID.ToString("B").ToUpper(); 
        }

        private XYChartSeries getSeriesByKey(string key)
        {
            foreach (XYChartSeries s in chart)
            {
                if (s.Key == key)
                    return s;
            }
            return null;
        }

        private XYChartSeries createSeries(IWirelineRun wirelinerun)
        {
            string key = getSeriesKey(wirelinerun);

            XYChartSeries se= chart.AddSeries(key, wirelinerun.RunNumber + "_Mobility");
            se.Color = Color.Blue;
            return se;
        }

    }
}
