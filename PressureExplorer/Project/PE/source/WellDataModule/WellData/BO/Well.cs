using System;
using System.Collections;
using System.ComponentModel;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.BO.Geography;
using RWeb6.BO.Contractors;
using RWeb6.FW.Persistence;
using RWeb6.FW.Administration;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.WellData
{
    /// <summary>
    /// Represents a well.
    /// </summary>
    /// <remarks>
    /// 07 Dec 2005	: Originally created by DI
    /// 16 Jan 2005 : Change parent from BOBase to BOBaseGuid
    /// 03 Jul 2006	: Change DateTime to Nullable.DateTime
    /// 04 Jul 2006	: Change some primitive type to QtyLength
    /// </remarks>

  public class Well : BOBaseGuid, IWell, IObjectDeletable
    {			
		#region Private members

        private DataSource dataSource;
        private IWellClassification status;
        private string wellName;
        private string costCode;
        private string contractOperator;
        private string field;
        private string permit;
        private string licenceNumber;
        private string state;
        private double easting;
        private double northing;
        private int utmZone;
        private string seismicReference;
        private string primaryObjective;
        private string secondaryObjective;
        private string playType;
		private QtyMDepth plannedTD;
        private QtyTVDepth plannedTVDSS;
        private QtyMDepth postDrillTD;
        private QtyTVDepth postDrillTVDSS;
        private QtyHeight permanentDatum;
        private QtyHeight rigKBAboveDatum;
        private QtyHeight rigRTAboveDatum;
        private QtyHeight glElevation;
        private QtyMDepth waterDepth;
		private DateTime? dateOnLocation;
		private DateTime? spudDate;
		private DateTime? dateTDReached;
        private string paOrComplete;
		private DateTime? dateFinished;
		private DateTime? dateOffContract;
        private string rigName;
        private string rigType;
        private QtyMDepth plugbackTDMD;
        //private string geologicalSummary;
        //private string drillingSummary;
        private bool archiveFlag;
        private bool qcFlag;
		private DateTime? dateOnContract;
		private IWellClassification purpose;
		private ContractorTypeLink contractorTypeLink;
        private IWellElevation wellElevation;
        private string countryID;
		private Country country;
		private GeoLocation geoLocation;
        private string uwi;
        private string api;
        private string county;
        private string province;
        private string location;
        private bool offShore;
        private decimal afeAmount;
        private IProject project;
        private IPlatformSlot platformSlot;
		private double totalCost;
		private double averageCost;
		private IList sideTracks;

		#endregion
				
		#region Constructor

		public Well()
		{			
			plannedTD = new QtyMDepth();
			plannedTVDSS = new QtyTVDepth();
			postDrillTD = new QtyMDepth();
			postDrillTVDSS = new QtyTVDepth();
			permanentDatum = new QtyHeight();
			rigKBAboveDatum = new QtyHeight();
			rigRTAboveDatum = new QtyHeight();
			glElevation = new QtyHeight();
			waterDepth = new QtyMDepth();
			plugbackTDMD = new QtyMDepth();
            sideTracks = new ArrayList();
		}

		#endregion

        #region Accessors

		[Browsable(false)]
        public DataSource DataSource
        {
            get { return dataSource; }
            set { dataSource = value; }
        }

      [Follow(), Browsable(true)]
        public IWellClassification Status
        {
            get { return status; }
            set { status = value; }
        }

		[Browsable(true), Primary(), DisplayName("Well Name"), Category("Well Information")]
        public string WellName
        {
            get { return wellName; }
            set 
            { 
                wellName = StringTruncate(value, 50); 
            }
        }

        [Browsable(true), DisplayName("Cost Code")]
        public string CostCode
        {
            get { return costCode; }
            set { costCode = value; }
        }

      [Browsable(true), DisplayName("Contract Operator"), Category("Well Information")]
        public string ContractOperator
        {
            get { return contractOperator; }
            set 
            { 
                contractOperator = StringTruncate(value, 50); 
            }
        }

      [Browsable(true), DisplayName("Field")]
        public string Field
        {
            get { return field; }
            set 
            {
                field = StringTruncate(value, 50);
            }
        }

      [Browsable(true), DisplayName("Permit")]
        public string Permit
        {
            get { return permit; }
            set 
            {
                permit = StringTruncate(value, 50); 
            }
        }

      [Browsable(true), DisplayName("Licence Number")]
        public string LicenceNumber
        {
            get { return licenceNumber; }
            set 
            {
                licenceNumber = StringTruncate(value, 50); 
            }
        }

      [Browsable(true), DisplayName("State")]
        public string State
        {
            get { return state; }
            set 
            {
                state = StringTruncate(value, 50); 
            }
        }

      [Browsable(true), DisplayName("Easting"), Category("Location")]
        public double Easting
        {
            get { return easting; }
            set { easting = value; }
        }

      [Browsable(true), DisplayName("Northing"), Category("Location")]
        public double Northing
        {
            get { return northing; }
            set { northing = value; }
        }

      [Browsable(true), DisplayName("UTM Zone"), Category("Location")]
        public int UtmZone
        {
            get { return utmZone; }
            set { utmZone = value; }
        }

      [Browsable(true), DisplayName("Seismic Reference"), Category("Location")]
        public string SeismicReference
        {
            get { return seismicReference; }
            set { seismicReference = value; }
        }

      [Browsable(true), DisplayName("Primary Objective"), Category("Objectives")]
        public string PrimaryObjective
        {
            get { return primaryObjective; }
            set { primaryObjective = value; }
        }

      [Browsable(true), DisplayName("Secondary Objective"), Category("Objectives")]
        public string SecondaryObjective
        {
            get { return secondaryObjective; }
            set { secondaryObjective = value; }
        }

      [Browsable(true), DisplayName("Play Type"), Category("Objectives")]
        public string PlayType
        {
            get { return playType; }
            set { playType = value; }
        }

      [Browsable(true), DisplayName("Planned TD"), Category("Depths")]
		public QtyMDepth PlannedTD
		{
			get { return plannedTD; }
			set { plannedTD = value; }
		}

      [Browsable(true), DisplayName("Planned TVDSS"), Category("Depths")]
        public QtyTVDepth PlannedTVDSS
        {
            get { return plannedTVDSS; }
            set { plannedTVDSS = value; }
        }

      [Browsable(true), DisplayName("Post Drill TD"), Category("Depths")]
        public QtyMDepth PostDrillTD
        {
            get { return postDrillTD; }
            set { postDrillTD = value; }
        }

      [Browsable(true), DisplayName("Post Drill TVDSS"), Category("Depths")]
        public QtyTVDepth PostDrillTVDSS
        {
            get { return postDrillTVDSS; }
            set { postDrillTVDSS = value; }
        }

      [Browsable(true), DisplayName("Permanent Datum"), Category("Elevations")]
        public QtyHeight PermanentDatum
        {
            get { return permanentDatum; }
            set { permanentDatum = value; }
        }

      [Browsable(true), DisplayName("Rig KB Above Datum"), Category("Elevations")]
        public QtyHeight RigKBAboveDatum
        {
            get { return rigKBAboveDatum; }
            set 
            { 
                rigKBAboveDatum = value;
                if (rigKBAboveDatum != null) rigKBAboveDatum.ValueChanged += rigKBAboveDatum_ValueChanged;
            }
        }

      [Browsable(true), DisplayName("Rig RT Above Datum"), Category("Elevations")]
        public QtyHeight RigRTAboveDatum
        {
            get { return rigRTAboveDatum; }
            set { rigRTAboveDatum = value; }
        }

      [Browsable(true), DisplayName("Gl Elevation"), Category("Elevations")]
        public QtyHeight GlElevation
        {
            get { return glElevation; }
            set { glElevation = value; }
        }

      [Browsable(true), DisplayName("Water Depth"), Category("Elevations")]
        public QtyMDepth WaterDepth
        {
            get { return waterDepth; }
            set 
			{ 
				waterDepth = value; 
				if(waterDepth != null)
				{
					offShore = waterDepth.SIValue > 0;
				}
			}
        }

      [Browsable(true), DisplayName("Date on Location"), Category("Dates")]
        public DateTime? DateOnLocation
        {
            get { return dateOnLocation; }
            set { dateOnLocation = value; }
        }

      [Browsable(true), DisplayName("Spud Date"), Category("Dates")]
        public DateTime? SpudDate
        {
            get { return spudDate; }
            set { spudDate = value; }
        }

      [Browsable(true), DisplayName("Date TD Reached"), Category("Dates")]
        public DateTime? DateTDReached
        {
            get { return dateTDReached; }
            set { dateTDReached = value; }
        }

      [Browsable(true), DisplayName("Pa or Complete")]
        public string PaOrComplete
        {
            get { return paOrComplete; }
            set { paOrComplete = value; }
        }

      [Browsable(true), DisplayName("Date Finished"), Category("Dates")]
        public DateTime? DateFinished
        {
            get { return dateFinished; }
            set { dateFinished = value; }
        }

      [Browsable(true), DisplayName("Date Off Contract"), Category("Dates")]
        public DateTime? DateOffContract
        {
            get { return dateOffContract; }
            set { dateOffContract = value; }
        }

      [Browsable(true), DisplayName("Rig Name")]
        public string RigName
        {
            get { return rigName; }
            set { rigName = value; }
        }

      [Browsable(true), DisplayName("Rig Type")]
        public string RigType
        {
            get { return rigType; }
            set { rigType = value; }
        }

      [Browsable(true), DisplayName("Plugback TDMD")]
        public QtyMDepth PlugbackTDMD
        {
            get { return plugbackTDMD; }
            set { plugbackTDMD = value; }
        }

      //[Browsable(true), DisplayName("Geological Summary")] //[Browsable(false)]
      //  public string GeologicalSummary
      //  {
      //      get { return geologicalSummary; }
      //      set { geologicalSummary = value; }
      //  }

      //[Browsable(true), DisplayName("Drilling Summary")] //[Browsable(false)]
      //  public string DrillingSummary
      //  {
      //      get { return drillingSummary; }
      //      set { drillingSummary = value; }
      //  }

      [Browsable(true), DisplayName("Archive Flag")]
        public bool ArchiveFlag
        {
            get { return archiveFlag; }
            set { archiveFlag = value; }
        }

      [Browsable(true), DisplayName("QC Flag")]
        public bool QcFlag
        {
            get { return qcFlag; }
            set { qcFlag = value; }
        }

      [Browsable(true), DisplayName("DateOnContract"), Category("Dates")]
        public DateTime? DateOnContract
        {
            get { return dateOnContract; }
            set { dateOnContract = value; }
        }

      [Browsable(true), DisplayName("Objective"), Category("Objectives")]
        public IWellClassification Purpose
        {
            get { return purpose; }
            set { purpose = value; }
        }
		
        [Browsable(false)]
		public GeoLocation GeoLocation
		{
			get { return geoLocation; }
			set	{ geoLocation = value; }
		}		
		
        [Browsable(false)]
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.Well)]
        public ContractorTypeLink ContractorTypeLink
		{
			get { return contractorTypeLink; }
			set { contractorTypeLink = value; }
        }

      [Browsable(true), Follow(), Category("Elevations")]
        public IWellElevation WellElevation
        {
            get { return wellElevation; }
            set { wellElevation = value; }
        }
       
        [Browsable(false)]
        public string CountryID
        {
            get { return countryID; }
            set { countryID = value; }
        }

      [Browsable(true), Follow(), Category("Well Information")]
		public Country Country
		{
			get { return country; }
			set { country = value; }
		}

      [Browsable(true), Category("Well Information")]
        public string Uwi
        {
            get { return uwi; }
            set 
            {
                uwi = StringTruncate(value, 20); 
            }
        }

      [Browsable(true), Category("Well Information")]
        public string Api
        {
            get { return api; }
            set 
            {
                api = StringTruncate(value, 20); 
            }
        }

      [Browsable(true), Category("County")]
        public string County
        {
            get { return county; }
            set 
            {
                county = StringTruncate(value, 30);
            }
        }

      [Browsable(true), Category("Province")]
        public string Province
        {
            get { return province; }
            set 
            {
                province = StringTruncate(value, 30); 
            }
        }

      [Browsable(true), Category("Location")]
        public string Location
        {
            get { return location; }
            set 
            {
                location = StringTruncate(value, 30);
            }
        }

      [Browsable(true), DisplayName("Offshore")]
        public bool OffShore
        {
            get { return offShore; }
            set { offShore = value; }
        }

      [Browsable(true), DisplayName("Afe Amount")]
        public decimal AfeAmount
        {
            get { return afeAmount; }
            set { afeAmount = value; }
        }

        [Follow()]
        public IProject Project
        {
            get { return project; }
            set { project = value; }
        }

      [Browsable(true), Follow(), Category("Well Information")]
        public IPlatformSlot PlatformSlot
        {
            get { return platformSlot; }
            set { platformSlot = value; }
        }

      [Browsable(true), DisplayName("Total Cost")]
		public double TotalCost
		{
			get { return totalCost; }
			set { totalCost = value; }
		}

      [Browsable(true), DisplayName("Average Cost")]
		public double AverageCost
		{
			get { return averageCost; }
			set { averageCost = value; }
		}
		
        [Browsable(false)] //[Browsable(true)]
		public IList SideTracks
		{
			get { return sideTracks; }
			set { sideTracks = value; }
		}

      [WellIDLocator(ThrowOnGuidEmptyValue=false)]
    public Guid WellID
      {
        get
        {
          return this.ID;
        }
      }

        #endregion

        #region Event Handlers

        private void rigKBAboveDatum_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("RigKBAboveDatum");
        }

        #endregion

        #region Public methods

        public override string ToString()
		{
			return wellName;
		}

		public SideTrack GetMainSideTrack()
		{
			foreach(SideTrack st in sideTracks)
			{
				if(!st.IsSideTrack && st.WellType == "Main")
				{
					return st;
				}
			}
			return null;
		}
        
		#endregion

    #region IObjectDeletable Members

    public bool CanBeDeleted()
    {
      return SideTracks.Count == 0;
    }

    public void CascadeDelete(string sessionKey)
    {
      ObjectDeleter od = new ObjectDeleter();
      foreach (ISideTrack st in SideTracks)
      {
        od.CascadeDelete(sessionKey, st);
      }
    }

    #endregion
  }
}
