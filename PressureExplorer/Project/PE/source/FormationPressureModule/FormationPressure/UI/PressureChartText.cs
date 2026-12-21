using RWeb6.UI.Windows.Chart;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.FormationPressure;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Represents a pressure view text.
    /// </summary>
    public class PressureChartText : ChartText, IPressureViewObject
    {
        #region Variable

        private readonly PressureChart pressureChart;
        private readonly Text viewText;

        #endregion

        #region Constructor

        internal PressureChartText(PressureChart c, Text t)
            : base(c)
        {
            pressureChart = c;
            viewText = t;
            SetChartTextProperties(this, t);

            registerEventHandler();
        }

        #endregion

        #region Methods

        private void registerEventHandler()
        {
            PropertyChanged += PressureChartText_PropertyChanged;
            viewText.DepthStart.UnitChanged += TextPosition_UnitChanged;
            viewText.PressureStart.UnitChanged += TextPosition_UnitChanged;
            pressureChart.PropertyChanged += pressureChart_PropertyChanged;
            pressureChart.PotentialGradient.UnitChanged += Potential_UnitChanged;
            pressureChart.PotentialGradient.ValueChanged += Potential_ValueChanged;
            pressureChart.PotentialGradientDepthOffset.UnitChanged += Potential_UnitChanged;
            pressureChart.PotentialGradientDepthOffset.ValueChanged += Potential_ValueChanged;
            pressureChart.Disposed += pressureChart_Disposed;
        }

        private void unregisterEventHandler()
        {
            PropertyChanged -= PressureChartText_PropertyChanged;

            if (viewText != null)
            {
                viewText.DepthStart.UnitChanged -= TextPosition_UnitChanged;
                viewText.PressureStart.UnitChanged -= TextPosition_UnitChanged;
            }

            if (pressureChart != null)
            {
                pressureChart.PropertyChanged -= pressureChart_PropertyChanged;
                pressureChart.PotentialGradient.UnitChanged -= Potential_UnitChanged;
                pressureChart.PotentialGradient.ValueChanged -= Potential_ValueChanged;
                pressureChart.PotentialGradientDepthOffset.UnitChanged -= Potential_UnitChanged;
                pressureChart.PotentialGradientDepthOffset.ValueChanged -= Potential_ValueChanged;
                pressureChart.Disposed -= pressureChart_Disposed;
            }
        }

        private void setTextPosition()
        {
            if (viewText.DepthStart.GetValue().HasValue && viewText.PressureStart.GetValue().HasValue)
            {
                Top = viewText.DepthStart.GetValue().Value;

                if (pressureChart.PotentialMode)
                    Left = pressureChart.CalculatePotential(viewText.DepthStart.GetValue(), viewText.PressureStart.GetValue());
                else
                    Left = viewText.PressureStart.GetValue().Value;
            }
            else
            {
                //TODO: check this valid default value, or throw error
                //Top = 0;
                //Left = 0;
                throw new RWeb6Exception("Cannot set text position. Text position values cannot be null.");  // in database it's null!
                // set logger?

            }
        }

        #endregion

        #region IPressureViewObject Members

        public BOBase PressureViewObject
        {
            get { return viewText; }
        }

        public void UpdatePressureViewObject()
        {
            SetViewTextProperties(viewText, this);
        }

        public void UpdateChartObject()
        {
            SetChartTextProperties(this, viewText);
        }

        #endregion

        #region Event handlers

        private void Potential_UnitChanged(object sender, FW.Units.UnitChangedEventArgs e)
        {
            if (pressureChart.PotentialMode)
                setTextPosition();
        }

        private void Potential_ValueChanged(object sender, FW.Units.ValueChangedEventArgs e)
        {
            if (pressureChart.PotentialMode)
                setTextPosition();
        }

        private void pressureChart_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "PotentialMode")
                setTextPosition();
        }

        private void PressureChartText_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Top":
                    viewText.DepthStart.SetValue(Top);
                    break;
                case "Left":
                    if (pressureChart.PotentialMode)
                    {
                        double pressure = pressureChart.CalculatePressure(Top, Left);
                        viewText.PressureStart.SetValue(pressure);
                    }
                    else
                        viewText.PressureStart.SetValue(Left);
                    break;
            }
        }

        private void TextPosition_UnitChanged(object sender, FW.Units.UnitChangedEventArgs e)
        {
            setTextPosition();
        }

        private void pressureChart_Disposed(object sender, System.EventArgs e)
        {
            unregisterEventHandler();
        }

        #endregion

        #region Overide Methods

        protected override void Delete()
        {
            unregisterEventHandler();
            base.Delete();
        }

        #endregion

        #region Static Utilities

        internal static void SetChartTextProperties(ChartText chartText, Text viewText)
        {
            //chartText.Top = viewText.DepthStart.GetValue();
            //bool potentialMode = false;
            //if (chartText.Chart is PressureChart)
            //{
            //    potentialMode = ((PressureChart)chartText.Chart).PotentialMode;
            //}

            //if (potentialMode)
            //{
            //    chartText.Left = ((PressureChart)chartText.Chart).CalculatePotential(viewText.DepthStart.GetValue(), viewText.PressureStart.GetValue());
            //}
            //else
            //{
            //    chartText.Left = viewText.PressureStart.GetValue();
            //}

            if (viewText.DepthStart.GetValue().HasValue && viewText.PressureStart.GetValue().HasValue)
            {
                chartText.Top = viewText.DepthStart.GetValue().Value;
                bool potentialMode = false;
                if (chartText.Chart is PressureChart)
                {
                    potentialMode = ((PressureChart)chartText.Chart).PotentialMode;
                }

                if (potentialMode)
                {
                    chartText.Left = ((PressureChart)chartText.Chart).CalculatePotential(viewText.DepthStart.GetValue(), viewText.PressureStart.GetValue());
                }
                else
                {
                    chartText.Left = viewText.PressureStart.GetValue().Value;
                }
            }
            else
            {
                //TODO: check this valid default value, or throw error
                //chartText.Top = 0;
                //chartText.Left = 0;
                throw new RWeb6Exception("Cannot set chart text properties. View object values cannot be null.");  // in database
                // set logger?

            }

            chartText.Text = viewText.Caption ?? string.Empty;
            chartText.BackColor = PressureChart.ConvertToChartColor(viewText.BackColor);
            chartText.BorderColor = PressureChart.ConvertToChartColor(viewText.BorderColor);
            chartText.BackgroundTransparent = viewText.Transparent;
            chartText.BorderVisible = viewText.HasBorder;
            chartText.Visible = viewText.Visible;
            chartText.Font.Name = viewText.FontName;
            chartText.Font.Bold = viewText.FontBold;
            chartText.Font.Italic = viewText.FontItalic;
            chartText.Font.Strikeout = viewText.FontStrikethru;
            chartText.Font.Underline = viewText.FontUnderline;
            chartText.Font.Color = PressureChart.ConvertToChartColor(viewText.FontColor);
            chartText.Font.Size = (int)(viewText.FontSize > 0 ? viewText.FontSize : 8);
            chartText.Chart.Focus();
        }

        /// <summary>
        /// Set view text properties from a ChartText object.
        /// </summary>
        /// <param name="viewText">A Pressure view text object</param>
        /// <param name="chartText">A ChartText object</param>
        internal static void SetViewTextProperties(Text viewText, ChartText chartText)
        {
            viewText.Caption = chartText.Text;
            viewText.BorderColor = PressureChart.ConvertToViewColor(chartText.BorderColor);
            viewText.HasBorder = chartText.BorderVisible;
            viewText.BackColor = PressureChart.ConvertToViewColor(chartText.BackColor);
            viewText.Transparent = chartText.BackgroundTransparent;
            viewText.FontBold = chartText.Font.Bold;
            viewText.FontItalic = chartText.Font.Italic;
            viewText.FontName = chartText.Font.Name;
            viewText.FontSize = chartText.Font.Size;
            viewText.FontStrikethru = chartText.Font.Strikeout;
            viewText.FontUnderline = chartText.Font.Underline;
            PressureChart chart = (PressureChart)chartText.Chart;
            if (chart.PotentialMode)
            {
                double pressure = chart.CalculatePressure(chartText.Top, chartText.Left);
                viewText.PressureStart.SetValue(pressure);
                //double pressure = chart.CalculatePressure((double?)chartText.Top, (double?)chartText.Left);
                //viewText.PressureStart.SetValue(pressure);
            }
            else
            {
                viewText.PressureStart.SetValue(chartText.Left);
            }
            viewText.DepthStart.SetValue(chartText.Top);
            viewText.FontColor = PressureChart.ConvertToViewColor(chartText.Title.Font.FontColor);
            viewText.Visible = chartText.Visible;
        }

        #endregion
    }
}