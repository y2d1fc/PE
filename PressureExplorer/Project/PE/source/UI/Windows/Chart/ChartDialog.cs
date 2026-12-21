using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Infragistics.Win.UltraWinEditors;
using Steema.TeeChart.Styles;
using Steema.TeeChart.Drawing;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.Chart
{
    public partial class ChartDialog : FormDialogOKCancel
    {
        private XYChart chart;
        private static ChartDialog dlg;
        private XYChartSeries currentSeries;

        protected const string NUMBER_FORMAT = "#,##0.0";

        protected ChartDialog()
        {
            InitializeComponent();
        }

        protected ChartDialog(XYChart chart)
        {
            InitializeComponent();
            this.chart = chart;
            
            setControlsDataSource();

            nudShiftX.Maximum = Decimal.MaxValue; nudShiftX.Minimum = Decimal.MinValue;
            nudShiftY.Maximum = Decimal.MaxValue; nudShiftY.Minimum = Decimal.MinValue;
        }

        protected XYChart Chart
        {
            get { return chart; }
            set { chart = value;}
        }

        #region Methods

        protected virtual void DisplayData()
        {
            UpdateGeneralInfo();
            UpdateAxesInfo();
            UpdateSeriesInfo();
        }

        private void setControlsDataSource()
        {
            string[] styles = Enum.GetNames(typeof(DashStyle));
            xAxisMajorStyle.DataSource = styles.Clone();
            xAxisMinorStyle.DataSource = styles.Clone();
            yAxisMajorStyle.DataSource = styles.Clone();
            yAxisMinorStyle.DataSource = styles.Clone();

            string[] shapes = Enum.GetNames(typeof(PointerStyles));
            cboShape.DataSource = shapes;
        }

        /// <summary>
        /// Show information in general tab
        /// </summary>
        protected void UpdateGeneralInfo()
        {
            showChartTitle.Checked = chart.Title.Visible;
            chartTitle.Text = chart.Title.Text;
            showIntercepts.Checked = chart.ShowIntercept;
            showInterceptDepth.Checked = chart.ShowInterceptDepth;
            backgroundColor.Color = translateColor(chart.BackColor); // chart.BackColor;
            DisplayFont(titleFont, chart.Title.Font);
        }

        /// <summary>
        /// Show information in axes tab.
        /// </summary>
        protected void UpdateAxesInfo()
        {
            // X-Axis
            string strAxisUnit = GetXAxisUnit(chart.XAxis.Title.Text);

            xAxisTitle.Text = chart.XAxis.Title.Text.Replace(strAxisUnit, " ").Trim();
            DisplayFont(xAxisFont, chart.XAxis.Title.Font);
            xAxisMin.Text = chart.XAxis.Minimum.ToString(NUMBER_FORMAT);
            xAxisMax.Text = chart.XAxis.Maximum.ToString(NUMBER_FORMAT);
            xAxisIncr.Text = chart.XAxis.Increment.ToString(NUMBER_FORMAT);
            xAxisTickCount.Value = (chart.XAxis.MinorTickCount >0)?chart.XAxis.MinorTickCount:0;
            showXMajorGrid.Checked = chart.XAxis.MajorGridLinesVisible;
            xAxisMajorColor.Color = translateColor(chart.XAxis.MajorGridLinesColor); // chart.XAxis.MajorGridLinesColor;
            xAxisMajorStyle.SelectedText = chart.XAxis.MajorGridLinesStyle.ToString();
            showXMinorGrid.Checked = chart.XAxis.MinorGridLinesVisible;
            xAxisMinorColor.Color = translateColor(chart.XAxis.MinorGridLinesColor); // chart.XAxis.MinorGridLinesColor;
            xAxisMinorStyle.SelectedText = chart.XAxis.MinorGridLinesStyle.ToString();

            // Y-Axis
            yAxisTitle.Text = (chart.YAxis.Title.Text).Replace("(" + chart.YAxis.Unit + ")"," ").Trim();
            DisplayFont(yAxisFont, chart.YAxis.Title.Font);
            yAxisMin.Text = chart.YAxis.Minimum.ToString(NUMBER_FORMAT);
            yAxisMax.Text = chart.YAxis.Maximum.ToString(NUMBER_FORMAT);
            yAxisIncr.Text = chart.YAxis.Increment.ToString(NUMBER_FORMAT);
            yAxisTickCount.Value = (chart.YAxis.MinorTickCount > 0)?chart.YAxis.MinorTickCount:0;
            showYMajorGrid.Checked = chart.YAxis.MajorGridLinesVisible;
            yAxisMajorColor.Color = translateColor(chart.YAxis.MajorGridLinesColor); // chart.YAxis.MajorGridLinesColor;
            yAxisMajorStyle.SelectedText = chart.YAxis.MajorGridLinesStyle.ToString();
            showYMinorGrid.Checked = chart.YAxis.MinorGridLinesVisible;
            yAxisMinorColor.Color = translateColor(chart.YAxis.MinorGridLinesColor); // chart.YAxis.MinorGridLinesColor;
            yAxisMinorStyle.SelectedText = chart.YAxis.MinorGridLinesStyle.ToString();

            // Setup Label X,Y Min Max
            lblXAxisMinimum.Text = "Minimum " + strAxisUnit + ":";
            lblXAxisMaximum.Text = "Maximum " + strAxisUnit + ":";
            lblXAxisIncrement.Text = "Increment " + strAxisUnit + ":";
            
            lblYAxisMinimum.Text = "Minimum (" + chart.YAxis.Unit + "):";
            lblYAxisMaximum.Text = "Maximum (" + chart.YAxis.Unit + "):";
            lblYAxisIncrement.Text = "Increment (" + chart.YAxis.Unit + "):";
        }

        private string GetXAxisUnit(string xAxisText)
        {
            string[] arrXAxisUnit = xAxisText.Split(new string[] { " " }, StringSplitOptions.None);
            return arrXAxisUnit[arrXAxisUnit.Length - 1];
        }
        /// <summary>
        /// update the series info from  the xyChart
        /// </summary>
        protected void UpdateSeriesInfo()
        {
            seriesList.SelectedIndexChanged -= seriesList_SelectedIndexChanged;

            currentSeries = null;

            // Populate list with series
            seriesList.Items.Clear();
            foreach (XYChartSeries s in chart.Series)
            {
                seriesList.Items.Add(s.ToString());

                if (s.Selected)
                {
                    currentSeries = s;
                }
            }

            if (seriesList.Items.Count > 0)
            {
                if (currentSeries == null)
                {
                    currentSeries = chart.Series[0];
                }

                
                seriesList.SelectedIndex = chart.Series.IndexOf(currentSeries);
                showSeriesInfo(currentSeries);
            }

            seriesList.SelectedIndexChanged += seriesList_SelectedIndexChanged;
        }

        public static Color translateColor(Color colorRGB)
        {
            Color colorName = colorRGB;
            if (colorRGB.Name.Substring(0, 2).ToUpper() == "FF")
            {
                colorName = ColorTranslator.FromHtml("#" + colorRGB.Name);
                if (!colorName.IsNamedColor)
                    colorName = colorRGB;
            }

            return colorName;
        }

        private void showSeriesInfo(XYChartSeries s)
        {
            txtTitle.Text = s.Title;
            seriesColor.Color = translateColor(s.Color); //colour;// s.Color;

            
            
            cboShape.SelectedIndex = cboShape.FindStringExact(s.SeriesMarker.Shape.ToString());

            seriesSize.Value = s.SeriesMarker.Size;
            chkSeriesVisible.Checked = s.Visible;
            chkShowInLegend.Checked = s.ShowInLegend;

            nudShiftY.Value = Convert.ToDecimal(s.ShiftY);
            nudShiftX.Value = Convert.ToDecimal(s.ShiftX);
        }

        protected virtual void SaveData()
        {
            // General tab
            chart.Title.Visible = showChartTitle.Checked;
            chart.Title.Text = chartTitle.Text;
            chart.Title.Font = (XYChartFont)titleFont.Tag;
            chart.ShowIntercept = showIntercepts.Checked;
            chart.ShowInterceptDepth = showInterceptDepth.Checked;
            chart.BackColor = backgroundColor.Color;

            double dblResult;

            // X-Axis
            chart.XAxis.Title.Text = xAxisTitle.Text + " " + GetXAxisUnit(lblXAxisMinimum.Text.Replace(":",""));
            chart.XAxis.Title.Font = (XYChartFont)xAxisFont.Tag;
            chart.XAxis.Minimum = double.TryParse(xAxisMin.Text,out dblResult)?dblResult:chart.XAxis.Minimum;
            chart.XAxis.Maximum = double.TryParse(xAxisMax.Text,out dblResult)?dblResult:chart.XAxis.Maximum;
            chart.XAxis.Increment = (double.TryParse(xAxisIncr.Text,out dblResult) && dblResult > 0) ? dblResult : chart.XAxis.Increment;
            chart.XAxis.MinorTickCount = (int)xAxisTickCount.Value;
            chart.XAxis.MajorGridLinesVisible = showXMajorGrid.Checked;
            chart.XAxis.MajorGridLinesColor = xAxisMajorColor.Color;
            chart.XAxis.MajorGridLinesStyle = (DashStyle)Enum.Parse(typeof(DashStyle), xAxisMajorStyle.SelectedValue.ToString());
            chart.XAxis.MinorGridLinesVisible = showXMinorGrid.Checked;
            chart.XAxis.MinorGridLinesColor = xAxisMinorColor.Color;
            chart.XAxis.MinorGridLinesStyle = (DashStyle)Enum.Parse(typeof(DashStyle), xAxisMinorStyle.SelectedValue.ToString());

            // Y-Axis
            chart.YAxis.Title.Text = yAxisTitle.Text + " (" + chart.YAxis.Unit + ")";
            chart.YAxis.Title.Font = (XYChartFont)yAxisFont.Tag;
            chart.YAxis.Minimum = double.TryParse(yAxisMin.Text,out dblResult)?dblResult:chart.YAxis.Minimum;
            chart.YAxis.Maximum = double.TryParse(yAxisMax.Text,out dblResult)?dblResult:chart.YAxis.Maximum;
            chart.YAxis.Increment = (double.TryParse(yAxisIncr.Text,out dblResult) && dblResult > 0)?dblResult:chart.YAxis.Increment;
            chart.YAxis.MinorTickCount = (int)yAxisTickCount.Value;
            chart.YAxis.MajorGridLinesVisible = showYMajorGrid.Checked;
            chart.YAxis.MajorGridLinesColor = yAxisMajorColor.Color;
            chart.YAxis.MajorGridLinesStyle = (DashStyle)Enum.Parse(typeof(DashStyle), yAxisMajorStyle.SelectedValue.ToString());
            chart.YAxis.MinorGridLinesVisible = showYMinorGrid.Checked;
            chart.YAxis.MinorGridLinesColor = yAxisMinorColor.Color;
            chart.YAxis.MinorGridLinesStyle = (DashStyle)Enum.Parse(typeof(DashStyle), yAxisMinorStyle.SelectedValue.ToString());

            // Series
            saveSeriesAttribute();
        }

        private void saveSeriesAttribute()
        {
            if (currentSeries == null)
            {
                return;
            }

            currentSeries.Title = txtTitle.Text;
            currentSeries.SeriesMarker.Color = seriesColor.Color;
            currentSeries.Visible = chkSeriesVisible.Checked;
            currentSeries.ShowInLegend = chkShowInLegend.Checked;
            currentSeries.SeriesMarker.Size = (int)seriesSize.Value;
            currentSeries.SeriesMarker.Shape = (PointerStyles)Enum.Parse(typeof(PointerStyles), cboShape.SelectedItem.ToString());
            currentSeries.ShiftX = Convert.ToDouble(nudShiftX.Value);
            currentSeries.ShiftY = Convert.ToDouble(nudShiftY.Value);
        }

        protected void DisplayFont(UltraTextEditor editor, XYChartFont font)
        {
            editor.Text = font.FontName + ", " + font.FontSize + "pt";
            editor.Tag = font;
        }

        private void setFont(XYChartFont xyChartFont, Font font)
        {
            xyChartFont.FontName = font.Name;
            xyChartFont.FontFloatSize = font.Size;
            xyChartFont.FontBold = font.Bold;
            xyChartFont.FontItalic = font.Italic;
            xyChartFont.FontUnderline = font.Underline;
            xyChartFont.FontStrikethru = font.Strikeout;
        }

        private void setChartFont(UltraTextEditor ultraTextEditor, FontDialog fontDialog)
        {
            XYChartFont xyChartFont = new XYChartFont(new ChartFont());
            setFont(xyChartFont, fontDialog.Font);
            xyChartFont.FontColor = fontDialog.Color;

            DisplayFont(ultraTextEditor, xyChartFont);
        }

        private void setFontDialog(UltraTextEditor ultraTextEditor)
        {
            XYChartFont xyChartFont = (XYChartFont)ultraTextEditor.Tag;

            fontDialog.Font = xyChartFont.DrawingFont;
            fontDialog.Color = xyChartFont.FontColor;
        }

        public static DialogResult ShowDialog(XYChart chart, int selectedTabIndex)
        {
            initializeDialog(chart);
            dlg.tabControl1.SelectedTab = dlg.tabControl1.TabPages[selectedTabIndex];
            return dlg.ShowDialog();
        }

        public static DialogResult ShowDialog(XYChart chart)
        {
            initializeDialog(chart);
            return dlg.ShowDialog();
        }

        public static DialogResult ShowDialog(XYChart chart, IWin32Window owner)
        {
            initializeDialog(chart);
            return dlg.ShowDialog(owner);
        }

        private static void initializeDialog(XYChart chart)
        {
            if (dlg == null || !(dlg.Chart.Equals(chart)))
            {
                if (dlg != null) dlg.Dispose();

                dlg = new ChartDialog(chart);
            }
            else
            {
                dlg.Chart = chart;
            }

            dlg.DisplayData();
        }

        #endregion

        #region Event Handler Methods
        private void btnOK_Click(object sender, EventArgs e)
        {
            SaveData();
            DialogResult = DialogResult.OK;
        }

        protected void titleFont_EditorButtonClick(object sender, EditorButtonEventArgs e)
        {                        
            if (sender == null)
            {
                return;
            }

            UltraTextEditor textEditor = (UltraTextEditor)sender;

            if (textEditor.Tag != null)
            {
                setFontDialog(textEditor);
            }

            // Display font dialog
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                setChartFont(textEditor, fontDialog);
            }
        }

        private void seriesList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Save previously selected series
            saveSeriesAttribute();

            // Get selected series and show its information
            XYChartSeries s = chart.Series[seriesList.SelectedIndex];
            showSeriesInfo(s);
            currentSeries = s;
        }

        private void showIntercepts_CheckedChanged(object sender, EventArgs e)
        {
            showInterceptDepth.Enabled = showIntercepts.Checked;
        }

        #endregion
                
    }
}
