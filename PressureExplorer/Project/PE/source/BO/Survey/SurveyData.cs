using System;
using System.Collections.Generic;
using System.Text;

using RWeb6.FW.Units;
using RWeb6.BO.Geography;
using RWeb6.BO.Survey.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Survey
{
    /// <summary>
    /// Represents a survey data taken from a station.
    /// </summary>
    [Serializable]
    public class SurveyData : BOBaseGuid
    {
        #region Variables

        private Survey _survey;
        private int? _sequence;
        private string _stationNo;
        private QtyMDepth _surveyDepth;
        private QtyAngle _inclination;
        private QtyAngle _azimuth;
        private QtyTVDepth _depthTVDRT;
        private QtyTVDepth _depthTVDSS;
        private QtyLength _localX;
        private QtyLength _localY;
        private double _easting; //Utm X
        private double _northing; //Utm Y
        private Latitude _latitude;
        private Longitude _longitude;

        private QtyCurvature _buldRate;
        private QtyCurvature _walkRate;
        private QtyCurvature _dls;

        private QtyLength _verticalSection;

        private string _surveyEntryType;
        private string _surveyPointType;

        //TODO: Implement audit trail
        //private Guid _dataSourceId;
        //private Guid _createdById;
        //private Guid _modifiedById;
        //private DateTime? _dateCreated;
        //private DateTime? _dateModified;

        private string _comments;
        private SurveyType _surveyType;
        private bool? _isCalculated;

        #endregion

        #region Constructor

        public SurveyData()
        {
            _survey = new Survey();
            _sequence = new int?();
            _stationNo = String.Empty;

            _surveyDepth = new QtyMDepth();
            _inclination = new QtyAngle();
            _azimuth = new QtyAngle();
            _depthTVDRT = new QtyTVDepth();
            _depthTVDSS = new QtyTVDepth();
            _localX = new QtyLength();
            _localY = new QtyLength();
            _easting = new double();
            _northing = new double();
            _latitude = new Latitude();
            _longitude = new Longitude();

            _buldRate = new QtyCurvature();
            _walkRate = new QtyCurvature();
            _dls = new QtyCurvature();

            _verticalSection = new QtyLength();

            _surveyEntryType = String.Empty;
            _surveyPointType = String.Empty;
       
            
            _comments = String.Empty;
            _surveyType = new SurveyType();
            _isCalculated = new bool?();

        }

        #endregion

        #region Properties

        public Survey Survey
        {
            get { return _survey; }
            set { _survey = value; }
        }

        public int? Sequence
        {
            get { return _sequence; }
            set { _sequence = value; }
        }

        public string StationNo
        {
            get { return _stationNo; }
            set { _stationNo = value; }
        }

        public QtyMDepth SurveyDepth
        {
            get { return _surveyDepth; }
            set { _surveyDepth = value; }
        }

        public QtyAngle Inclination
        {
            get { return _inclination; }
            set { _inclination = value; }
        }

        public QtyAngle Azimuth
        {
            get { return _azimuth; }
            set { _azimuth = value; }
        }

        public QtyTVDepth DepthTVDRT
        {
            get { return _depthTVDRT; }
            set { _depthTVDRT = value; }
        }

        public QtyTVDepth DepthTVDSS
        {
            get { return _depthTVDSS; }
            set { _depthTVDSS = value; }
        }

        public QtyLength LocalX
        {
            get { return _localX; }
            set { _localX = value; }
        }

        public QtyLength LocalY
        {
            get { return _localY; }
            set { _localY = value; }
        }

        public double Easting
        {
            get { return _easting; }
            set { _easting = value; }
        }

        public double Northing
        {
            get { return _northing; }
            set { _northing = value; }
        }

        public Latitude Latitude
        {
            get { return _latitude; }
            set { _latitude = value; }
        }

        public Longitude Longitude
        {
            get { return _longitude; }
            set { _longitude = value; }
        }

        public QtyCurvature BuildRate
        {
            get { return _buldRate; }
            set { _buldRate = value; }
        }

        public QtyCurvature WalkRate
        {
            get { return _walkRate; }
            set { _walkRate = value; }
        }

        public QtyCurvature Dls
        {
            get { return _dls; }
            set { _dls = value; }
        }

        public QtyLength VerticalSection
        {
            get { return _verticalSection; }
            set { _verticalSection = value; }
        }

        public string SurveyEntryType
        {
            get { return _surveyEntryType; }
            set { _surveyEntryType = value; }
        }

        public string SurveyPointType
        {
            get { return _surveyPointType; }
            set { _surveyPointType = value; }
        }



        public string Comments
        {
            get { return _comments; }
            set { _comments = value; }
        }

        public SurveyType SurveyType
        {
            get { return _surveyType; }
            set { _surveyType = value; }

        }

        public bool? IsCalculated
        {
            get { return _isCalculated; }
            set { _isCalculated = value; }

        }

        #endregion

    }
}
