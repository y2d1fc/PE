using log4net;
using RWeb6.FW.Units;
using RWeb6.UI.Windows.FormationPressure;
using Steema.TeeChart.Styles;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.UI.Windows.Chart;
using Infragistics.Win.UltraWinToolbars;
using RWeb6.FW.Persistence;
using System;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Represents a series in pressure view.
    /// </summary>
    public class PressureChartSeries : XYChartSeries, IPressureViewObject
    {
        private static readonly ILog logger = LogManager.GetLogger(typeof (PressureChartSeries));

        #region Event and delegate

        public delegate void PressureChartPointRemovedEventHandler(object sender, PressureChartPoint point);
        public event PressureChartPointRemovedEventHandler PressureChartPointRemoved;

        #endregion

        #region Variables

        private readonly PressureChart pressureChart;
        private readonly PlotSeries plotSeries;
        private readonly PressureDepthSeries pressureDepthSeries;

        #endregion

        #region Constructor

        internal protected PressureChartSeries(PressureChart chart, PlotSeries plotSeries, PressureDepthSeries pressureDepthSeries)
            : base(chart)
        {
            pressureChart = chart;
            this.plotSeries = plotSeries;
            this.pressureDepthSeries = pressureDepthSeries;

            SetChartSeriesProperties(this, plotSeries);
            PropertyChanged += PressureChartSeries_PropertyChanged;
            pressureChart.PotentialGradient.ValueChanged += ValueChanged;
            pressureChart.PotentialGradient.UnitChanged += UnitChanged;
            pressureChart.PotentialGradientDepthOffset.ValueChanged += ValueChanged;
            pressureChart.PotentialGradientDepthOffset.UnitChanged += UnitChanged;
            pressureChart.PropertyChanged += pressureChart_PropertyChanged;

            pressureChart.AfterDraw += pressureChart_AfterDraw;
        }

        #endregion

        #region Accessor

        //YFC 20140505
        //Add Property Publish Point 
        public System.Collections.Generic.IList<XYChartSeriesPoint> Points
        {
            get { return this.points; }
        }

        public PressureChart PressureChart
        {
            get { return pressureChart; }
        }

        //ARS-20120215
        public PlotSeries PlotSeries
        {
            get { return plotSeries; }
        }

        //TODO: the type of series can be indentify by pressure_depth Series
        public bool IsHydrostatic
        {
            get
            {
                //if (plotSeries.SeriesID != null)
                //{
                //    return plotSeries.SeriesID.Substring(0, 1) == "H";
                //}
                //return false;

                return PressureDepthSeries.PlotType == PressureDepthSeriesType.HydrostaticAfter || PressureDepthSeries.PlotType == PressureDepthSeriesType.HydrostaticBefore;
            }
        }

        public PressureDepthSeries PressureDepthSeries
        {
            get { return pressureDepthSeries; }
        }

        public override double ShiftX
        {
            get
            {
                return base.ShiftX;
            }
            set
            {
                base.ShiftX = value;
                //if (!pressureChart.PotentialMode)   //ARS-20120408
                //    base.ShiftX = value;
                //else
                //    throw new Exception("Pressure not allowed to be shifted in Normalized State");
                
            }
        }

        public override double ShiftY
        {
            get
            {
                return base.ShiftY;
            }
            set
            {
                base.ShiftY = value;
                //if (!pressureChart.PotentialMode)   //ARS-20120408
                //    base.ShiftY = value;
                //else
                //    throw new Exception("Depth not allowed to be shifted in Normalized State");
            }
        }

        #endregion

        #region Add/Remove points

        /// <summary>
        /// Add Or Update point. If the point doesn't exist it will be added to the series
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public void AddOrUpdate(FormationPressureData data)
        {
            //ARS-20120322 add try-catch
            try
            {
                //If exist, update existing point
                foreach (PressureChartPoint point in points)
                {
                    if (point.PressureViewObject as FormationPressureData == data)
                    {
                        point.UpdatePressureData(data);
                        return;
                    }
                }

                //Check weather plotType is compatible with the data type
                if ((PressureDepthSeries.PlotType == PressureDepthSeriesType.Outlier && !data.OutlierPoint) ||
                    (PressureDepthSeries.PlotType == PressureDepthSeriesType.FISP && data.OutlierPoint))
                {
                    return;
                }

                // Don't plot bad points
                QtyTVDepth depth = (QtyTVDepth)PressureDepthSeries.YProperty.GetValue(data, null);
                QtyPressure pressure = (QtyPressure)PressureDepthSeries.XProperty.GetValue(data, null);

                if (!depth.SIValue.HasValue || !pressure.SIValue.HasValue)
                {
                    return;
                }

                //If not exist, create new point
                PressureChartPoint newPoint = new PressureChartPoint(this, data, pressureDepthSeries.XProperty, pressureDepthSeries.YProperty);

                newPoint.Key = pressureDepthSeries.GetPointKey(data);
                points.Add(newPoint);
                UpdateReferencePoints();
            }
            catch (Exception ex)
            {
                string errDesc = ex.Message;
            }

        }

        //YFC 20260408 == Add Update Pressure Data For LWD
        public void AddOrUpdate(FormationLWDPressureData data)
        {
            //ARS-20120322 add try-catch
            try
            {
                //If exist, update existing point
                foreach (PressureChartPoint point in points)
                {
                    if (point.PressureViewObject as FormationLWDPressureData == data)
                    {
                        point.UpdatePressureData(data);
                        return;
                    }
                }

                //Check weather plotType is compatible with the data type
                if ((PressureDepthSeries.PlotType == PressureDepthSeriesType.Outlier ) ||
                    (PressureDepthSeries.PlotType == PressureDepthSeriesType.FISP ))
                {
                    return;
                }

                // Don't plot bad points
                QtyTVDepth depth = (QtyTVDepth)PressureDepthSeries.YProperty.GetValue(data, null);
                QtyPressure pressure = (QtyPressure)PressureDepthSeries.XProperty.GetValue(data, null);

                if (!depth.SIValue.HasValue || !pressure.SIValue.HasValue)
                {
                    return;
                }

                //If not exist, create new point
                PressureChartPoint newPoint = new PressureChartPoint(this, data, pressureDepthSeries.XProperty, pressureDepthSeries.YProperty);

                newPoint.Key = pressureDepthSeries.GetPointKey(data);
                points.Add(newPoint);
                UpdateReferencePoints();
            }
            catch (Exception ex)
            {
                string errDesc = ex.Message;
            }

        }

        public void Delete(FormationPressureData data)
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i] is PressureChartPoint)
                {
                    PressureChartPoint p = (PressureChartPoint)points[i];
                    if (p.PressureViewObject as FormationPressureData == data)
                    {
                        Delete(p);
                        break;
                    }
                }
            }
        }

        public void Delete(PressureChartPoint point)
        {
            Delete(point.Key);
            OnPressureChartPointRemoved(point);
        }

        public new void Clear()
        {
            while (points.Count > 0)
            {
                PressureChartPoint point = points[0] as PressureChartPoint;
                Delete(point);
            }
        }

        #endregion

        #region Event handler

        private void pressureChart_AfterDraw(object sender, Steema.TeeChart.Drawing.Graphics3D g)
        {
            if (SeriesPointShifting)
            {
                ShiftX = plotSeries.ShiftPressure.GetValue().GetValueOrDefault();
                ShiftY = plotSeries.ShiftDepth.GetValue().GetValueOrDefault();

                SeriesPointShifting = false;
            }
        }


        private void PressureChartSeries_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            setViewSeriesProperties(e.PropertyName);
        }

        private void UnitChanged(object sender, FW.Units.UnitChangedEventArgs e)
        {
            ResetShift();
            
            //ARS-20120322 test
            ShiftX = plotSeries.ShiftPressure.GetValue().GetValueOrDefault();
            ShiftY = plotSeries.ShiftDepth.GetValue().GetValueOrDefault();

            if (pressureChart.PotentialMode)
                UpdateChartObject();
        }

        private void ValueChanged(object sender, FW.Units.ValueChangedEventArgs e)
        {
            if (pressureChart.PotentialMode)
            {
                ResetShift();
                UpdateChartObject();
            }
        }

        private void pressureChart_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
           
            if (e.PropertyName == "PotentialMode")
            {
                ResetShift();     
                UpdateChartObject();
            }
        }

        protected override void toolTip_GetText(Steema.TeeChart.Tools.MarksTip sender, Steema.TeeChart.Tools.MarksTipGetTextEventArgs e)
        {
            try
            {
                string xUnit = Chart.XAxis.Unit;
                string yUnit = Chart.YAxis.Unit;

                string[] text = e.Text.Split(' ');
                e.Text = string.Format("Depth = {0} ({1}), {2} = {3} ({4})", text[1], yUnit,
                    pressureChart.PotentialMode ? "Potential" : "Pressure", text[0], pressureChart.PotentialMode ? yUnit : xUnit);
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message);
            }
        }

        #endregion

        #region Static utility

        internal static void SetChartSeriesProperties(XYChartSeries series, PlotSeries ps)
        {
            series.Title = ps.SeriesLabel;
            series.ShowInLegend = ps.ShowInLegend;
            series.Pointer.Style = ConvertToChartShape((PlotSeriesShape)ps.SeriesShape);
            series.SeriesMarker.Size = ps.SeriesShapeSize > 0 ? ps.SeriesShapeSize : (byte)3;
            series.SeriesMarker.Color = PressureChart.ConvertToChartColor(ps.SeriesShapeColor);
            series.Visible = ps.Visible;
        }

        internal static void SetViewSeriesProperties(PlotSeries viewSeries, XYChartSeries chartSeries)
        {
            viewSeries.SeriesLabel = chartSeries.Title;
            viewSeries.ShowInLegend = chartSeries.ShowInLegend;
            viewSeries.SeriesShape = (byte)ConvertToViewShape(chartSeries.Pointer.Style);
            viewSeries.SeriesShapeSize = (byte)chartSeries.SeriesMarker.Size;
            viewSeries.SeriesShapeColor = PressureChart.ConvertToViewColor(chartSeries.SeriesMarker.Color);
            viewSeries.Visible = chartSeries.Visible;
            viewSeries.ShiftPressure.SetValue(chartSeries.ShiftX);
            viewSeries.ShiftDepth.SetValue(chartSeries.ShiftY);
        }

        internal static PointerStyles ConvertToChartShape(PlotSeriesShape viewShape)
        {
            PointerStyles p = PointerStyles.Circle;

            switch (viewShape)
            {
                case PlotSeriesShape.Box:
                case PlotSeriesShape.BoxOpen:
                    p = PointerStyles.Rectangle;
                    break;
                case PlotSeriesShape.Circle:
                    p = PointerStyles.Circle;
                    break;
                case PlotSeriesShape.Plus:
                    p = PointerStyles.SmallDot;
                    break;
                case PlotSeriesShape.Cross:
                    p = PointerStyles.Cross;
                    break;
                case PlotSeriesShape.CrossX:
                    p = PointerStyles.DiagCross;
                    break;
                case PlotSeriesShape.Diamond:
                    p = PointerStyles.Diamond;
                    break;
                case PlotSeriesShape.DiamondOpen:
                    p = PointerStyles.Star;
                    break;
                case PlotSeriesShape.Triangle:
                    p = PointerStyles.Triangle;
                    break;
                case PlotSeriesShape.TriangleDownOpen:
                case PlotSeriesShape.TriangleDown:
                    p = PointerStyles.DownTriangle;
                    break;
                case PlotSeriesShape.TriangleLeftOpen:
                case PlotSeriesShape.TriangleLeft:
                    p = PointerStyles.LeftTriangle;
                    break;
                case PlotSeriesShape.TriangleRightOpen:
                case PlotSeriesShape.TriangleRight:
                    p = PointerStyles.RightTriangle;
                    break;
            }
            return p;
        }

        internal static PlotSeriesShape ConvertToViewShape(PointerStyles chartShape)
        {
            PlotSeriesShape shape = PlotSeriesShape.Circle;
            switch (chartShape)
            {
                case PointerStyles.Rectangle:
                    shape = PlotSeriesShape.Box;
                    break;
                case PointerStyles.Circle:
                    shape = PlotSeriesShape.Circle;
                    break;
                case PointerStyles.Cross:
                    shape = PlotSeriesShape.Cross;
                    break;
                case PointerStyles.DiagCross:
                    shape = PlotSeriesShape.CrossX;
                    break;
                case PointerStyles.Star:
                    shape = PlotSeriesShape.DiamondOpen;
                    break;
                case PointerStyles.Diamond:
                    shape = PlotSeriesShape.Diamond;
                    break;
                case PointerStyles.Triangle:
                    shape = PlotSeriesShape.Triangle;
                    break;
                case PointerStyles.DownTriangle:
                    shape = PlotSeriesShape.TriangleDown;
                    break;
                case PointerStyles.LeftTriangle:
                    shape = PlotSeriesShape.TriangleLeft;
                    break;
                case PointerStyles.RightTriangle:
                    shape = PlotSeriesShape.TriangleRight;
                    break;
                case PointerStyles.SmallDot:
                    shape = PlotSeriesShape.Plus;
                    break;
            }
            return shape;
        }

        #endregion

        #region IPressureViewObject Members

        public BOBase PressureViewObject
        {
            get { return plotSeries; }
        }

        public void UpdatePressureViewObject()
        {
            SetViewSeriesProperties(plotSeries, this);
        }

        public void UpdateChartObject()
        {
            for (int i = 0; i < points.Count; i++)
            {
                if (points[i] is PressureChartPoint)
                {
                    ((PressureChartPoint)points[i]).UpdateChartObject();
                }
            }
        }

        #endregion

        #region Event broadcast

        protected void OnPressureChartPointRemoved(PressureChartPoint point)
        {
            if (PressureChartPointRemoved != null)
            {
                PressureChartPointRemoved(this, point);
            }
        }

        #endregion

        #region Private utilities

        private void setViewSeriesProperties(string propertyName)
        {
            switch (propertyName)
            {
                case "ShiftX":
                    plotSeries.ShiftPressure.SetValue(ShiftX);
                    break;
                case "ShiftY":
                    plotSeries.ShiftDepth.SetValue(ShiftY);
                    break;
                case "Title":
                    plotSeries.SeriesLabel = Title;
                    break;
                case "Visible":
                    plotSeries.Visible = Visible;
                    break;
            }
        }

        //NOTE: moved to class pressure_depth series 
        //private string getPointKey(FormationPressureData data)
        //{
        //    string flag = getSeriesFlag();
        //    string key = flag + data.ID.ToString("B").ToUpper();
        //    return key;
        //}

        //private string getSeriesFlag()
        //{
        //    return plotSeries.SeriesID.Substring(0, 1);
        //}

        //private QtyPressure getPressure(FormationPressureData data)
        //{
        //    return data.FsipPsia;
        //}

        //private QtyPressure getHydrostatic(FormationPressureData data)
        //{
        //    return data.HydrostaticAfterPsia;
        //}

        #endregion

        #region Overide Method

        public override ToolBase[] GetContextMenuItems()
        {

            ToolBase chartSeriesProperties = new ButtonTool("chart_series_properties");
            chartSeriesProperties.SharedProps.Caption = "Series Properties";

            chartSeriesProperties.ToolClick += delegate {
                                                            PressureChartDialog.ShowDialog(pressureChart, 3, pressureChart.SessionKey);
            };

            // add the new menu to menus of base class...
            ToolBase[] xyChartSeriesContextMenuItems = base.GetContextMenuItems();
            ToolBase[] contextMenuItems = new ToolBase[xyChartSeriesContextMenuItems.Length + 1];
            xyChartSeriesContextMenuItems.CopyTo(contextMenuItems, 0);
            contextMenuItems[contextMenuItems.Length - 1] = chartSeriesProperties;

            return contextMenuItems;
        }

        #endregion
    }
}