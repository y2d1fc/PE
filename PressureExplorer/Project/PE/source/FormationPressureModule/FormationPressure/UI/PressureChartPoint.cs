using System;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Units;
using RWeb6.BO.FormationPressure;
using RWeb6.UI.Windows.Chart;
using System.Reflection;
using System.ComponentModel;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.FormationPressure;
using RWeb6.BO.Wireline;

namespace RWeb6.FormationPressure.UI
{
    public class PressureChartPoint : XYChartSeriesPoint, IPressureViewObject
    {
        #region Variables

        protected FormationPressureData data;
        protected FormationLWDPressureData lwdData;
        protected QtyPressure pressure;
        protected QtyTVDepth depth;

        private readonly PropertyInfo xProp;
        private readonly PropertyInfo yProp;
        private readonly PressureChart chart;

        private readonly PressureChartSeries series;

        #endregion

        #region Constructor

        internal protected PressureChartPoint(PressureChartSeries series, FormationPressureData data, PropertyInfo xProp, PropertyInfo yProp)
            : base(series)
        {
            this.data = data;
            this.data.PropertyChanged += data_PropertyChanged;

            this.xProp = xProp;
            this.yProp = yProp;

            pressure = (QtyPressure)xProp.GetValue(data, null);
            depth = (QtyTVDepth)yProp.GetValue(data, null);

            this.series = series;
            chart = (PressureChart)series.Chart;

            //TODO: re-check result
            base.Y = Depth;
            base.X = getXAxisValue();

            Disposed += PressureChartPoint_Disposed;
            chart.Disposed += PressureChartPoint_Disposed;
        }


        internal protected PressureChartPoint(PressureChartSeries series, FormationLWDPressureData data, PropertyInfo xProp, PropertyInfo yProp)
            : base(series)
        {
            this.lwdData = data;
            this.lwdData.PropertyChanged += data_PropertyChanged;

            this.xProp = xProp;
            this.yProp = yProp;

            pressure = (QtyPressure)xProp.GetValue(data, null);
            depth = (QtyTVDepth)yProp.GetValue(data, null);

            this.series = series;
            chart = (PressureChart)series.Chart;

            //TODO: re-check result
            base.Y = Depth;
            base.X = getXAxisValue();

            Disposed += PressureChartPoint_Disposed;
            chart.Disposed += PressureChartPoint_Disposed;
        }


        #endregion

        #region Event Handlers

        private void data_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == yProp.Name)
            {
                if (depth.SIValue.HasValue)
                    Y = Depth;
            }
            else if (e.PropertyName == xProp.Name)
            {
                if(pressure.SIValue.HasValue)
                    X = getXAxisValue();
            }

            if(!depth.SIValue.HasValue || !pressure.SIValue.HasValue)
            {
                delete();
            }
        }

        private void PressureChartPoint_Disposed(object sender, EventArgs e)
        {
            if (chart != null)
            {
                chart.Disposed -= PressureChartPoint_Disposed;
            }

            data.PropertyChanged -= data_PropertyChanged;
        }

        #endregion

        #region Accessor

        public double Pressure
        {
            get { return pressure.GetValue(chart.XAxisUnit).GetValueOrDefault(); }
        }

        public double Depth
        {
            get { return depth.GetValue(chart.YAxisUnit).GetValueOrDefault(); }
        }

        //ARS-20111127
        public string[] Info
        {
            get
            {
                string[] s = new string[3];
                //YFC 20260903 == Add for lwd if lwdRun Isinya tidak ada
                if (this.data.RunType == "LWD")
                {
                    if (this.data.LWDRun == null)
                    {
                        WirelineFacade wirelineFacade = new WirelineFacade();
                        string _sessionKey = Guid.NewGuid().ToString();
                        LWDRun lwdRun = wirelineFacade.GetLWDRunByID(_sessionKey, this.data.WirelineRun.ID);
                        this.data.LWDRun = lwdRun;
                        this.data.WirelineRun.LWDRun = lwdRun;
                    }
                }
                
                if (this.data.Well != null)
                {
                    s[0] = this.data.Well.ToString();
                    //YFC20260430
                    if (this.data.WirelineRun.RunType == "LWD")
                        s[1] = "Suite ";
                    else
                        s[1] = "Suite " + this.data.WirelineSuite.ToString();
                    s[2] = "Run " + this.data.WirelineRun.ToString();
                    
                }
                return s;
            }
        }


        #endregion

        #region IPressureViewObject Members

        public BOBase PressureViewObject
        {
            get { return data; }
        }

        public void UpdatePressureViewObject()
        {
            // Do nothing
        }

        public void UpdateChartObject()
        {
            X = getXAxisValue();

            //ARS-20120322
            //aware of shifted value
            double depthShift = (double)this.series.PlotSeries.ShiftDepth.GetValue().GetValueOrDefault();
            Y = Depth + depthShift;

            //original
            //Y = Depth;
        }

        #endregion

        #region Utility

        internal void UpdatePressureData(FormationPressureData pressureData)
        {
            if ((series.PressureDepthSeries.PlotType == PressureDepthSeriesType.FISP && pressureData.OutlierPoint) ||
                (series.PressureDepthSeries.PlotType == PressureDepthSeriesType.Outlier && !pressureData.OutlierPoint))
            {
                delete();
            }
            else
            {
                QtyBase currentValue = (QtyBase)xProp.GetValue(data, null);
                QtyBase newValue = (QtyBase)xProp.GetValue(pressureData, null);

                currentValue.SetValue(newValue.GetValue(), newValue.Unit);

                currentValue = (QtyBase)yProp.GetValue(data, null);
                newValue = (QtyBase)yProp.GetValue(pressureData, null);

                currentValue.SetValue(newValue.GetValue(), newValue.Unit);
            }
        }

        //YFC 20260408 == Add Update Pressure Data For LWD
        internal void UpdatePressureData(FormationLWDPressureData pressureData)
        {
            if ((series.PressureDepthSeries.PlotType == PressureDepthSeriesType.FISP ) ||
                (series.PressureDepthSeries.PlotType == PressureDepthSeriesType.Outlier))
            {
                delete();
            }
            else
            {
                QtyBase currentValue = (QtyBase)xProp.GetValue(data, null);
                QtyBase newValue = (QtyBase)xProp.GetValue(pressureData, null);

                currentValue.SetValue(newValue.GetValue(), newValue.Unit);

                currentValue = (QtyBase)yProp.GetValue(data, null);
                newValue = (QtyBase)yProp.GetValue(pressureData, null);

                currentValue.SetValue(newValue.GetValue(), newValue.Unit);
            }
        }

        private double getXAxisValue()
        {
            if (depth.SIValue.HasValue && pressure.SIValue.HasValue)
            {
                double result = 0;
                if (((PressureChartSeries)Series).PressureChart.PotentialMode)
                {
                    //ARS-20120320
                    //CalculatePotential yang dipassing adalah nilai depth dan pressure sebelum dishift??
                    double depthShift = (double)this.series.PlotSeries.ShiftDepth.GetValue().GetValueOrDefault();
                    double pressureShift = (double)this.series.PlotSeries.ShiftPressure.GetValue().GetValueOrDefault();
                    result = ((PressureChartSeries)Series).PressureChart.CalculatePotential(Depth + depthShift, Pressure + pressureShift);

                    //original
                    //result = ((PressureChartSeries)Series).PressureChart.CalculatePotential(Depth, Pressure);
                }
                else
                {
                    //ARS-20120322
                    //return value and its shift
                    double pressureShift = (double)this.series.PlotSeries.ShiftPressure.GetValue().GetValueOrDefault();  
                    result = Pressure + pressureShift;
                    
                    //original
                    //result = Pressure;
                }
                return result;
                
            }

            return 0;   // <-- not right!
        }

        private void delete()
        {
            data.PropertyChanged -= data_PropertyChanged;
            series.Delete(this);
        }

        #endregion

        #region Overide method

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            Type t = GetType();
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Depth"), "Depth ("+chart.YAxis.Unit+")", "Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Pressure"), ((chart.PotentialMode)?"Potential ("+chart.YAxis.Unit+")":"Pressure ("+chart.XAxis.Unit+")"), "Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Series"), "Series", ""));
            return pdc;
        }

        public override string ToString()
        {
            return "Series Point";
        }

        #endregion
    }
}