namespace RWeb.PressureExplorer.Interface.Constants
{
    public static class SmartPartID
    {
        private const string PRESSURE_CHART_ID_PREFIX = "PressureChart_";
        public static string GetPressureChartID(string viewID)
        {
            return PRESSURE_CHART_ID_PREFIX + viewID;
        }
    }
}
