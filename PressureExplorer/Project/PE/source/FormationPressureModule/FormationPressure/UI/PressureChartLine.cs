using System;
using System.ComponentModel;
using RWeb.Infrastructure.Interface;
using RWeb6.UI.Windows.FormationPressure;
using Steema.TeeChart.Drawing;
using RWeb6.UI.Windows.Chart;
using RWeb6.FW.Units;
using System.Windows.Forms;
using RWeb6.FW.Persistence;
using Infragistics.Win.UltraWinToolbars;
using BOGradient = RWeb6.BO.FormationPressure.GraphView.Gradient;
using Resources=RWeb6.FormationPressure.UI.Properties.Resources;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Represents a pressure view gradient.
    /// </summary>
    public class PressureChartLine : ChartLine, IPressureViewObject
    {
        #region Variable

        private static UnitPreference gradientUnitPreference;

        //To calculate slope
        private readonly QtyPressure qtyPressure = new QtyPressure();
        private readonly QtyTVDepth qtyTvDepth = new QtyTVDepth();

        private readonly BO.FormationPressure.GraphView.Gradient gradient;
        private readonly PressureChart pressureChart;
        private readonly UnitPreference tempGradientUnitPref;

        #endregion

        #region Constructor

        internal PressureChartLine(PressureChart chart, BOGradient gradient)
            : base(chart)
        {
            pressureChart = chart;
            this.gradient = gradient;

            tempGradientUnitPref = (UnitPreference)GradientUnitPreference.Clone();

            SetChartLineProperties(this, gradient, false);

            if (Annotation.Left == 0 || Annotation.Top == 0 || gradient.ID == Guid.Empty)
            {
                SetChartLineDefault();
            }
            
            registerEventHandler();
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
            set
            {
                if (!LockGradient)
                {
                    EndPos = new PointDouble(calculateEndPosX(value.Value), EndPos.Y);
                    OnPropertyChanged("PressureSlope");
                }
            }
        }

        public string PressureEquation
        {
            get { return GetEquation(); }
        }

        internal static UnitPreference GradientUnitPreference
        {
            get
            {
                if (gradientUnitPreference == null)
                {
                    //load from cache
                    gradientUnitPreference = UnitSetter.GetUnitPreference(typeof (BO.FormationPressure.GraphView.Gradient).GetProperty("GradientValue"));
                }
                return gradientUnitPreference;
            }
        }

        #endregion

        #region Private Methods

/*
        private void setChartLineProperties()
        {
            this.PropertyChanged -= PressureChartLine_PropertyChanged;
            SetChartLineProperties(this, gradient);
            PropertyChanged += PressureChartLine_PropertyChanged;
        }
*/
        private void registerEventHandler()
        {
            // Assign event handler for UI's events
            PropertyChanged += PressureChartLine_PropertyChanged;

            pressureChart.PropertyChanged += pressureChart_PropertyChanged;
            pressureChart.PotentialGradient.ValueChanged += Potential_ValueChanged;
            pressureChart.PotentialGradient.UnitChanged += Potential_UnitChanged;
            pressureChart.Disposed += pressureChart_Disposed;

            // Assign event handler for BO's events
            gradient.DepthStart.UnitChanged += LinePosition_UnitChanged;
            gradient.DepthEnd.UnitChanged += LinePosition_UnitChanged;
            gradient.PressureStart.UnitChanged += LinePosition_UnitChanged;
            gradient.PressureEnd.UnitChanged += LinePosition_UnitChanged;

            gradient.View.UnitSystemChanged += View_UnitSystemChanged;
        }

        private void unregisterEventHandler()
        {
            // Assign event handler for UI's events
            PropertyChanged -= PressureChartLine_PropertyChanged;

            if (pressureChart != null)
            {
                pressureChart.PropertyChanged -= pressureChart_PropertyChanged;
                pressureChart.PotentialGradient.ValueChanged -= Potential_ValueChanged;
                pressureChart.PotentialGradient.UnitChanged -= Potential_UnitChanged;
            }

            if (gradient != null)
            {
                gradient.DepthStart.UnitChanged -= LinePosition_UnitChanged;
                gradient.DepthEnd.UnitChanged -= LinePosition_UnitChanged;
                gradient.PressureStart.UnitChanged -= LinePosition_UnitChanged;
                gradient.PressureEnd.UnitChanged -= LinePosition_UnitChanged;
                gradient.View.UnitSystemChanged -= View_UnitSystemChanged;
            }
        }

        /// <summary>
        /// Calculate EndPos X value coordinate base on the slope
        /// </summary>
        /// <param name="slope"></param>
        /// <returns></returns>
        private double calculateEndPosX(double slope)
        {
            gradient.GradientValue.SetValue(slope);

            qtyTvDepth.Unit = pressureChart.YAxisUnit;
            qtyTvDepth.SetValue(StartPos.Y - EndPos.Y);

            double startX = CalculatePressure(pressureChart, StartPos.Y, StartPos.X);

            qtyPressure.Unit = pressureChart.XAxisUnit;
            qtyPressure.SetValue(startX);

            qtyPressure.SIValue = qtyPressure.SIValue.Value - (gradient.GradientValue.SIValue.Value * qtyTvDepth.SIValue.Value);
            return (pressureChart.PotentialMode) ? pressureChart.CalculatePotential(EndPos.Y, qtyPressure.GetValue()) : qtyPressure.GetValue().Value;
        }

        private void lockTool_ToolClick(object sender, ToolClickEventArgs e)
        {
            LockGradient = !LockGradient;
            pressureChart.Refresh();
        }

        #endregion

        #region Chart object event handlers

        private void pressureChart_Disposed(object sender, EventArgs e)
        {
            unregisterEventHandler();
        }

        private void pressureChart_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PotentialMode")
            {
                SetChartLineProperties(this, gradient, true);
            }
        }

        private void Potential_UnitChanged(object sender, UnitChangedEventArgs e)
        {
            if (pressureChart.PotentialMode)
                SetChartLineProperties(this, gradient, true);
        }

        private void Potential_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (pressureChart.PotentialMode)
            {
                SetChartLineProperties(this, gradient, true);
            }
        }

        private void PressureChartLine_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SetViewGradientProperties(gradient, this, e.PropertyName);
        }

        #endregion

        #region Gradient's event handler

        private void View_UnitSystemChanged(UnitSystem oldUnitSystem, UnitSystem newUnitSystem)
        {
            SetChartLineProperties(this, gradient, true);
        }

        private void LinePosition_UnitChanged(object sender, UnitChangedEventArgs e)
        {
            SetChartLineProperties(this, gradient, true);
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
            SetChartLineProperties(this, gradient, false);
        }

        #endregion

        #region Static utility

        internal static void SetChartLineProperties(ChartLine chartLine, BO.FormationPressure.GraphView.Gradient gradient, bool updatePositionOnly)
        {
            chartLine.StartPos = new PointDouble(calculateX((PressureChart)chartLine.Chart, gradient.DepthStart.GetValue().GetValueOrDefault(),
                                                            gradient.PressureStart.GetValue().GetValueOrDefault()), gradient.DepthStart.GetValue().GetValueOrDefault());

            chartLine.EndPos = new PointDouble(calculateX((PressureChart)chartLine.Chart, gradient.DepthEnd.GetValue().GetValueOrDefault(),
                                                          gradient.PressureEnd.GetValue().GetValueOrDefault()), gradient.DepthEnd.GetValue().GetValueOrDefault());

            if (updatePositionOnly)
                return;

            chartLine.Color = PressureChart.ConvertToChartColor(gradient.Color);
            chartLine.Style = PressureChart.ConvertToChartLineStyle(gradient.LineStyle);
            chartLine.Width = gradient.LineSize > 0 ? (int)gradient.LineSize : 1;
            chartLine.Visible = gradient.Visible;
            chartLine.ShowInLegend = gradient.ShowInLegend;

            chartLine.Annotation.Text = gradient.Caption ?? string.Empty;
            //chartLine.Annotation.Label = gradient.TrendLabel;
            chartLine.LabelText = gradient.TrendLabel;

            DisplayAttributes displayAttr = DisplayAttributes.None;
            if (gradient.ShowLabel)
                displayAttr |= DisplayAttributes.ShowLabelText;
            if (gradient.ShowEquation)
                displayAttr |= DisplayAttributes.ShowEquation;
            if (gradient.ShowRSquared)
                displayAttr |= DisplayAttributes.ShowRSquared;
            if (gradient.ShowGradient)
                displayAttr |= DisplayAttributes.ShowGradient;

            chartLine.LineDisplayAttributes = displayAttr;

            if (gradient.ShowRSquared)
            {
                string RSquaredFormat = gradient.RSquare.ToString("0.0000");
                chartLine.Annotation.Text = chartLine.Annotation.Text.Replace("0.0000", RSquaredFormat);
            }

            chartLine.Annotation.BackColor = gradient.CaptionBackColor == 0 ? System.Drawing.Color.White : PressureChart.ConvertToChartColor(gradient.CaptionBackColor);
            chartLine.Annotation.BackgroundTransparent = gradient.CaptionTransparent;
            chartLine.Annotation.BorderColor = PressureChart.ConvertToChartColor(gradient.CaptionBorderColor);
            chartLine.Annotation.BorderVisible = gradient.CaptionHasBorder;

            //Position of the label
            BO.FormationPressure.GraphView.Plot p = (BO.FormationPressure.GraphView.Plot)gradient.View.Plots[0];

            if (p.XAxis.AxisMin.Unit == null)
                p.XAxis.AxisMin.Unit = gradient.GradientValue.Unit;
            //{
            //    RWeb6.FW.Units.UnitSetter unitsetter = new RWeb6.FW.Units.UnitSetter(gradient.View.UnitSystem);
            //    unitsetter.SetUnits(p.XAxis.AxisMin);
            //}
                //p.XAxis.AxisMin.Unit = gradient.GradientValue.Unit;

            if (p.YAxis.AxisMin.Unit == null)
                p.YAxis.AxisMin.Unit = gradient.GradientValue.Unit;

            double leftPos = gradient.CaptionOffsetX.GetValue(p.XAxis.AxisMin.Unit).GetValueOrDefault();
            double topPos = gradient.CaptionOffsetY.GetValue(p.YAxis.AxisMin.Unit).GetValueOrDefault();

            if (leftPos > 0 && topPos > 0)
            {
                chartLine.Annotation.Left = leftPos;
                chartLine.Annotation.Top = topPos;
            }

            // Font attributes
            chartLine.Annotation.Font.Name = gradient.FontName;
            chartLine.Annotation.Font.Bold = gradient.FontBold;
            chartLine.Annotation.Font.Italic = gradient.FontItalic;
            chartLine.Annotation.Font.Strikeout = gradient.FontStrikethru;
            chartLine.Annotation.Font.Underline = gradient.FontUnderline;
            chartLine.Annotation.Font.Color = PressureChart.ConvertToChartColor(gradient.FontColor);

            if (gradient.FontSize > 0)
            {
                chartLine.Annotation.Font.Size = (int)gradient.FontSize;
            }

            chartLine.LockGradient =  gradient.KeepWithData;
        }

        internal static void SetViewGradientProperties(BO.FormationPressure.GraphView.Gradient gradient, ChartLine chartLine, string propertyName)
        {
            PressureChart pressureChart = (PressureChart)chartLine.Chart;

            switch (propertyName)
            {
                case "StartPos":
                    if (pressureChart.PotentialMode)
                        gradient.PressureStart.SetValue(pressureChart.CalculatePressure(chartLine.StartPos.Y, chartLine.StartPos.X));
                    else
                        gradient.PressureStart.SetValue(chartLine.StartPos.X);

                    gradient.DepthStart.SetValue(chartLine.StartPos.Y);
                    break;
                case "EndPos":
                    if (pressureChart.PotentialMode)
                        gradient.PressureEnd.SetValue(pressureChart.CalculatePressure(chartLine.EndPos.Y, chartLine.EndPos.X));
                    else
                        gradient.PressureEnd.SetValue(chartLine.EndPos.X);

                    gradient.DepthEnd.SetValue(chartLine.EndPos.Y);

                    break;
            }
        }

        internal static void SetViewGradientProperties(BO.FormationPressure.GraphView.Gradient gradient, ChartLine chartLine)
        {
            gradient.KeepWithData = (chartLine is TrendLine);
            gradient.LineStyle = PressureChart.ConvertToViewDashStyle(chartLine.Style);
            gradient.LineSize = (byte)(chartLine.Width < 256 ? chartLine.Width : 255);
            gradient.Color = PressureChart.ConvertToViewColor(chartLine.Color);

            if (((PressureChart)chartLine.Chart).PotentialMode)
            {
                PressureChart pc = (PressureChart)chartLine.Chart;
                gradient.PressureStart.SetValue(pc.CalculatePressure(chartLine.StartPos.Y, chartLine.StartPos.X));
                gradient.PressureEnd.SetValue(pc.CalculatePressure(chartLine.EndPos.Y, chartLine.EndPos.X));
                //gradient.CaptionOffsetX.SetValue(pc.CalculatePressure(chartLine.Annotation.Top, chartLine.Annotation.Left) - pc.CalculatePressure(0, 0)); // - chartLine.Chart.XAxis.Minimum); 
                gradient.CaptionOffsetX.SIValue = 0;
            }
            else
            {
                gradient.PressureStart.SetValue(chartLine.StartPos.X);
                gradient.PressureEnd.SetValue(chartLine.EndPos.X);
                gradient.CaptionOffsetX.SetValue(chartLine.Annotation.Left);
            }

            gradient.DepthStart.SetValue(chartLine.StartPos.Y);
            gradient.DepthEnd.SetValue(chartLine.EndPos.Y);

            gradient.CaptionOffsetY.SetValue(chartLine.Annotation.Top);

            gradient.ShowRSquared = (chartLine.LineDisplayAttributes & DisplayAttributes.ShowRSquared) == DisplayAttributes.ShowRSquared; // chartLine.Annotation.ShowRSquared;
            gradient.ShowLabel = (chartLine.LineDisplayAttributes & DisplayAttributes.ShowLabelText) == DisplayAttributes.ShowLabelText; //chartLine.Annotation.ShowLabel;
            gradient.ShowEquation = (chartLine.LineDisplayAttributes & DisplayAttributes.ShowEquation) == DisplayAttributes.ShowEquation; // chartLine.Annotation.ShowEquation;
            gradient.ShowGradient = (chartLine.LineDisplayAttributes & DisplayAttributes.ShowGradient) == DisplayAttributes.ShowGradient;//chartLine.Annotation.ShowGradient;

            if (chartLine.Slope.HasValue)
            {
                //gradient.GradientValue.SetValue(chartLine.Slope.Value);
                if (gradient.GradientValue.SIValue.HasValue && gradient.GradientValue.SIValue.Value != 0)
                {
                    gradient.Slope = 1 / gradient.GradientValue.SIValue.Value;

                    if (chartLine.HorizontalOffset.HasValue)
                    {
                        gradient.YSection.SetValue(-chartLine.HorizontalOffset.Value / chartLine.Slope.Value);
                    }
                }
            }

            gradient.Caption = chartLine.Annotation.Text;
            gradient.CaptionBackColor = PressureChart.ConvertToViewColor(chartLine.Annotation.BackColor);
            gradient.CaptionBorderColor = PressureChart.ConvertToViewColor(chartLine.Annotation.BorderColor);
            gradient.CaptionHasBorder = chartLine.Annotation.BorderVisible;
            //gradient.TrendLabel = chartLine.Annotation.Label;
            gradient.TrendLabel = chartLine.LabelText;

            gradient.FontName = chartLine.Annotation.Font.Name;
            gradient.FontBold = chartLine.Annotation.Font.Bold;
            gradient.FontItalic = chartLine.Annotation.Font.Italic;
            gradient.FontUnderline = chartLine.Annotation.Font.Underline;
            gradient.FontStrikethru = chartLine.Annotation.Font.Strikeout;
            gradient.FontColor = PressureChart.ConvertToViewColor(chartLine.Annotation.Font.Color);
            gradient.FontSize = chartLine.Annotation.Font.Size;

            gradient.Visible = chartLine.Visible;
            gradient.ShowInLegend = chartLine.ShowInLegend;
            gradient.KeepWithData = chartLine.LockGradient;
        }

        internal static string FormatGradientText(string gradientText, double? slope, string unitName)
        {
            if (slope.HasValue)
                gradientText += slope.Value.ToString(NUMERIC_STRING_FORMAT) + " " + unitName;
            else
                gradientText += "N/A";

            return gradientText;
        }

        internal static double CalculatePressure(PressureChart chart, double y, double x)
        {
            double pressure = chart.PotentialMode ? chart.CalculatePressure(y, x) : x;
            return pressure;
        }

        /// <summary>
        /// Calculate X value coordinate because in potential mode this would be different.
        /// </summary>
        /// <param name="chart"></param>
        /// <param name="depth"></param>
        /// <param name="pressure"></param>
        /// <returns></returns>
        private static double calculateX(PressureChart chart, double depth, double pressure)
        {
            double x = chart.PotentialMode ? chart.CalculatePotential(depth, pressure) : pressure;
            return x;
        }

        #endregion

        #region IHasAnnotation override

        /// <remarks>Slope formula = (StartX - EndX)/(StartY-EndY)</remarks>
        public override double? GetSlope()
        {
            qtyPressure.Unit = pressureChart.XAxisUnit;
            qtyTvDepth.Unit = pressureChart.YAxisUnit;

            if (StartPos.Y != EndPos.Y)
            {
                double startX = CalculatePressure(pressureChart, StartPos.Y, StartPos.X);
                double endX = CalculatePressure(pressureChart, EndPos.Y, EndPos.X);

                qtyPressure.SetValue(startX - endX);
                qtyTvDepth.SetValue(StartPos.Y - EndPos.Y);

                gradient.GradientValue.SIValue = qtyPressure.SIValue.Value / qtyTvDepth.SIValue.Value;
                gradient.GradientValue.Unit = tempGradientUnitPref.GetUnit(gradient.View.UnitSystem);
            }
            else
            {
                gradient.GradientValue.SIValue = null;
            }

            return gradient.GradientValue.GetValue();
        }

        public override string GetEquation()
        {
            double? slope = GetSlope();
            double? horizOffset = GetHorizontalOffset();
            return slope != null && horizOffset != null ? GetEquationString(GetSlope(), GetHorizontalOffset()) : string.Empty;
        }

        public override double? GetHorizontalOffset()
        {
            double? horizOffset = null;
            double? slope = GetSlope();
            if (slope.HasValue)
            {
                double startX = CalculatePressure(pressureChart, StartPos.Y, StartPos.X);
                horizOffset = startX - Slope.Value * StartPos.Y;
            }
            return horizOffset;
        }

        #endregion

        #region ICustomTypeDescriptor override

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = base.GetProperties();
            Type t = GetType();
            string slopeUnit = gradient.GradientValue.Unit.UnitName;
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("StartPressure", typeof(double)), "Start Pressure (" + pressureChart.XAxis.Unit + ")", "Gradient Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("EndPressure", typeof(double)), "End Pressure (" + pressureChart.XAxis.Unit + ")", "Gradient Data"));
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PressureSlope"), "Slope (" + slopeUnit + ")", "Gradient Data"));
            return pdc;
        }

        #endregion

        #region Override method

        public override ToolBase[] GetContextMenuItems()
        {
            //Get Array of ToolBase from the parent
            ToolBase[] arrToolBase = base.GetContextMenuItems();

            ButtonTool lockTool = new ButtonTool("Lock_Gradient");
            lockTool.SharedProps.Caption = string.Format("{0} Gradient \"{1}\"", (LockGradient) ? "Unlock" : "Lock", ToString());
            lockTool.ToolClick += lockTool_ToolClick;
            lockTool.CustomizedImage = (LockGradient) ? Resources.UnlockIcon : Resources.LockIcon;

            //Resize The Array
            Array.Resize(ref arrToolBase, arrToolBase.Length + 1);

            //Add the new button tool
            arrToolBase[arrToolBase.Length - 1] = lockTool;

            return arrToolBase;
        }

        protected override void Delete()
        {
            unregisterEventHandler();
            base.Delete();
        }

        protected override string SetGradientText(string gradientText)
        {
            if (gradient != null) gradientText = FormatGradientText(gradientText, GetSlope(), tempGradientUnitPref.GetUnit(gradient.View.UnitSystem).UnitName);
            return gradientText;
        }

        public override DialogResult ShowPropertiesDialog()
        {
            return PressureChartLineDialog.ShowDialog(this, gradient, tempGradientUnitPref);
        }

        #endregion
    }
}
