using System;
using System.ComponentModel;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.UI.Windows.Chart;
using Steema.TeeChart.Drawing;
using System.Drawing;
using System.Windows.Forms;
using BOView = RWeb6.BO.FormationPressure.GraphView.View;

namespace RWeb6.FormationPressure.UI
{
    /// <summary>
    /// Represents an R-Web 5.0 style chart label.
    /// </summary>
    public class PressureChartLabel : ChartLabel
    {
        #region Variables

        private BOView view;
        private PressureChart pressureChart;
        private PressureChartLabelTitle title;
        private Plot plot;

        private bool showLabel;

        #endregion

        #region Constructors

        internal PressureChartLabel(PressureChart pressureChart)
            : base(pressureChart)
        {
            pressureChart.Label = this;

            this.pressureChart = pressureChart;
            view = pressureChart.View;
            plot = view.Plots[0] as Plot;

            title = new PressureChartLabelTitle(this);

            //Defaults
            Shape.ShapeStyle = TextShapeStyle.RoundRectangle;
            Shape.Shadow.Visible = false;
            TextAlign = StringAlignment.Center;

            View.DataRunAdded += View_DataRunChanged;
            View.DataRunRemoved += View_DataRunChanged;
            View.ViewSaved += View_ViewSaved;
            title.PropertyChanged += title_PropertyChanged;
        }

        #endregion

        #region Properties


        internal BOView View
        {
            get { return view; }
        }

        public override string Text
        {
            get { return title.Text; }
        }

        [Browsable(true), Category("Appearance")]
        public PressureChartLabelTitle Title
        {
            get { return title; }
        }

        internal PressureChart PressureChart
        {
            get { return pressureChart; }
        }

        public bool ShowLabel
        {
            get { return showLabel; }
            set
            {
                showLabel = value;
                Visible = value;
            }
        }

        #endregion

        #region Custom property descriptors

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = base.GetProperties();

            if (DesignMode) return pdc;
            else
            {
                Type t = this.GetType();
                pdc.Insert(0, new ChartObjectPropertyDescriptor(this, t.GetProperty("ShowLabel"), "Show Label", "Appearance", new BooleanTypeConverter())); //ARS-Task18
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Title", typeof(PressureChartLabelTitle)), "Title", "Appearance"));
                return pdc;
            }
        }

        #endregion

        #region Methods

        public override string ToString()
        {
            return "Label";
        }

        internal void SetPlotLabelProperties(Plot plot)
        {
            //PressureChartLabel properties
            plot.LabelBackground = PressureChart.ConvertToViewColor(BackColor);
            plot.LabelBorder = PressureChart.ConvertToViewColor(BorderColor);
            plot.LabelHAlign = (Byte)HorizontalAlign;
            plot.LabelVAlign = (Byte)VerticalAlign;
            plot.LabelOffsetX.SIValue = OffsetX;
            plot.LabelOffsetY.SIValue = OffsetY;
            plot.ShowLabel = ShowLabel;


            //PressureChartLabelTitle properties
            plot.LabelTitle = Title.Title;
            PressureChart.SetViewFontProperties(plot.LabelTitleFont, Title.Font);
            plot.LabelTitleMask = Title.TitleAttribute.GetPressureChartLabelAttribute() + getChartLabelSourceMask(Title.TitleFromAttribute);
            plot.LabelSubTitle = Title.Subtitle;
            PressureChart.SetViewFontProperties(plot.LabelSubTitleFont, Title.Font);
            plot.LabelSubTitleMask = Title.SubtitleAttribute.GetPressureChartLabelAttribute() + getChartLabelSourceMask(Title.SubtitleFromAttribute);
            plot.LabelText = Title.Label;
            PressureChart.SetViewFontProperties(plot.LabelTextFont, Title.Font);
            plot.LabelTextMask = Title.LabelAttribute.GetPressureChartLabelAttribute() + getChartLabelSourceMask(Title.LabelFromAttribute);

        }

        private void setChartLabelProperties()
        {
            //PressureChartLableTitle properties
            Title.Title = plot.LabelTitle ?? string.Empty;
            Title.TitleAttribute.SetAttribute(plot.LabelTitleMask);
            Title.TitleFromAttribute = isChartLabelTextFromAttribute(plot.LabelTitleMask);

            //TODO: Fix this, PressureChartLabelTitle should have different font for Title, SubTitle and Label Text
            PressureChart.SetChartFontProperties(Title.Font, plot.LabelTitleFont);
            Title.Font.FontColor = PressureChart.ConvertToChartColor(plot.LabelTitleFont.FontColor);

            Title.Subtitle = plot.LabelSubTitle;
            Title.SubtitleFromAttribute = isChartLabelTextFromAttribute(plot.LabelSubTitleMask);
            Title.SubtitleAttribute.SetAttribute(plot.LabelSubTitleMask);
            Title.Label = plot.LabelText;
            Title.LabelFromAttribute = isChartLabelTextFromAttribute(plot.LabelTextMask);
            Title.LabelAttribute.SetAttribute(plot.LabelTextMask);

            //PressureChartLabel properties
            ShowLabel = plot.ShowLabel;
            BackColor = PressureChart.ConvertToChartColor(plot.LabelBackground);
            BorderColor = PressureChart.ConvertToChartColor(plot.LabelBorder);
            HorizontalAlign = (plot.LabelHAlign != 0) ? (ChartLabel.HAlign)plot.LabelHAlign : ChartLabel.HAlign.Right;
            VerticalAlign = (plot.LabelVAlign != 0) ? (ChartLabel.VAlign)plot.LabelVAlign : ChartLabel.VAlign.Top;
            //OffsetX = plot.LabelOffsetX.SIValue;
            //OffsetY = plot.LabelOffsetY.SIValue;            
            OffsetX = plot.LabelOffsetX.SIValue.GetValueOrDefault();
            OffsetY = plot.LabelOffsetY.SIValue.GetValueOrDefault();

            SetVisibility();
        }

        protected override void SetVisibility()
        {
            if (pressureChart.Series.Count == 0) 
                Visible = false;
            else
                Visible = ShowLabel;
        }

        private static bool isChartLabelTextFromAttribute(int mask)
        {
            return ((mask & 32768) == 0);
        }

        private static int getChartLabelSourceMask(bool fromAttribute)
        {
            return (fromAttribute ? 0 : 32768);
        }

        #endregion

        #region Event Handler Methods

        protected override void ChartEvent(EventArgs e)
        {
            if (e is Steema.TeeChart.Tools.AfterDrawEventArgs)
            {
                if (IsLoading)
                {
                    setChartLabelProperties();
                    IsLoading = false;
                }

                base.ChartEvent(e);

                if (Visible && AdjustPosition)
                {
                    UpdatePosition(true, true);
                    AdjustPosition = false;
                }
            }
        }

        private void View_DataRunChanged(DataRun[] dataRuns)
        {
            Title.Refresh();
            SetVisibility();
        }

        private void View_ViewSaved(object sender, EventArgs e)
        {
            title.PropertyChanged -= new PropertyChangedEventHandler(title_PropertyChanged);
            Title.Refresh();
            title.PropertyChanged += new PropertyChangedEventHandler(title_PropertyChanged);
        }

        private void title_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        #endregion

        #region IXYChartComponent overide

        public override DialogResult ShowPropertiesDialog()
        {
            return PressureChartDialog.ShowDialog(this.pressureChart, 5, this.pressureChart.SessionKey);
        }

        #endregion
    }
}