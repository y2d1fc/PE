
using RWeb6.FW.Units;

namespace RWeb6.BO.FormationPressure.GraphView
{
    /// <summary>
    /// Represents an X axis.
    /// </summary>
    public class PlotAxisX : PlotAxis
    {
        #region Variables

        //Variable for Normalize/Potential mode
        readonly QtyTVDepth axisMaxNormalize = new QtyTVDepth();
        readonly QtyTVDepth axisMinNormalize = new QtyTVDepth();
        readonly QtyTVDepth unitNormalize = new QtyTVDepth();
        readonly QtyTVDepth minorUnitNormalize = new QtyTVDepth();

        #endregion

        #region Properties

        public QtyTVDepth AxisMaxNormalize
        {
            get { return axisMaxNormalize;}
        }

        public QtyTVDepth AxisMinNormalize
        {
            get { return axisMinNormalize;}
        }

        public QtyTVDepth UnitNormalize
        {
            get { return unitNormalize; }
        }

        public QtyTVDepth MinorUnitNormalize
        {
            get{return minorUnitNormalize; }
        }

        #endregion

        #region Constructor

        private PlotAxisX()
        {
            axisMax = new QtyPressure();
            axisMin = new QtyPressure();
            unit = new QtyPressure();
            minorUnit = new QtyPressure();
             
            if (DefaultMax == null || DefaultMin == null)
            {
                DefaultMin = new QtyPressure();
                DefaultMax = new QtyPressure();
                
                //default min, max = 0 - 500 bar
                DefaultMin.Unit = UnitFactory.CreateUnit(1029); // unit id for bar is 1029
                DefaultMin.SetValue(0);

                DefaultMax.Unit = DefaultMin.Unit;
                DefaultMax.SetValue(500);
            }

        }

        internal PlotAxisX(Plot plot):this()
        {
            Plot = plot;
        }

        #endregion

        #region Method

        internal void SetNormalizeUnit(RWeb6.FW.Units.Unit unit)
        {
            axisMaxNormalize.Unit = unit;
            axisMinNormalize.Unit = unit;
            unitNormalize.Unit = unit;
            minorUnitNormalize.Unit = unit;
        }

        #endregion
    }
}
