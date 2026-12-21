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
  public class FormationPressureData : BOBaseGuid,IFormationPressureData, IObjectDeletable
  {
    #region Private members

    private FormationTop formationTop; //*
    private WirelineRun wirelineRun;
    private LWDRun lwdRun;
    private int? pretestNumber; //*
    private int? programmedNumber;
    private string miniPretestNumber;
    private QtyMDepth pretestMD; //*
    private QtyMDepth programmedMD;
    private QtyTVDepth pretestTVDSS; //*
    private QtyTVDepth programmedTVDSS;
    private DateTime? setTime; //*
    private QtyPressure hydrostaticBeforePsia;
    private QtyPressure hydrostaticBeforePsig;
    private DateTime? startDDTime;
    private QtyVolume drawDownVolume;
    private QtyPressure ifpPsia;
    private DateTime? timeFillUp;
    private QtyPressure ffpPsia;
    private QtyPressure isipPsia; //*
    private DateTime? startShutInTime;
    private QtyPressure fsipPsia; //*
    private DateTime? endShutInTime;
    private QtyTemperature gaugeTemperature;
    private QtyPressure hydrostaticAfterPsia;
    private QtyPressure hydrostaticAfterPsig;
    private QtyMobility mobility; //*
    private string comments; //*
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
      //private Guid wrAuto;

    private QtyMassPerVolume emwFsip;
    private QtyMassPerVolume emwHydrostaticAfterPsia;
    private QtyMassPerVolume emwHydrostaticAfterPsig;
    private QtyMassPerVolume emwHydrostaticBeforePsia;
    private QtyMassPerVolume emwHydrostaticBeforePsig;

    private string zones;

    private IList samples;

    private QtyPressure initialFormationEMW; //*

    //////<!--SixSecSlope, AnnualPressureBefore, AnnualPressureAfter, CirculationRate, FinalTemperature, InitialDrawDownPressure, MudWeight, NumberBestTest, PretestDuration1, PretestDuration2-->
    private QtyPressure sixSecSlope;
    private QtyPressure annualPressureBefore;
    private QtyPressure annualPressureAfter;
    private QtyPressure circulationRate;
    private QtyTemperature finalTemperature;
    private QtyPressure initialDrawDownPressure;
    private QtyWeight mudWeight;
    private double numberBestTest;
    private QtyPressure pretestDuration1;
    private QtyPressure pretestDuration2;

    //////<!--PretestRate1, PretestRate2, PretestVol1, PretestVol2, ProbeOrientation, PumpStatus, QualityBitBestTest, RepeatDrawDownPressure1, RepeatDrawDownPressure2, RepeatFormationEMW1-->
    private QtyPressure pretestRate1;
    private QtyPressure pretestRate2;
    private QtyVolume pretestVol1;
    private QtyVolume pretestVol2;
    private QtyPressure probeOrientation;
    private string pumpStatus;
    private string qualityBitBestTest;
    private QtyPressure repeatDrawDownPressure1;
    private QtyPressure repeatDrawDownPressure2;
    private QtyPressure repeatFormationEMW1;

    //////<!--RepeatFormationEMW2, RepeateFormationPressure1, RepeateFormationPressure2, TestType, TestTypeRemark, TimeSinceDrilled, TotalTestTime, WellDeviation-->
    private QtyPressure repeatFormationEMW2;
    private QtyPressure repeateFormationPressure1;
    private QtyPressure repeateFormationPressure2;
    private string testType;
    private string testTypeRemark;
    private QtyPressure timeSinceDrilled;
    private QtyPressure totalTestTime;
    private QtyPressure wellDeviation;
    private string resultRemark;
    
    #endregion

    #region Constructor

    public FormationPressureData()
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


      initialFormationEMW = new QtyPressure();

      sixSecSlope = new QtyPressure();
      annualPressureBefore = new QtyPressure();
      annualPressureAfter = new QtyPressure();
      circulationRate = new QtyPressure();
      finalTemperature = new QtyTemperature();
      initialDrawDownPressure = new QtyPressure();
      mudWeight = new QtyWeight();
      pretestDuration1 = new QtyPressure();
      pretestDuration2 = new QtyPressure();

      pretestRate1 = new QtyPressure();
      pretestRate2 = new QtyPressure();
      pretestVol1 = new QtyVolume();
      pretestVol2 = new QtyVolume();
      probeOrientation = new QtyPressure();
      repeatDrawDownPressure1 = new QtyPressure();
      repeatDrawDownPressure2 = new QtyPressure();
      repeatFormationEMW1 = new QtyPressure();

      repeatFormationEMW2 = new QtyPressure();
      repeateFormationPressure1 = new QtyPressure();
      repeateFormationPressure2 = new QtyPressure();
      timeSinceDrilled = new QtyPressure();
      totalTestTime = new QtyPressure();
      wellDeviation = new QtyPressure();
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

    //private RunViewFull runViewFull;
    //public RunViewFull RunViewFull
    //{
    //    get { return runViewFull; }
    //    set { runViewFull = value; OnPropertyChanged("RunViewFull"); }
    //}

      //public Guid WRAuto
      //{
      //    get { return wrAuto; }
      //    set
      //    {
      //        wrAuto = value;
      //        OnPropertyChanged("LWDRun");
      //    }
      //}

    [Description("Project"), ReadOnly(true)]
    public IProject Project
    {
      get 
      {
          if (wirelineRun.RunType == "LWD")
              if (lwdRun == null)
                  return wirelineRun.LWDRun.SideTrack.Well.Project;   
              else
                    return lwdRun.SideTrack.Well.Project;
              
          else
              return wirelineRun.WirelineSuite.SideTrack.Well.Project; 
      }
    }

    [Description("Well"), ReadOnly(true)]
    [Browsable(true)]
    public IWell Well
    {
      get 
      {
          if (wirelineRun.RunType == "LWD")
          {
              
                if (lwdRun == null)
                    return wirelineRun.LWDRun.SideTrack.Well;   
                else  
                    return lwdRun.SideTrack.Well;
          }
              
          else
              return wirelineRun.WirelineSuite.SideTrack.Well; 
      }
    }

    [WellIDLocator(ThrowOnGuidEmptyValue = false), Browsable(false)]
    public Guid WellID
    {
      get
      {
        return Well.ID;
      }
    }

      [DisplayName("RunType"), Description("Run Type"), ReadOnly(true)]
      public string RunType
      {
          get
          {
              return wirelineRun.RunType; 
          }
      }

    [DisplayName("Suite"), Description("Suite"), ReadOnly(true)]
    public WirelineSuite WirelineSuite
    {
      get { return wirelineRun.WirelineSuite; }
    }

      //Remark Sementara
    [Follow(), DisplayName("Run"), Description("Wireline Run")]
    [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.FormationPressureData)]
    public WirelineRun WirelineRun
    {
        get { return wirelineRun; }
        set
        {
            wirelineRun = value;
            OnPropertyChanged("WirelineRun");
        }
    }

      [Follow(), DisplayName("Run"), Description("LWD Run")]
      [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.FormationPressureData)]
      public LWDRun LWDRun
      {
          get { return lwdRun; }
          set
          {
              lwdRun = value;
              OnPropertyChanged("LWDRun");
          }
      }

      //private object run;
      //public object Run
      //{
      //    get { return }
      //}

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

    [Description("Set Time"), DisplayName("Set Time"),Category("Date Time")]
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

      [Description("Hydrostatic Before Psia"), DisplayName("Hydrostatic Before Psia"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "Hydrostatic Before Psia")]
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

      [Description("EMW Hydrostatic Before Psia"), DisplayName("EMW Hydrostatic Before Psia")]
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

      [Description("Hydrostatic Before Psig"), DisplayName("Hydrostatic Before Psig"), Category("Pressures")]
    public QtyPressure HydrostaticBeforePsig
    {
      get { return hydrostaticBeforePsig; }
      set
      {
        hydrostaticBeforePsig = value;
        OnPropertyChanged("HydrostaticBeforePsig");
      }
    }

      [Description("EMW Hydrostatic Before Psig"), DisplayName("EMW Hydrostatic Before Psig")]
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

      [Description("Initial Flow Press"), DisplayName("Initial Flow Press"), Category("Pressures")]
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

      [Description("Final Flow Press"), DisplayName("Final Flow Press"), Category("Pressures")]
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

      [Description("Initial Shut In Press"), DisplayName("Initial Shut In Press"), Category("Pressures")]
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

    [Description("Final Shut in Press"), DisplayName("Final Shut in Press"), Category("Pressures")]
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

    [Description("Hydrostatic After Psia"), DisplayName("Hydrostatic After Psia"), Category("Pressures")]
    [UnitPreferenceConfigurable(DisplayName = "Hydrostatic After  Psia")]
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

      [Description("EMW Hydrostatic After Psia"), DisplayName("EMW Hydrostatic After Psia")]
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

      [Description("Hydrostatic After Psig"), DisplayName("Hydrostatic After Psig"), Category("Pressures")]
    public QtyPressure HydrostaticAfterPsig
    {
      get { return hydrostaticAfterPsig; }
      set
      {
        hydrostaticAfterPsig = value;
        OnPropertyChanged("HydrostaticAfterPsig");
      }
    }

      [Description("EMW Hydrostatic After Psig"), DisplayName("EMW Hydrostatic After Psig")]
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

    //[Description("Gas Point"), DisplayName("Gas Point"), Browsable(false)]
    [Description("Gas Point"), DisplayName("Gas Point")]
    public bool GasPoint
    {
      get { return gasPoint; }
      set
      {
        gasPoint = value;
        OnPropertyChanged("GasPoint");

        if (gasPoint)
        {
          waterPoint = false;
          outlierPoint = false;
          oilPoint = false;

          //OnPropertyChanged("WaterPoint");
          //OnPropertyChanged("OutlierPoint");
          //OnPropertyChanged("OilPoint");


        }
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

    //[Description("Oil Point"), DisplayName("Oil Point"), Browsable(false)]
      [Description("Oil Point"), DisplayName("Oil Point")]
    public bool OilPoint
    {
      get { return oilPoint; }
      set
      {
        oilPoint = value;
        OnPropertyChanged("OilPoint");

        if (oilPoint)
        {
          waterPoint = false;
          outlierPoint = false;
          gasPoint = false;
        }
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
        oilSeriesName = StringTruncate(value,50);
        OnPropertyChanged("OilSeriesName");
      }
    }

    //[Description("Water Point"), DisplayName("Water Point"), Browsable(false)]
      [Description("Water Point"), DisplayName("Water Point")]
    public bool WaterPoint
    {
      get { return waterPoint; }
      set
      {
        waterPoint = value;
        OnPropertyChanged("WaterPoint");

        if (waterPoint)
        {
          oilPoint = false;
          gasPoint = false;
          outlierPoint = false;
        }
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
              if (outlierPoint != value)
              {
                  outlierPoint = value;
                  OnPropertyChanged("OutlierPoint");
              }

              if (outlierPoint)
              {
                  gasPoint = false;
                  waterPoint = false;
                  oilPoint = false;
              }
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
    [Reference(FacadeType = typeof(FormationPressureFacade),MethodName= "GetPretestResults")]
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
              zones  = StringTruncate(value, 50);
              OnPropertyChanged("Zones");
          }
      }





      [Description("Initial Formation EMW"), DisplayName("Initial Formation EMW"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "InitialFormationEMW")]
      public QtyPressure InitialFormationEMW
      {
          get { return initialFormationEMW; }
          set
          {
              initialFormationEMW = value;
              OnPropertyChanged("InitialFormationEMW");
          }
      }




      [Description("6 Sec Slope"), DisplayName("6 Sec Slope"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "SixSecSlope")]
      public QtyPressure SixSecSlope
      {
          get { return sixSecSlope; }
          set
          {
              sixSecSlope = value;
              OnPropertyChanged("SixSecSlope");
          }
      }

      [Description("Annual Pressure Before"), DisplayName("Annual Pressure Before"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "AnnualPressureBefore")]
      public QtyPressure AnnualPressureBefore
      {
          get { return annualPressureBefore; }
          set
          {
              annualPressureBefore = value;
              OnPropertyChanged("AnnualPressureBefore");
          }
      }

      [Description("Annual Pressure After"), DisplayName("Annual Pressure After"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "AnnualPressureAfter")]
      public QtyPressure AnnualPressureAfter
      {
          get { return annualPressureAfter; }
          set
          {
              annualPressureAfter = value;
              OnPropertyChanged("AnnualPressureAfter");
          }
      }

      [Description("Circulation Rate"), DisplayName("Circulation Rate"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "CirculationRate")]
      public QtyPressure CirculationRate
      {
          get { return circulationRate; }
          set
          {
              circulationRate = value;
              OnPropertyChanged("CirculationRate");
          }
      }

      [Description("Mud Weight"), DisplayName("Mud Weight")]
      [UnitPreferenceConfigurable(DisplayName = "MudWeight")]
      public QtyWeight MudWeight
      {
          get { return mudWeight; }
          set
          {
              mudWeight = value;
              OnPropertyChanged("MudWeight");
          }
      }

      [Description("Final Temperature"), DisplayName("Final Temperature")]
      [UnitPreferenceConfigurable(DisplayName = "FinalTemperature")]
      public QtyTemperature FinalTemperature
      {
          get { return finalTemperature; }
          set
          {
              finalTemperature = value;
              OnPropertyChanged("FinalTemperature");
          }
      }

      [Description("Initial DrawDown Pressure"), DisplayName("Initial DrawDown Pressure"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "InitialDrawDownPressure")]
      public QtyPressure InitialDrawDownPressure
      {
          get { return initialDrawDownPressure; }
          set
          {
              initialDrawDownPressure = value;
              OnPropertyChanged("InitialDrawDownPressure");
          }
      }

      [Description("Number Best Test"), DisplayName("Number Best Test")]
      public double NumberBestTest
      {
          get { return numberBestTest; }
          set
          {
              numberBestTest = value;
              OnPropertyChanged("NumberBestTest");
          }
      }

      [Description("Pretest Duration 1"), DisplayName("Pretest Duration 1"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "PretestDuration1")]
      public QtyPressure PretestDuration1
      {
          get { return pretestDuration1; }
          set
          {
              pretestDuration1 = value;
              OnPropertyChanged("PretestDuration1");
          }
      }

      [Description("Pretest Duration 2"), DisplayName("Pretest Duration 2"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "PretestDuration2")]
      public QtyPressure PretestDuration2
      {
          get { return pretestDuration2; }
          set
          {
              pretestDuration2 = value;
              OnPropertyChanged("InitialFormationEMW");
          }
      }





      [Description("Pretest Rate 1"), DisplayName("Pretest Rate 1"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "PretestRate1")]
      public QtyPressure PretestRate1
      {
          get { return pretestRate1; }
          set
          {
              pretestRate1 = value;
              OnPropertyChanged("PretestRate1");
          }
      }

      [Description("Pretest Rate 2"), DisplayName("Pretest Rate 2"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "PretestRate2")]
      public QtyPressure PretestRate2
      {
          get { return pretestRate2; }
          set
          {
              pretestRate2 = value;
              OnPropertyChanged("PretestRate2");
          }
      }

      [Description("Pretest Vol 1"), DisplayName("Pretest Vol 1")]
      [UnitPreferenceConfigurable(DisplayName = "PretestVol1")]
      public QtyVolume PretestVol1
      {
          get { return pretestVol1; }
          set
          {
              pretestVol1 = value;
              OnPropertyChanged("PretestVol1");
          }
      }

      [Description("Pretest Vol 2"), DisplayName("Pretest Vol 2")]
      [UnitPreferenceConfigurable(DisplayName = "PretestVol2")]
      public QtyVolume PretestVol2
      {
          get { return pretestVol2; }
          set
          {
              pretestVol2 = value;
              OnPropertyChanged("PretestVol2");
          }
      }

      [Description("Probe Orientation"), DisplayName("Probe Orientation"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "ProbeOrientation")]
      public QtyPressure ProbeOrientation
      {
          get { return probeOrientation; }
          set
          {
              probeOrientation = value;
              OnPropertyChanged("ProbeOrientation");
          }
      }

      [Description("Pump Status"), DisplayName("Pump Status")]
      public string PumpStatus
      {
          get { return pumpStatus; }
          set
          {
              pumpStatus = value;
              OnPropertyChanged("PumpStatus");
          }
      }

      [Description("Quality Bit Best Test"), DisplayName("Quality Bit Best Test")]
      public string QualityBitBestTest
      {
          get { return qualityBitBestTest; }
          set
          {
              qualityBitBestTest = value;
              OnPropertyChanged("QualityBitBestTest");
          }
      }

      [Description("Repeat Draw Down Pressure 1"), DisplayName("Repeat Draw Down Pressure 1"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "RepeatDrawDownPressure1")]
      public QtyPressure RepeatDrawDownPressure1
      {
          get { return repeatDrawDownPressure1; }
          set
          {
              repeatDrawDownPressure1 = value;
              OnPropertyChanged("RepeatDrawDownPressure1");
          }
      }

      [Description("Repeat Draw Down Pressure 2"), DisplayName("Repeat Draw Down Pressure 2"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "RepeatDrawDownPressure2")]
      public QtyPressure RepeatDrawDownPressure2
      {
          get { return repeatDrawDownPressure2; }
          set
          {
              repeatDrawDownPressure2 = value;
              OnPropertyChanged("RepeatDrawDownPressure2");
          }
      }

      [Description("Repeat Formation EMW 1"), DisplayName("Repeat Formation EMW 1"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "RepeatFormationEMW1")]
      public QtyPressure RepeatFormationEMW1
      {
          get { return repeatFormationEMW1; }
          set
          {
              repeatFormationEMW1 = value;
              OnPropertyChanged("RepeatFormationEMW1");
          }
      }




      [Description("Repeat Formation EMW 2"), DisplayName("Repeat Formation EMW 2"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "RepeatFormationEMW2")]
      public QtyPressure RepeatFormationEMW2
      {
          get { return repeatFormationEMW2; }
          set
          {
              repeatFormationEMW2 = value;
              OnPropertyChanged("RepeatFormationEMW2");
          }
      }

      [Description("Repeat Formation Pressure 1"), DisplayName("Repeat Formation Pressure 1"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "RepeateFormationPressure1")]
      public QtyPressure RepeateFormationPressure1
      {
          get { return repeateFormationPressure1; }
          set
          {
              repeateFormationPressure1 = value;
              OnPropertyChanged("RepeateFormationPressure1");
          }
      }

      [Description("Repeat Formation Pressure 2"), DisplayName("Repeat Formation Pressure 2"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "RepeateFormationPressure2")]
      public QtyPressure RepeateFormationPressure2
      {
          get { return repeateFormationPressure2; }
          set
          {
              repeateFormationPressure2 = value;
              OnPropertyChanged("RepeateFormationPressure2");
          }
      }

      [Description("Test Type"), DisplayName("Test Type")]
      public string TestType
      {
          get { return testType; }
          set
          {
              testType = value;
              OnPropertyChanged("TestType");
          }
      }

      [Description("Test Type Remark"), DisplayName("Test Type Remark")]
      public string TestTypeRemark
      {
          get { return testTypeRemark; }
          set
          {
              testTypeRemark = value;
              OnPropertyChanged("TestTypeRemark");
          }
      }

      [Description("Result Remark"), DisplayName("Result Remark")]
      public string ResultRemark
      {
          get { return resultRemark; }
          set
          {
              resultRemark = value;
              OnPropertyChanged("ResultRemark");
          }
      }

      [Description("Time Since Drilled"), DisplayName("Time Since Drilled"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "TimeSinceDrilled")]
      public QtyPressure TimeSinceDrilled
      {
          get { return timeSinceDrilled; }
          set
          {
              timeSinceDrilled = value;
              OnPropertyChanged("TimeSinceDrilled");
          }
      }

      [Description("Total Test Time"), DisplayName("Total Test Time"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "TotalTestTime")]
      public QtyPressure TotalTestTime
      {
          get { return totalTestTime; }
          set
          {
              totalTestTime = value;
              OnPropertyChanged("TotalTestTime");
          }
      }

      [Description("Well Deviation"), DisplayName("Well Deviation"), Category("Pressures")]
      [UnitPreferenceConfigurable(DisplayName = "WellDeviation")]
      public QtyPressure WellDeviation
      {
          get { return wellDeviation; }
          set
          {
              wellDeviation = value;
              OnPropertyChanged("WellDeviation");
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
                  Double dblPressure = pressure.SIValue.Value/6894.76;

                  //Convert m to ft
                  Double dblDepth = pretestTVDSS.SIValue.Value/0.3048;

                  //Update YFC20260530 ==== 
                  //Add RT Elevation
                  if (wirelineRun.RunType == "LWD")
                  {
                      if (hydrostatic && wirelineRun != null &&
                      wirelineRun.LWDRun.SideTrack.Well.RigKBAboveDatum != null)
                      {
                          dblDepth = dblDepth +
                                     (wirelineRun.LWDRun.SideTrack.Well.RigKBAboveDatum.SIValue.GetValueOrDefault() /
                                      0.3048);
                      }
                  }
                  else
                  {
                      if (hydrostatic && wirelineRun != null &&
                      wirelineRun.WirelineSuite.SideTrack.Well.RigKBAboveDatum != null)
                      {
                          dblDepth = dblDepth +
                                     (wirelineRun.WirelineSuite.SideTrack.Well.RigKBAboveDatum.SIValue.GetValueOrDefault() /
                                      0.3048);
                      }
                  }
                  
                  

                  //Calculate mud weight
                  if (dblDepth != 0)
                  {
                      dblMudWeight = dblPressure/(dblDepth*0.052);
                  }
              }
          }
          //Convert ppg to kg/m3 (SI)
          return dblMudWeight*119.826;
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
