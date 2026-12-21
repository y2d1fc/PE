using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Principal;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Units;
using RWeb6.BO.Wireline;
using RWeb6.FW.Persistence;
using RWeb.FormationPressure.Interface;
using RWeb.Infrastructure.Module;
using System.Collections.Generic;
using System.Windows.Forms ;
using RWeb6.BO.LogData;

namespace RWeb6.BO.FormationPressure.GraphView
{
    /// <summary>
    /// Represents a pretest interpretation.
    /// </summary>
    [Serializable]
    public class View : BOBaseGuid,IView, IObjectDeletable
    {
        #region Constants for default

        private const string DefaultDescription = "New View";
        internal const string DefaultFontName = "Arial";

        #endregion

        #region This instance's state

        private UnitSystem unitSystem;
        private UnitSetter unitSetter;

        #endregion

        #region Fields

        private WirelineRun wirelineRun;
        private LWDRun lwdRun; //YFC 20260402 Add For LWD Run
        private IIdentity user;
        private string description;
        private bool definitive;
        private DateTime? created;
        private DateTime? modified;
        private byte seriesGroup;
        private string statusFilter;
        //private Guid rowguid;
        private IList dataRuns;
        //private IList viewCurve;
        private IList plots;
        private IList fonts;
        private IList lines;
        private IList gradients;
        private IList texts;
        private IList extendedAttributes;    //ARS-20120127

        private IList<ViewCurve> viewCurveList; //YFC-20260930
        private IList<Curve> logCurveList; //YFC-20260930

        //private IList<Guid> curveIdList;
        

        private string eventCurveFrom;

        
        private Hashtable zonesList;
        private Hashtable  pressureDataList;
        private bool showLegendZones;
        private bool selectedAll;
        private bool userCheckZone;

        private const string RUNTYPELWD = "LWD";
        private const string RUNTYPEWIRELINE = "WR";

        #endregion

        #region Constructor

        public View()
        {
            //don't clone the parent, and specified the fields that should not be cloned (assign the same reference)
            doNotCloneFields = new string[] { "lwdRun", "wirelineRun", "unitSetter", "user" };

            fonts = new ArrayList();
            lines = new ArrayList();
            gradients = new ArrayList();
            texts = new ArrayList();

            logCurveList = new List<Curve>(); //YFC-20260930
            viewCurveList = new List<ViewCurve>(); //YFC-20260930

            // Default settings
            unitSystem = UnitSystem.INTERNAL;
            unitSetter = new UnitSetter(unitSystem);
            created = DateTime.Now;
            modified = DateTime.Now;
            dataRuns = new ArrayList();
            //viewCurve = new ArrayList();
            description = DefaultDescription;

            // Plot collection should contain at least one plot
            plots = new ArrayList();
            Plot p = new Plot();
            unitSetter.SetUnits(p);
            p.View = this;
            plots.Add(p); // contains one plot by default

            //ARS-20120127
            extendedAttributes = new ArrayList();
            ViewAttribute v = new ViewAttribute(this);
            extendedAttributes.Add(v);
            //end of ARS-20120127

            zonesList = new Hashtable(); //YFC 20140414
            pressureDataList = new Hashtable(); //YFC 20140414
            showLegendZones = true; //YFC 20140414
            selectedAll = true; //YFC 20140414
            userCheckZone = false; //YFC 20140419

            
        }

        #endregion

        #region Properties

        [Browsable(true), DisplayName("Run"), ReadOnly(true), Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.Views)]
        public WirelineRun WirelineRun
        {
            get { return wirelineRun; }
            set
            {
                wirelineRun = value;
                OnPropertyChanged("WirelineRun");
            }
        }

        //YFC 20260402 Add Property for LWDRun
        [Browsable(true), DisplayName("LWDRun"), ReadOnly(true), Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.Views)]
        public LWDRun LWDRun
        {
            get { return lwdRun; }
            set
            {
                lwdRun = value;
                OnPropertyChanged("LWDRun");
            }
        }


        [Browsable(true), DisplayName("Author"), ReadOnly(true)]
        public IIdentity User
        {
            get { return user; }
            set { user = value; }
        }

        [Browsable(true), DisplayName("Name"), ReadOnly(true)]
        public string Description
        {
            get { return description; }
            set
            {
                if (description == value)
                {
                    return;
                }
                description = StringTruncate(value, 50);
                OnPropertyChanged("Name");
            }
        }

        [Browsable(true), DisplayName("Definitive"), ReadOnly(false)]
        public bool Definitive
        {
            get { return definitive; }
            set
            {
                if (definitive == value)
                {
                    return;
                }
                definitive = value;
                OnPropertyChanged("Definitive");
            }
        }

        [DisplayName("EventCurveFrom"), Browsable(false)]
        public string EventCurveFrom
        {
            get { return eventCurveFrom; }
            set { eventCurveFrom = value; }
        }

        [Browsable(true), DisplayName("Created"), ReadOnly(true)]
        public DateTime? Created
        {
            get { return created; }
            set { created = value; }
        }

        [Browsable(true), DisplayName("Modified"), ReadOnly(true)]
        public DateTime? Modified
        {
            get { return modified; }
            set { modified = value; }
        }


        //[Description("Project"), ReadOnly(true)]
        //public string Project
        //{
        //    get 
        //    {
        //        if (wirelineRun.RunType == "LWD")
        //            return wirelineRun.LWDRun.SideTrack.Well.Project.ProjectName; 
        //        else
        //            return wirelineRun.WirelineSuite.SideTrack.Well.Project.ProjectName; 
        //    }
        //}

        [Browsable(false)]
        public byte SeriesGroup
        {
            get { return seriesGroup; }
            set { seriesGroup = value; }
        }

        [Browsable(false)]
        public string StatusFilter
        {
            get { return statusFilter; }
            set { statusFilter = value; }
        }

        //ARS-20120127
        [Browsable(false)]
        public IList ExtendedAttributes
        {
            get { return extendedAttributes; }
            set { extendedAttributes = value; }
        }
        //end of ARS-20120127

        ////YFC-20260924 == Add For Save CurveIdList Saat Save Format Chart
        //[Browsable(false)]
        //public IList<Guid> CurveIdList
        //{
        //    get { return curveIdList; }
        //    set { curveIdList = value; }
        //}


        [Browsable(false)]
        public IList<ViewCurve> ViewCurveList
        {
            get { return viewCurveList; }
            set { viewCurveList = value; }


        }

        [Browsable(false)]
        public IList<Curve> LogCurveList
        {
            get { return logCurveList; }
            set { logCurveList = value; }


        }
        //YFC-20260924

        

        [Browsable(false), Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.PressureViews)]
        public IList DataRuns
        {
            get
            {
                return dataRuns;
            }
            set
            {
                dataRuns = value;
            }
        }

        //[Browsable(false), Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.ViewCurve)]
        //public IList ViewCurve
        //{
        //    get
        //    {
        //        return viewCurve;
        //    }
        //    set
        //    {
        //        viewCurve = value;
        //        //OnPropertyChanged("ViewCurve");
        //    }
        //}

        //[Browsable(false), Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.ViewCurve)]
        //public IList ViewCurve
        //{
        //    get
        //    {
        //        return viewCurve;
        //    }
        //    set
        //    {
        //        viewCurve = value;
        //    }
        //}

        [Browsable(false)]
        public IList Plots
        {
            get
            {
                return plots;
            }
            set { plots = value; }
        }

        //[Browsable(false)]
        //public IList Fonts
        //{
        //    get { return fonts; }
        //    set { fonts = value; }
        //}

        [Browsable(false)]
        public IList Lines
        {
            get { return lines; }
            set { lines = value; }
        }

        [Browsable(false)]
        public IList Gradients
        {
            get { return gradients; }
            set { gradients = value; }
        }

        [Browsable(false)]
        public IList Texts
        {
            get { return texts; }
            set { texts = value; }
        }

        //public Guid RowGuid
        //{
        //    get { return rowguid; }
        //    set { rowguid = value; }
        //}

        [Browsable(false)]
        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
        }

        [Browsable(false)]
        public IList WirelineRuns
        {
            get
            {
                IList runs = new ArrayList();
                if (wirelineRun != null)
                {
                    runs.Add(wirelineRun);
                }
                if (dataRuns != null)
                {
                    foreach (DataRun dr in dataRuns)
                    {
                        if (wirelineRun != null)
                        {
                            if (dr.WirelineRun.ID != wirelineRun.ID) // Avoid duplicate run
                            {
                                runs.Add(dr.WirelineRun);
                            }
                        }
                        else
                        {
                            runs.Add(dr.WirelineRun);
                        }
                    }
                }
                return runs;
            }
        }

        [Browsable(true), DisplayName("Suite"), ReadOnly(true)]
        public string WirelineSuite
        {
            get 
            {
                if (wirelineRun.RunType == "LWD")
                    return string.Empty; 
                else
                    return wirelineRun.WirelineSuite.Suite; 
            }
        }

        [Browsable(true), DisplayName("Well"), ReadOnly(true)]
        public string Well
        {
            get 
            { 
                //YFC 20260430 
                if (wirelineRun.RunType == "LWD")
                {
                    if (wirelineRun.LWDRun == null)
                    {
                        string _sessionKey = Guid.NewGuid().ToString();
                        WirelineFacade wellFacade = new WirelineFacade();
                        LWDRun lwdRun = wellFacade.GetLWDRunByID(_sessionKey, wirelineRun.ID);
                        wirelineRun.LWDRun = lwdRun;
                    }
                    return wirelineRun.LWDRun.SideTrack.Well.WellName;  
                }
                else
                    return wirelineRun.WirelineSuite.SideTrack.Well.WellName; 
            }
        }

        [Browsable(true), Description("Project"), ReadOnly(true)]
        public string Project
        {
            get 
            {
                //YFC 20260430 
                if (wirelineRun.RunType == "LWD")
                {
                    if (wirelineRun.LWDRun == null)
                    {
                        WirelineFacade wellFacade = new WirelineFacade();
                        string _sessionKey = Guid.NewGuid().ToString();
                        LWDRun lwdRun = wellFacade.GetLWDRunByID(_sessionKey, wirelineRun.ID);
                        wirelineRun.LWDRun = lwdRun; 
                    }
                    return wirelineRun.LWDRun.SideTrack.Well.Project.ProjectName; 
                }
                else
                    return wirelineRun.WirelineSuite.SideTrack.Well.Project.ProjectName; 
            }
        }

        private Guid uniqueViewID = Guid.NewGuid();

        [Browsable(false)]
        public Guid UniqueViewID
        {
            get { return uniqueViewID; }
        }

        [Browsable(false)]
       public Guid wellID
      {
        get
        {
            if (wirelineRun.RunType == "LWD")
                return ((BOBaseGuid)lwdRun .SideTrack.Well).ID;
            else
                return ((BOBaseGuid)wirelineRun.WirelineSuite.SideTrack.Well).ID;
        }
      }

        [Browsable(false), Description("Default Unit System for the View, this value depend on the Default Unit System in the parent Project")]
        public UnitSystem DefaultUnitSystem
        {
            get
            {
                //YFC 20260430 
                if (wirelineRun != null)
                {
                    if (wirelineRun.RunType == "LWD")
                        return wirelineRun.LWDRun.SideTrack.Well.Project.DefaultUnitSystem;
                    else
                        return wirelineRun.WirelineSuite.SideTrack.Well.Project.DefaultUnitSystem;
                }
                else
                    return null;

                //return (wirelineRun != null)? wirelineRun.WirelineSuite.SideTrack.Well.Project.DefaultUnitSystem : null;
            }
        }

        //YFC 20140414
        [Browsable(false)]
        public Hashtable ZonesList
        {
            get { return zonesList ; }
            set { zonesList = value; }
        }

        //YFC 20140414
        [Browsable(false)]
        public Hashtable  PressureDataList
        {
            get { return pressureDataList ; }
            set { pressureDataList  = value; }
        }

        //YFC 20140414
        [Browsable(false)]
        public bool ShowLegendZones
        {
            get { return showLegendZones ; }
            set { showLegendZones = value; }
        }

        //YFC 20140414
        [Browsable(false)]
        public bool SelectedAll
        {
            get { return selectedAll ; }
            set { selectedAll = value; }
        }

        //YFC 20140414
        [Browsable(false)]
        public bool UserCheckZone
        {
            get { return userCheckZone; }
            set { userCheckZone = value; }
        }
        

        #endregion

        #region Add/Remove Data Run

        //YFC 20140414 
        //Add Method AddDataRun with Pressure Data in Passing
        public DataRun AddDataRun(WirelineRun wirelineRun, IList listFpd)
        {
            if (isDataRunExist(wirelineRun))
            {
                return null;
            }

            DataRun dr = addDataRun(wirelineRun);
            setDefaultWirelineRun();
            DataRun[] dataRuns = new DataRun[1];
            dataRuns[0] = dr;
            OnDataRunAdded(dataRuns, listFpd); //, RUNTYPEWIRELINE);
            return dr;
        }

        //YFC 20260408 == Add Data Run for LWD
        public DataRun AddDataRun(LWDRun lwdRun, IList listFpd)
        {
            if (isDataRunExist(lwdRun))
            {
                return null;
            }

            DataRun dr = addDataRun(lwdRun);
            setDefaultLWDRun();
            DataRun[] dataRuns = new DataRun[1];
            dataRuns[0] = dr;
            OnDataRunAdded(dataRuns, listFpd); //, RUNTYPELWD);
            return dr;
        }

        public DataRun AddDataRun(WirelineRun wirelineRun)
        {
            if (isDataRunExist(wirelineRun))
            {
                return null;
            }

            DataRun dr = addDataRun(wirelineRun);
            setDefaultWirelineRun();
            DataRun[] dataRuns = new DataRun[1];
            dataRuns[0] = dr;
            OnDataRunAdded(dataRuns);
            return dr;
        }

        public DataRun[] AddDataRun(WirelineRun[] wirelineRuns)
        {
            DataRun[] dataRuns = new DataRun[wirelineRuns.Length];

            for (int i = 0; i < wirelineRuns.Length; i++)
            {
                dataRuns[i] = addDataRun(wirelineRuns[i]);
                //adjustAxis(dataRuns[i]);
            }
            setDefaultWirelineRun();
            OnDataRunAdded(dataRuns);
            return dataRuns;
        }

        private DataRun addDataRun(WirelineRun wirelineRun)
        {
            DataRun dr = new DataRun();
            dr.WirelineRun = wirelineRun;
            dr.View = this;
            dataRuns.Add(dr);
            return dr;
        }

        //YFC 20260408 == Add Data Run for LWD
        private DataRun addDataRun(LWDRun lwdRun)
        {
            DataRun dr = new DataRun();
            dr.LWDRun = lwdRun;
            dr.View = this;
            dataRuns.Add(dr);
            return dr;
        }

        public void RemoveDataRun(WirelineRun wirelineRun)
        {
            DataRun dr = removeDataRun(wirelineRun);
            setDefaultWirelineRun();

            if (dr != null)
            {
                DataRun[] dataRuns = new DataRun[1];
                dataRuns[0] = dr;
                OnDataRunRemoved(dataRuns);
            }
        }

        public void RemoveDataRun(WirelineRun[] wirelineRuns)
        {
            bool found = false;
            IList dataRunsList = new ArrayList();

            foreach (WirelineRun wr in wirelineRuns)
            {
                DataRun dr = removeDataRun(wr);
                if (dr != null)
                {
                    dataRunsList.Add(dr);
                    found = true;
                }
            }
            if (found)
            {
                setDefaultWirelineRun();
                DataRun[] dataRuns = new DataRun[dataRunsList.Count];
                for (int i = 0; i < dataRuns.Length; i++)
                {
                    dataRuns[i] = (DataRun)dataRunsList[i];
                }
                OnDataRunRemoved(dataRuns);
            }
        }

        private void setDefaultWirelineRun()
        {
            if (wirelineRun == null && dataRuns.Count > 0)
            {
                wirelineRun = ((DataRun)dataRuns[0]).WirelineRun;
            }
        }

        //YFC 20260408 == Add Data Run for LWD
        private void setDefaultLWDRun()
        {
            if (lwdRun == null && dataRuns.Count > 0)
            {
                lwdRun = ((DataRun)dataRuns[0]).LWDRun;
            }
        }

        private DataRun removeDataRun(WirelineRun wirelineRun)
        {
            if (this.wirelineRun == wirelineRun)
            {
                this.wirelineRun = null;
            }

            for (int i = dataRuns.Count - 1; i >= 0; i--)
            {
                if (((DataRun)dataRuns[i]).WirelineRun.ID == wirelineRun.ID)
                {
                    DataRun dr = (DataRun)dataRuns[i];
                    dataRuns.RemoveAt(i);
                    return dr;
                }
            }
            return null;
        }

        #endregion

        #region Unit setter utility

        public void SetUnitSystem(UnitSystem unitSystem)
        {
            bool fireEvent = false;
            UnitSystem old = null;

            if (this.unitSystem != null)
            {
                if (!this.unitSystem.Equals(unitSystem))
                {
                    fireEvent = true;
                    old = this.unitSystem;
                    if (UnitSystemChanging != null)
                        UnitSystemChanging(old, unitSystem);
                }
            }

            this.unitSystem = unitSystem;
            unitSetter = new UnitSetter(unitSystem);
            unitSetter.SetUnits(this);

            //YFC 20140324 Setting Unit Untuk semuat object di view


            // Set unit for objects inside this view            
            setUnitForPlots(unitSetter);
            setUnitForWirelineRun(unitSetter, wirelineRun);
            setUnitForDataRuns(unitSetter);
            setUnitForTexts(unitSetter);
            setUnitForLines(unitSetter);
            setUnitForGradients(unitSetter);



            if (fireEvent)
            {
                OnUnitSystemChanged(old, this.unitSystem);
            }
        }

        /// <summary>
        /// Set unit for plot and it's axes.
        /// </summary>
        /// <param name="us"></param>
        private void setUnitForPlots(UnitSetter us)
        {
            if (Plots.Count == 0)
            {
                Plot plot = new Plot();
                plot.View = this;
                Plots.Add(plot);
            }

            foreach (Plot p in plots)
            {
                us.SetUnits(p);

                if (p.PlotsSeries != null)
                {
                    foreach (PlotSeries ps in p.PlotsSeries)
                        us.SetUnits(ps);
                }


                //UnitPreference up = UnitFactory.CreateUnitPreference(sessionKey, typeof(FormationPressureData).GetProperty("PretestTVDSS"));
                //Load UnitPreference from Cache
                UnitPreference up = UnitSetter.GetUnitPreference(typeof (FormationPressureData).GetProperty("PretestTVDSS"));

                Unit yUnit = up.GetUnit(unitSystem);
                p.YAxis.SetUnit(yUnit);

                p.XAxis.SetNormalizeUnit(yUnit);

                //load UnitPreference from Cache
                up = UnitSetter.GetUnitPreference(typeof (FormationPressureData).GetProperty("FsipPsia"));
                //up = UnitFactory.CreateUnitPreference(sessionKey, typeof(FormationPressureData).GetProperty("FsipPsia"));

                Unit xUnit = up.GetUnit(unitSystem);
                p.XAxis.SetUnit(xUnit);
            }
        }

        private void setUnitForTexts(UnitSetter us)
        {
            foreach (Text t in Texts)
            {
                us.SetUnits(t);
            }
        }

        private void setUnitForLines(UnitSetter us)
        {
            foreach (Line l in Lines)
            {
                us.SetUnits(l);
            }
        }

        private void setUnitForGradients(UnitSetter us)
        {
            foreach (Gradient g in Gradients)
            {
                us.SetUnits(g);
                foreach (GradientPoint gp in g.GradientPoints)
                {
                    us.SetUnits(gp);
                }
            }
        }

        private void setUnitForDataRuns(UnitSetter us)
        {
            foreach (DataRun dr in DataRuns)
            {
                setUnitForWirelineRun(us, dr.WirelineRun);
            }
        }

        private void setUnitForWirelineRun(UnitSetter us, WirelineRun wr)
        {
            if (wr == null)
            {
                return;
            }

            us.SetUnits(wr);
        }

        //private void setUnit(PlotAxisX axis)
        //{
        //    double range = axis.AxisMax.GetValue() - axis.AxisMin.GetValue();
        //    axis.Unit.SetValue(range / 5, axis.Unit.Unit);
        //    axis.MinorUnit.SetValue(axis.Unit.GetValue() / 4, axis.MinorUnit.Unit);
        //}
/*
        private void setUnit(PlotAxisX axis)
        {
            // See PloxAxisX ctor for DefaultMin & DefaultMax values. If not set an exception will be thrown.
            double? range = axis.AxisMax.GetValue() - axis.AxisMin.GetValue();
            if (range.HasValue)
            {
                axis.Unit.SetValue(range / 5, axis.Unit.Unit);
                axis.MinorUnit.SetValue(axis.Unit.GetValue() / 4, axis.MinorUnit.Unit);
            }
            else
            {
                throw new RWeb6Exception("X-axis min & max values are not set. Cannot save null values to database.");
            }
        }
*/

        //private void setUnit(PlotAxisY axis)
        //{         
        //    double range = axis.AxisMax.GetValue() - axis.AxisMin.GetValue();            
        //    axis.Unit.SetValue(range / 5, axis.Unit.Unit);
        //    axis.MinorUnit.SetValue(axis.Unit.GetValue() / 4, axis.MinorUnit.Unit);
        //}
/*
        private void setUnit(PlotAxisY axis)
        {
            // See PloxAxisY ctor for DefaultMin & DefaultMax values. If not set an exception will be thrown.
            double? range = axis.AxisMax.GetValue() - axis.AxisMin.GetValue();
            if (range.HasValue)
            {
                axis.Unit.SetValue(range / 5, axis.Unit.Unit);
                axis.MinorUnit.SetValue(axis.Unit.GetValue() / 4, axis.MinorUnit.Unit);
            }
            else
            {
                throw new RWeb6Exception("Y-axis min & max values are not set. Cannot save null values to database.");
            }
        }
*/

        #endregion

        #region Public methods for Text, Line, etc.

        public Text AddText()
        {
            Text t = new Text();
            unitSetter.SetUnits(t);
            t.View = this;
            texts.Add(t);
            return t;
        }

        /// <summary>
        /// Get a pressure view text object by passing its Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Text GetText(Guid id)
        {
            foreach (Text t in texts)
            {
                if (t.ID == id)
                {
                    return t;
                }
            }
            return null;
        }

        public Line AddLine()
        {
            Line l = new Line();
            unitSetter.SetUnits(l);
            l.View = this;
            lines.Add(l);
            return l;
        }

        public Gradient AddGradient()
        {
            Gradient g = new Gradient();
            unitSetter.SetUnits(g);
            g.View = this;
            gradients.Add(g);
            return g;
        }

        public Gradient GetGradient(Guid id)
        {
            foreach (Gradient g in gradients)
            {
                if (g.ID == id)
                {
                    return g;
                }
            }
            return null;
        }

        public PlotSeries AddPlotSeries()
        {
            Plot p = (Plot)plots[0];
            PlotSeries ps = p.AddPlotSeries();
            unitSetter.SetUnits(ps);
            return ps;
        }

        public PlotSeries GetPlotSeries(string seriesId)
        {
            foreach (Plot p in plots)
            {
                foreach (PlotSeries ps in p.PlotsSeries)
                {
                    if (ps.SeriesID == seriesId)
                    {
                        return ps;
                    }
                }
            }
            return null;
        }

        public Font CreateFont()
        {
            Font f = new Font();
            f.View = this;
            fonts.Add(f);
            return f;
        }


        //ARS-20120127
        public ViewAttribute AddExtendedAttribute()
        {
            if (this.extendedAttributes.Count > 0)
                return (ViewAttribute)this.extendedAttributes[0];
            else
            {
                ViewAttribute v = new ViewAttribute(this);
                this.extendedAttributes.Add(v);
                return v;
            }
        }

        public ViewAttribute GetExtendedAttribute()
        {
            return this.AddExtendedAttribute();
        }

        #endregion

        #region Events fires by this object

        public delegate void DataRunChangedEventHandler(DataRun[] dataRuns);
        public event DataRunChangedEventHandler DataRunAdded;

        //YFC add Event with passing fpd
        public delegate void DataRunExdChangedEventHandler(DataRun[] dataRuns, IList listFpd); //, string typeRun);
        public event DataRunExdChangedEventHandler DataRunAddedExd;

        public event DataRunChangedEventHandler DataRunRemoved;
        public delegate void AxisChangedEventHandler();
        public event AxisChangedEventHandler AxisChanged;
        public delegate void UnitSystemChangedEventHandler(UnitSystem oldUnitSystem, UnitSystem newUnitSystem);
        public event UnitSystemChangedEventHandler UnitSystemChanged;
        public event UnitSystemChangedEventHandler UnitSystemChanging;

        public delegate void PrimaryRunChangedEventHandler();
        public event PrimaryRunChangedEventHandler PrimaryRunChanged;

        /// <summary>
        /// Occurs when view object saved to the database
        /// </summary>
        public event EventHandler ViewSaved;

        /// <summary>
        /// Raise ViewSaved event, when view saved to the database 
        /// </summary>
        internal void NotifyViewSaved()
        {
            if (ViewSaved != null)
                ViewSaved(this, new EventArgs());
        }

        //YFC 20140414
        //Add With Passing ListFpd
        protected void OnDataRunAdded(DataRun[] dataRuns, IList listFpd) //, string typeRun)
        {
            if (DataRunAddedExd != null)
            {
                DataRunAddedExd(dataRuns, listFpd); //, typeRun);
            }
        }

        protected void OnDataRunAdded(DataRun[] dataRuns)
        {
            if (DataRunAdded != null)
            {
                DataRunAdded(dataRuns);
            }
        }

        protected void OnDataRunRemoved(DataRun[] dataRuns)
        {
            if (DataRunRemoved != null)
            {
                DataRunRemoved(dataRuns);
            }
        }

        protected void OnAxisChanged()
        {
            if (AxisChanged != null)
            {
                AxisChanged();
            }
        }

        protected void OnUnitSystemChanged(UnitSystem oldUnitSystem, UnitSystem newUnitSystem)
        {
            if (UnitSystemChanged != null)
            {
                UnitSystemChanged(oldUnitSystem, unitSystem);
            }
        }

        protected void OnPrimaryRunChanged()
        {
            if (PrimaryRunChanged != null)
                PrimaryRunChanged();
        }

        public void ChangePrimaryRun()
        {
            OnPrimaryRunChanged();
        }

        #endregion

        #region Private Utilities

        private bool isDataRunExist(WirelineRun wirelineRun)
        {
            foreach (DataRun dr in dataRuns)
            {
                if (dr.WirelineRun.ID == wirelineRun.ID)
                {
                    return true;
                }
            }
            return false;
        }

        //YFC 20260408 == Add Data Run for LWD
        private bool isDataRunExist(LWDRun lwdRun)
        {
            foreach (DataRun dr in dataRuns)
            {
                if (dr.LWDRun.ID == lwdRun.ID)
                {
                    return true;
                }
            }
            return false;
        }

        #endregion

        #region ICustomTypeDescriptor override

        public override PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {
            return GetProperties();
        }

        public override PropertyDescriptorCollection GetProperties()
        {
            PropertyDescriptorCollection pdc = new PropertyDescriptorCollection(null);
            Type t = GetType();
            pdc.Add(new BOPropertyDescriptor(this, t.GetProperty("Description"), "Description", "Appearance"));
            pdc.Add(new BOPropertyDescriptor(this, t.GetProperty("User"), "Owner", "Appearance"));
            pdc.Add(new BOPropertyDescriptor(this, t.GetProperty("Definitive"), "Definitive", "Appearance"));
            pdc.Add(new BOPropertyDescriptor(this, t.GetProperty("Created"), "Created Date", "Appearance"));
            pdc.Add(new BOPropertyDescriptor(this, t.GetProperty("Modified"), "Modified Date", "Appearance"));

            return pdc;
        }

        #endregion

        #region Override methods

        public override string ToString()
        {
            return description;
        }

        #endregion

        #region IColoneable override

        public override object Clone()
        {
            View v = (View)base.Clone();

            v.uniqueViewID = Guid.NewGuid();

            foreach (Text t in v.Texts)
                t.View = v;

            foreach (Line l in v.Lines)
                l.View = v;

            foreach (Gradient g in v.Gradients)
                g.View = v;

            //v.Fonts = new ArrayList();
            foreach (Plot plot in v.Plots)
            {
                plot.View = v;

                plot.ChartLabelFont.View = v;
                //v.Fonts.Add(plot.ChartLabelFont);
                plot.LabelSubTitleFont.View = v;
                //v.Fonts.Add(plot.LabelSubTitleFont);
                plot.LabelTextFont.View = v;
                //v.Fonts.Add(plot.LabelTextFont);
                plot.LabelTitleFont.View = v;
                //v.Fonts.Add(plot.LabelTitleFont);
                plot.LegendFont.View = v;
                //v.Fonts.Add(plot.LegendFont);

                if (plot.XAxis.AxisFont != null)
                {
                    plot.XAxis.AxisFont.View = v;
                    //v.Fonts.Add(plot.XAxis.AxisFont);
                }

                if (plot.YAxis.AxisFont != null)
                {
                    plot.YAxis.AxisFont.View = v;
                    //v.Fonts.Add(plot.YAxis.AxisFont);
                }

                foreach (PlotSeries ps in plot.PlotsSeries)
                {
                    ps.DataLabelFont.View = v;
                    //v.Fonts.Add(ps.DataLabelFont);
                }
            }

            foreach (DataRun dr in v.DataRuns)
                dr.View = v;

            return v;
        }

        #endregion

        #region IObjectDeletable Members

        public bool CanBeDeleted()
        {
          return true;
          //foreach (Plot plot in plots)
          //{
          //  foreach (PlotSeries plotSeries in plot.PlotsSeries)
          //  {
          //    string seriesID = plotSeries.SeriesID;

          //    if (string.IsNullOrEmpty(seriesID))
          //    {
          //      continue;
          //    }

          //    if (wirelineRun.ID.ToString() != plotSeries.SeriesID.Substring(1, plotSeries.SeriesID.Length - 1))
          //    {

          //    }
          //  }
          //}
        }

        public void CascadeDelete(string sessionKey)
        {
          //do nothing?
        }

        #endregion

        #region View ExtendedAttribute
        //ARS-20120127
        [Browsable(false)]
        public bool IsMobilityVisible
        {
            get { return ((ViewAttribute)this.extendedAttributes[0]).IsMobilityVisible; }
            set { ((ViewAttribute)this.extendedAttributes[0]).IsMobilityVisible = value; }
        }
        [Browsable(false)]
        public bool IsNormalized
        {
            get { return ((ViewAttribute)this.extendedAttributes[0]).IsNormalized; }
            set { ((ViewAttribute)this.extendedAttributes[0]).IsNormalized = value; }
        }
        [Browsable(false)]
        public double NormalGradient
        {
            get { return ((ViewAttribute)this.extendedAttributes[0]).NormalGradient; }
            set { ((ViewAttribute)this.extendedAttributes[0]).NormalGradient = value; }
        }

        #endregion

    }
}
