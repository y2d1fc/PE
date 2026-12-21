using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Units;
using RWeb6.BO.WellData;
using RWeb6.BO.Contractors;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;

namespace RWeb6.BO.Survey
{
  /// <summary>
  /// Represents a survey.
  /// </summary>
  /// <history>
  /// [Dany]              Created
  /// [fani]  12/03/2007  Modified
  /// </history>
  [Serializable]
  public class Survey : BOBaseGuid
  {
    #region Variables

    private IWell _well;
    private ISideTrack _sideTrack;

    private string _surveyName;
    private bool? _isDefinitive;
    private string _northReference;
    private DateTime? _surveyDate;
    private string _dlsMethod;
    private Contractor _serviceCompany;
    private bool? _isSingleShot;
    private QtyMDepth _topDepthMDRT;
    private QtyMDepth _baseDepthMDRT;
    private QtyTVDepth _topDepthTVDRT;
    private QtyTVDepth _baseDepthTVDRT;
    private QtyLength _clDogLeg;
    private string _surveyCalculationMethod;
    private SurveyType _surveyType;

    //TODO: Add surveyConfFactId variable to Survey Class, but first find out what is the usage of this field in the table 
    //private Guid _surveyConfFactId; 

    private QtyAngle _magneticDeclination;
    private QtyAngle _verticalSectionAzimuth;
    private QtyMDepth _tiePointMD;
    private QtyTVDepth _tiePointTVD;
    private QtyLength _tiePointXOffset;
    private QtyLength _tiePointYOffset;
    private QtyAngle _tiePointInclination;
    private QtyAngle _tiePointAzimuth;
    private string _jobNo;
    private string _remarks;

    private IList _surveyDataList;

    //TODO: Implement audit trail for Survey data

    //private Guid _createdById;
    //private Guid _modifiedById;
    //private DateTime? _dateCreated;
    //private DateTime? _dateModified;



    #endregion

    #region Constructor

    public Survey()
    {
      _well = new Well();
      _sideTrack = new SideTrack();
      _surveyName = string.Empty;
      _isDefinitive = new bool?();
      _northReference = string.Empty;
      _surveyDate = new DateTime?();
      _dlsMethod = string.Empty;
      _serviceCompany = new Contractor();
      _isSingleShot = new bool?();

      _topDepthMDRT = new QtyMDepth();
      _baseDepthMDRT = new QtyMDepth();
      _topDepthTVDRT = new QtyTVDepth();
      _baseDepthTVDRT = new QtyTVDepth();
      _clDogLeg = new QtyLength();

      _surveyCalculationMethod = string.Empty;
      _surveyType = new SurveyType();


      _magneticDeclination = new QtyAngle();
      _verticalSectionAzimuth = new QtyAngle();
      _tiePointMD = new QtyMDepth();
      _tiePointTVD = new QtyTVDepth();
      _tiePointXOffset = new QtyLength();
      _tiePointYOffset = new QtyLength();
      _tiePointInclination = new QtyAngle();
      _tiePointAzimuth = new QtyAngle();

      _remarks = string.Empty;
      _jobNo = string.Empty;

      _surveyDataList = new ArrayList();
    }

    #endregion

    #region Properties

    public IWell Well
    {
      get { return _well; }
      set { _well = value; }
    }

    public ISideTrack SideTrack
    {
      get { return _sideTrack; }
      set { _sideTrack = value; }
    }

    public string SurveyName
    {
      get { return _surveyName; }
      set { _surveyName = value; }
    }

    public bool? IsDefinitive
    {
      get { return _isDefinitive; }
      set { _isDefinitive = value; }
    }

    public string NorthReference
    {
      get { return _northReference; }
      set { _northReference = value; }
    }

    public DateTime? SurveyDate
    {
      get { return _surveyDate; }
      set { _surveyDate = value; }
    }

    public string DlsMethod
    {
      get { return _dlsMethod; }
      set { _dlsMethod = value; }
    }

    public Contractor ServiceCompany
    {
      get { return _serviceCompany; }
      set { _serviceCompany = value; }
    }

    public bool? IsSingleShot
    {
      get { return _isSingleShot; }
      set { _isSingleShot = value; }
    }

    public QtyMDepth TopDepthMDRT
    {
      get { return _topDepthMDRT; }
      set { _topDepthMDRT = value; }
    }

    public QtyMDepth BaseDepthMDRT
    {
      get { return _baseDepthMDRT; }
      set { _baseDepthMDRT = value; }
    }

    public QtyTVDepth TopDepthTVDRT
    {
      get { return _topDepthTVDRT; }
      set { _topDepthTVDRT = value; }
    }

    public QtyTVDepth BaseDepthTVDRT
    {
      get { return _baseDepthTVDRT; }
      set { _baseDepthTVDRT = value; }
    }

    public QtyLength ClDogLeg
    {
      get { return _clDogLeg; }
      set { _clDogLeg = value; }
    }

    public string SurveyCalculationMethod
    {
      get { return _surveyCalculationMethod; }
      set { _surveyCalculationMethod = value; }
    }

    public SurveyType SurveyType
    {
      get { return _surveyType; }
      set { _surveyType = value; }
    }

    public QtyAngle MagneticDeclination
    {
      get { return _magneticDeclination; }
      set { _magneticDeclination = value; }
    }

    public QtyAngle VerticalSectionAzimuth
    {
      get { return _verticalSectionAzimuth; }
      set { _verticalSectionAzimuth = value; }
    }

    public QtyMDepth TiePointMD
    {
      get { return _tiePointMD; }
      set { _tiePointMD = value; }
    }

    public QtyTVDepth TiePointTVD
    {
      get { return _tiePointTVD; }
      set { _tiePointTVD = value; }
    }

    public QtyLength TiePointXOffset
    {
      get { return _tiePointXOffset; }
      set { _tiePointXOffset = value; }
    }

    public QtyLength TiePointYOffset
    {
      get { return _tiePointYOffset; }
      set { _tiePointYOffset = value; }
    }

    public QtyAngle TiePointInclination
    {
      get { return _tiePointInclination; }
      set { _tiePointInclination = value; }
    }

    public QtyAngle TiePointAzimuth
    {
      get { return _tiePointAzimuth; }
      set { _tiePointAzimuth = value; }
    }

    public string Remarks
    {
      get { return _remarks; }
      set { _remarks = value; }
    }

    public string JobNo
    {
      get { return _jobNo; }
      set { _jobNo = value; }
    }


    public IList SurveyDataList
    {
      get
      {
        if (_surveyDataList == null)
        {
          SurveyFacade sf = new SurveyFacade();
          //TODO: 20090909 Review this session key
          _surveyDataList = sf.GetSurveyData(Guid.NewGuid().ToString(), this);
        }
        return _surveyDataList;
      }
      set { _surveyDataList = value; }
    }

    #endregion

    #region Public methods
    /// <summary>
    /// Interpolate TVD for given MD.
    /// </summary>
    /// <param name="hole"></param>
    /// <param name="md"></param>
    /// <returns></returns>
    public QtyTVDepth Interpolate(QtyMDepth md)
    {
      // Instantiate global class of COM object and set its properties
      PDSISCalc.cSurveyGlobals g = new PDSISCalc.cSurveyGlobalsClass();
      g.SurveyMethod = 0; // Minimum curvature
      g.VerticalSectionAzimuth = VerticalSectionAzimuth.GetValue().GetValueOrDefault();
      g.DogLegDistance = ClDogLeg.GetValue().GetValueOrDefault();
      g.DogLegUnit = 0;
      if (ClDogLeg.Unit.UnitName == "m")
      {
        g.DogLegDistance = 30;
      }
      else
      {
        g.DogLegDistance = 100;
        g.DogLegUnit = 1;
      }

      // Get point above and below given depth
      SurveyData sda = GetSurveyDataAbove(md);
      PDSISCalc.cSurveyPoint pa = createSurveyPoint(sda);
      SurveyData sdb = GetSurveyDataBelow(md);
      PDSISCalc.cSurveyPoint pb = createSurveyPoint(sdb);
      int northingFactor = (pa.Northing < 0 || pb.Northing < 0) ? -1 : 1;

      // Do interpolation
      PDSISCalc.Functions f = new PDSISCalc.FunctionsClass();
      PDSISCalc.cSurveyPoint newPoint = null;
      short depthType = 0; double depth = md.GetValue().GetValueOrDefault();
      int result = f.Interpolate(ref depth, ref depthType, ref pa, ref pb, ref newPoint);

      // Throw exception if calculation failed
      if (result != 0 || newPoint == null)
      {
        throw new RWeb6Exception("Unable to calculate TVD from entered MD.");
      }

      newPoint.Northing = newPoint.Northing * northingFactor;

      // Convert interpolated depth to QtyTVDepth and return
      QtyTVDepth tvd = new QtyTVDepth();
      tvd.Unit = md.Unit;
      tvd.SetValue(newPoint.TrueVerticalDepth); // - hole.Well.RigRTAboveDatum.GetValue()); // TODO: please check again
      return tvd;
    }


    //TODO: Review this method (GetSurveyDataAbove)
    /// <summary>
    /// Return SurveyData above given MD.
    /// </summary>
    /// <param name="md"></param>
    /// <returns></returns>
    public SurveyData GetSurveyDataAbove(QtyMDepth md)
    {
      if (SurveyDataList.Count == 0)
      {
        return null;
      }

      // Since SurveyData ordered from shallowest to deepest, we should move backward
      for (int i = SurveyDataList.Count - 1; i >= 0; i--)
      {
        if (((SurveyData)SurveyDataList[i]).SurveyDepth.SIValue < md.SIValue)
        {
          return (SurveyData)SurveyDataList[i];
        }
      }

      return null;
    }

    //TODO: Review this method (GetSurveyDataBelow)
    /// <summary>
    /// Return SurveyData below given MD.
    /// </summary>
    /// <param name="md"></param>
    /// <returns></returns>
    public SurveyData GetSurveyDataBelow(QtyMDepth md)
    {
      if (SurveyDataList.Count == 0)
      {
        return null;
      }

      for (int i = 0; i < SurveyDataList.Count; i++)
      {
        if (((SurveyData)SurveyDataList[i]).SurveyDepth.SIValue > md.SIValue)
        {
          return (SurveyData)SurveyDataList[i];
        }
      }

      return null;
    }

    #endregion

    #region Private utility for interpolation using RWeb5 COM object

    /// <summary>
    /// Return an instance PDSISCalc.cSurveyPoint for given SurveyData.
    /// </summary>
    /// <param name="sd"></param>
    /// <returns></returns>
    private PDSISCalc.cSurveyPoint createSurveyPoint(SurveyData sd)
    {
      PDSISCalc.cSurveyPoint sp = new PDSISCalc.cSurveyPointClass();
      sp.MeasuredDepth = sd.SurveyDepth.GetValue().GetValueOrDefault();
      sp.Inclination = sd.Inclination.GetValue().GetValueOrDefault();
      sp.Azimuth = sd.Azimuth.GetValue().GetValueOrDefault();
      sp.TrueVerticalDepth = sd.DepthTVDRT.GetValue().GetValueOrDefault();
      sp.VerticalSection = sd.VerticalSection.GetValue().GetValueOrDefault();
      sp.NorthSouth = sd.LocalY.GetValue().GetValueOrDefault();
      sp.EastWest = sd.LocalX.GetValue().GetValueOrDefault();

      // TODO: WalkRate, BuildRate, Dls, 
      sp.Northing = Math.Abs(sd.Northing);
      sp.Easting = Math.Abs(sd.Easting);
      return sp;
    }

    #endregion
  }
}
