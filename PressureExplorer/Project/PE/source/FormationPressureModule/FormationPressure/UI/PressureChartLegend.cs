using System;
using System.Text;
using System.ComponentModel;
using RWeb6.FormationPressure.UI.Properties;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.UI.Windows.Chart;
using Steema.TeeChart.Drawing;
using Steema.TeeChart.Tools;
using System.Drawing;
using System.Windows.Forms;
using BOView = RWeb6.BO.FormationPressure.GraphView.View;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Represents an R-Web 5.0 style chart legend.
    /// </summary>
    /// <history>
    ///     20 Feb 2008 :   Created
    /// </history>
    public class PressureChartLegend : ChartLabel
    {
        #region Variables

        private readonly BOView view;
        private readonly PressureChart pressureChart;
        private bool showLegend;
        private readonly Plot plot;
    
        #endregion

        #region Constructors

        internal PressureChartLegend(PressureChart pressureChart)
            : base(pressureChart)
        {
            this.showLegend = true;
            pressureChart.Legend = this;//Asign custom legend to chart;

            this.pressureChart = pressureChart;
            view = pressureChart.View;
            plot = view.Plots[0] as Plot;

            //Defaults
            Shape.ShapeStyle =  TextShapeStyle.RoundRectangle;
            Shape.Shadow.Visible = false;
            TextAlign = StringAlignment.Near;

            this.pressureChart.SeriesCreated += pressureChart_SeriesCreated;
            this.pressureChart.SeriesRemoving += pressureChart_SeriesRemoving;
            this.pressureChart.ChartControlAdded += pressureChart_ChartControlAdded;
            this.pressureChart.ChartControlRemoving += pressureChart_ChartControlRemoving;
        }
        #endregion

        #region Properties

        internal PressureChart PressureChart
        {
            get { return pressureChart; }
        }

        /// <summary>
        /// Set the visibility of the legend in the chart
        /// </summary>
        [Browsable(true), Category("Appearance")]
        public bool ShowLegend
        {
            get { return showLegend; }
            set { 
                showLegend = value;
                SetVisibility();
            }
        }

        #endregion

        #region Methods

        //PropertyList in the PressureExplorer, use this method as Title for the control
        public override string ToString()
        {
            return "Legend";       
        }

        /// <summary>
        /// Save PressureChartLegend properties to Plot object
        /// </summary>
        /// <param name="plot"></param>
        internal void SetPlotLegendProperties(Plot plot)
        {
            plot.ShowLegend = ShowLegend;
            plot.LegendBackground = PressureChart.ConvertToViewColor(BackColor);
            plot.LegendBorderColor = PressureChart.ConvertToViewColor(BorderColor);
            PressureChart.SetViewFontProperties(plot.LegendFont, Font);

            plot.LegendHAlign = (Byte)HorizontalAlign;
            plot.LegendVAlign = (Byte)VerticalAlign;
            plot.LegendOffsetX.SIValue = OffsetX;
            plot.LegendOffsetY.SIValue = OffsetY;

        }

        /// <summary>
        /// Set PressureChartLegend properties base on data from Plot object
        /// </summary>
        private void setChartLegendProperties()
        {
            ShowLegend = plot.ShowLegend;
            BackColor = PressureChart.ConvertToChartColor(plot.LegendBackground);
            BorderColor = PressureChart.ConvertToChartColor(plot.LegendBorderColor);
            
            PressureChart.SetChartFontProperties(Font, plot.LegendFont);

            HorizontalAlign = (plot.LegendHAlign != 0) ? (HAlign)plot.LegendHAlign : HAlign.Left;
            VerticalAlign = (plot.LegendVAlign != 0) ? (VAlign)plot.LegendVAlign : VAlign.Bottom;
            //OffsetX = plot.LegendOffsetX.SIValue;
            //OffsetY = plot.LegendOffsetY.SIValue;            
            OffsetX = plot.LegendOffsetX.SIValue.GetValueOrDefault();
            OffsetY = plot.LegendOffsetY.SIValue.GetValueOrDefault();
        }

        protected override void SetVisibility()
        {
            Visible = !String.IsNullOrEmpty(Text) && ShowLegend;
        }


        private static bool seriesIsVisible(PressureChartSeries series, System.Collections.Hashtable zones)
        {
            string zoneFinal = "";
            foreach (PressureChartPoint point in series.Points)
            {
                RWeb6.BO.FormationPressure.FormationPressureData fpd = point.PressureViewObject as RWeb6.BO.FormationPressure.FormationPressureData;
                if (fpd != null)
                {
                    if (fpd.Zones == null)
                        zoneFinal = "N/A";
                    else
                        zoneFinal = fpd.Zones;

                    // Check apakah ada di salah satu zone
                    foreach (System.Collections.DictionaryEntry  pair in zones)
                    {
                        if (zoneFinal == (string)pair.Key && (CheckState)pair.Value == CheckState.Checked)
                        {
                            return true;
                        }

                    }
                }
            }

            return false;
        }

        private void setLegendText()
        {
            StringBuilder sbText = new StringBuilder();


            //MessageBox.Show("Event CheckBox"); 

            ////pressureChart.Series 
            //foreach (PressureChartSeries series in pressureChart.Series)
            //{
            //    if (series.ShowInLegend && series.Visible)
            //    {
            //        foreach (System.Collections.Generic.KeyValuePair<string, CheckState> pair in pressureChart.View.ZonesList)
            //        {
            //            if (series.PressureDepthSeries.Zone == pair.Key && pair.Value == CheckState.Checked)
            //            {
            //                sbText.Append("       " + series + "\r\n");
            //                break;
            //            }
            //        }
            //    }
            //}

            System.Collections.Generic.IList<PressureChartSeries> listSeries = new System.Collections.Generic.List<PressureChartSeries>();
            foreach (PressureChartSeries series in PressureChart.Series)
            {
                series.Visible = seriesIsVisible(series, PressureChart.View.ZonesList);
                if (series.ShowInLegend && series.Visible)
                    sbText.Append("       " + series + "\r\n");
                

                //if (!listSeries.Contains(series))
                //{
                //    listSeries.Add(series);
                //    if (series.ShowInLegend && series.Visible)
                //        sbText.Append("       " + series + "\r\n");
                //}
            }

            //foreach (XYChartSeries series in PressureChart.Series)
            //{
            //    if (series.ShowInLegend && series.Visible)
            //        sbText.Append("       " + series + "\r\n");
            //}

            //foreach (PressureChartSeries series in PressureChart.Series)
            //{
            //    if (series.ShowInLegend && series.Visible)
            //        sbText.Append("       " + series + "\r\n");
            //}

            foreach (ChartLine line in PressureChart.ChartLines)
            {
                if (line.ShowInLegend && line.Visible)
                    sbText.Append("       " + ((String.IsNullOrEmpty(line.LabelText)) ? "No Name" :line.LabelText ) + "\r\n");
            }
           
            Text = sbText.ToString();

            //if (Text == string.Empty)
            //    Text = "Gelo Maneh Siah";

            SetVisibility();
        }

        private void drawLegendSymbol()
        {
            int vertOffset = 1;
            

            //For series symbol
            int imgSize = Font.FontSize;

            //For lines symbol
            int lineStartPointX = LeftScrPos + 8;
            int linePointY = TopScrPos + Font.FontSize - 3;
            int lineWidth = Font.FontSize - 2;
            
            //Calculate spacer for legend symbol
            int spacer;
            if ((Shape.Font.Size % 2) == 0)
                spacer = Font.FontSize + (Font.FontSize / 2 + 2);
            else
                spacer = Font.FontSize + (Font.FontSize / 2 + 3);

            //Generate legend for series
            foreach (XYChartSeries series in PressureChart.Series)
            {
                if (series.ShowInLegend && series.Visible)
                {
                    Rectangle r = new Rectangle(LeftScrPos + 5, TopScrPos + vertOffset, imgSize + series.SeriesMarker.Size, imgSize + series.SeriesMarker.Size);
                    PressureChart.Chart.Graphics3D.Draw(r, SeriesPointIconUtil.GetSeriesPointStyleIcon(series.Pointer.Style, series.Pointer.Color), ImageMode.Stretch, true);

                    if (series.ShiftX != 0 || series.ShiftY != 0)
                    {
                        r.X = r.Left + Font.FontSize + 1;

                        PressureChart.Chart.Graphics3D.Draw(r, Resources.RedArrow, ImageMode.Stretch, true);
                    }

                    vertOffset += spacer;
                }
            }

            //Generate legend for lines
            foreach (ChartLine line in PressureChart.ChartLines)
            {
                if (line.ShowInLegend && line.Visible)
                {
                    PointF point1=new PointF(lineStartPointX, linePointY + vertOffset);
                    PointF point2=new PointF(lineStartPointX + lineWidth, linePointY + vertOffset);

                    PressureChart.Chart.Graphics3D.DrawLine(line.Pen.DrawingPen, point1, point2 );

                    vertOffset += spacer;
                }
            }            
        }

        private void refresh()
        {
            AdjustPosition = true;
            legendItemHasChanged = true;
        }

        #endregion

        #region Custom property descriptors

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = base.GetProperties();

            if (DesignMode) 
                return pdc;

            Type t = GetType();
            pdc.Insert(0, new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowLegend"), "Show Legend", "Appearance", new BooleanTypeConverter()));   //ARS-Task18
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Font"), "Font", "Appearance"));
            return pdc;
        }

        #endregion

        #region Event Handler Methods

        private bool legendItemHasChanged=true;

        protected override void ChartEvent(EventArgs e)
        {
            if (e is AfterDrawEventArgs)
            {
                if (IsLoading)
                {
                    setChartLegendProperties();
                    IsLoading = false;
                }

                if (ShowLegend)
                {
                    if (legendItemHasChanged)
                    {
                        setLegendText();
                        legendItemHasChanged = false;
                    }

                    base.ChartEvent(e);

                    if (Visible)
                    {
                        drawLegendSymbol();

                        if (AdjustPosition)
                        {
                            UpdatePosition(true, true);
                            AdjustPosition = false;
                        }
                    }
                }
            }
        }

        private void pressureChart_SeriesCreated(object sender, XYChartSeries series)
        {
            series.PropertyChanged += chartItemPropertyChanged;
            refresh();
        }

        private void pressureChart_SeriesRemoving(object sender, XYChartSeries series)
        {
            series.PropertyChanged -= chartItemPropertyChanged;
            if (series.ShowInLegend && series.Visible)
                refresh();
        }

        private void pressureChart_ChartControlAdded(object sender, object control)
        {
            ChartLine line = control as ChartLine;
            if (line == null)
            {
                return;
            }
            
            line.PropertyChanged += chartItemPropertyChanged;
            if (line.ShowInLegend && line.Visible)
            {
                refresh();
            }            
        }

        private void pressureChart_ChartControlRemoving(object sender, object control)
        {
            ChartLine line = control as ChartLine;
            if (line == null)
            {
                return;
            }
            
            line.PropertyChanged -= chartItemPropertyChanged;
            if (line.ShowInLegend && line.Visible)
            {
                refresh();
            }
        }

        private void chartItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "ShowInLegend" || e.PropertyName == "Visible")
                refresh();
            else if (e.PropertyName == "LabelText" || e.PropertyName == "Title") setLegendText();
        }

        #endregion

        #region ISelectable overide

        public override string DisplayName
        {
            get{return "Legend";}
        }

        public override DialogResult ShowPropertiesDialog()
        {
            return PressureChartDialog.ShowDialog(pressureChart, 4, pressureChart.SessionKey);
        }

        #endregion
    }
}