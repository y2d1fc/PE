using System;
using System.IO;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using System.Xml;
using System.Xml.Serialization;
using System.ComponentModel;
using System.Reflection;

//ARS-20120127
//new class for WLPView_Attribute


namespace RWeb6.BO.FormationPressure.GraphView
{
    [Serializable]
    public class ViewAttribute: BOBaseGuid
    {
        #region Private Member

        private View view;
        private string xml;
        private int graphType;  //AS-20150507

        #endregion

        #region Constructor

        internal ViewAttribute()
        {
            // do not clone the parent
            doNotCloneFields = new string[] { "view" };
            this.xml = string.Empty; 
        }

        internal ViewAttribute(View obj)
		{
            // do not clone the parent
            doNotCloneFields = new string[] { "view" };
            this.xml = string.Empty; 
            this.view = obj;
        }

        #endregion  


        #region Accessors

        [XmlIgnore()]
        public View View
        {
            get { return view; }
            set { view = value; }
        }

        [XmlIgnore()]
        public string Xml
        {
            get 
            {
                xml = propertyToXml();
                return xml; 
            }

            set
            {
                xml = value;
                xmlToProperty();
            }
        }


        [XmlIgnore()]
        public int GraphType    //AS-20150507
        {
            get { return graphType; }
            set { graphType = value; }
        }
	

        #endregion

        #region Property for encapsulation

        private bool isNormalized = false;
        private bool isMobilityVisible = false;
        private double normalGradient = 0;
        private double xAxisMin = 0;
        private double xAxisMax = 0;
        private double xAxisIncrement = 0;
        private double yAxisMin = 0;
        private double yAxisMax = 0;
        private double yAxisIncrement = 0;
        private double elevation = 0;
        private string unitSystemId = string.Empty; //ARS-20120326

        [Browsable(false)]
        public string UnitSystemId
        {
            get { return unitSystemId; }
            set { unitSystemId = value; }
        }

        [Browsable(false)]
        public bool IsNormalized
        {
            get { return isNormalized; }
            set { isNormalized = value; }
        }

        [Browsable(false)]
        public bool IsMobilityVisible
        {
            get { return isMobilityVisible; }
            set { isMobilityVisible = value; }
        }

        [Browsable(false)]
        public double NormalGradient
        {
            //save value in SI
            get { return normalGradient; }
            set { normalGradient = value; }
        }

        [Browsable(false)]
        public double Elevation
        {
            //save value in SI
            get { return elevation; }
            set { elevation = value; }
        }

        [Browsable(false)]
        public double XAxisMin
        {
            //for normalized chart
            get { return xAxisMin; }
            set { xAxisMin = value; }
        }

        [Browsable(false)]
        public double XAxisMax
        {
            //for normalized chart
            get { return xAxisMax; }
            set { xAxisMax = value; }
        }

        [Browsable(false)]
        public double XAxisIncrement
        {
            //for normalized chart
            get { return xAxisIncrement; }
            set { xAxisIncrement = value; }
        }

        [Browsable(false)]
        public double YAxisMin
        {
            //for normalized chart
            get { return yAxisMin; }
            set { yAxisMin = value; }
        }

        [Browsable(false)]
        public double YAxisMax
        {
            //for normalized chart
            get { return yAxisMax; }
            set { yAxisMax = value; }
        }

        [Browsable(false)]
        public double YAxisIncrement
        {
            //for normalized chart
            get { return yAxisIncrement; }
            set { yAxisIncrement = value; }
        }

        #endregion  


        #region Utility

        private string propertyToXml()
        {
            XmlDocument doc = new XmlDocument();
            XmlSerializer serializer = new XmlSerializer(this.GetType());
            MemoryStream stream = new MemoryStream();
            try
            {
                serializer.Serialize(stream, this);
                stream.Position = 0;
                doc.Load(stream);
                return doc.InnerXml;
            }
            catch
            {
                throw;
            }
            finally
            {
                stream.Close();
                stream.Dispose();
            }

            //return string.Format("{0}|{1}|{2}", isMobilityVisible.ToString(), isNormalized.ToString(), normalGradient.ToString());
        }

        private void xmlToProperty()
        {
            StringReader read = new StringReader(xml);
            XmlSerializer serializer = new XmlSerializer(this.GetType());
            XmlReader reader = new XmlTextReader(read);
            try
            {
                ViewAttribute va = (ViewAttribute)serializer.Deserialize(reader);

                //fill this property from xml value
                this.isMobilityVisible = va.IsMobilityVisible;
                this.IsNormalized = va.IsNormalized;
                this.normalGradient = va.NormalGradient;
                this.elevation = va.Elevation;

                this.xAxisMax = va.XAxisMax;
                this.xAxisMin = va.XAxisMin;
                this.xAxisIncrement = va.xAxisIncrement;
                this.yAxisMax = va.YAxisMax;
                this.YAxisMin = va.YAxisMin;
                this.yAxisIncrement = va.yAxisIncrement;
                this.unitSystemId = va.unitSystemId;
            }
            catch
            {
                throw;
            }
            finally
            {
                reader.Close();
                read.Close();
                read.Dispose();
            }
        }

        #endregion

    }

    
}
