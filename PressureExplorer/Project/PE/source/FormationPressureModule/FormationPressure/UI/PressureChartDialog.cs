using System;
using System.Windows.Forms;
using RWeb6.UI.Windows.Chart;
using RWeb6.UI.Windows.FormationPressure;
using Infragistics.Win.UltraWinEditors;
using System.Collections.Generic;

namespace RWeb6.FormationPressure.UI
{
    public partial class PressureChartDialog : ChartDialog
    {
        private static PressureChartDialog dlg;
        private PressureChart pressureChart;
        private string sessionKey; //YFC 20140519

        #region Constructor

        protected PressureChartDialog(PressureChart chart, string sessionKey)
            : base(chart)
        {
            InitializeComponent();
            this.pressureChart = chart;
            this.sessionKey = sessionKey; //YFC 20140519
        
            
            //Legend
            leLegend.chkShow.Text = "Show Legend";
            leLegend.font.EditorButtonClick += new Infragistics.Win.UltraWinEditors.EditorButtonEventHandler(titleFont_EditorButtonClick);
            
            //Label
            leLabel.chkShow.Text = "Show Label";
            lteSubTitle.Header = "SubTitle Options";
            lteLabel.Header = "Label Text Options";
            leLabel.font.EditorButtonClick += new Infragistics.Win.UltraWinEditors.EditorButtonEventHandler(titleFont_EditorButtonClick);

            //Show Legend Zones
            chkShowLegendZones.Checked = this.pressureChart.View.ShowLegendZones; //YFC 20140519
            chkSelected.Checked = this.pressureChart.View.SelectedAll;  //YFC 20140519

            chkListBox.ItemCheck += new ItemCheckEventHandler(chkListBox_ItemCheck); //YFC 20140519
            chkSelected.CheckedChanged += new EventHandler(chkSelected_CheckedChanged); //YFC 20140519
            chkShowLegendZones.CheckedChanged += new EventHandler(chkShowLegendZones_CheckedChanged); //YFC 20140519
            //this.chkListBox.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.chkListBox_ItemCheck);
            //chkListBox.ItemCheck += chkListBox_Check;
            chkListBox.ItemCheck += new ItemCheckEventHandler(chkListBox_ItemCheck);
            chkSelected.CheckedChanged += new EventHandler(chkSelected_CheckedChanged);
        }

        //YFC 20140519
        void chkShowLegendZones_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkBox = (CheckBox)sender;
            if (chkBox.Checked)
                this.pressureChart.View.ShowLegendZones = true; 
            else
                this.pressureChart.View.ShowLegendZones = false;
        }

        //YFC 20140519
        void chkSelected_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkBox = (CheckBox)sender;
            if (chkBox.Checked)
                SelectAllCheckBoxes(true);
            else
                SelectAllCheckBoxes(false);
        }

        //YFC 20140519
        void chkListBox_ItemCheck(object sender, ItemCheckEventArgs e)
        {

            if (this.populatingZones)
            {
                return;
            }

            CheckedListBox checkBoxList = (CheckedListBox)sender;
            string selectedZones = (string)checkBoxList.Items[e.Index];


            if (selectedZones != null)
            {
                this.pressureChart.View.UserCheckZone = true;

                if (e.CurrentValue == CheckState.Unchecked)
                {
                    this.pressureChart.View.ZonesList[selectedZones] = CheckState.Checked;
                    plotZones(selectedZones);
                }
                else
                {
                    this.pressureChart.View.ZonesList[selectedZones] = CheckState.Unchecked;
                    Chart.Plotter.EraseZones(this.pressureChart, selectedZones);
                    plotZones();

                    if (Chart.Series.Count == 0)
                    {
                        chkFisp.Checked = false;
                        this.pressureChart.View.UserCheckZone = false;
                    }
                }

                
            }
        }

        private bool populatingZones; //YFC 20140519

        //YFC 20140519
        private void UpdateZonesInfo()
        {
            this.populatingZones = true;

            
            System.Collections.ArrayList arrList = new System.Collections.ArrayList();
            foreach (System.Collections.DictionaryEntry zone in this.pressureChart.View.ZonesList)
            {
                arrList.Add(zone.Key);
            }

            arrList.Sort();
            this.chkListBox.Items.Clear();
            foreach (string zoneArrList in arrList)
            {
                foreach (System.Collections.DictionaryEntry zone in this.pressureChart.View.ZonesList)
                {
                    if (zoneArrList == (string)zone.Key)
                    {
                        this.chkListBox.Items.Add(zone.Key, (CheckState)zone.Value);
                        break;
                    }
                }
            }
            this.populatingZones = false;
        }

        #endregion

        #region Property

        protected new PressureChart Chart
        {
            get { return pressureChart; }
            set { pressureChart = value; }
        }

        #endregion

        #region Overide Methods

        protected override void SaveData()
        {
            base.SaveData();

            saveLabelInfo();
            saveLegendInfo();
            
        }

        protected override void DisplayData()
        {
            base.DisplayData();

            //UpdateSeriesInfo();
            initializeCheckBoxes(); //ARS-20120121
            showLegendInfo();
            showLabelInfo();
            UpdateZonesInfo(); //YFC 20140519
        }

        #endregion

        #region Private Methods

        //YFC 20140519
        private void showLegendInfo()
        {
            leLegend.chkShow.Checked = Chart.ChartLegend.ShowLegend;
            DisplayFont(leLegend.font, Chart.ChartLegend.Font);
            leLegend.backGroundColor.Color = translateColor(Chart.ChartLegend.BackColor);
            leLegend.borderColor.Color = translateColor(Chart.ChartLegend.BorderColor);

            leLegend.cboHzAlign.SelectedIndex = leLegend.cboHzAlign.FindStringExact(Enum.GetName(typeof(ChartLabel.HAlign), Chart.ChartLegend.HorizontalAlign));
            leLegend.cboVtAlign.SelectedIndex = leLegend.cboVtAlign.FindStringExact(Enum.GetName(typeof(ChartLabel.VAlign), Chart.ChartLegend.VerticalAlign));

            //To fix a bug cause by invalid old data in the database, have to enclose this line with try catch. 
            try
            {
                leLegend.nudOffsetX.Value = (decimal)Chart.ChartLegend.OffsetX;
                leLegend.nudOffsetY.Value = (decimal)Chart.ChartLegend.OffsetY;
            }
            catch { }
        }

        private void showLabelInfo()
        {
            PressureChartLabel chartLabel = Chart.ChartLabel;

            //General
            leLabel.chkShow.Checked = chartLabel.ShowLabel;
            leLabel.cboHzAlign.SelectedIndex = leLabel.cboHzAlign.FindStringExact(Enum.GetName(typeof(ChartLabel.HAlign), chartLabel.HorizontalAlign));
            leLabel.cboVtAlign.SelectedIndex = leLabel.cboVtAlign.FindStringExact(Enum.GetName(typeof(ChartLabel.VAlign), chartLabel.VerticalAlign));

            //To fix a bug cause by invalid old data in the database, have to enclose this line with try catch. 
            try
            {
                leLabel.nudOffsetX.Value = (decimal)chartLabel.OffsetX;
                leLabel.nudOffsetY.Value = (decimal)chartLabel.OffsetY;
            }
            catch { }

            DisplayFont(leLabel.font, chartLabel.Title.Font);
            leLabel.backGroundColor.Color = translateColor(chartLabel.BackColor);
            leLabel.borderColor.Color = translateColor(chartLabel.BorderColor);

            //Title, SubTitle, Label Text
            lteTitle.UseAttributes = chartLabel.Title.TitleFromAttribute;
            lteTitle.TitleText = chartLabel.Title.Title;
            lteSubTitle.UseAttributes = chartLabel.Title.SubtitleFromAttribute;
            lteSubTitle.TitleText = chartLabel.Title.Subtitle;
            lteLabel.UseAttributes = chartLabel.Title.LabelFromAttribute;
            lteLabel.TitleText = chartLabel.Title.Label;

            if (lteTitle.UseAttributes) setLabelEditorAttributes(lteTitle, chartLabel.Title.TitleAttribute);
            if (lteSubTitle.UseAttributes) setLabelEditorAttributes(lteSubTitle, chartLabel.Title.SubtitleAttribute);
            if (lteLabel.UseAttributes) setLabelEditorAttributes(lteLabel, chartLabel.Title.LabelAttribute);
        }

        private void setLabelEditorAttributes(LabelTitleEditor editor, PressureChartLabelTitleAttribute attribute)
        {
            editor.AddWell = attribute.Well;
            editor.AddSuite = attribute.Suite;
            editor.AddView = attribute.View;
            editor.AddAuthor = attribute.Author;
            editor.AddCreated = attribute.Created;
            editor.AddModified = attribute.Modified;
        }

        private void saveLegendInfo()
        {
            // Legend
            Chart.ChartLegend.BackColor = leLegend.backGroundColor.Color;
            Chart.ChartLegend.BorderColor = leLegend.borderColor.Color;
            Chart.ChartLegend.Font= (XYChartFont)leLegend.font.Tag;
            Chart.ChartLegend.ShowLegend = leLegend.chkShow.Checked;

            // Legend positioning
            Chart.ChartLegend.HorizontalAlign = (ChartLabel.HAlign)Enum.Parse(typeof(ChartLabel.HAlign), leLegend.cboHzAlign.SelectedValue.ToString());
            Chart.ChartLegend.VerticalAlign = (ChartLabel.VAlign)Enum.Parse(typeof(ChartLabel.VAlign), leLegend.cboVtAlign.SelectedValue.ToString());
            Chart.ChartLegend.OffsetX = (double)leLegend.nudOffsetX.Value;
            Chart.ChartLegend.OffsetY = (double)leLegend.nudOffsetY.Value;
        }

        private void saveLabelInfo()
        {
            //Title, Subtitle and Label Text
            pressureChart.ChartLabel.Title.TitleFromAttribute = lteTitle.UseAttributes;
            pressureChart.ChartLabel.Title.Title = lteTitle.TitleText;
            pressureChart.ChartLabel.Title.SubtitleFromAttribute = lteSubTitle.UseAttributes;
            pressureChart.ChartLabel.Title.Subtitle = lteSubTitle.TitleText;
            pressureChart.ChartLabel.Title.LabelFromAttribute = lteLabel.UseAttributes;
            pressureChart.ChartLabel.Title.Label = lteLabel.TitleText;

            if (lteTitle.UseAttributes) setLabelTitleAttributes(pressureChart.ChartLabel.Title.TitleAttribute, lteTitle);
            if (lteSubTitle.UseAttributes) setLabelTitleAttributes(pressureChart.ChartLabel.Title.SubtitleAttribute, lteSubTitle);
            if (lteLabel.UseAttributes) setLabelTitleAttributes(pressureChart.ChartLabel.Title.LabelAttribute, lteLabel);

            //General
            pressureChart.ChartLabel.BackColor = leLabel.backGroundColor.Color;
            pressureChart.ChartLabel.BorderColor = leLabel.borderColor.Color;
            pressureChart.ChartLabel.Title.Font = (XYChartFont)leLabel.font.Tag;
            pressureChart.ChartLabel.ShowLabel = leLabel.chkShow.Checked;

            //label positioning must be set after label title, coz the width and the height of the title use by label positioning calculation
            pressureChart.ChartLabel.HorizontalAlign = (ChartLabel.HAlign)Enum.Parse(typeof(ChartLabel.HAlign), leLabel.cboHzAlign.SelectedValue.ToString());
            pressureChart.ChartLabel.VerticalAlign = (ChartLabel.VAlign)Enum.Parse(typeof(ChartLabel.VAlign), leLabel.cboVtAlign.SelectedValue.ToString());
            pressureChart.ChartLabel.OffsetX = (double)leLabel.nudOffsetX.Value;
            pressureChart.ChartLabel.OffsetY = (double)leLabel.nudOffsetY.Value;
        }

        private void setLabelTitleAttributes(PressureChartLabelTitleAttribute attribute, LabelTitleEditor editor)
        {
            attribute.Well = editor.AddWell;
            attribute.Suite = editor.AddSuite;
            attribute.View = editor.AddView;
            attribute.Author = editor.AddAuthor;
            attribute.Created = editor.AddCreated;
            attribute.Modified = editor.AddModified;
        }


        #endregion

        public static DialogResult ShowDialog(PressureChart chart, int selectedTabIndex, string sessionKey)
        {
            initializeDialog(chart, sessionKey);
            dlg.tabControl1.SelectedTab = dlg.tabControl1.TabPages[selectedTabIndex];
            return dlg.ShowDialog();
        }

        public static DialogResult ShowDialog(PressureChart chart, string sessionKey)
        {
            initializeDialog(chart, sessionKey);
            return dlg.ShowDialog();
        }

        public static DialogResult ShowDialog(PressureChart chart, IWin32Window owner, string sessionKey)
        {
            initializeDialog(chart, sessionKey);
            return dlg.ShowDialog(owner);
        }

        private static void initializeDialog(PressureChart chart, string sessionKey)
        {
            if (dlg == null || !(dlg.Chart.Equals(chart)))
            {
                if (dlg != null) dlg.Dispose();

                dlg = new PressureChartDialog(chart, sessionKey);
            }
            else
            {
                dlg.Chart = chart;
            }

            dlg.DisplayData();
        }

        #region plot series


        // initialize the check boxes for selection the series to plot
        private bool updatingCheckBoxesState = false;
        private void initializeCheckBoxes()
        {

            // each check box represent a particular type of series
            chkIsip.Tag = PressureDepthSeriesType.ISIP;
            chkFisp.Tag = PressureDepthSeriesType.FISP;
            chkOutlier.Tag = PressureDepthSeriesType.Outlier;
            chkHydrostaticAfter.Tag = PressureDepthSeriesType.HydrostaticAfter;
            chkHydrostaticBefore.Tag = PressureDepthSeriesType.HydrostaticBefore;
            chkMiniPresPsia.Tag = PressureDepthSeriesType.MinimumPressurePsia;

            // initial state of check boxes
            updatingCheckBoxesState = true;


            //ARS-20120121
            chkIsip.Checked = false;
            chkFisp.Checked = false;
            chkOutlier.Checked = false;
            chkHydrostaticAfter.Checked = false;
            chkHydrostaticBefore.Checked = false;
            chkMiniPresPsia.Checked = false;
            //end of ARS-20120121

            foreach (PressureChartSeries series in Chart.Series)
            {
                switch (series.PressureDepthSeries.PlotType)
                {
                    case PressureDepthSeriesType.None:
                        break;
                    case PressureDepthSeriesType.FISP:
                        chkFisp.Checked = true;
                        break;
                    case PressureDepthSeriesType.HydrostaticAfter:
                        chkHydrostaticAfter.Checked = true;
                        break;
                    case PressureDepthSeriesType.HydrostaticBefore:
                        chkHydrostaticBefore.Checked = true;
                        break;
                    case PressureDepthSeriesType.ISIP:
                        chkIsip.Checked = true;
                        break;
                    case PressureDepthSeriesType.Outlier:
                        chkOutlier.Checked = true;
                        break;
                    case PressureDepthSeriesType.MinimumPressurePsia:
                        chkMiniPresPsia.Checked = true;
                        break;
                    default:
                        break;
                }
            }
            updatingCheckBoxesState = false;

            // register event for check boxes
            chkIsip.CheckedChanged += SeriesTypecheckBoxes_CheckedChanged;
            chkFisp.CheckedChanged += SeriesTypecheckBoxes_CheckedChanged;
            chkOutlier.CheckedChanged += SeriesTypecheckBoxes_CheckedChanged;
            chkHydrostaticAfter.CheckedChanged += SeriesTypecheckBoxes_CheckedChanged;
            chkHydrostaticBefore.CheckedChanged += SeriesTypecheckBoxes_CheckedChanged;
            chkMiniPresPsia.CheckedChanged += SeriesTypecheckBoxes_CheckedChanged;
        }

        private void SeriesTypecheckBoxes_CheckedChanged(object sender, EventArgs e)
        {

            // if the check boxes are check programmatically, do nothing
                if (updatingCheckBoxesState)
                return;

            UltraCheckEditor seriesTypeCheckbox = (UltraCheckEditor)sender;
            PressureDepthSeriesType type = (PressureDepthSeriesType)seriesTypeCheckbox.Tag;

            //YFC 20140519
            System.Collections.Hashtable _zoneList = new System.Collections.Hashtable();
            _zoneList = pressureChart.View.ZonesList;
 
            if (seriesTypeCheckbox.Checked)
            {
                pressureChart.OutlierChecked = true;

                AddSelectedType(type, _zoneList);

                // add the type to default plot types
                Chart.Plotter.DefaultPlottingSeriesType = Chart.Plotter.DefaultPlottingSeriesType | type;
            }
            else
            {
                pressureChart.OutlierChecked = false;

                if (PressureChartTrendLine.VerifyChartTrendLine(Chart, type))
                {
                    RemoveSelectedType(type);

                    // remove the type from the default plot types
                    Chart.Plotter.DefaultPlottingSeriesType = Chart.Plotter.DefaultPlottingSeriesType & (~type);
                }
                else
                    seriesTypeCheckbox.Checked = true;
            }

            // remove empty series
            Chart.Plotter.RemoveSeriesWithoutPoints();

            UpdateSeriesInfo();
        }

        public void AddSelectedType(PressureDepthSeriesType type, System.Collections.Hashtable  zoneList)
        {
            Chart.Plotter.Plot(type, zoneList);
        }

        public void AddSelectedType(PressureDepthSeriesType type)
        {
            AddSelectedType(type, null);
        }

        public void RemoveSelectedType(PressureDepthSeriesType type)
        {
            Chart.Plotter.Erase(type);
        }

        #endregion

        //YFC 20140519
        private void SelectAllCheckBoxes(bool checkedValue) 
        {
            for (int i = 0; i <= (chkListBox.Items.Count - 1); i++)
            {
                chkListBox.SetItemChecked(i, checkedValue);
            }

            pressureChart.View.SelectedAll = checkedValue;
        }

        //YFC 20140519
        private void plotZones(string selectedZones)
        {
            PressureDepthSeriesType type = new PressureDepthSeriesType();

            Chart.Plotter.DefaultPlottingSeriesType = Chart.Plotter.DefaultPlottingSeriesType | type;

            if (Chart.Series.Count == 0)
                chkFisp.Checked = true;

            if (chkFisp.Checked)
            {
                type = PressureDepthSeriesType.FISP;
                Chart.Plotter.PlotZones(type, selectedZones);
            }
            
            if (chkHydrostaticAfter.Checked)
            {
                type = PressureDepthSeriesType.HydrostaticAfter;
                Chart.Plotter.PlotZones(type, selectedZones);
            }
            
            if (chkHydrostaticBefore.Checked)
            {
                type = PressureDepthSeriesType.HydrostaticBefore ;
                Chart.Plotter.PlotZones(type, selectedZones);
            }
            
            if (chkIsip.Checked)
            {
                type = PressureDepthSeriesType.ISIP ;
                Chart.Plotter.PlotZones(type, selectedZones);
            }
            
            if (chkMiniPresPsia.Checked)
            {
                type = PressureDepthSeriesType.MinimumPressurePsia;
                Chart.Plotter.PlotZones(type, selectedZones);
            }
            
            if (chkOutlier.Checked)
            {
                type = PressureDepthSeriesType.Outlier;
                Chart.Plotter.PlotZones(type, selectedZones);
            }

            Chart.Plotter.RemoveSeriesWithoutPoints();
            UpdateSeriesInfo();
        }

        //YFC 20140519
        private void plotZones()
        {
            PressureDepthSeriesType type = new PressureDepthSeriesType();

            System.Collections.Hashtable _zoneList = new System.Collections.Hashtable();
            _zoneList = pressureChart.View.ZonesList;

            Chart.Plotter.DefaultPlottingSeriesType = Chart.Plotter.DefaultPlottingSeriesType | type;
            
            if (chkFisp.Checked)
            {
                type = PressureDepthSeriesType.FISP;
                Chart.Plotter.Plot(type, _zoneList );
            }

            if (chkHydrostaticAfter.Checked)
            {
                type = PressureDepthSeriesType.HydrostaticAfter;
                Chart.Plotter.Plot(type, _zoneList);
            }

            if (chkHydrostaticBefore.Checked)
            {
                type = PressureDepthSeriesType.HydrostaticBefore;
                Chart.Plotter.Plot(type, _zoneList);
            }

            if (chkIsip.Checked)
            {
                type = PressureDepthSeriesType.ISIP;
                Chart.Plotter.Plot(type, _zoneList);
            }

            if (chkMiniPresPsia.Checked)
            {
                type = PressureDepthSeriesType.MinimumPressurePsia;
                Chart.Plotter.Plot(type, _zoneList);
            }

            if (chkOutlier.Checked)
            {
                type = PressureDepthSeriesType.Outlier;
                Chart.Plotter.Plot(type, _zoneList);
            }

            Chart.Plotter.RemoveSeriesWithoutPoints();

            UpdateSeriesInfo();
        }
    }
}