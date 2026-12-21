using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Units;
using RWeb6.BO.WellData;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb.Infrastructure.Module;
using System.Drawing;

namespace RWeb6.BO.LogData
{
    /// <summary>
    /// Represents a curve.
    /// </summary>
    public class Curve : BOBaseGuid
    {
        #region Fields

        private ISideTrack sideTrack;
        private Guid parentGuid;
        private CurveType type;
        //private CurveSubType subType;
        private QtyLength sampleInterval;
        private QtyTVDepth topDepth;
        private QtyTVDepth bottomDepth;
        private string name;
        private QtyLength depthOffset;
        private Unit unit;
        private string comment;
        private double[] curveData;
        private double[] curveDepthData; //Add YFC 20151021
        private string methodType; //Add YFC 20151021
        private string xmlData;
        // the default value for nullValue is double.NaN...
        private double nullValue = double.NaN;
        private string xmlDataCurve; //Add YFC 20260922 For Field Xml_Data in Table LogCurve

        //YFC 20140307 -- Add Field CurveID Mapping
        private Guid curveID;
        private Color curveColor;
        //private Guid groupLogId;

        private string eventCurveFrom;

        #endregion

        #region Constructor

        public Curve()
        {
            sampleInterval = new QtyLength();
            topDepth = new QtyTVDepth();
            bottomDepth = new QtyTVDepth();
            depthOffset = new QtyLength();
            depthOffset.SIValue = 0;
            
            
        }

        #endregion

        #region Accessors
        [Browsable(false), Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.LogCurves)]
        public ISideTrack SideTrack
        {
            get { return sideTrack; }
            set { sideTrack = value; }
        }

        [DisplayName("Well"), Browsable(true), ReadOnly(true)]
        public IWell Well
        {
            get { return SideTrack.Well; }
        }

        [DisplayName("ParentGuid"), Browsable(false)]
        public Guid ParentGuid
        {
            get { return parentGuid; }
            set { parentGuid = value; }
        }

        //================================================================
        //YFC 20140307, Add curveid dan curvecolor property
        //================================================================
        [DisplayName("CurveID"), Browsable(true)]
        public Guid CurveID
        {
            get { return curveID ; }
            set { curveID = value; }
        }

        [DisplayName("CurveColor"), Browsable(false)]
        public Color CurveColor
        {
            get { return curveColor; }
            set { curveColor = value; }
        }
        //================================================================


        [Browsable(false)]
        public CurveType Type
        {
            get { return type; }
            set { type = value; }
        }

        [Description("Curve Type"), DisplayName("Curve Type"), Browsable(true), ReadOnly(true)]
        public String CurveTypeName
        {
            get { return Type.Type; }
        }

        [DisplayName("Sample Interval"), Browsable(true)]
        public QtyLength SampleInterval
        {
            get { return sampleInterval; }
            set { sampleInterval = value; }
        }

        [DisplayName("Top TVD"), Browsable(true)]
        public QtyTVDepth TopDepth
        {
            get { return topDepth; }
            set { topDepth = value; }
        }

        [DisplayName("Bottom TVD"), Browsable(true)]
        public QtyTVDepth BottomDepth
        {
            get { return bottomDepth; }
            set { bottomDepth = value; }
        }

        [DisplayName("NullValue"), Browsable(false)]
        public double NullValue
        {
            get { return nullValue; }
            set { nullValue = value; }
        }

        /// <summary>
        /// Gets or Sets the unit for curve data
        /// </summary>
        [Follow, DisplayName("Unit"), Browsable(true)]
        public Unit Unit
        {
            get { return unit; }
            set { unit = value; }
        }

        [DisplayName("Name"), Browsable(true)]
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        [DisplayName("Depth Offset"), Browsable(true)]
        public QtyLength DepthOffset
        {
            get { return depthOffset; }
            set { depthOffset = value; }
        }

        [DisplayName("Comment"), Browsable(true)]
        public string Comment
        {
            get { return comment; }
            set { comment = value; }
        }

        [DisplayName("XmlDataCurve"), Browsable(true)]
        public string XmlDataCurve
        {
            get { return xmlDataCurve ; }
            set { xmlDataCurve = value; }
        }

        [DisplayName("XmlData"), Browsable(false)]
        public string XmlData
        {
            get { return xmlData; }
            set { xmlData = value; }
        }

        //YFC 20260927 Event Curve From 1. Load View, 2. Load LAS File, 3. Update Property Curve
        [DisplayName("EventCurveFrom"), Browsable(false)]
        public string EventCurveFrom
        {
            get { return eventCurveFrom; }
            set { eventCurveFrom = value; }
        }

        [DisplayName("CurveData"), Browsable(false)]
        public double[] CurveData
        {
            get { return curveData; }
            set { curveData = value; }
        }

        //[DisplayName("GroupLogId"), Browsable(false)]
        //public Guid GroupLogId
        //{
        //    get { return groupLogId; }
        //    set { groupLogId = value; }
        //}

        //YFC 20151021
        [DisplayName("CurveDepthData"), Browsable(false)]
        public double[] CurveDepthData
        {
            get { return curveDepthData ; }
            set { curveDepthData = value; }
        }

        //YFC 20151021
        [DisplayName("MethodType"), Browsable(false)]
        public string MethodType
        {
            get { return methodType; }
            set { methodType = value; }
        }

        

        /// <summary>
        /// Get Curve Data value as Byte[].
        /// </summary>
        ///<remarks>This property is for Nhibernate mapping purposes. Use CurveData property to get the real Curve Data value</remarks>
        [Browsable(false)]
        public byte[] RawCurveData
        {
            get { return convertDoubleArrayToByteArray(curveData); }
            set { curveData = convertByteArrayToDoubleArray(value); }
        }

        #endregion

        #region Utility

        private static double[] convertByteArrayToDoubleArray(byte[] value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            double[] result = new double[value.Length / 8];

            for (int i = 0; i < value.Length; i = i + 8)
            {
                byte[] b = new byte[8];

                Buffer.BlockCopy(value, i, b, 0, 8);

                double d = BitConverter.ToDouble(b, 0);

                result[i/8] = d;
            }

            return result;
        }

        private static byte[] convertDoubleArrayToByteArray(double[] value)
        {
            if (value == null)
                throw new ArgumentNullException("value");

            byte[] result = new byte[Buffer.ByteLength(value)];
            Buffer.BlockCopy(value, 0, result, 0, result.Length);

            return result;
        }

        #endregion

        #region Public methods

        public BOBase GetParentObject()
        {
            // TODO: return parent object based on curve type
            return null;
        }

        #endregion
    }
}
