using System;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.BO.Geology;
using RWeb6.FW.Persistence;
using RWeb.Wireline.Interface;

namespace RWeb6.BO.Wireline
{
	/// <summary>
	/// Summary description for WirelinePressureData.
	/// </summary>
	public class WirelinePressureData : BOBaseGuid
	{
		#region Private members
		
		private FormationTop formationTop;
		private WirelineRun wirelineRun;
		private int pretestNumber;
		private int programmedNumber;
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
		private double throttleSetting;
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
        private string runType;
        private object run;
        
        //private BOBaseGuid run;
        //private string headerType; //Add YFC 20260326 == Add Property Header Type (Wireline atau LWD)
        //private LWDRun _LwdRun;
        //private WirelineRun _WirelineRun;
        
		#endregion

		#region Constructor

		public WirelinePressureData()
		{
			pretestMD = new QtyMDepth();
			programmedMD = new QtyMDepth();
			pretestTVDSS = new QtyTVDepth();
			programmedTVDSS = new QtyTVDepth();
			hydrostaticBeforePsia = new QtyPressure();
			HydrostaticBeforePsig = new QtyPressure();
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
		}

		#endregion

		#region Accessors

        //// Owning relation (mengisi kolom wrauto saat insert/update)
        //public virtual WirelineRun WirelineRun 
        //{
        //    get { return _WirelineRun; }
        //    set { _WirelineRun = value; } 
        //}

        // Read-only relation (kolom sama: wrauto) -> join ke lwdrun.lwdheaderid
        //public virtual LWDRun LwdRun
        //{
        //    get { return _LwdRun; }
        //    set { _LwdRun = value; }
        //}

        //// Parent polymorphic: bisa WirelineRun atau LwdRun
        //public BOBaseGuid Run 
        //{ 
        //    get { return run; } 
        //    set { run = value; } 
        //}

        public string RunType 
        {
            get { return runType; }
            set { runType = value; } 
        }

        public object Run 
        {
            get { return run; }
            set { run = value; } 
        }

        public FormationTop FormationTop
		{
			get { return formationTop; }
			set { formationTop = value; }
		}
        public WirelineRun WirelineRun
        {
            get { return wirelineRun; }
            set { wirelineRun = value; }
        }			
		public int PretestNumber
		{
			get { return pretestNumber; }
			set { pretestNumber = value; }
		}
		public int ProgrammedNumber
		{
			get { return programmedNumber; }
			set { programmedNumber = value; }
		}
		public string MiniPretestNumber
		{
			get { return miniPretestNumber; }
			set { miniPretestNumber = value; }
		}
		public QtyMDepth PretestMD
		{
			get { return pretestMD; }
			set { pretestMD = value; }
		}
		public QtyMDepth ProgrammedMD
		{
			get { return programmedMD; }
			set { programmedMD = value; }
		}
		public QtyTVDepth PretestTVDSS
		{
			get { return pretestTVDSS; }
			set { pretestTVDSS = value; }
		}
		public QtyTVDepth ProgrammedTVDSS
		{
			get { return programmedTVDSS; }
			set { programmedTVDSS = value; }
		}
		public DateTime? SetTime
		{
			get { return setTime; }
			set { setTime = value; }
		}
		public QtyPressure HydrostaticBeforePsia
		{
			get { return hydrostaticBeforePsia; }
			set { hydrostaticBeforePsia = value; }
		}
		public QtyPressure HydrostaticBeforePsig
		{
			get { return hydrostaticBeforePsig; }
			set { hydrostaticBeforePsig = value; }
		}
		public DateTime? StartDDTime
		{
			get { return startDDTime; }
			set { startDDTime = value; }
		}
		public QtyVolume DrawDownVolume
		{
			get { return drawDownVolume; }
			set { drawDownVolume = value; }
		}
		public QtyPressure IfpPsia
		{
			get { return ifpPsia; }
			set { ifpPsia = value; }
		}
		public DateTime? TimeFillUp
		{
			get { return timeFillUp; }
			set { timeFillUp = value; }
		}
		public QtyPressure FfpPsia
		{
			get { return ffpPsia; }
			set { ffpPsia = value; }
		}
		public QtyPressure IsipPsia
		{
			get { return isipPsia; }
			set { isipPsia = value; }
		}
		public DateTime? StartShutInTime
		{
			get { return startShutInTime; }
			set { startShutInTime = value; }
		}
		public QtyPressure FsipPsia
		{
			get { return fsipPsia; }
			set { fsipPsia = value; }
		}
		public DateTime? EndShutInTime
		{
			get { return endShutInTime; }
			set { endShutInTime = value; }
		}
		public QtyTemperature GaugeTemperature
		{
			get { return gaugeTemperature; }
			set { gaugeTemperature = value; }
		}
		public QtyPressure HydrostaticAfterPsia
		{
			get { return hydrostaticAfterPsia; }
			set { hydrostaticAfterPsia = value; }
		}
		public QtyPressure HydrostaticAfterPsig
		{
			get { return hydrostaticAfterPsig; }
			set { hydrostaticAfterPsig = value; }
		}
		public QtyMobility Mobility
		{
			get { return mobility; }
			set { mobility = value; }
		}
		public string Comments
		{
			get { return comments; }
			set { comments = value; }
		}
		public bool SampleTaken
		{
			get { return sampleTaken; }
			set { sampleTaken = value; }
		}
		public bool GasPoint
		{
			get { return gasPoint; }
			set { gasPoint = value; }
		}
		public int GasSeries
		{
			get { return gasSeries; }
			set { gasSeries = value; }
		}
		public string GasSeriesName
		{
			get { return gasSeriesName; }
			set { gasSeriesName = value; }
		}
		public bool OilPoint
		{
			get { return oilPoint; }
			set { oilPoint = value; }
		}
		public int OilSeries
		{
			get { return oilSeries; }
			set { oilSeries = value; }
		}
		public string OilSeriesName
		{
			get { return oilSeriesName; }
			set { oilSeriesName = value; }
		}
		public bool WaterPoint
		{
			get { return waterPoint; }
			set { waterPoint = value; }
		}
		public int WaterSeries
		{
			get { return waterSeries; }
			set { waterSeries = value; }
		}
		public string WaterSeriesName
		{
			get { return waterSeriesName; }
			set { waterSeriesName = value; }
		}
		public bool OutlierPoint
		{
			get { return outlierPoint; }
			set { outlierPoint = value; }
		}
		public int OutlierSeries
		{
			get { return outlierSeries; }
			set { outlierSeries = value; }
		}
		public string OutlierSeriesName
		{
			get { return outlierSeriesName; }
			set { outlierSeriesName = value; }
		}
		public DateTime? StartPumpoutTime
		{
			get { return startPumpoutTime; }
			set { startPumpoutTime = value; }
		}
		public DateTime? EndPumpoutTime
		{
			get { return endPumpoutTime; }
			set { endPumpoutTime = value; }
		}
		public QtyPressure MinimumPressurePsia
		{
			get { return minimumPressurePsia; }
			set { minimumPressurePsia = value; }
		}
		public QtyVolume VolumePumped
		{
			get { return volumePumped; }
			set { volumePumped = value; }
		}
		public QtyResistivity ResistivityInitial
		{
			get { return resistivityInitial; }
			set { resistivityInitial = value; }
		}
		public QtyResistivity ResistivityEnd
		{
			get { return resistivityEnd; }
			set { resistivityEnd = value; }
		}
		public bool VariableThrottle
		{
			get { return variableThrottle; }
			set { variableThrottle = value; }
		}
		public double ThrottleSetting
		{
			get { return throttleSetting; }
			set { throttleSetting = value; }
		}
		public DateTime? OpenToChamberTime
		{
			get { return openToChamberTime; }
			set { openToChamberTime = value; }
		}
		public DateTime? SealChamberTime
		{
			get { return sealChamberTime; }
			set { sealChamberTime = value; }
		}
		public QtyPressureGradient OilGradient
		{
			get { return oilGradient; }
			set { oilGradient = value; }
		}
		public int OilGradientSeries
		{
			get { return oilGradientSeries; }
			set { oilGradientSeries = value; }
		}
		public QtyPressureGradient GasGradient
		{
			get { return gasGradient; }
			set { gasGradient = value; }
		}
		public int GasGradientSeries
		{
			get { return gasGradientSeries; }
			set { gasGradientSeries = value; }
		}
		public QtyPressureGradient WaterGradient
		{
			get { return waterGradient; }
			set { waterGradient = value; }
		}
		public int WaterGradientSeries
		{
			get { return waterGradientSeries; }
			set { waterGradientSeries = value; }
		}
		public QtyPressureGradient HydroGradient
		{
			get { return hydroGradient; }
			set { hydroGradient = value; }
		}
		public string PretestResult
		{
			get { return pretestResult; }
			set { pretestResult = value; }
		}
		public string OfaColour
		{
			get { return ofaColour; }
			set { ofaColour = value; }
		}
		public string OfaFluidType
		{
			get { return ofaFluidType; }
			set { ofaFluidType = value; }
		}

        //Add YFC 20260326 == Add Property Header Type (Wireline atau LWD)
        //public string HeaderType
        //{
        //    get { return headerType ; }
        //    set { headerType = value; }
        //}

        [WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid WellID
        {
            get
            {
                return WirelineRun.WellID;
            }
        }
		#endregion
	}
}
