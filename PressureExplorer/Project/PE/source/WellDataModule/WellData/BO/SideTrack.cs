using System;
using System.Collections;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.BO.Geography;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.WellData
{
    /// <summary>
    /// Represents a well sidetrack.
    /// </summary>
  public class SideTrack : BOBaseGuid, ISideTrack, IObjectDeletable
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
        private int id;

        #endregion

        #region Constructor

        public SideTrack()
        {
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
        [Browsable(true), DisplayName("Parent Hole")]//, Reference(typeof(WellDataFacade), "GetParentHoles", true, true)]
        public ISideTrack ParentHole
        {
          get { return parentHole; }
          set { parentHole = value; }
        }

        //[Browsable(false)]
        [Browsable(true),DisplayName("Sidetrack #")]//, Reference(typeof(WellDataFacade), "GetWellTypes", true, true)]
        public string WellType
        {
            get { return wellType; }
            set { wellType = value; }
        }

        [Follow()]
        [Browsable(true), DisplayName("Hole Type"), Reference(FacadeType= typeof(WellDataFacade), MethodName = "GetWellTypes")]
        public IWellClassification Purpose
        {
            get { return purpose; }
            set { purpose = value; }
        }

        [Browsable(true), DisplayName("UWI")]
        public string Uwi
        {
            get { return uwi; }
            set { uwi = value; }
        }

        [Browsable(true), DisplayName("Kick Off MD")]
        public QtyMDepth KickOffMD
        {
            get { return kickOffMD; }
            set { kickOffMD = value; }
        }

        [Browsable(true), DisplayName("Kick Off TVD")]
        public QtyMDepth KickOffTVD
        {
            get { return kickOffTVD; }
            set { kickOffTVD = value; }
        }

        [Browsable(true), DisplayName("Kick Off Date Time")]
        public DateTime? KickOffDate
        {
            get { return kickOffDate; }
            set { kickOffDate = value; }
        }

        [Browsable(true), DisplayName("TD Driller MD")]
        public QtyMDepth DrillerMD
        {
            get { return drillerMD; }
            set { drillerMD = value; }
        }

        [Browsable(true), DisplayName("TD Driller TVD")]
        public QtyMDepth DrillerTVD
        {
            get { return drillerTVD; }
            set { drillerTVD = value; }
        }
        
        [Browsable(true), DisplayName("Total Depth Date Time")]
        public DateTime? DateTDReached
        {
            get { return dateTDReached; }
            set { dateTDReached = value; }
        }

        [Browsable(true), DisplayName("TD Logger")]
        public QtyMDepth LoggerMD
        {
            get { return loggerMD; }
            set { loggerMD = value; }
        }

        #endregion

        [Browsable(false), DisplayName("Sequence")]
        public int Sequence
        {
            get { return sequence; }
            set { sequence = value; }
        }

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

        [WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid WellID
        {
            get
            {
                return well.ID;
            }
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
