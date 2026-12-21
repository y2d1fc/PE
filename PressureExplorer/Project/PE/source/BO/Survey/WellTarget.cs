using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb6.BO.WellData;
using RWeb6.BO.Geography;
using FW.Persistence.Interface;

namespace RWeb6.BO.Survey
{
    //public enum TargetGeometry : int
    //{
    //    Circle = 1,
    //    Polygon = 2
    //}
    //public enum TargetNorthSouth
    //{
    //    N,
    //    S
    //}
    //public enum TargetEastWest
    //{
    //    E,
    //    W
    //}
    //public enum WellTargetPath
    //{
    //    Vertical,
    //    Deviated
        
    //}

    public class WellTarget : BOBaseGuid, IDeleteable
    {
        public WellTarget() { }

        private ISideTrack sideTrack;
        private string type;
        private string target_Name;
        private string tolerance;
        private string seismic_Reference;
        private double angle;
       
        private int geometryTypeCode;
        private int? seq;

        private QtyLength target_tvd;
        private QtyLength easting;
        private QtyLength northing;
        private QtyLength intersect_Easting;
        private QtyLength intersect_Northing;
        private QtyLength target_md;

        private Latitude _latitude;
        private Longitude _longitude;

        private string nS;
      
        private string eW;

     

        //private QtyPlaneAngle lat_deg;

        [Follow, DisplayName("SideTrack"), Browsable(false)]
        public ISideTrack SideTrack
        {
            get { return sideTrack; }
            set { sideTrack = value; }
        }

        //[DisplayName("Type"), Browsable(true)]
        [Browsable(false)]
        public string Type
        {
            get 
            { 
                return type; 
            }
            set 
            { 
                type = value; 
            }
        }

        [DisplayName("Type"), Browsable(true), Reference()]
        public RWeb6.BO.Survey.WellTargetsEnum.WellTargetPath? TypeOnGrid
        {
            get
            {
                //return (TargetGeometry)geometryTypeCode;
                if (type == "D")
                {
                    return RWeb6.BO.Survey.WellTargetsEnum.WellTargetPath.Deviated;
                }
                if (type == "V")
                {
                    return RWeb6.BO.Survey.WellTargetsEnum.WellTargetPath.Vertical;
                }
                return null; 
            }
            set
            {
                if (value ==  RWeb6.BO.Survey.WellTargetsEnum.WellTargetPath.Deviated)
                {
                    type = "D";
                }
                else if (value == RWeb6.BO.Survey.WellTargetsEnum.WellTargetPath.Vertical)
                {
                    type = "V";
                }
                else
                {
                    type = string.Empty;
                }
                 
                //geometryTypeCode = (string)value;
            }
        }

        [Browsable(false)]
        public string NS
        {
            get { return nS; }
            set { nS = value; }
        }

        [Browsable(false)]
        public string EW
        {
            get { return eW; }
            set { eW = value; }
        }
        [DisplayName("North South"), Browsable(true), Reference()]
        public RWeb6.BO.Survey.WellTargetsEnum.TargetNorthSouth NSOnGrid
        {
            get
            {
                //return (TargetGeometry)geometryTypeCode;
                if (Latitude.NorthSouth == "N")
                {
                    return RWeb6.BO.Survey.WellTargetsEnum.TargetNorthSouth.N;
                }
                else
                {
                    return RWeb6.BO.Survey.WellTargetsEnum.TargetNorthSouth.S;
                }
            }
            set
            {
                if (value == RWeb6.BO.Survey.WellTargetsEnum.TargetNorthSouth.N)
                {
                    nS = "N";
                }
                else 
                {
                    nS = "S";
                }
             
            }
        }
        [DisplayName("East West"), Browsable(true), Reference()]
        public RWeb6.BO.Survey.WellTargetsEnum.TargetEastWest EWOnGrid
        {
            get
            {
                if (Longitude.EastWest == "E")
                {
                    return RWeb6.BO.Survey.WellTargetsEnum.TargetEastWest.E;
                }
                else
                {
                    return RWeb6.BO.Survey.WellTargetsEnum.TargetEastWest.W;
                }
                //return null;
            }
            set
            {
                if (value == RWeb6.BO.Survey.WellTargetsEnum.TargetEastWest.E)
                {
                    eW = "E";
                }
                else 
                {
                    eW = "W";
                }
            
            }
        }
   
        [Primary(), DisplayName("Target Name"), Browsable(true)]
        public string Target_Name
        {
            get { return target_Name; }
            set { target_Name = value; }
        }

        [DisplayName("Target Tolerance"), Browsable(true)]
        public string Tolerance
        {
            get { return tolerance; }
            set { tolerance = value; }
        }

        [DisplayName("Seismic Reference"), Browsable(true)]
        public string Seismic_Reference
        {
            get { return seismic_Reference; }
            set { seismic_Reference = value; }
        }

        [DisplayName("Intersection Angle"), Browsable(true)]
        public double Angle
        {
            get { return angle; }
            set { angle = value; }
        }

        [Browsable(false)]
        public int GeometryTypeCode
        {
            get { return geometryTypeCode; }
            set { geometryTypeCode = value; }
        }

        [DisplayName("Target Geometry"), Browsable(true), Reference() ]
        public RWeb6.BO.Survey.WellTargetsEnum.TargetGeometry GeometryTypeCodeOnGrid
        {
            get
            {
                return (RWeb6.BO.Survey.WellTargetsEnum.TargetGeometry)geometryTypeCode;
            }
            set 
            { 
                geometryTypeCode = (int)value; 
            }
        }

        [DisplayName("Seq"), Browsable(false)]
        public int? Seq
        {
            get { return seq; }
            set { seq = value; }
        }

  
        [DisplayName("Target TVD"), Browsable(true)]
        public QtyLength Target_tvd
        {
            get { return target_tvd; }
            set { target_tvd = value; }
        }

        [DisplayName("Target Easting"), Browsable(true)]
        public QtyLength Easting
        {
            get { return easting; }
            set { easting = value; }
        }

        [DisplayName("Target Northing"), Browsable(true)]
        public QtyLength Northing
        {
            get { return northing; }
            set { northing = value; }
        }

        [DisplayName("Intersect Easting"), Browsable(true)]
        public QtyLength Intersect_Easting
        {
            get { return intersect_Easting; }
            set { intersect_Easting = value; }
        }

        [DisplayName("Intersect Northing"), Browsable(true)]
        public QtyLength Intersect_Northing
        {
            get { return intersect_Northing; }
            set { intersect_Northing = value; }
        }

        [DisplayName("Target MD"), Browsable(true)]
        public QtyLength Target_md
        {
            get { return target_md; }
            set { target_md = value; }
        }

        //[DisplayName("Target Latitude"), Browsable(false)]
        [Browsable(false),Follow()]
        public Latitude Latitude
        {
            get { return _latitude; }
            set { _latitude = value; }
        }
        //[Browsable(true), Follow()]
        [DisplayName("Target Latitude Deg"), Category("Latitude"), Browsable(true)]
        public int? LatDeg
        {
            get
            {
                return (int)Latitude.Degree;
            }
            set
            {
                Latitude.Degree = (int)value;
            }
        }
        [DisplayName("Target Latitude Min"), Category("Latitude"), Browsable(true)]
        public int? LatMin
        {
            get
            {
                return (int)Latitude.Minute;
            }
            set
            {

                Latitude.Minute = (int)value;
            }
        }
        [DisplayName("Target Latitude Sec"), Category("Latitude"), Browsable(true)]
        public double? LatSec
        {
            get
            {
                return (double)Latitude.Second;
            }
            set
            {
                Latitude.Second = (double)value;
            }
        }

  
        [Browsable(false), Follow()]
        public Longitude Longitude
        {
            get { return _longitude; }
            set { _longitude = value; }
        }

        [DisplayName("Target Longitude Deg"), Category("Longitude"), Browsable(true)]
        public int LongDeg
        {
            get
            {
                return (int)Longitude.Degree;
            }
            set
            {
                Longitude.Degree = (int)value;
            }
        }
        [DisplayName("Target Longitude Min"), Category("Longitude"), Browsable(true)]
        public int LongMin
        {
            get
            {
                return (int)Longitude.Minute;
            }
            set
            {
                Longitude.Minute = (int)value;
            }
        }
        [DisplayName("Target Longitude Sec"), Category("Longitude"), Browsable(true)]
        public double LongSec
        {
            get
            {
                return (double)Longitude.Second;
            }
            set
            {
                Longitude.Second = (double)value;
            }
        }

        #region IDeleteable Members

        public void Delete()
        {
            try
            {
                SurveyFacade pf = new SurveyFacade();
                //TODO: 20090909 Review this session key
                pf.Delete(Guid.NewGuid().ToString(), this);
            }
            catch (Exception)
            {

                throw new Exception("Object couldn't be deleted.");
            }
           
        }

        #endregion

        #region IDeleteable Members


        public void Delete(string sessionKey)
        {
          throw new Exception("The method or operation is not implemented.");
        }

        #endregion
      }
}