using System;
using RWeb.Infrastructure.Interface;
using RWeb6.UI.Windows.Chart;
using RWeb6.BO.FormationPressure.GraphView;
using System.Drawing;
using System.ComponentModel;

namespace RWeb6.FormationPressure.UI
{
    public class PressureChartHorizontalLine : ChartHorizontalLine
    {
        private readonly Line boHorizontalLine;
        private readonly PressureChart pressureChart;

        public PressureChartHorizontalLine(PressureChart chart, Line BOLine)
            : base(chart)
        {
            pressureChart = chart;
            boHorizontalLine = BOLine;
            registerEventHandlers();
            setProperties(false, true);
            setPositionInfoToBO();
        }

        #region properties

        [Browsable(false)]
        public Line BOHorizontalLine
        {
            get { return boHorizontalLine; }
        }

        #endregion

        #region reg, unregister event handlers

        protected void registerEventHandlers()
        {
            pressureChart.View.UnitSystemChanged += View_UnitSystemChanged;
            pressureChart.PropertyChanged += Chart_PropertyChanged;
            pressureChart.Disposed += pressureChart_Disposed;
            PropertyChanged += PressureChartHorizontalLine_PropertyChanged;
        }

        protected void unregisterEventHandlers()
        {
            if (pressureChart != null)
            {
                pressureChart.PropertyChanged -= Chart_PropertyChanged;
                pressureChart.Disposed -= pressureChart_Disposed;

                if (pressureChart.View != null)
                {
                    pressureChart.View.UnitSystemChanged -= View_UnitSystemChanged;
                }
            }

            PropertyChanged -= PressureChartHorizontalLine_PropertyChanged;
        }

        #endregion

        #region UI to BO binding

        private void PressureChartHorizontalLine_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "Depth" || e.PropertyName == "X1" || e.PropertyName == "X2")
            {
                setPositionInfoToBO();
            }
        }

        private void Chart_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            //how to place horizontal line in potential mode
            if (e.PropertyName == "PotentialMode")
            {
                setProperties(true, false);
                setPositionInfoToBO();
            }
        }

        private void pressureChart_Disposed(object sender, EventArgs e)
        {
            unregisterEventHandlers();
        }

        #endregion

        #region BO to UI binding

        private void View_UnitSystemChanged(UnitSystem oldUnitSystem, UnitSystem newUnitSystem)
        {
            setProperties(true, false);
            setPositionInfoToBO();
        }

        #endregion

        #region Private Methods

        private void setProperties(bool updatePositionOnly, bool isInitialize)
        {
            PropertyChanged -= PressureChartHorizontalLine_PropertyChanged;

            Depth = BOHorizontalLine.DepthStart.GetValue().GetValueOrDefault();

            double pressureStart = BOHorizontalLine.PressureStart.GetValue().GetValueOrDefault();
            double pressureEnd = BOHorizontalLine.PressureEnd.GetValue().GetValueOrDefault();

            if (pressureChart.PotentialMode && !isInitialize)
            {
                X1 = pressureChart.CalculatePotential(Depth, pressureStart);
                X2 = pressureChart.CalculatePotential(Depth, pressureEnd);
            }
            else
            {
                X1 = pressureStart;
                X2 = pressureEnd;
            }

            if (updatePositionOnly)
            {
                PropertyChanged += PressureChartHorizontalLine_PropertyChanged;
                return;
            }
            
            //line
            Color = ColorTranslator.FromWin32(BOHorizontalLine.Color);
            Width = BOHorizontalLine.LineSize;
            Style = PressureChart.ConvertToChartLineStyle((byte)BOHorizontalLine.LineStyle);
            Visible = BOHorizontalLine.Visible;

            //label
            Label = BOHorizontalLine.Label ?? string.Empty;
            LabelBorderColor = ColorTranslator.FromWin32(BOHorizontalLine.CaptionBorderColor);
            LabelBackgroundColor = ColorTranslator.FromWin32(BOHorizontalLine.CaptionBackColor);
            LabelHorizontalAlign = (HAlign)BOHorizontalLine.AlignHoriz;
            ShowLabel = BOHorizontalLine.ShowLabel;
            ShowLabelBorder = BOHorizontalLine.CaptionHasBorder;

            RWeb6.FW.Units.Unit pressureUnit = BOHorizontalLine.PressureStart.Unit;
            RWeb6.FW.Units.Unit depthUnit = BOHorizontalLine.DepthStart.Unit;

            if (BOHorizontalLine.CaptionOffsetX.GetValue(pressureUnit).GetValueOrDefault() != 0 && BOHorizontalLine.CaptionOffsetY.GetValue(depthUnit).GetValueOrDefault() != 0)
            {
                LabelPosLeft = BOHorizontalLine.CaptionOffsetX.GetValue(pressureUnit).GetValueOrDefault();
                LabelPosTop = BOHorizontalLine.CaptionOffsetY.GetValue(depthUnit).GetValueOrDefault();
            }

            //font
            FontStrikeThrough = BOHorizontalLine.FontStrikethru;
            FontItalic = BOHorizontalLine.FontItalic;
            FontBold = BOHorizontalLine.FontBold;
            FontColor = ColorTranslator.FromWin32(BOHorizontalLine.FontColor);
            FontSize = BOHorizontalLine.FontSize;
            FontName = BOHorizontalLine.FontName;

            PropertyChanged += PressureChartHorizontalLine_PropertyChanged;
        }

        #endregion

        #region Public Methods

        public void UpdateBOHorizontalLine()
        {
            setPositionInfoToBO();

            //line
            BOHorizontalLine.Color = ColorTranslator.ToWin32(Color);
            BOHorizontalLine.LineSize = (short)Width;
            BOHorizontalLine.LineStyle = PressureChart.ConvertToViewDashStyle(Style);
            BOHorizontalLine.Visible = Visible;

            //label
            BOHorizontalLine.Label = Label;
            BOHorizontalLine.CaptionBackColor = ColorTranslator.ToWin32(LabelBackgroundColor);
            BOHorizontalLine.CaptionBorderColor = ColorTranslator.ToWin32(LabelBorderColor);
            BOHorizontalLine.AlignHoriz = Convert.ToByte(LabelHorizontalAlign);
            BOHorizontalLine.ShowLabel = ShowLabel;
            BOHorizontalLine.CaptionHasBorder = ShowLabelBorder;

            if (pressureChart.PotentialMode)
            {
                BOHorizontalLine.CaptionOffsetX.SIValue = 0;//Don't save the location when in potential mode, Because the position will be incorrect when the view is re-open.
            }
            else
            {
                BOHorizontalLine.CaptionOffsetX.SetValue(LabelPosLeft, BOHorizontalLine.PressureStart.Unit);
            }                
            
            BOHorizontalLine.CaptionOffsetY.SetValue(LabelPosTop, BOHorizontalLine.DepthStart.Unit);

            //font
            BOHorizontalLine.FontColor = ColorTranslator.ToWin32(FontColor);
            BOHorizontalLine.FontSize = FontSize;
            BOHorizontalLine.FontName = FontName;
            BOHorizontalLine.FontBold = FontBold;
            BOHorizontalLine.FontItalic = FontItalic;
            BOHorizontalLine.FontStrikethru = FontStrikeThrough;
        }

        private void setPositionInfoToBO()
        {
            // positioning properties
            BOHorizontalLine.DepthStart.SetValue(Depth);
            BOHorizontalLine.DepthEnd.SetValue(Depth);

            if (pressureChart.PotentialMode)
            {
                BOHorizontalLine.PressureStart.SetValue(pressureChart.CalculatePressure(Depth, X1));
                BOHorizontalLine.PressureEnd.SetValue(pressureChart.CalculatePressure(Depth, X2));
            }
            else
            {
                BOHorizontalLine.PressureStart.SetValue(X1);
                BOHorizontalLine.PressureEnd.SetValue(X2);
            }
        }

        #endregion

        #region Overide Method

        protected override void Delete()
        {
            unregisterEventHandlers();
            base.Delete();
        }

        #endregion
    }
}