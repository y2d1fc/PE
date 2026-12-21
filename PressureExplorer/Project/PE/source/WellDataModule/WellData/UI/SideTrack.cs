using System;
using System.Collections;
using RWeb6.FW.Units;
using RWeb6.BO.Geography;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb.WellData.Interface;

namespace RWeb6.BO.WellData
{
    /// <summary>
    /// Represents a well sidetrack.
    /// </summary>
    public class SideTrack : BOBaseGuid, ISideTrack
    {

        #region Private members

        private IWell well;
        private ISideTrack parentHole;
        private bool isSideTrack;
        private QtyMDepth kickOffMD;
        private QtyMDepth kickOffTVD;
        private DateTime? kickOffDate;
        private QtyMDepth drillerMD;
        private QtyMDepth loggerMD;
        private QtyMDepth drillerTVD;
        private DateTime? dateTimeTD;
        private string maintenanceSource;
        private int sequence;
        private QtyMDepth plannedTD;
        private QtyMDepth plannedTVDSS;
        private QtyMDepth postDrillTD;
        private QtyMDepth postDrillTVDSS;
        private string primaryObjective;
        private string secondaryObjective;
        private string seismicReference;
        private Latitude latitude;
        private Longitude longitude;
        private DateTime? dateTDReached;
        private string playType;
        private double easting;
        private double northing;
        private IWellClassification purpose;
        private QtyLength plugbackTDMD;
        private string uwi;
        private string wellType;
        private AuditRecord auditRecord;
        private IList sideTracks;
        private IList wirelineSuites;
        private int id;

        #endregion

        #region Constructor

        public SideTrack()
        {
          wirelineSuites = new ArrayList();
        }

        #endregion

        #region Accessors

        #region Used by R-WEB 5

        [Browsable(false), DisplayName("Hole ID")]
        public int HoleID
        {
            get { return id; }
            set { id = value; }
        }

        [Follow()]
        [Browsable(true), DisplayName("Parent Hole")]
        public ISideTrack ParentHole
        {
          get { return parentHole; }
          set { parentHole = value; }
        }

        //[Browsable(false)]
        [DisplayName("Hole Type"), Reference(typeof(WellDataFacade), "GetWellTypes")]
        public string WellType
        {
            get { return wellType; }
            set { wellType = value; }
        }

        [Follow]
        [Browsable(false)]
        public IWellClassification Purpose
        {
            get { return purpose; }
            set { purpose = value; }
        }


      [DisplayName("Kick Off MD")]
      public QtyMDepth KickOffMD
      {
          get { return kickOffMD; }
          set { kickOffMD = value; }
      }

      [DisplayName("Kick Off TVD")]
      public QtyMDepth KickOffTVD
      {
          get { return kickOffTVD; }
          set { kickOffTVD = value; }
      }

      [DisplayName("Kick-Off Date Time")]
      public DateTime? KickOffDate
      {
          get { return kickOffDate; }
          set { kickOffDate = value; }
      }

      [DisplayName("TD Driller")]
      public QtyMDepth DrillerMD
      {
          get { return drillerMD; }
          set { drillerMD = value; }
      }

      [DisplayName("Total Depth Date Time")]
      public DateTime? DateTDReached
      {
          get { return dateTDReached; }
          set { dateTDReached = value; }
      }

      [DisplayName("TD Logger")]
      public QtyMDepth LoggerMD
      {
          get { return loggerMD; }
          set { loggerMD = value; }
      }

      [DisplayName("TD TVD Driller")]
      public QtyMDepth DrillerTVD
      {
          get { return drillerTVD; }
          set { drillerTVD = value; }
      }

        [Primary(), Browsable(true), DisplayName("Sidetrack #")]
        public int Sequence
        {
            get { return sequence; }
            set { sequence = value; }
        }

      #endregion

      [Follow()]
      [Browsable(false)]
      public IWell Well
      {
          get { return well; }
          set { well = value; }
      }

      [Primary(), DisplayName("Is Side Track")]
      [Browsable(false)]
      public bool IsSideTrack
    {
      get { return isSideTrack; }
      set { isSideTrack = value; }
    }

      [Browsable(false)]
      public DateTime? DateTimeTD
    {
      get { return dateTimeTD; }
      set { dateTimeTD = value; }
    }

      [Browsable(false)]
      public string MaintenanceSource
    {
      get { return maintenanceSource; }
      set { maintenanceSource = value; }
    }

      [Browsable(false)]
      public QtyMDepth PlannedTD
    {
      get { return plannedTD; }
      set { plannedTD = value; }
    }

      [Browsable(false)]
      public QtyMDepth PlannedTVDSS
    {
      get { return plannedTVDSS; }
      set { plannedTVDSS = value; }
    }

      [Browsable(false)]
      public QtyMDepth PostDrillTD
    {
      get { return postDrillTD; }
      set { postDrillTD = value; }
    }

      [Browsable(false)]
      public QtyMDepth PostDrillTVDSS
    {
      get { return postDrillTVDSS; }
      set { postDrillTVDSS = value; }
    }

      [Browsable(false)]
      public string PrimaryObjective
    {
      get { return primaryObjective; }
      set { primaryObjective = value; }
    }

      [Browsable(false)]
      public string SecondaryObjective
    {
      get { return secondaryObjective; }
      set { secondaryObjective = value; }
    }

      [Browsable(false)]
      public string SeismicReference
    {
      get { return seismicReference; }
      set { seismicReference = value; }
    }

      [Follow]
      [Browsable(false)]
      public Latitude Latitude
    {
      get { return latitude; }
      set { latitude = value; }
    }

      [Follow]
      [Browsable(false)]
      public Longitude Longitude
    {
      get { return longitude; }
      set { longitude = value; }
    }

      [Browsable(false)]
      public string PlayType
    {
      get { return playType; }
      set { playType = value; }
    }

      [Browsable(false)]
      public double Easting
    {
      get { return easting; }
      set { easting = value; }
    }

      [Browsable(false)]
      public double Northing
    {
      get { return northing; }
      set { northing = value; }
    }

      [Browsable(false)]
      public QtyLength PlugbackTDMD
    {
      get { return plugbackTDMD; }
      set { plugbackTDMD = value; }
    }

      [Browsable(false)]
      public string Uwi
    {
      get { return uwi; }
      set { uwi = value; }
    }

      //[Follow]
      [Browsable(false)]
      public AuditRecord AuditRecord
    {
      get { return auditRecord; }
      set { auditRecord = value; }
    }

      [Browsable(false)]
      public IList SideTracks
    {
      get { return sideTracks; }
      set { sideTracks = value; }
    }

      [Browsable(false)]
      public IList WirelineSuites
    {
      get { return wirelineSuites; }
      set { wirelineSuites = value; }
    }

      #endregion
  }
}
