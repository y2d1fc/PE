using System;
using System.Collections;
using System.ComponentModel;
using RWeb6.FW.Units;
using RWeb6.BO.Geology;
using RWeb6.BO.Wireline;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb.FormationPressure.Interface;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.FormationPressure
{
    [UnitPreferenceConfigurable]
    public class FormationWirelinePressureData : BOBaseGuid, IFormationPressureData, IObjectDeletable
    {
        #region Private members

        private FormationTop formationTop;
        private WirelineRunForImport wirelineRun;
        private int? pretestNumber;
        private int? programmedNumber;
        private string miniPretestNumber;
        private QtyMDepth pretestMD;
        private QtyMDepth programmedMD;
        private QtyTVDepth pretestTVDSS;
        private QtyTVDepth programmedTVDSS;
        private DateTime? setTime;
        private QtyPressure hydrostaticBeforePsia;
        private QtyPressure hydrostaticBeforePsig;
        private DateTime? startDDTime;
        private QtyVolume drawDownVolume;
        private QtyPressure ifpPsia;
        private DateTime? timeFillUp;
        private QtyPressure ffpPsia;
        private QtyPressure isipPsia;
        private DateTime? startShutInTime;
        private QtyPressure fsipPsia;
        private DateTime? endShutInTime;
        private QtyTemperature gaugeTemperature;
        private QtyPressure hydrostaticAfterPsia;
        private QtyPressure hydrostaticAfterPsig;
        private QtyMobility mobility;
        private string comments;
        private bool sampleTaken;
        private bool gasPoint;
        private int gasSeries;
        private string gasSeriesName;
        private bool oilPoint;
        private int oilSeries;
        private string oilSeriesName;
        private bool waterPoint;
        private int waterSeries;
        private string waterSeriesName;
        private bool outlierPoint;
        private int outlierSeries;
        private string outlierSeriesName;
        private DateTime? startPumpoutTime;
        private DateTime? endPumpoutTime;
        private QtyPressure minimumPressurePsia;
        private QtyVolume volumePumped;
        private QtyResistivity resistivityInitial;
        private QtyResistivity resistivityEnd;
        private bool variableThrottle;
        private double? throttleSetting;
        private DateTime? openToChamberTime;
        private DateTime? sealChamberTime;
        private QtyPressureGradient oilGradient;
        private int oilGradientSeries;
        private QtyPressureGradient gasGradient;
        private int gasGradientSeries;
        private QtyPressureGradient waterGradient;
        private int waterGradientSeries;
        private QtyPressureGradient hydroGradient;
        private string pretestResult;
        private string ofaColour;
        private string ofaFluidType;

        private QtyMassPerVolume emwFsip;
        private QtyMassPerVolume emwHydrostaticAfterPsia;
        private QtyMassPerVolume emwHydrostaticAfterPsig;
        private QtyMassPerVolume emwHydrostaticBeforePsia;
        private QtyMassPerVolume emwHydrostaticBeforePsig;

        private string zones;

        private IList samples;

        #endregion

        #region Constructor

        public FormationWirelinePressureData()
        {
            pretestMD = new QtyMDepth();
            programmedMD = new QtyMDepth();
            pretestTVDSS = new QtyTVDepth();
            programmedTVDSS = new QtyTVDepth();
            hydrostaticBeforePsia = new QtyPressure();
            hydrostaticBeforePsig = new QtyPressure();
            drawDownVolume = new QtyVolume();
            ifpPsia = new QtyPressure();
            ffpPsia = new QtyPressure();
            isipPsia = new QtyPressure();
            fsipPsia = new QtyPressure();
            gaugeTemperature = new QtyTemperature();
            hydrostaticAfterPsia = new QtyPressure();
            hydrostaticAfterPsig = new QtyPressure();
            mobility = new QtyMobility();
            minimumPressurePsia = new QtyPressure();
            volumePumped = new QtyVolume();
            resistivityInitial = new QtyResistivity();
            resistivityEnd = new QtyResistivity();
            oilGradient = new QtyPressureGradient();
            gasGradient = new QtyPressureGradient();
            waterGradient = new QtyPressureGradient();
            hydroGradient = new QtyPressureGradient();

            emwFsip = new QtyMassPerVolume();
            emwHydrostaticAfterPsia = new QtyMassPerVolume();
            emwHydrostaticAfterPsig = new QtyMassPerVolume();
            emwHydrostaticBeforePsia = new QtyMassPerVolume();
            emwHydrostaticBeforePsig = new QtyMassPerVolume();

            samples = new ArrayList();

            //TODO: make Quantity Classes immutable structs??? then we don't need to listen to value Change..,
            // and Unit Change events!!!!!  And Quantity classes are small, making them stucts may improve performance.

            pretestTVDSS.ValueChanged += pretestTVDSS_ValueChanged;
            fsipPsia.ValueChanged += fsipPsia_ValueChanged;
            hydrostaticAfterPsia.ValueChanged += hydrostaticAfterPsia_ValueChanged;
            hydrostaticBeforePsia.ValueChanged += hydrostaticBeforePsia_ValueChanged;
            isipPsia.ValueChanged += isipPsia_ValueChanged;
            mobility.ValueChanged += mobility_ValueChanged;
        }

        private void mobility_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("Mobility");
        }

        private void isipPsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("IsipPsia");
        }

        private void hydrostaticBeforePsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("HydrostaticBeforePsia");
        }

        //TODO: make Quantity Classes immutable structs, then we don't need to listen to value Change..,
        // and Unit Change events!!!!!  And Quantity classes are small, making them stucts may improve performance.
        private void hydrostaticAfterPsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("HydrostaticAfterPsia");
        }

        private void fsipPsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("FsipPsia");
        }

        private void pretestTVDSS_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("PretestTVDSS");
        }

        private void minimumPressurePsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("MinimumPressurePsia");
        }

        #endregion

        #region Accessors

        [Description("Project"), ReadOnly(true)]
        public IProject Project
        {
            get { return wirelineRun.WirelineSuite.SideTrack.Well.Project; }
        }

        [Description("Well"), ReadOnly(true)]
        [Browsable(true)]
        public IWell Well
        {
            get { return wirelineRun.WirelineSuite.SideTrack.Well; }
        }

        [WellIDLocator(ThrowOnGuidEmptyValue = false), Browsable(false)]
        public Guid WellID
        {
            get
            {
                return Well.ID;
            }
        }

        [DisplayName("Suite"), Description("Suite"), ReadOnly(true)]
        public WirelineSuite WirelineSuite
        {
            get { return wirelineRun.WirelineSuite; }
        }

        [Follow(), DisplayName("Run"), Description("Wireline Run")]
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.FormationWirelinePressureData)]
        public WirelineRunForImport WirelineRun
        {
            get { return wirelineRun; }
            set
            {
                wirelineRun = value;
                OnPropertyChanged("WirelineRun");
            }
        }

        [Description("Pretest Number")]
        [DisplayName("Pretest Number")]
        public int? PretestNumber
        {
            get { return pretestNumber; }
            set
            {
                pretestNumber = value;
                OnPropertyChanged("PretestNumber");
            }
        }

        [Description("Prog. Number")]
        [DisplayName("Prog. Number")]
        public int? ProgrammedNumber
        {
            get { return programmedNumber; }
            set
            {
                programmedNumber = value;
                OnPropertyChanged("ProgrammedNumber");
            }
        }

        [Description("Mini Pretest Number")]
        [DisplayName("Mini Pretest Number")]
        public string MiniPretestNumber
        {
            get { return miniPretestNumber; }
            set
            {
                if (miniPretestNumber != value)
                {
                    miniPretestNumber = StringTruncate(value, 5);
                    OnPropertyChanged("MiniPretestNumber");
                }
            }
        }

        [Description("Pretest Depth"), NotifyParentProperty(true)]
        [DisplayName("Depth MD")]
        public QtyMDepth PretestMD
        {
            get { return pretestMD; }
            set
            {
                pretestMD = value;
                OnPropertyChanged("PretestMD");
            }
        }

        [Description("Prog. Depth")]
        [DisplayName("Program MD")]
        public QtyMDepth ProgrammedMD
        {
            get { return programmedMD; }
            set
            {
                programmedMD = value;
                OnPropertyChanged("ProgrammedMD");
            }
        }

        [Description("Pretest Depth")]
        [DisplayName("Depth TVD")]
        public QtyTVDepth PretestTVDSS
        {
            get { return pretestTVDSS; }
            set
            {
                pretestTVDSS = value;
                OnPropertyChanged("PretestTVDSS");

                if (pretestTVDSS != null)
                    pretestTVDSS.ValueChanged += pretestTVDSS_ValueChanged;
            }
        }

        [Description("Prog. Depth")]
        [DisplayName("Program TVD")]
        public QtyTVDepth ProgrammedTVDSS
        {
            get { return programmedTVDSS; }
            set
            {
                programmedTVDSS = value;
                OnPropertyChanged("ProgrammedTVDSS");
            }
        }

        [Description("Formation")]
        [DisplayName("Formation"), Browsable(false)]
        public FormationTop FormationTop
        {
            get { return formationTop; }
            set
            {
                formationTop = value;
                OnPropertyChanged("FormationTop");
            }
        }

        [Description("Set Time"), DisplayName("Set Time"), Category("Date Time")]
        public DateTime? SetTime
        {
            get { return setTime; }
            set
            {
                if (setTime != value)
                {
                    setTime = value;
                    OnPropertyChanged("SetTime");
                }
            }
        }

        [Description("Hydrostatic Before"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "Hydrostatic Before")]
        public QtyPressure HydrostaticBeforePsia
        {
            get { return hydrostaticBeforePsia; }
            set
            {
                hydrostaticBeforePsia = value;
                OnPropertyChanged("HydrostaticBeforePsia");

                if (hydrostaticBeforePsia != null)
                    hydrostaticBeforePsia.ValueChanged += hydrostaticBeforePsia_ValueChanged;
            }
        }

        [Description("EMW Hydrostatic Before"), DisplayName("EMW HydrostaticBeforePsia")]
        [UnitPreferenceConfigurable(typeof(WirelineMud), "MudWeight")]
        public QtyMassPerVolume EmwHydrostaticBeforePsia
        {
            get
            {
                emwHydrostaticBeforePsia.SIValue = calculateMudWeight(hydrostaticBeforePsia, true);
                return emwHydrostaticBeforePsia;
            }
            private set
            {
                emwHydrostaticBeforePsia = value;
            }
        }

        [Description("Hydrostatic Before"), Category("Pressures")]
        public QtyPressure HydrostaticBeforePsig
        {
            get { return hydrostaticBeforePsig; }
            set
            {
                hydrostaticBeforePsig = value;
                OnPropertyChanged("HydrostaticBeforePsig");
            }
        }

        [Description("EMW Hydrostatic Before"), DisplayName("EMW HydrostaticBeforePsig")]
        [UnitPreferenceConfigurable(typeof(WirelineMud), "MudWeight")]
        public QtyMassPerVolume EmwHydrostaticBeforePsig
        {
            get
            {
                emwHydrostaticBeforePsig.SIValue = calculateMudWeight(hydrostaticBeforePsig, true);
                return emwHydrostaticBeforePsig;
            }
            private set
            {
                emwHydrostaticBeforePsig = value;
            }
        }

        [Description("Start Draw Down Time"), DisplayName("Start Draw Down Time"), Category("Date Time")]
        public DateTime? StartDDTime
        {
            get { return startDDTime; }
            set
            {
                startDDTime = value;
                OnPropertyChanged("StartDDTime");
            }
        }

        [Description("Draw Down Volume"), DisplayName("Draw Down Volume")]
        public QtyVolume DrawDownVolume
        {
            get { return drawDownVolume; }
            set
            {
                drawDownVolume = value;
                OnPropertyChanged("DrawDownVolume");
            }
        }

        [Description("IFP"), DisplayName("Initial Flow Press"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "IFP")]
        public QtyPressure IfpPsia
        {
            get { return ifpPsia; }
            set
            {
                ifpPsia = value;
                OnPropertyChanged("IfpPsia");
            }
        }

        [Description("Time Fill Up"), DisplayName("Time Fill Up"), Category("Date Time")]
        public DateTime? TimeFillUp
        {
            get { return timeFillUp; }
            set
            {
                timeFillUp = value;
                OnPropertyChanged("TimeFillUp");
            }
        }

        [Description("FFP"), DisplayName("Final Flow Press"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "FFP")]
        public QtyPressure FfpPsia
        {
            get { return ffpPsia; }
            set
            {
                ffpPsia = value;
                OnPropertyChanged("FfpPsia");
            }
        }

        [Description("ISIP"), DisplayName("Initial Shut In Press"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "ISIP")]
        public QtyPressure IsipPsia
        {
            get { return isipPsia; }
            set
            {
                isipPsia = value;
                OnPropertyChanged("IsipPsia");

                if (isipPsia != null)
                    isipPsia.ValueChanged += isipPsia_ValueChanged;
            }
        }


        [Description("Start Shut in Time"), DisplayName("Start Shut in Time"), Category("Date Time")]
        public DateTime? StartShutInTime
        {
            get { return startShutInTime; }
            set
            {
                startShutInTime = value;
                OnPropertyChanged("StartShutInTime");
            }
        }

        [Description("FSIP"), DisplayName("Final Shut in Press"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "FSIP")]
        public QtyPressure FsipPsia
        {
            get { return fsipPsia; }
            set
            {
                fsipPsia = value;
                OnPropertyChanged("FsipPsia");

                if (fsipPsia != null)
                    fsipPsia.ValueChanged += fsipPsia_ValueChanged;
            }
        }

        [Description("EMW FSIP"), DisplayName("EMW FSIP")]
        [UnitPreferenceConfigurable(typeof(WirelineMud), "MudWeight")]
        public QtyMassPerVolume EmwFsip
        {
            get
            {
                emwFsip.SIValue = calculateMudWeight(fsipPsia, false);
                return emwFsip;
            }
            private set
            {
                emwFsip = value;
            }
        }

        [Description("End Shut in Time"), DisplayName("End Shut in Time"), Category("Date Time")]
        public DateTime? EndShutInTime
        {
            get { return endShutInTime; }
            set
            {
                endShutInTime = value;
                OnPropertyChanged("EndShutInTime");
            }
        }

        [Description("Gauge Temperature"), DisplayName("Gauge Temp")]
        [UnitPreferenceConfigurable(DisplayName = "Gauge Temperature")]
        public QtyTemperature GaugeTemperature
        {
            get { return gaugeTemperature; }
            set
            {
                gaugeTemperature = value;
                OnPropertyChanged("GaugeTemperature");
            }
        }

        [Description("Hydrostatic After"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "Hydrostatic After")]
        public QtyPressure HydrostaticAfterPsia
        {
            get { return hydrostaticAfterPsia; }
            set
            {
                hydrostaticAfterPsia = value;
                OnPropertyChanged("HydrostaticAfterPsia");

                if (hydrostaticAfterPsia != null)
                    hydrostaticAfterPsia.ValueChanged += hydrostaticAfterPsia_ValueChanged;
            }
        }

        [Description("EMW Hydrostatic After"), DisplayName("EMW HydrostaticAfterPsia")]
        [UnitPreferenceConfigurable(typeof(WirelineMud), "MudWeight")]
        public QtyMassPerVolume EmwHydrostaticAfterPsia
        {
            get
            {
                emwHydrostaticAfterPsia.SIValue = calculateMudWeight(hydrostaticAfterPsia, true);
                return emwHydrostaticAfterPsia;
            }
            private set
            {
                emwHydrostaticAfterPsia = value;
            }
        }

        [Description("Hydrostatic After"), Category("Pressures")]
        public QtyPressure HydrostaticAfterPsig
        {
            get { return hydrostaticAfterPsig; }
            set
            {
                hydrostaticAfterPsig = value;
                OnPropertyChanged("HydrostaticAfterPsig");
            }
        }

        [Description("EMW Hydrostatic After"), DisplayName("EMW HydrostaticAfterPsig")]
        [UnitPreferenceConfigurable(typeof(WirelineMud), "MudWeight")]
        public QtyMassPerVolume EmwHydrostaticAfterPsig
        {
            get
            {
                emwHydrostaticAfterPsig.SIValue = calculateMudWeight(hydrostaticAfterPsig, true);
                return emwHydrostaticAfterPsig;
            }
            private set
            {
                emwHydrostaticAfterPsig = value;
            }
        }

        [Description("Mobility")]
        public QtyMobility Mobility
        {
            get { return mobility; }
            set
            {
                mobility = value;
                OnPropertyChanged("Mobility");
                if (mobility != null)
                {
                    mobility.ValueChanged += mobility_ValueChanged;
                }
            }
        }

        [Description("Comments")]
        public string Comments
        {
            get { return comments; }
            set
            {
                comments = value;
                OnPropertyChanged("Comments");

            }
        }

        [Description("Sample Taken"), DisplayName("Sample Taken")]
        public bool SampleTaken
        {
            get { return sampleTaken; }
            set
            {
                sampleTaken = value;
                OnPropertyChanged("SampleTaken");
            }
        }

        [Description("Gas Point"), DisplayName("Gas Point")]
        public bool GasPoint
        {
            get { return gasPoint; }
            set
            {
                gasPoint = value;
                OnPropertyChanged("GasPoint");
            }
        }

        [Description("Gas Series"), DisplayName("Gas Series"), Browsable(false)]
        public int GasSeries
        {
            get { return gasSeries; }
            set
            {
                gasSeries = value;
                OnPropertyChanged("GasSeries");
            }
        }

        [Description("Gas Series Name"), DisplayName("Gas Series Name"), Browsable(false)]
        public string GasSeriesName
        {
            get { return gasSeriesName; }
            set
            {
                gasSeriesName = StringTruncate(value, 50);
                OnPropertyChanged("GasSeriesName");
            }
        }

        [Description("Oil Point"), DisplayName("Oil Point")]
        public bool OilPoint
        {
            get { return oilPoint; }
            set
            {
                oilPoint = value;
                OnPropertyChanged("OilPoint");
            }
        }

        [Description("Oil Series"), DisplayName("Oil Series"), Browsable(false)]
        public int OilSeries
        {
            get { return oilSeries; }
            set
            {
                oilSeries = value;
                OnPropertyChanged("OilSeries");
            }
        }

        [Description("Oil Series Name"), DisplayName("Oil Series Name"), Browsable(false)]
        public string OilSeriesName
        {
            get { return oilSeriesName; }
            set
            {
                oilSeriesName = StringTruncate(value, 50);
                OnPropertyChanged("OilSeriesName");
            }
        }

        [Description("Water Point"), DisplayName("Water Point")]
        public bool WaterPoint
        {
            get { return waterPoint; }
            set
            {
                waterPoint = value;
                OnPropertyChanged("WaterPoint");
            }
        }

        [Description("Water Series"), DisplayName("Water Series"), Browsable(false)]
        public int WaterSeries
        {
            get { return waterSeries; }
            set
            {
                waterSeries = value;
                OnPropertyChanged("WaterSeries");
            }
        }

        [Description("Water Series Name"), DisplayName("Water Series Name"), Browsable(false)]
        public string WaterSeriesName
        {
            get { return waterSeriesName; }
            set
            {
                waterSeriesName = StringTruncate(value, 50);
                OnPropertyChanged("WaterSeriesName");
            }
        }

        [Description("Outlier Point"), DisplayName("Outlier Point")]
        public bool OutlierPoint
        {
            get { return outlierPoint; }
            set
            {
                outlierPoint = value;
                OnPropertyChanged("OutlierPoint");
                
            }
        }

        [Description("Outlier Series"), DisplayName("Outlier Series"), Browsable(false)]
        public int OutlierSeries
        {
            get { return outlierSeries; }
            set
            {
                outlierSeries = value;
                OnPropertyChanged("OutlierSeries");
            }
        }

        [Description("Outlier Series Name"), DisplayName("Outlier Series Name"), Browsable(false)]
        public string OutlierSeriesName
        {
            get { return outlierSeriesName; }
            set
            {
                outlierSeriesName = StringTruncate(value, 50);
                OnPropertyChanged("OutlierSeriesName");
            }
        }

        [Description("Start Pumpout Time"), DisplayName("Start Pumpout Time"), Category("Date Time")]
        public DateTime? StartPumpoutTime
        {
            get { return startPumpoutTime; }
            set
            {
                startPumpoutTime = value;
                OnPropertyChanged("StartPumpoutTime");
            }
        }

        [Description("End Pumpout Time"), DisplayName("End Pumpout Time"), Category("Date Time")]
        public DateTime? EndPumpoutTime
        {
            get { return endPumpoutTime; }
            set
            {
                endPumpoutTime = value;
                OnPropertyChanged("EndPumpoutTime");
            }
        }

        [DisplayName("Minimum Pressure"), Category("Pressures"), Description("Minimum Pressure")]
        public QtyPressure MinimumPressurePsia
        {
            get { return minimumPressurePsia; }
            set
            {
                minimumPressurePsia = value;
                OnPropertyChanged("MinimumPressurePsia");

                if (minimumPressurePsia != null)
                    minimumPressurePsia.ValueChanged += minimumPressurePsia_ValueChanged;
            }
        }

        [Description("Volume Pumped")]
        [DisplayName("Volume Pumped")]
        public QtyVolume VolumePumped
        {
            get { return volumePumped; }
            set
            {
                volumePumped = value;
                OnPropertyChanged("VolumePumped");
            }
        }

        [Description("Resistivity Initial")]
        [DisplayName("Resistivity Initial")]
        public QtyResistivity ResistivityInitial
        {
            get { return resistivityInitial; }
            set
            {
                resistivityInitial = value;
                OnPropertyChanged("ResistivityInitial");
            }
        }

        [Description("Resistivity End")]
        [DisplayName("Resistivity End")]
        public QtyResistivity ResistivityEnd
        {
            get { return resistivityEnd; }
            set
            {
                resistivityEnd = value;
                OnPropertyChanged("ResistivityEnd");
            }
        }

        [Description("Variable Throttle"), DisplayName("Variable Throttle")]
        public bool VariableThrottle
        {
            get { return variableThrottle; }
            set
            {
                variableThrottle = value;
                OnPropertyChanged("VariableThrottle");
            }
        }

        [Description("Throttle Setting")]
        [DisplayName("Throttle Setting")]
        public double? ThrottleSetting
        {
            get { return throttleSetting; }
            set
            {
                throttleSetting = value;
                OnPropertyChanged("ThrottleSetting");
            }
        }

        [Description("Open To Chamber Time"), DisplayName("Open To Chamber Time"), Category("Date Time")]
        public DateTime? OpenToChamberTime
        {
            get { return openToChamberTime; }
            set
            {
                openToChamberTime = value;
                OnPropertyChanged("OpenToChamberTime");
            }
        }

        [Description("Seal Chamber Time"), DisplayName("Seal Chamber Time"), Category("Date Time")]
        public DateTime? SealChamberTime
        {
            get { return sealChamberTime; }
            set
            {
                sealChamberTime = value;
                OnPropertyChanged("SealChamberTime");
            }
        }

        [Description("Oil Gradient")]
        [DisplayName("Oil Gradient"), Browsable(false)]
        public QtyPressureGradient OilGradient
        {
            get { return oilGradient; }
            set
            {
                oilGradient = value;
                OnPropertyChanged("OilGradient");

            }
        }

        [Description("Oil Gradient Series")]
        [DisplayName("Oil Gradient Series"), Browsable(false)]
        public int OilGradientSeries
        {
            get { return oilGradientSeries; }
            set
            {
                oilGradientSeries = value;
                OnPropertyChanged("OilGradientSeries");

            }
        }

        [Description("Gas Gradient")]
        [DisplayName("Gas Gradient"), Browsable(false)]
        public QtyPressureGradient GasGradient
        {
            get { return gasGradient; }
            set
            {
                gasGradient = value;
                OnPropertyChanged("GasGradient");
            }
        }

        [Description("Gas Gradient Series")]
        [DisplayName("Gas Gradient Series"), Browsable(false)]
        public int GasGradientSeries
        {
            get { return gasGradientSeries; }
            set
            {
                gasGradientSeries = value;
                OnPropertyChanged("GasGradientSeries");
            }
        }

        [Description("Water Gradient")]
        [DisplayName("Water Gradient"), Browsable(false)]
        public QtyPressureGradient WaterGradient
        {
            get { return waterGradient; }
            set
            {
                waterGradient = value;
                OnPropertyChanged("WaterGradient");
            }
        }

        [Description("Water Gradient Series")]
        [DisplayName("Water Gradient Series"), Browsable(false)]
        public int WaterGradientSeries
        {
            get { return waterGradientSeries; }
            set
            {
                waterGradientSeries = value;
                OnPropertyChanged("WaterGradientSeries");
            }
        }

        [Description("Hydro Gradient")]
        [DisplayName("Hydro Gradient"), Browsable(false)]
        public QtyPressureGradient HydroGradient
        {
            get { return hydroGradient; }
            set
            {
                hydroGradient = value;
                OnPropertyChanged("HydroGradient");
            }
        }

        [Description("Pretest Result")]
        [DisplayName("Pretest Result")]
        [Reference(FacadeType = typeof(FormationPressureFacade), MethodName = "GetPretestResults")]
        public string PretestResult
        {
            get { return pretestResult; }
            set
            {
                pretestResult = value;
                OnPropertyChanged("PretestResult");
            }
        }

        [Description("OFA Colour"), DisplayName("OFA Colour")]
        public string OfaColour
        {
            get { return ofaColour; }
            set
            {
                ofaColour = StringTruncate(value, 50);
                OnPropertyChanged("OfaColour");
            }
        }

        [Description("OFA Fluid Type"), DisplayName("OFA Fluid Type")]
        public string OfaFluidType
        {
            get { return ofaFluidType; }
            set
            {
                ofaFluidType = StringTruncate(value, 50);
                OnPropertyChanged("OfaFluidType");
            }
        }

        [Browsable(false)]
        public IList Samples
        {
            get { return samples; }
            set { samples = value; }
        }

        [Description("Zones"), DisplayName("Zones")]
        public string Zones
        {
            get { return zones; }
            set
            {
                zones = StringTruncate(value, 50);
                OnPropertyChanged("Zones");
            }
        }

        #endregion

        #region Utility

        private Double? calculateMudWeight(QtyBase pressure, bool hydrostatic)
        {
            Double? dblMudWeight = new Double?();

            if (pressure != null && pressure.SIValue.HasValue)
            {
                if (pretestTVDSS != null && pretestTVDSS.SIValue.HasValue)
                {
                    //Convert SI to psi
                    Double dblPressure = pressure.SIValue.Value / 6894.76;

                    //Convert m to ft
                    Double dblDepth = pretestTVDSS.SIValue.Value / 0.3048;

                    //Add RT Elevation
                    if (hydrostatic && wirelineRun != null &&
                        wirelineRun.WirelineSuite.SideTrack.Well.RigKBAboveDatum != null)
                    {
                        dblDepth = dblDepth +
                                   (wirelineRun.WirelineSuite.SideTrack.Well.RigKBAboveDatum.SIValue.GetValueOrDefault() /
                                    0.3048);
                    }

                    //Calculate mud weight
                    if (dblDepth != 0)
                    {
                        dblMudWeight = dblPressure / (dblDepth * 0.052);
                    }
                }
            }
            //Convert ppg to kg/m3 (SI)
            return dblMudWeight * 119.826;
        }

        #endregion

        public override string ToString()
        {
            return "Pretest Data#" + PretestNumber;
        }


        #region IObjectDeletable Members

        public bool CanBeDeleted()
        {
            return samples.Count == 0;
        }

        public void CascadeDelete(string sessionKey)
        {
            ObjectDeleter od = new ObjectDeleter();
            foreach (FormationPressureSample fps in samples)
            {
                od.CascadeDelete(sessionKey, fps);
            }
        }

        #endregion
    }
}
