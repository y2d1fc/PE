using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Persistence;
using RWeb6.UI.Windows.Chart;
using RWeb6.FW.Units;
using RWeb6.BO.FormationPressure;
using RWeb6.BO.FormationPressure.GraphView;
using RWeb6.UI.Windows.ChartWorkspace;
using RWeb6.UI.Windows.FormationPressure;
using Steema.TeeChart.Drawing;
using System.Collections;
using RWeb6.BO.Wireline;


using BOGradient = RWeb6.BO.FormationPressure.GraphView.Gradient;
using log4net;
using RWeb6.UI.Windows.Base;
using Microsoft.Practices.CompositeUI.SmartParts;

namespace RWeb6.FormationPressure.UI
{
    [SmartPart]
    public partial class PressureChart : DepthChart
    {
        #region Logging
        private static readonly ILog logger = LogManager.GetLogger(typeof(PressureChart));
        #endregion

        #region Private variables

        private BO.FormationPressure.GraphView.View view;
        private PressureChartLabel chartLabel;
        private PressureChartLegend chartLegend;

        private PressureChartZones chartZones; //YFC 20140414

        protected bool potentialMode;
        private QtyPressureGradient potentialGradient;
        private QtyTVDepth potentialGradientDepthOffset;
        private bool outlierChecked;

        //private IList<Dictionary<string, CheckState>> dicZonesList; //YFC 20140414  



        ////YFC 20140414
        ////Add Property formationPressureDataList
        //private List<Dictionary<Guid, FormationPressureData>> pressureData;
        //public List<Dictionary<Guid,FormationPressureData>> PressureData
        //{
        //    get { return pressureData; }
        //    set { pressureData = value; }
        //}

        private IList pressureData;
        public IList PressureData
        {
            get { return pressureData; }
            set { pressureData = value; }
        }

        
/*
        private PlotSeriesShape[] shapes = (PlotSeriesShape[])Enum.GetValues(typeof(PlotSeriesShape));
*/

        private readonly WirelinePressurePlotter plotter;
        private const PressureDepthSeriesType potentialSeriesType = PressureDepthSeriesType.FISP | PressureDepthSeriesType.ISIP | PressureDepthSeriesType.MinimumPressurePsia | PressureDepthSeriesType.Outlier;

        private readonly string _sessionKey;

        public static readonly Color POTENTIALMODE_AXIS_COLOR = Color.Red;
        public static readonly Color NORMALMODE_AXIS_COLOR = Color.Black;

        //ARS-20120724 ex ARS-20120718
        private string normal_TitleX = "Pressure";
        private string normalize_TitleX = "Excess Pressure";

        #endregion

        #region Constructor

        
        public PressureChart(string sessionKey)//SessionKey from PressureChartViewPresenter
        {
            if (DesignMode)
                return;

            InitializeComponent();

            _sessionKey = sessionKey;

            AfterDraw += PressureChart_AfterDraw;

            // Defaults
            XAxis.Title.Text = "Pressure";

            

            ChartTexts = new PressureChartTextCollection(this);
            ChartLines = new PressureChartLineCollection(this);
            HorizontalLines = new PressureChartHorizontalLineCollection(this);
            plotter = new WirelinePressurePlotter(this);

            XAxis.PropertyChanged += Axis_PropertyChanged;
            YAxis.PropertyChanged += Axis_PropertyChanged;
            DoubleClickedBackground += PressureChart_DblClickBackground;
            Disposed += PressureChart_Disposed;
        }

        private void PotentialGradient_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (PotentialMode)
            {
                double minY, maxY, minX, maxX;
                getChartPointsMinMaxValue(potentialSeriesType, out minY, out minX, out maxY, out maxX);
                XAxis.AdjustMaxMin(maxX, minX);
            }
        }

        #endregion

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                initializeQuantities();
            }

            base.OnLoad(e);
        }

        private bool quantitiesInitialized;
        private void initializeQuantities()
        {
            if (quantitiesInitialized)
                return;

            potentialGradient = new QtyPressureGradient();
            //potentialGradient.UnitPreference = UnitFactory.CreateUnitPreference(_sessionKey, typeof(FormationPressureData).GetProperty("WaterGradient"));
            potentialGradient.UnitPreference =
                UnitSetter.GetUnitPreference(typeof (FormationPressureData).GetProperty("WaterGradient"));//load from Cache
            potentialGradient.Unit = potentialGradient.UnitPreference.MetricUnit;
            potentialGradient.SetValue(9.7);

            potentialGradientDepthOffset = new QtyTVDepth();
            //potentialGradientDepthOffset.UnitPreference = UnitFactory.CreateUnitPreference(_sessionKey, typeof(FormationPressureData).GetProperty("PretestTVDSS"));
            potentialGradientDepthOffset.UnitPreference = 
                UnitSetter.GetUnitPreference(typeof(FormationPressureData).GetProperty("PretestTVDSS"));
            potentialGradientDepthOffset.Unit = potentialGradient.UnitPreference.MetricUnit;
            potentialGradientDepthOffset.SetValue(0);

            quantitiesInitialized = true;


        }

        #region Accessors

        [Browsable(false)]
        public BO.FormationPressure.GraphView.View View
        {
            get { return view; }
        }

        [Browsable(true), Category("Appearance")]
        public PressureChartLabel ChartLabel
        {
            get { return chartLabel; }
        }

        [Browsable(true), Category("Appearance")]
        public PressureChartLegend ChartLegend
        {
            get { return chartLegend; }
        }

        //YFC 20140414
        [Browsable(true), Category("Appearance")]
        public PressureChartZones ChartZones
        {
            get { return chartZones ; }
        }
        
        ////YFC 20140414
        //[Browsable(false)]
        //public IList<Dictionary<string, CheckState>> DicZonesList 
        //{
        //    get { return dicZonesList ; }
        //    set { dicZonesList = value; }
        //}

        
        [Browsable(false)]
        public bool PotentialMode
        {
            get { return potentialMode; }
            set
            {
                if (potentialMode != value)
                {
                    potentialMode = value;

                    if (potentialMode)
                    {
                        setChartXAxisScale(potentialSeriesType);
                        
                        //XAxis.Title.Text = "Excess Pressure (" + YAxis.Unit + ")";
                        if (normalize_TitleX.ToUpper().EndsWith(" (" + YAxis.Unit.ToUpper() + ")"))   //ARS-20120724 ex ARS-20120718
                            XAxis.Title.Text = normalize_TitleX;
                        else
                            XAxis.Title.Text = normalize_TitleX + " (" + YAxis.Unit + ")";
                        XAxis.Title.ForeColor = POTENTIALMODE_AXIS_COLOR;
                        XAxis.AxisColor = POTENTIALMODE_AXIS_COLOR;
                        XAxis.Labels.Font.Color = POTENTIALMODE_AXIS_COLOR;
                        XAxis.Title.Font.FontBold = true;

                        if (PotentialGradient != null)
                            PotentialGradient.ValueChanged += PotentialGradient_ValueChanged;
                    }
                    else
                    {
                        setChartAxesProperties();

                        //XAxis.Title.Text = "Pressure (" + XAxis.Unit + ")";
                        if (normal_TitleX.ToUpper().EndsWith(" (" + XAxis.Unit.ToUpper() + ")"))
                            XAxis.Title.Text = normal_TitleX;
                        else
                            XAxis.Title.Text = normal_TitleX + " (" + XAxis.Unit + ")";
                        XAxis.Title.ForeColor = NORMALMODE_AXIS_COLOR;
                        XAxis.AxisColor = NORMALMODE_AXIS_COLOR;
                        XAxis.Labels.Font.Color = NORMALMODE_AXIS_COLOR;
                        XAxis.Title.Font.FontBold = false;

                        if (PotentialGradient != null)
                            PotentialGradient.ValueChanged -= PotentialGradient_ValueChanged;
                    }

                    OnPropertyChanged("PotentialMode");
                }
            }
        }

        
        [Browsable(false)]
        public bool OutlierChecked
        {
            get { return outlierChecked; }
            set { outlierChecked = value; }
        }

        [Browsable(false)]
        public QtyPressureGradient PotentialGradient
        {
            get { return potentialGradient; }
            set
            {
                //if (!potentialMode)
                //{
                //    return;
                //}
                potentialGradient = value;

                OnPropertyChanged("PotentialGradient");
            }
        }

        [Browsable(false)]
        public QtyTVDepth PotentialGradientDepthOffset
        {
            get { return potentialGradientDepthOffset; }
            set
            {
                // can we first set the potential parameters before switch to potential mode??
                //if (!potentialMode)
                //{
                //    return;
                //}
                potentialGradientDepthOffset = value;
                OnPropertyChanged("PotentialGradientDepthOffset");
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public new PressureChartTextCollection ChartTexts
        {
            get
            {
                return (PressureChartTextCollection)base.ChartTexts;
            }
            protected set
            {
                base.ChartTexts = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public new PressureChartLineCollection ChartLines
        {
            get { return (PressureChartLineCollection)base.ChartLines; }
            protected set
            {
                base.ChartLines = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Browsable(false)]
        public new PressureChartHorizontalLineCollection HorizontalLines
        {
            get { return (PressureChartHorizontalLineCollection)base.HorizontalLines; }
            protected set { base.HorizontalLines = value; }
        }

        [Browsable(false)]
        public WirelinePressurePlotter Plotter
        {
            get { return plotter; }
        }

        [Browsable(false)]
        public Unit XAxisUnit
        {
            get { return getPlot().XAxis.AxisMin.Unit; }
        }

        [Browsable(false)]
        public Unit YAxisUnit
        {
            get { return getPlot().YAxis.AxisMin.Unit; }
        }

        [Browsable(false)]
        internal string SessionKey
        {
            get
            {
                return _sessionKey;
            }
        }

        #endregion

        #region Public methods

        //private void getZones(WirelineRun wirelineRun, string sessionKey, IList<string> zones)
        //{
        //    IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(sessionKey, wirelineRun);
        //    string zoneName="";
        //    foreach (FormationPressureData fpd in pressureDataList)
        //    {
        //        //if (fpd.Zones != null)
        //        //{
        //        if (fpd.Zones == null)
        //            zoneName = "N/A";
        //        else
        //            zoneName = fpd.Zones;

        //        if (!zones.Contains(zoneName))
        //        {
        //            zones.Add(zoneName);
        //            this.view.ZonesList.Add(zoneName, CheckState.Checked);
        //        }
        //        //}
        //    }

        //    this.view.PressureDataList.Add(wirelineRun.ID, pressureDataList);
        //    PressureDataGrid.DataPressureGlobalList = this.view.PressureDataList;
        //}

        /// <summary>
        /// Show chart representation of a view object.
        /// </summary>
        /// <param name="view"></param>
        public void LoadView(BO.FormationPressure.GraphView.View view, string sessionKey)
        {
            isLoading = true;
            IsDirty = false;

            initializeQuantities();

            if (this.view != null)
            {
                ClearAll();
                unregisterViewEventHandler();
            }

            this.view = view;

            
            
            registerViewEventHandler();

            if (chartLabel != null)
                UnregisterChartItemPropertyChangedEvent(chartLabel);

            chartLabel = new PressureChartLabel(this);
            RegisterChartItemPropertyChangedEvent(chartLabel);

            if (chartLegend != null)
                UnregisterChartItemPropertyChangedEvent(chartLegend);


            chartLegend = new PressureChartLegend(this);
            RegisterChartItemPropertyChangedEvent(chartLegend);

            if (chartZones != null)
                UnregisterChartItemPropertyChangedEvent(chartZones);

            chartZones = new PressureChartZones(this);
            RegisterChartItemPropertyChangedEvent(chartZones);

            this.outlierChecked = false;

            loadViewObjects();

            // for new view, set the default scale
            if (view.ID.Equals(Guid.Empty) || getPlot().ID.Equals(Guid.Empty))
            {
                setChartAxesScale();
                setViewAxesProperties();
            }
        }

        //TODO: check the result, should potential can be null or 0 (consider in visual context, ,too, namely view)
        // warning: many refs
        public double CalculatePotential(double? depth, double? pressure)
        {
            if (depth.HasValue && pressure.HasValue)
            {
                double slope = PotentialGradient.GetValue().GetValueOrDefault();
                double offset = -slope * PotentialGradientDepthOffset.GetValue().GetValueOrDefault();

                double normalY = (pressure.Value - offset) / slope;
                double potential = normalY - depth.Value;
                return potential;
            }

            //TODO: another valid result? (should be 0 instead of null?)
            return 0;
        }

        public double CalculatePressure(double? depth, double? potential)
        {
            if (depth.HasValue && potential.HasValue)
            {
                double slope = PotentialGradient.GetValue().GetValueOrDefault();
                double offset = -slope * PotentialGradientDepthOffset.GetValue().GetValueOrDefault();
                double pressure = slope * (depth.Value + potential.Value) + offset;
                return pressure;
            }

            //TODO: another valid result?
            return 0;
        }

        public override void ShowPropertiesDialog()
        {
            
            PressureChartDialog.ShowDialog(this, 0, this.SessionKey);
        }

        public void updateAllViewObjects()
        {
            setViewPlotProperties();

            foreach (ChartText text in ChartTexts)
            {
                updatePressureView(text);
            }

            foreach (ChartLine line in ChartLines)
            {
                updatePressureView(line);
            }

            foreach (XYChartSeries chartSeries in Series)
            {
                updatePressureView(chartSeries);
            }

            foreach (PressureChartHorizontalLine horizontalLine in HorizontalLines)
            {
                horizontalLine.UpdateBOHorizontalLine();
            }
        }

        private static void updatePressureView(IXYChartComponent chartComponent)
        {
            IPressureViewObject pressureView = chartComponent as IPressureViewObject;
            if (pressureView != null)
            {
                pressureView.UpdatePressureViewObject();
            }
        }

        /// <summary>
        /// Get a collection of TrendLine from the chart
        /// </summary>
        /// <returns></returns>
        public List<PressureChartTrendLine> GetTrendLines()
        {
            List<PressureChartTrendLine> trendLines = new List<PressureChartTrendLine>();

            foreach (ChartLine line in ChartLines)
            {
                PressureChartTrendLine trendLine = line as PressureChartTrendLine;
                if (trendLine != null)
                {
                    trendLines.Add(trendLine);
                }                
            }

            return trendLines;
        }

        public List<XYChartSeriesPoint> GetChartPointsByPressureData(FormationPressureData data)
        {
            List<XYChartSeriesPoint> points = new List<XYChartSeriesPoint>();
            foreach (PressureChartSeries series in Series)
            {
                foreach (XYChartSeriesPoint p in series)
                {
                    if (p.DataKey == data.ID)
                        points.Add(p);
                }
            }
            return points;
        }

        public FormationPressureData GetDataByPressurePoint(XYChartSeriesPoint point)
        {
            try
            {
                return new FormationPressureFacade().GetPressureDataById(_sessionKey, point.DataKey);
            }
            catch (PersistenceException pex)
            {
                ErrorDialog.ShowErrorDialog(pex, logger);
                return null;
            }
        }

        #endregion

        #region Add and remove PressureChart objects

        public PressureChartSeries AddSeries(PlotSeries plotSeries, PressureDepthSeries pressureDepthSeries)
        {
            //ARS-20120322 add try-catch
            try
            {
                PressureChartSeries series = new PressureChartSeries(this, plotSeries, pressureDepthSeries);
                Series.Add(series);
                OnSeriesCreated(series);
                return series;
            }
            catch (Exception ex)
            {
                string errDesc = ex.Message;
            }
            return null;    //error
        }

        public PressureChartSeries AddSeries(PlotSeries plotSeries)
        {
            try
            {
                PressureDepthSeries depthSeries = PressureDepthSeries.GetPressureDepthSeries(_sessionKey, plotSeries);

                if (depthSeries == null)
                    return null;

                PressureChartSeries series = new PressureChartSeries(this, plotSeries, depthSeries);
				//PressureChartSeries series = new PressureChartSeries(this._sessionKey, this, plotSeries);
                Series.Add(series);
                OnSeriesCreated(series);
                return series;
            }
            catch (Exception ex)
            {
                logger.Error(ex.Message, ex);
                throw;
            }
        }

        public override void RemoveSeries(XYChartSeries series)
        {
            PressureChartSeries chartSeries = series as PressureChartSeries;
            Plot plot = getPlot();

            if (chartSeries != null)
            {
                chartSeries.Clear();
                plot.PlotsSeries.Remove(chartSeries.PressureViewObject);
            }

            base.RemoveSeries(series);
        }

        #endregion

        #region View event handler

        /// <summary>
        /// Refresh chart if unit system changed.
        /// </summary>
        /// <param name="oldUnitSystem"></param>
        /// <param name="newUnitSystem"></param>
        private void view_UnitSystemChanged(UnitSystem oldUnitSystem, UnitSystem newUnitSystem)
        {
            setChartAxesProperties();

            // Change unit for gradients
            potentialGradient.Unit = potentialGradient.UnitPreference.GetUnit(newUnitSystem);
            potentialGradientDepthOffset.Unit = potentialGradientDepthOffset.UnitPreference.GetUnit(newUnitSystem);

            // Refresh series
            for (int i = Series.Count - 1; i >= 0; i--)
            {
                ((PressureChartSeries)Series[i]).UpdateChartObject();
            }

            // for new view without primary run, always set to default scale
            if (FormationPressureFacade.IsViewUnsaved(_sessionKey, view) && view.WirelineRun == null)
            {
                setChartAxesScale();
                setViewAxesProperties();
            }
        }

        /// <summary>
        /// When data run removed from view, we should remove points belongs to that run from chart.
        /// </summary>
        /// <param name="dataRuns"></param>
        private void view_DataRunRemoved(DataRun[] dataRuns)
        {
            //TODO: move this to wirelinePressurePlotter, the it's the responsiblity of plotter to listen to this event!!!!

            foreach (DataRun dr in dataRuns)
                plotter.Erase(dr.WirelineRun);

            Plotter.RemoveSeriesWithoutPoints();
        }

        /// <summary>
        /// When data run added to view, we should plot its pressure data.
        /// </summary>
        /// <param name="dataRuns"></param>
        private void view_DataRunAdded(DataRun[] dataRuns)
        {
            //TODO: move this to wirelinePressurePlotter, the it's the responsiblity of plotter to listen to this event!!!!
            
            
            // Add new series
            for (int i = 0; i < dataRuns.Length; i++)
            {                
                plotter.Plot(dataRuns[i].WirelineRun);
            }

            // if the empty series is created during plotting, remove it
            Plotter.RemoveSeriesWithoutPoints();
        }

        //YFC 20140414
        //Add with Passing Fpd
        private void view_DataRunAddedExd(DataRun[] dataRuns, IList  listFpd) //, string typeRun)
        {
            //TODO: move this to wirelinePressurePlotter, the it's the responsiblity of plotter to listen to this event!!!!



            plotter.Plot(listFpd); //, typeRun);
            
            // if the empty series is created during plotting, remove it
            Plotter.RemoveSeriesWithoutPoints();
        }

        private void view_ViewSaved(object sender, EventArgs e)
        {
            IsDirty = false;
        }

        private void view_PrimaryRunChanged()
        {
            IsDirty = true;
        }

        #endregion

        #region PressureChart event handler

        private void PressureChart_DblClickBackground(object sender, MouseEventArgs e)
        {
            IXYChartComponent chartComponent = PrimarySelection as IXYChartComponent;

            if (chartComponent != null)
            {
                chartComponent.ShowPropertiesDialog();
            }
            else
            {
                if (XAxis.IsAxisTitleClicked(e.Location))
                    PressureChartDialog.ShowDialog(this, 1, this.SessionKey);
                else if (YAxis.IsAxisTitleClicked(e.Location))
                    PressureChartDialog.ShowDialog(this, 2, this.SessionKey);
                else
                    PressureChartDialog.ShowDialog(this, 0, this.SessionKey);
            }
        }

        private void PressureChart_Zoomed(object sender, Rectangle zoomArea)
        {
            XAxis.AdjustIncrement(); 
            YAxis.AdjustIncrement(); 

            setViewAxesProperties();
        }

        private void PressureChart_RestoreView(object sender)
        {
            setChartAxesScale();

            setViewAxesProperties();
        }

        private void PressureChart_AfterDraw(object sender, Graphics3D g)
        {
            // Should be drawn at the last minute, other wise chart position returns by axes won't be correct!!! :(
            // failed to force the Chart to ajust it's coordinate right before adding Lines, Texts etc
            // the Steema.Chart has no Update method ....
            if (isLoading && View != null)
            {
                loadTextsAndLines();

                // repaint, sometimes the lines added to the chart not show immediately?? don't konw why...
                Chart.Chart.Invalidate();
            }
        }

        private void Axis_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            ChartAxis objChartAxis = (ChartAxis)sender;

            if (view == null)
                return;

            if (objChartAxis == YAxis)
            {
                setViewAxisProperties(e.PropertyName, getPlot().YAxis, objChartAxis);
            }
            else
            {
                setViewAxisProperties(e.PropertyName, getPlot().XAxis, objChartAxis);
            }
            if (e.PropertyName == "TitleText")
            {
                if (this.potentialMode)
                    normalize_TitleX = getCleanTitleX(((ChartAxis)sender).TitleText);
                else
                    normal_TitleX = getCleanTitleX(((ChartAxis)sender).TitleText);
            }
        }

        //ARS-20120812
        private string getCleanTitleX(string axisTitle)
        {
            string tmp;
            if (this.potentialMode)
                tmp = axisTitle.Replace("(" + YAxis.Unit + ")", "").Trim();
            else
                tmp = axisTitle.Replace("(" + XAxis.Unit + ")", "").Trim();
            return tmp;
        }

        #endregion

        #region Load View utilities

        private void registerViewEventHandler()
        {
            view.DataRunAdded += view_DataRunAdded;
            view.DataRunAddedExd += view_DataRunAddedExd;
            view.DataRunRemoved += view_DataRunRemoved;
            view.UnitSystemChanged += view_UnitSystemChanged;
            view.ViewSaved += view_ViewSaved;
            view.PrimaryRunChanged += view_PrimaryRunChanged;
        }

        private void unregisterViewEventHandler()
        {
            if (view != null)
            {
                view.DataRunAdded -= view_DataRunAdded;
                view.DataRunAddedExd -= view_DataRunAddedExd;
                view.DataRunRemoved -= view_DataRunRemoved;
                view.UnitSystemChanged -= view_UnitSystemChanged;
                view.ViewSaved -= view_ViewSaved;
                view.PrimaryRunChanged -= view_PrimaryRunChanged;
            }
        }

        private void loadViewObjects()
        {
            setChartProperties();
            loadSeries();
            plotPressureChart();
        }

        private void setChartProperties()
        {
            Plot plot = getPlot();

            // Intercept
            ShowIntercept = plot.ShowInterceptPoints;
            ShowInterceptDepth = plot.ShowInterceptDepth;

            BackColor = ConvertToChartColor(plot.ChartBackground);

            //Title
            Title.Visible = plot.ShowChartLabel;
            Title.Text = plot.ChartLabel ?? string.Empty;
            SetChartFontProperties(Title.Font, plot.ChartLabelFont);

            //Potential Gradient
            PotentialGradient.Unit = PotentialGradient.UnitPreference.GetUnit(view.UnitSystem);
            PotentialGradientDepthOffset.Unit = PotentialGradientDepthOffset.UnitPreference.GetUnit(view.UnitSystem);

            //Axes 
            //Need to set axis properties here since ChartLabel and Legend stored in offset
            setChartAxesProperties();
        }

        /// <summary>
        /// Set X and Y axis properties.
        /// </summary>
        private void setChartAxesProperties()
        {
            Plot plot = getPlot();
            setChartAxisProperties(XAxis, plot.XAxis);
            setChartAxisProperties(YAxis, plot.YAxis);

            if (potentialMode)
            {
                //XAxis.Title.Text = "Potential (" + YAxis.Unit + ")";
                if (normalize_TitleX.ToUpper().EndsWith(" (" + YAxis.Unit + ")"))
                    XAxis.Title.Text = normalize_TitleX;
                else
                    XAxis.Title.Text = normalize_TitleX + " (" + YAxis.Unit + ")";
                
            }
        }

        private void setChartAxisProperties(ChartAxis chartAxis, PlotAxis viewAxis)
        {
            double min;
            double max;

            PlotAxisX viewAxisX = viewAxis as PlotAxisX;

            chartAxis.Automatic = false;

            if (viewAxisX == null || !PotentialMode)
            {
                min = viewAxis.AxisMin.GetValue().GetValueOrDefault();
                max = viewAxis.AxisMax.GetValue().GetValueOrDefault();
            }
            else
            {
                min = viewAxisX.AxisMinNormalize.GetValue().GetValueOrDefault();
                max = viewAxisX.AxisMaxNormalize.GetValue().GetValueOrDefault();
            }

            if (min == 0 && (viewAxisX == null || !PotentialMode))
                min = viewAxis.DefaultMin.GetValue().GetValueOrDefault();
            if (max == 0 && (viewAxisX == null || !PotentialMode))
                max = viewAxis.DefaultMax.GetValue().GetValueOrDefault();

            chartAxis.Minimum = min;
            chartAxis.Maximum = max;

            if (viewAxis.Unit.GetValue() > 0)
            {
                if (viewAxisX == null || !PotentialMode)
                    chartAxis.Increment = viewAxis.Unit.GetValue().GetValueOrDefault();
                else
                    chartAxis.Increment = viewAxisX.UnitNormalize.GetValue().GetValueOrDefault();
            }

            chartAxis.MajorGridLinesColor = ConvertToChartColor(viewAxis.AxisColor);
            chartAxis.MajorGridLinesStyle = ConvertToChartLineStyle(viewAxis.AxisLineStyle);
            chartAxis.MinorGridLinesColor = ConvertToChartColor(viewAxis.MinorAxisColor);
            chartAxis.MinorGridLinesStyle = ConvertToChartLineStyle(viewAxis.MinorAxisLineStyle);

            //Only set the minor unit when the chart loading 
            if (viewAxis.MinorUnit.GetValue() > 0 && isLoading)
            {
                if (viewAxisX == null || !PotentialMode)
                {
                    //chartAxis.MinorTickCount = (int)(viewAxis.Unit.GetValue() / viewAxis.MinorUnit.GetValue());
                    chartAxis.MinorTickCount = (int) Math.Round((double) (viewAxis.Unit.GetValue()/viewAxis.MinorUnit.GetValue()));
                }
                else
                {
                    //chartAxis.MinorTickCount = (int)(viewAxisX.UnitNormalize.GetValue() / viewAxisX.MinorUnitNormalize.GetValue());
                    chartAxis.MinorTickCount = (int) Math.Round((double) (viewAxisX.UnitNormalize.GetValue()/viewAxisX.MinorUnitNormalize.GetValue()));
                }
            }

            chartAxis.Unit = viewAxis.Unit.Unit.UnitName.Trim();

            SetChartFontProperties(chartAxis.Title.Font, viewAxis.AxisFont);
        }

        /// <summary>
        /// Show chart objects to chart.
        /// </summary>
        private void loadTextsAndLines()
        {
            loadTexts();
            loadLines();
            loadHorizontalLines();
        }

        private void loadSeries()
        {
            Plot plot = getPlot();

            if (plot == null)
                return;
                for (int i = 0; i < plot.PlotsSeries.Count; i++)
                {
                    //If PressureChartSeries is null, that mean the plot series contain bad data so it should be removed from the plot
                    if(AddSeries((PlotSeries)plot.PlotsSeries[i]) == null)
                    {
                        plot.PlotsSeries.RemoveAt(i);
                    }
                }
        }

        //YFC 20140519
        private void getZones(ref IList<string> zones, ref RWeb6.BO.FormationPressure.GraphView.View view, IList pressureDataList)
        {
            bool zoneSame = true;
            string zonesName = "";

            foreach (DictionaryEntry pair in view.ZonesList)
            {
                zones.Add((string)pair.Key);
            }

            foreach (FormationPressureData fpd in pressureDataList)
            {
                if (fpd.Zones == null)
                    zonesName = "N/A";
                else
                    zonesName = fpd.Zones;

                if (!zones.Contains(zonesName))
                {
                    zones.Add(zonesName);
                    
                    Hashtable zonesList = new Hashtable();
                    foreach (DictionaryEntry pair in view.ZonesList)
                    {
                        zonesList.Add(pair.Key, pair.Value);
                    }

                    foreach (DictionaryEntry pair in zonesList)
                    {
                        if ((string)pair.Key != zonesName)
                            zoneSame = false;
                        else
                        {
                            zoneSame = true;
                            break;
                        }
                    }

                    if (zonesList.Count == 0)
                        view.ZonesList.Add(zonesName, view.UserCheckZone ? CheckState.Unchecked : CheckState.Checked);
                    else if (!zoneSame)
                        view.ZonesList.Add(zonesName, view.UserCheckZone ? CheckState.Unchecked : CheckState.Checked);

                }
            }

            ////Get zone removed
            //if (!wirelineSelected && first)
            //{
            //    IList<string> zoneRemove = new List<string>();
            //    foreach (string zone in zones)
            //    {
            //        bool zoneWirelineExist = false;
            //        string zoneName = "";

            //        foreach (WirelineRun wirelineRun in view.WirelineRuns)
            //        {
            //            //bool zoneExist = false;
            //            IList apressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, wirelineRun);
            //            foreach (FormationPressureData fpd in apressureDataList)
            //            {
            //                if (fpd.Zones == null || fpd.Zones == "")
            //                    zoneName = "N/A";
            //                else
            //                    zoneName = fpd.Zones;

            //                if (zone == zoneName)
            //                {
            //                    //zoneExist = true;
            //                    zoneWirelineExist = true;
            //                    break;
            //                }
            //            }

            //            if (!zoneWirelineExist)
            //                continue;
            //            else
            //                break;

            //        }

            //        if (!zoneWirelineExist)
            //            zoneRemove.Add(zone);
            //    }

            //    IList<string> zonesPindah = new List<string>();
            //    foreach (string zone in zones)
            //    {
            //        zonesPindah.Add(zone);
            //    }

            //    Hashtable zonesPindahHastable = new Hashtable();
            //    foreach (DictionaryEntry pair in pcv.PressureChart.View.ZonesList)
            //    {
            //        zonesPindahHastable.Add(pair.Key, pair.Value);
            //    }

            //    foreach (string zoneClear in zoneRemove)
            //    {
            //        foreach (string zone in zonesPindah)
            //        {
            //            if (zone == zoneClear)
            //                zones.Remove(zoneClear);
            //        }

            //        foreach (DictionaryEntry zone in zonesPindahHastable)
            //        {
            //            if ((string)zone.Key == zoneClear)
            //                pcv.PressureChart.View.ZonesList.Remove(zoneClear);
            //        }
            //    }

            //    first = false;
            //}
        }

        //YFC 20140519
        private void getPressureData(ref IList<string> zones, ref IList<Guid> wirelineIdList, RWeb6.BO.FormationPressure.GraphView.View view, WirelineRun run)
        {
            IList pressureDataList = new FormationPressureFacade().GetFormationPressureDataByWirelineRun(SessionKey, run);
            //YFC20260504 ==
            foreach (FormationPressureData pressureData in pressureDataList)
            {
                if (pressureData.WirelineRun.RunType == "LWD")
                {
                    WirelineFacade wirelineFacade = new WirelineFacade();
                    LWDRun lwdRun = wirelineFacade.GetLWDRunByID(SessionKey, pressureData.WirelineRun.ID);
                    pressureData.LWDRun = lwdRun;
                    pressureData.WirelineRun.LWDRun = lwdRun;
                }
            }

            getZones(ref zones, ref view, pressureDataList); 


            if (!wirelineIdList.Contains(run.ID))
            {
                wirelineIdList.Add(run.ID);

                bool ada = false;
                foreach (System.Collections.DictionaryEntry pair in view.PressureDataList)
                {
                    if ((Guid)pair.Key == run.ID)
                    {
                        ada = true;
                        break;
                    }
                }

                if (!ada)
                    view.PressureDataList.Add(run.ID, pressureDataList);

                
                PressureDataGrid.DataPressureGlobalList = view.PressureDataList;
            }
        }

        /// <summary>
        /// Plot all series contains in current view.
        /// </summary>
        private void plotPressureChart()
        {
            IList<string> zones = new List<string>();
            IList<Guid> wirelineIdList = new List<Guid>();
            //TODO: any chance that the "main run" is not in the dataruns collection???
            if (view.WirelineRun != null) //&& new FormationPressureFacade().HasReadPermission(SessionKey, view.WirelineRun))
            {
                Plotter.Plot(view.WirelineRun);
                getPressureData(ref zones, ref wirelineIdList, view, view.WirelineRun); //YFC 20140519
            }



            foreach (DataRun dr in view.DataRuns)
            {
                if (view.WirelineRun != null && dr.WirelineRun != null && dr.WirelineRun.ID == view.WirelineRun.ID)
                    continue;

                if (dr.WirelineRun != null)
                {
                    Plotter.Plot(dr.WirelineRun);
                    getPressureData(ref zones, ref wirelineIdList, view, dr.WirelineRun); //YFC 20140519
                }
            }

            

            // if the empty series is created during plotting, remove it
            Plotter.RemoveSeriesWithoutPoints();
        }

        /// <summary>
        /// Show text from current view to chart.
        /// </summary>
        private void loadTexts()
        {
            foreach (Text t in view.Texts)
                ChartTexts.Add(t);
        }

        /// <summary>
        /// Show gradient and trend lines from current view to chart.
        /// </summary>
        private void loadLines()
        {
            foreach (BO.FormationPressure.GraphView.Gradient gradient in view.Gradients)
                ChartLines.Add(gradient);
        }

        private void loadHorizontalLines()
        {
            foreach (Line line in view.Lines)
            {
                HorizontalLines.Add(line);
            }
        }

        /// <summary>
        /// Set attributes of XYChartFont from GraphView font.
        /// </summary>
        internal static void SetChartFontProperties(XYChartFont xyChartFont, BO.FormationPressure.GraphView.Font viewFont)
        {
            xyChartFont.FontName = viewFont.FontName;
            xyChartFont.FontSize = (int)viewFont.FontSize;
            xyChartFont.FontColor = ConvertToChartColor(viewFont.FontColor);
            xyChartFont.FontBold = viewFont.FontBold;
            xyChartFont.FontItalic = viewFont.FontItalic;
            xyChartFont.FontUnderline = viewFont.FontUnderline;
            xyChartFont.FontStrikethru = viewFont.FontStrikethru;
        }

        /// <summary>
        /// Set properties value for RWeb6.BO.FormationPressure.GraphView.Font object from XYChartFont object
        /// </summary>
        internal static void SetViewFontProperties(BO.FormationPressure.GraphView.Font viewFont, XYChartFont xyChartFont)
        {
            viewFont.FontName = xyChartFont.FontName;
            viewFont.FontSize = xyChartFont.FontSize;
            viewFont.FontColor = ConvertToViewColor(xyChartFont.FontColor);
            viewFont.FontBold = xyChartFont.FontBold;
            viewFont.FontItalic = xyChartFont.FontItalic;
            viewFont.FontUnderline = xyChartFont.FontUnderline;
            viewFont.FontStrikethru = xyChartFont.FontStrikethru;
        }

        #endregion

        #region Assign attributes from Chart objects to Pressure View objects

        private void setViewPlotProperties()
        {
            Plot plot = getPlot();
            plot.ChartBackground = ConvertToViewColor(BackColor);

            //Title
            plot.ChartLabel = Title.Text;
            plot.ShowChartLabel = Title.Visible;
            SetViewFontProperties(plot.ChartLabelFont, Title.Font);

            //Intercept
            plot.ShowInterceptDepth = ShowInterceptDepth;
            plot.ShowInterceptPoints = ShowIntercept;
            

            //Axes
            setViewAxesProperties();

            //Label
            chartLabel.SetPlotLabelProperties(plot);

            //Legend
            chartLegend.SetPlotLegendProperties(plot);

            //Zones
            chartZones .SetPlotZonesProperties(plot);
        }

        private void setViewAxesProperties()
        {
            Plot p = getPlot();

            setViewAxisProperties(p.XAxis, XAxis);
            setViewAxisProperties(p.YAxis, YAxis);
        }

        private void setViewAxisProperties(PlotAxis viewAxis, IVerticalAxis chartAxis)
        {
            viewAxis.AxisColor = ConvertToViewColor(chartAxis.MajorGridLinesColor);
            viewAxis.MinorAxisColor = ConvertToViewColor(chartAxis.MinorGridLinesColor);
            viewAxis.AxisLineStyle = ConvertToViewDashStyle(chartAxis.MajorGridLinesStyle);
            viewAxis.MinorAxisLineStyle = ConvertToViewDashStyle(chartAxis.MinorGridLinesStyle);

            PlotAxisX plotAxisX = viewAxis as PlotAxisX;

            if (!PotentialMode || plotAxisX == null)
            {
                viewAxis.AxisMin.SetValue(chartAxis.Minimum);
                viewAxis.AxisMax.SetValue(chartAxis.Maximum);
                viewAxis.Unit.SetValue(chartAxis.Increment);
                viewAxis.MinorUnit.SetValue(chartAxis.Increment/(chartAxis.MinorTickCount));
            }
            else
            {
                plotAxisX.AxisMinNormalize.SetValue(chartAxis.Minimum);
                plotAxisX.AxisMaxNormalize.SetValue(chartAxis.Maximum);
                plotAxisX.UnitNormalize.SetValue(chartAxis.Increment);
                plotAxisX.MinorUnitNormalize.SetValue(chartAxis.Increment/(chartAxis.MinorTickCount));
            }

            SetViewFontProperties(viewAxis.AxisFont, ((ChartAxis) chartAxis).Title.Font);
        }

        private void setViewAxisProperties(string propertyName, PlotAxis plotAxis, IVerticalAxis chartAxis)
        {
            PlotAxisX plotAxisX = plotAxis as PlotAxisX;

            if (!PotentialMode || plotAxisX == null)
            {
                switch (propertyName)
                {
                    case "Minimum":
                        plotAxis.AxisMin.SetValue(chartAxis.Minimum);
                        break;
                    case "Maximum":
                        plotAxis.AxisMax.SetValue(chartAxis.Maximum);
                        break;
                    case "Increment":
                        plotAxis.Unit.SetValue(chartAxis.Increment);
                        break;
                }
            }
            else
            {
                switch (propertyName)
                {
                    case "Minimum":
                        plotAxisX.AxisMinNormalize.SetValue(chartAxis.Minimum);
                        break;
                    case "Maximum":
                        plotAxisX.AxisMaxNormalize.SetValue(chartAxis.Maximum);
                        break;
                    case "Increment":
                        plotAxisX.UnitNormalize.SetValue(chartAxis.Increment);
                        break;
                }
            }
        }

/*        private static void setViewFontProperties(BO.FormationPressure.GraphView.Font viewFont, XYChartFont xyChartFont)
        {
            viewFont.FontBold = xyChartFont.FontBold;
            viewFont.FontColor = ConvertToViewColor(xyChartFont.FontColor);
            viewFont.FontItalic = xyChartFont.FontItalic;
            viewFont.FontName = xyChartFont.FontName;
            viewFont.FontSize = xyChartFont.FontSize;
            viewFont.FontStrikethru = xyChartFont.FontStrikethru;
            viewFont.FontUnderline = xyChartFont.FontUnderline;
        }*/

        #endregion

        #region Private Methods

        private Plot getPlot()
        {
            if (view == null || view.Plots.Count == 0)
            {
                

                return null;
            }
            return (Plot)view.Plots[0];
        }

        /// <summary>
        /// Set both axes scale nicely fit for all series.
        /// </summary>
        private void setChartAxesScale()
        {
            double minY, maxY, minX, maxX;

            // Get minimum and maximum for x and y
            if (!PotentialMode)
                getChartPointsMinMaxValue(Plotter.DefaultPlottingSeriesType, out minY, out minX, out maxY, out maxX);
            else
                getChartPointsMinMaxValue(potentialSeriesType, out minY, out minX, out maxY, out maxX);

            //no points, set to default scale
            if (maxX == 0 || maxY == 0)
            {
                XAxis.Minimum = getPlot().XAxis.DefaultMin.GetValue().GetValueOrDefault();
                XAxis.Maximum = getPlot().XAxis.DefaultMax.GetValue().GetValueOrDefault();
                XAxis.AdjustIncrement();

                YAxis.Minimum = getPlot().YAxis.DefaultMin.GetValue().GetValueOrDefault();
                YAxis.Maximum = getPlot().YAxis.DefaultMax.GetValue().GetValueOrDefault();
                YAxis.AdjustIncrement();
            }
            else
            {
                XAxis.AdjustMaxMin(maxX, minX);
                YAxis.AdjustMaxMin(maxY, minY);
            }
        }

        /// <summary>
        /// Set X axis scale base on PressureDepthSeriesType value. Use this method when swicthing to/from normalize mode
        /// </summary>
        private void setChartXAxisScale(PressureDepthSeriesType seriesType)
        {
            double minX, maxX, value;

            double? xAxisMin = new double?();
            double? xAxisMax = new double?();

            foreach (PressureChartSeries series in Series)
            {
                if ((seriesType & series.PressureDepthSeries.PlotType) == series.PressureDepthSeries.PlotType && series.Visible)
                {
                    for (int i = 0; i < series.Count; i++)
                    {
                        
                        //ARS-20120314
                        //original
                        //ARS-20120320
                        //X dan Y yang dipassing sudah termasuk shiftnya
                        value = PotentialMode ? CalculatePotential(series[i].Y, series[i].X) : CalculatePressure(series[i].Y, series[i].X);

                        if (xAxisMax == null)
                        {
                            xAxisMin = value; xAxisMax = xAxisMin;
                        }
                        else
                        {
                            if (xAxisMin > value) xAxisMin = value;
                            if (xAxisMax < value) xAxisMax = value;
                        }
                    }
                }
            }

            if (xAxisMax.HasValue)
            {
                minX = xAxisMin.Value; maxX = xAxisMax.Value;
                XAxis.AdjustMaxMin(maxX, minX);
            }
            else if (Series.Count > 0 && seriesType != Plotter.DefaultPlottingSeriesType)
                setChartXAxisScale(Plotter.DefaultPlottingSeriesType);
        }

        /// <summary>
        /// Get maximum and minimum point coordinate base on Series type
        /// </summary>
        private void getChartPointsMinMaxValue(PressureDepthSeriesType seriesType, out double minY, out double minX, out double maxY, out double maxX)
        {
            //Default value
            minX = MinXValue();
            minY = MinYValue();
            maxX = MaxXValue();
            maxY = MaxYValue();

            double? yAxisMin = new double?();
            double? yAxisMax = new double?();
            double? xAxisMin = new double?();
            double? xAxisMax = new double?();

            foreach (PressureChartSeries series in Series)
            {
                if ((seriesType & series.PressureDepthSeries.PlotType) == series.PressureDepthSeries.PlotType)
                {
                    if (xAxisMax == null)
                    {
                        yAxisMin = series.MinYValue();
                        yAxisMax = series.MaxYValue();
                        xAxisMin = series.MinXValue();
                        xAxisMax = series.MaxXValue();
                    }
                    else
                    {
                        if (xAxisMin > series.MinXValue()) xAxisMin = series.MinXValue();
                        if (yAxisMin > series.MinYValue()) yAxisMin = series.MinYValue();

                        if (xAxisMax < series.MaxXValue()) xAxisMax = series.MaxXValue();
                        if (yAxisMax < series.MaxYValue()) yAxisMax = series.MaxYValue();
                    }
                }
            }

            if (xAxisMax.HasValue)
            {
                minY = yAxisMin.Value;
                maxY = yAxisMax.Value;
                minX = xAxisMin.Value;
                maxX = xAxisMax.Value;
            }
        }

        /// <summary>
        /// calculate the pressure from the given x,y coordinates
        /// </summary>
        public double GetPressureFormCoordinate(double y, double x)
        {
            return PotentialMode ? CalculatePressure(y, x) : x;
        }

        /// <summary>
        /// calculate the x coordinate base on the pressure and depth
        /// </summary>
        /// <param name="depth"></param>
        /// <param name="pressure"></param>
        /// <returns></returns>
        public double GetCoordinateFromPressure(double depth, double pressure)
        {
            return PotentialMode ? CalculatePotential(depth, pressure) : pressure;
        }

        #endregion

        #region Static utility for R-WEB 6 graphing object

        /// <summary>
        /// Convert a color in BGR format to System.Drawing.Color.
        /// </summary>
        internal protected static Color ConvertToChartColor(int viewColor)
        {
            int r = viewColor & 255;
            int g = (viewColor >> 8) & 255;
            int b = (viewColor >> 16) & 255;
            return Color.FromArgb(r, g, b);
        }

        /// <summary>
        /// Convert a System.Drawing.Color to a BGR format.
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        internal protected static int ConvertToViewColor(Color c)
        {
            int vbRgb = c.B * 256 * 256 + c.G * 256 + c.R;
            return vbRgb;
        }

        internal protected static byte ConvertToViewDashStyle(System.Drawing.Drawing2D.DashStyle chartLineStyle)
        {
            switch (chartLineStyle)
            {
                case System.Drawing.Drawing2D.DashStyle.Dash:
                    return 1;
                case System.Drawing.Drawing2D.DashStyle.DashDot:
                    return 3;
                case System.Drawing.Drawing2D.DashStyle.DashDotDot:
                    return 4;
                case System.Drawing.Drawing2D.DashStyle.Dot:
                    return 2;
                case System.Drawing.Drawing2D.DashStyle.Solid:
                    return 0;
                default:
                    return 0;
            }
        }

        internal protected static System.Drawing.Drawing2D.DashStyle ConvertToChartLineStyle(byte viewLineStyle)
        {
            switch (viewLineStyle)
            {
                case 0:
                    return System.Drawing.Drawing2D.DashStyle.Solid;
                case 1:
                    return System.Drawing.Drawing2D.DashStyle.Dash;
                case 2:
                    return System.Drawing.Drawing2D.DashStyle.Dot;
                case 3:
                    return System.Drawing.Drawing2D.DashStyle.DashDot;
                case 4:
                    return System.Drawing.Drawing2D.DashStyle.DashDotDot;
                default:
                    return System.Drawing.Drawing2D.DashStyle.Solid;
            }
        }

        #endregion

        #region PressureChart event handler

        private void PressureChart_ChartControlRemoving(object sender, object control)
        {
            PressureChartText chartText = control as PressureChartText;
            if (chartText != null)
            { 
                Text objText = chartText.PressureViewObject as Text;
                if (objText != null)
                {
                    view.Texts.Remove(objText);
                    return;
                }
            }

            IPressureViewObject pressureView = control as IPressureViewObject;

            if (control is ChartLine && pressureView != null)
            {
                BOGradient objGradient = pressureView.PressureViewObject as BOGradient;
                if (objGradient != null)
                {
                    view.Gradients.Remove(objGradient);
                    return;
                }
            }

            if (control is PressureChartHorizontalLine)
            {
                PressureChartHorizontalLine objHorizontalLine = (PressureChartHorizontalLine)control;
                view.Lines.Remove(objHorizontalLine.BOHorizontalLine);
            }
        }

        private void PressureChart_Disposed(object sender, EventArgs e)
        {
            unregisterViewEventHandler();
        }

        #endregion

        #region Overridden ICustomTypeDescriptor members

        public override PropertyDescriptorCollection GetProperties()
        {

            PropertyDescriptorCollection pdc = base.GetProperties();
            Type t = GetType();
            if (!DesignMode)
            {
                pdc.Insert(1, new ChartObjectPropertyDescriptor(this, t.GetProperty("ChartLabel", typeof(PressureChartLabel)), "Label", "Appearance"));
                pdc.Insert(2, new ChartObjectPropertyDescriptor(this, t.GetProperty("ChartLegend", typeof(PressureChartLegend)), "Legend", "Appearance"));
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PotentialMode"), "Potential Mode", "Potential", new BooleanTypeConverter()));    //ARS-Task18

                //ARS-20111127
                string potentialGradientUnit = string.Format("{0}/{1}", XAxis.Unit, YAxis.Unit);
                pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PotentialGradient"), "Potential Gradient (" + potentialGradientUnit + ")", "Potential"));   //ARS-20111127
                //pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PotentialGradient"), "Potential Gradient", "Potential"));   //ARS-20111127

                //ARS-20120725 ex ARS-20120718
                //pdc.Add(new ChartObjectPropertyDescriptor(this, t.GetProperty("PotentialGradientDepthOffset"), "Elevation (" + YAxis.Unit + ")", "Potential"));
            }
            return pdc;
        }

        #endregion

        public override string ToString()
        {
            return "Pressure Chart";
        }

        
    }
}
