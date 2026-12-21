using System;
using System.Collections;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.BO.Contractors;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;
using RWeb.Wireline.Interface;
using RWeb.Infrastructure.Module;


namespace RWeb6.BO.Wireline
{
  /// <summary>
  /// Represents a wireline.
  /// </summary>
  public class WirelineSuite : BOBaseGuid,IWirelineSuite, IObjectDeletable
  {
    #region Private members

    private ISideTrack sideTrack;
    private DateTime? date;
    private int sequence;
    private string suite;
    private string depthReference;
    private DateTime? dateStart;
    private DateTime? dateEnd;
    private ContractorTypeLink contractorTypeLink;
    private string engineers;
    private string witnesses;
    private QtyLength bitSize;
    private QtyMDepth drillersDepth;
    private QtyMDepth loggersDepth;
    private QtyMDepth drillersShoeDepth;
    private QtyMDepth loggersShoeDepth;
    private string surveyType;
    private QtyTemperature surfaceTemperature;
    private QtyTemperature seaBedTemperature;
    private QtyTemperature maxBHTTemperature;
    private QtyMDepth maxBHTDepth;
    private QtyTemperature exBHT;
    private string exBHTMethod;
    private double geoGradient; //TODO: Qty Temperature per length (what is the name of the class?)
    private QtyAngle maxDeviation;
    private QtyMDepth deviationDepth;
    private string unitNumber;
    private string unitType;
    private string holeProblems;
    private string comments;
    private QtyTVDepth loggersTVDepth;
    private IList wirelineRuns;
    private IList wirelineMuds;
    
    #endregion

    #region Constructor

      public WirelineSuite()
      {
          bitSize = new QtyMDepth();
          drillersDepth = new QtyMDepth();
          loggersDepth = new QtyMDepth();
          drillersShoeDepth = new QtyMDepth();
          loggersShoeDepth = new QtyMDepth();
          surfaceTemperature = new QtyTemperature();
          seaBedTemperature = new QtyTemperature();
          maxBHTTemperature = new QtyTemperature();
          maxBHTDepth = new QtyMDepth();
          exBHT = new QtyTemperature();
          deviationDepth = new QtyMDepth();
          loggersDepth = new QtyMDepth();
          drillersShoeDepth = new QtyMDepth();
          loggersShoeDepth = new QtyMDepth();
          surfaceTemperature = new QtyTemperature();
          seaBedTemperature = new QtyTemperature();
          maxBHTTemperature = new QtyTemperature();
          maxBHTDepth = new QtyMDepth();
          exBHT = new QtyTemperature();
          maxDeviation = new QtyAngle();
          deviationDepth = new QtyMDepth();
          loggersTVDepth = new QtyTVDepth();
          wirelineRuns = new ArrayList();
          wirelineMuds = new ArrayList();
      }

      public WirelineSuite(ISideTrack sideTrack):this()
      {
          this.sideTrack = sideTrack;
      }

    #endregion

    #region Accessors

    [Follow()]
    [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.WirelineSuite)]
    public ISideTrack SideTrack
    {
      get { return sideTrack; }
      set { sideTrack = value; }
    }

    [DisplayName("Date")]
    public DateTime? Date
    {
      get { return date; }
      set { date = (value.HasValue)?value.Value.Date:value; }
    }

    [Browsable(false)]
    public int Sequence
    {
      get { return sequence; }
      set { sequence = value; }
    }

    [Primary(), DisplayName("Suite Name")]
    public string Suite
    {
      get { return suite; }
      set 
      { 
          suite = StringTruncate(value, 25); 
      }
    }

      [DisplayName("Depth Reference")]
    public string DepthReference
    {
      get { return depthReference; }
      set 
      { 
          depthReference = StringTruncate(value, 30); 
      }
    }

      [DisplayName("Date Start")]
    public DateTime? DateStart
    {
      get { return dateStart; }
      set { dateStart = (value.HasValue) ? value.Value.Date : value; }
    }

      [DisplayName("Date End")]
    public DateTime? DateEnd
    {
      get { return dateEnd; }
      set { dateEnd = (value.HasValue) ? value.Value.Date : value; }
    }

      [DisplayName("Contractor Type Link")]
      [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.WirelineSuite)]
    public ContractorTypeLink ContractorTypeLink
    {
      get { return contractorTypeLink; }
      set { contractorTypeLink = value; }
    }

      [DisplayName("Engineers")]
    public string Engineers
    {
      get { return engineers; }
      set { engineers = value; }
    }

      [DisplayName("Witnesses")]
    public string Witnesses
    {
      get { return witnesses; }
      set { witnesses = value; }
    }

      [DisplayName("Bit Size")]
    public QtyLength BitSize
    {
      get { return bitSize; }
      set { bitSize = value; }
    }

      [DisplayName("Driller Depth")]
    public QtyMDepth DrillersDepth
    {
      get { return drillersDepth; }
      set { drillersDepth = value; }
    }

      [DisplayName("Loggers Depth")]
    public QtyMDepth LoggersDepth
    {
      get { return loggersDepth; }
      set { loggersDepth = value; }
    }

      [DisplayName("Drillers Shoe Depth")]
    public QtyMDepth DrillersShoeDepth
    {
      get { return drillersShoeDepth; }
      set { drillersShoeDepth = value; }
    }

      [DisplayName("Loggers Shoe Depth")]
    public QtyMDepth LoggersShoeDepth
    {
      get { return loggersShoeDepth; }
      set { loggersShoeDepth = value; }
    }

      [DisplayName("Survey Type")]
    public string SurveyType
    {
      get { return surveyType; }
      set 
      { 
          surveyType = StringTruncate(value, 50); 
      }
    }

      [DisplayName("Surface Temperature")]
    public QtyTemperature SurfaceTemperature
    {
      get { return surfaceTemperature; }
      set { surfaceTemperature = value; }
    }

      [DisplayName("Seabed Temperature")]
    public QtyTemperature SeaBedTemperature
    {
      get { return seaBedTemperature; }
      set { seaBedTemperature = value; }
    }

      [DisplayName("Max BHT Temperature")]
    public QtyTemperature MaxBHTTemperature
    {
      get { return maxBHTTemperature; }
      set { maxBHTTemperature = value; }
    }

      [DisplayName("Max BHT Depth")]
    public QtyMDepth MaxBHTDepth
    {
      get { return maxBHTDepth; }
      set { maxBHTDepth = value; }
    }

      [DisplayName("Ex-BHT")]
    public QtyTemperature ExBHT
    {
      get { return exBHT; }
      set { exBHT = value; }
    }

      [DisplayName("Ex-BHT Method")]
    public string ExBHTMethod
    {
      get { return exBHTMethod; }
      set { exBHTMethod = value; }
    }

      [DisplayName("Geo Gradient")]
    public double GeoGradient
    {
      get { return geoGradient; }
      set { geoGradient = value; }
    }

      [DisplayName("Max Deviation")]
    public QtyAngle MaxDeviation
    {
      get { return maxDeviation; }
      set { maxDeviation = value; }
    }

      [DisplayName("Deviation Depth")]
    public QtyMDepth DeviationDepth
    {
      get { return deviationDepth; }
      set { deviationDepth = value; }
    }

      [DisplayName("Unit Number")]
    public string UnitNumber
    {
      get { return unitNumber; }
      set 
      { 
          unitNumber = StringTruncate(value, 50); 
      }
    }

      [DisplayName("Drillers Shoe Depth")]
    public string UnitType
    {
      get { return unitType; }
      set 
      { 
          unitType = StringTruncate(value, 50); 
      }
    }

      [DisplayName("Drillers Shoe Depth")]
    public string HoleProblems
    {
      get { return holeProblems; }
      set { holeProblems = value; }
    }

      [DisplayName("Drillers Shoe Depth")]
    public string Comments
    {
      get { return comments; }
      set { comments = value; }
    }

      [DisplayName("Drillers Shoe Depth")]
    public QtyTVDepth LoggersTVDepth
    {
      get { return loggersTVDepth; }
      set { loggersTVDepth = value; }
    }

      [Browsable(false)]
    public IList WirelineRuns
    {
      get { return wirelineRuns; }
      set { wirelineRuns = value; }
    }
    
       [Browsable(false)]
    public IList WirelineMuds
    {
       get { return wirelineMuds; }
       set { wirelineMuds = value; }
    }


   [WellIDLocator(ThrowOnGuidEmptyValue = false)]
    public Guid WellID
    {
        get
        {
            return SideTrack.Well.ID;
        }
    }

    #endregion

    public override string ToString()
    {
      return suite;
    }

    #region IObjectDeletable Members

    public bool CanBeDeleted()
    {
      return wirelineMuds.Count == 0 && wirelineRuns.Count == 0;
    }

    public void CascadeDelete(string sessionKey)
    {
      ObjectDeleter od = new ObjectDeleter();
      foreach (WirelineMud wm in wirelineMuds)
      {
        od.CascadeDelete(sessionKey, wm);
      }
      foreach (WirelineRun wr in wirelineRuns)
      {
        od.CascadeDelete(sessionKey, wr);
      }
    }

    #endregion
  }
}
