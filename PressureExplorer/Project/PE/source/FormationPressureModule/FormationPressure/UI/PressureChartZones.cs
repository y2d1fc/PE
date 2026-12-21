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
using System.Collections;
using System.Collections.Generic; 

namespace RWeb6.FormationPressure.UI
{
    public partial class PressureChartZones : ChartLabel
    {

#region Variabel
        private readonly PressureChart _pressureChart;
        private readonly Plot plot;
        private readonly BOView view;
        private static bool changePretestData;
        private static IList<RWeb6.BO.FormationPressure.FormationPressureData> pressureDataGrid; 
        //private WirelinePressurePlotter ListenRefreshAdjustPosition ; 
        //private bool showZones; 
        //private readonly IList _pressureData;
#endregion

#region  Constructors
        internal PressureChartZones(PressureChart pressureChart)
            : base(pressureChart)
        {
            //this.showZones = true;

            pressureDataGrid = new List<RWeb6.BO.FormationPressure.FormationPressureData>(); //YFC 20140509
            AdjustPositionGlobal = false;
            changePretestData = false;

            pressureChart.Zones = this;
            this._pressureChart = pressureChart;
            view = pressureChart.View;
            plot = view.Plots[0] as Plot;

            //Defaults
            Shape.ShapeStyle = TextShapeStyle.RoundRectangle;
            Shape.Shadow.Visible = false;
            TextAlign = StringAlignment.Near;

            this._pressureChart.SeriesCreated += pressureChart_SeriesCreated;
            this._pressureChart.SeriesRemoving += pressureChart_SeriesRemoving;
            
            //this.ListenRefreshAdjustPosition.RefreshLegendZonePosition += ListenRefreshAdjustPosition_RefreshLegendZonePosition;
            
            //this.pressureChart.ChartControlAdded += pressureChart_ChartControlAdded;
            //this.pressureChart.ChartControlRemoving += pressureChart_ChartControlRemoving;

            ///this._pressureData = pressureData;

        }

        //void ListenRefreshAdjustPosition_RefreshLegendZonePosition(object sender, EventArgs e)
        //{
        //    AdjustPosition = true;
        //}
#endregion

#region Properties
        internal PressureChart PressureChart
        {
            get { return this._pressureChart; }
        }

        public static bool ChangePretestData
        {
            get { return changePretestData; }
            set { changePretestData = value; }
        }

        public static IList<RWeb6.BO.FormationPressure.FormationPressureData> PressureDataGrid
        {
            get { return pressureDataGrid; }
            set { pressureDataGrid = value; }
        }

        ///// <summary>
        ///// Set the visibility of the legend in the chart
        ///// </summary>
        //[Browsable(true), Category("Appearance")]
        //public bool ShowZones
        //{
        //    get { return showZones; }
        //    set { 
        //        showZones = value;
        //        SetVisibility();
        //    }
        //}

        //internal IList PressureData
        //{
        //    get { return this._pressureData; }
        //}
#endregion

        private void refresh()
        {
            AdjustPosition = true;
            zonesItemHasChanged = true;
        }

#region Override
        private bool zonesItemHasChanged = true;

        protected override void ChartEvent(EventArgs e)
        {
            if (e is AfterDrawEventArgs)
            {
                if (IsLoading)
                {
                    setChartZonesProperties();
                    IsLoading = false;
                }

                //if (ShowZones)
                //{
                //    if (zonesItemHasChanged)
                //    {
                //        setZonesText ();
                //        zonesItemHasChanged = false;
                //    }

                //    base.ChartEvent(e);

                //    if (Visible)
                //    {
                //        if (AdjustPosition)
                //        {
                //            UpdatePosition(true, true);
                //            AdjustPosition = false;
                //        }
                //    }
                //}

                if (zonesItemHasChanged || changePretestData)
                {
                    setZonesText();
                    zonesItemHasChanged = false;
                    changePretestData = false;
                }

                base.ChartEvent(e);

                if (AdjustPosition)
                {
                    UpdatePosition(true, true);
                    AdjustPosition = false;
                }
                else
                {

                    if (AdjustPositionGlobal)
                    {
                        UpdatePosition(true, true);
                        AdjustPositionGlobal = false;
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
            refresh();
        }

        //private void pressureChart_ChartControlAdded(object sender, object control)
        //{
        //    ChartLine line = control as ChartLine;
        //    if (line == null)
        //    {
        //        return;
        //    }

        //    line.PropertyChanged += chartItemPropertyChanged;
        //    if (line.ShowInLegend && line.Visible)
        //    {
        //        refresh();
        //    }
        //}

        //private void pressureChart_ChartControlRemoving(object sender, object control)
        //{
        //    //ChartLine line = control as ChartLine;
        //    //if (line == null)
        //    //{
        //    //    return;
        //    //}

        //    //line.PropertyChanged -= chartItemPropertyChanged;
        //    //if (line.ShowInLegend && line.Visible)
        //    //{
        //    //    refresh();
        //    //}
        //}

        private void chartItemPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            setZonesText();
        }

        //PropertyList in the PressureExplorer, use this method as Title for the control
        public override string ToString()
        {
            return "Zones";
        }

        protected override void SetVisibility()
        {
            Visible = !String.IsNullOrEmpty(Text) && this._pressureChart.View.ShowLegendZones; //&& ShowZones ;
        }
#endregion

        //public static System.Collections.Generic.IList<string> ZoneList;
        //public static System.Collections.Generic.IList<Dictionary<string, CheckState>> ZoneDicList;

        private Hashtable refreshZoneLegend(IList<RWeb6.BO.FormationPressure.FormationPressureData> pressureDataAllGrid)
        {

            System.Collections.Generic.IList<string> zoneList = new System.Collections.Generic.List<string>();
            Hashtable zoneDicList = new Hashtable();
            foreach (DictionaryEntry pair in this._pressureChart.View.ZonesList)
            {
                zoneList.Add((string)pair.Key);
                zoneDicList.Add(pair.Key, pair.Value);
            }


            string zoneName = "";
            foreach (RWeb6.BO.FormationPressure.FormationPressureData pressure in pressureDataAllGrid)
            {
                if (pressure.Zones == null)
                    zoneName = "N/A";
                else
                    zoneName = pressure.Zones;

                if (!zoneList.Contains(zoneName))
                {
                    zoneList.Add(zoneName);
                    zoneDicList.Add(zoneName, this._pressureChart.View.UserCheckZone ? CheckState.Unchecked : CheckState.Checked);
                }
            }

            //int count = zoneDicList.Count;

            //foreach (KeyValuePair<string, CheckState> pairNew in zoneDicList)
            //{
            //    foreach (KeyValuePair<string, CheckState> pairBefore in this._pressureChart.View.ZonesList)
            //    {
            //        if (pairNew.Key == pairBefore.Key )
            //            zoneDicList[pairNew.Key ] = 
            //    }
            //}


            foreach (DictionaryEntry pairBefore in this._pressureChart.View.ZonesList)
            {
                foreach (DictionaryEntry pairNew in zoneDicList)
                {
                    if (pairBefore.Key == pairNew.Key)
                    {
                        zoneDicList[(string)pairBefore.Key] = (CheckState)pairBefore.Value;
                        break;
                    }
                }
            }

            //if (count != zoneDicList.Count )
            //    zoneDicList.Remove(zoneDicList. .Keys.Last());

            return zoneDicList;
        }

        private void setZonesText()
        {
            StringBuilder sbText = new StringBuilder();

            //Dictionary<string, CheckState> zoneListNew = Dictionary<string, CheckState>();

            //this._pressureChart.View.ZonesList.Clear();
            //IList<string> zoneName = new List<string>();

            //foreach (RWeb6.BO.Wireline.WirelineRun run in this._pressureChart.View.WirelineRuns)
            //{
            //    System.Collections.IList pressureDataList = new RWeb6.BO.FormationPressure.FormationPressureFacade().GetFormationPressureDataByWirelineRun(this._pressureChart.SessionKey , run);
            //    foreach (RWeb6.BO.FormationPressure.FormationPressureData fpd in pressureDataList)
            //    {
            //        if (!zoneName.Contains(fpd.Zones))
            //        {
            //            zoneName.Add(fpd.Zones);
            //            zoneListNew.Add(fpd.Zones, CheckState.Checked);  
            //        }
            //    }
            //}


            //foreach (KeyValuePair<string, CheckState> zone in this._pressureChart.View.ZonesList)
            //{
            //    foreach (KeyValuePair<string, CheckState> zoneNew in zoneListNew)
            //    {
            //        if (zone.Key == zoneNew.Key )

            //    }
            //}

            Hashtable zoneRefresh = new Hashtable();
            if (changePretestData)
            {
                zoneRefresh = refreshZoneLegend(pressureDataGrid);
                //this._pressureChart.View.ZonesList.Clear(); 
                this._pressureChart.View.ZonesList = zoneRefresh;
                //zoneRefresh.Clear();  
                zoneRefresh = this._pressureChart.View.ZonesList;
            }
            else
            {
                zoneRefresh = this._pressureChart.View.ZonesList;
            }

            //else
            //{
            //    foreach (KeyValuePair<string, CheckState> zone in this._pressureChart.View.ZonesList)
            //    {
            //        if (zone.Value == CheckState.Checked)
            //        {
            //            sbText.Append("   Zone : " + zone.Key + "  \r\n");
            //        }
            //    }
            //}

            System.Collections.ArrayList arrList = new System.Collections.ArrayList();
            foreach (DictionaryEntry zone in zoneRefresh)
            {
                arrList.Add(zone.Key);
            }

            arrList.Sort();

            foreach (string arrListZone in arrList)
            {
                foreach (DictionaryEntry zone in zoneRefresh)
                {
                    if (arrListZone == (string)zone.Key)
                    {
                        if ((CheckState)zone.Value == CheckState.Checked)
                        {
                            sbText.Append("   Zone : " + zone.Key + "  \r\n");
                        }
                        break;
                    }
                }
            }

            Text = sbText.ToString();

            SetVisibility();
        }

        internal void SetPlotZonesProperties(Plot plot)
        {
            //plot.ShowZones = ShowZones;
            plot.ZonesBackground = PressureChart.ConvertToViewColor(BackColor);
            plot.ZonesBorderColor = PressureChart.ConvertToViewColor(BorderColor);
            PressureChart.SetViewFontProperties(plot.ZonesFont, Font);

            plot.ZonesHAlign = (Byte)HorizontalAlign;
            plot.ZonesVAlign = (Byte)VerticalAlign;
            //plot.ZonesOffsetX.SIValue = OffsetX;
            //plot.ZonesOffsetY.SIValue = OffsetY;

        }

        private void setChartZonesProperties()
        {
            //ShowZones = plot.ShowZones;
            BackColor = PressureChart.ConvertToChartColor(plot.ZonesBackground);
            BorderColor = PressureChart.ConvertToChartColor(plot.ZonesBorderColor);

            PressureChart.SetChartFontProperties(Font, plot.ZonesFont);

            HorizontalAlign = (plot.ZonesHAlign != 0) ? (HAlign)plot.ZonesHAlign : HAlign.Right;
            VerticalAlign = (plot.ZonesVAlign != 0) ? (VAlign)plot.ZonesVAlign : VAlign.Bottom;
            //OffsetX = plot.ZonesOffsetX.SIValue.GetValueOrDefault();
            //OffsetY = plot.ZonesOffsetY.SIValue.GetValueOrDefault();
        }

        #region IXYChartComponent overide

        public override DialogResult ShowPropertiesDialog()
        {
            return PressureChartDialog.ShowDialog(this._pressureChart, 6, this._pressureChart.SessionKey);
        }

        #endregion

        #region Custom property descriptors

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = base.GetProperties();

            if (DesignMode)
                return pdc;

            Type t = GetType();
            pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("Font"), "Font", "Appearance"));
            return pdc;
        }

        #endregion
        

        
    }
}
