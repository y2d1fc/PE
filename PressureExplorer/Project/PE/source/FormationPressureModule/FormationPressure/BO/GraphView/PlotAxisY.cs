using RWeb6.FW.Units;

namespace RWeb6.BO.FormationPressure.GraphView
{
    /// <summary>
    /// Summary description for PlotAxisY.
    /// </summary>
    public class PlotAxisY : PlotAxis
    {
        private PlotAxisY()
        {
            axisMax = new QtyTVDepth();
            axisMin = new QtyTVDepth();
            unit = new QtyTVDepth();
            minorUnit = new QtyTVDepth();
            ReverseAxis = true;

            if (DefaultMin == null || DefaultMax == null)
            {
                DefaultMin = new QtyTVDepth();
                DefaultMax = new QtyTVDepth();

                //default min, max = 0 - 4000 m
                DefaultMin.Unit = UnitFactory.CreateUnit(321); //id for metre is 321
                DefaultMin.SetValue(0);

                DefaultMax.Unit = DefaultMin.Unit;
                DefaultMax.SetValue(4000);
            }
        }

        internal PlotAxisY(Plot plot):this()
        {
            Plot = plot;
        }
    }
}
