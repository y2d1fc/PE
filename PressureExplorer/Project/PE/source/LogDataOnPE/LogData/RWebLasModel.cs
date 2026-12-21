using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Units;

namespace RWeb6.BO.LogData
{
    //TODO: reconsider the naming and the structure
    public class RWebLasModel
    {
        private List<Curve> curves = new List<Curve>();
        private List<CurveType> curveTypes = new List<CurveType>();
        private QtyTVDepth startDepth;
        private QtyTVDepth endDepth;
        private QtyTVDepth step;
        private double nullValue;

        public RWebLasModel()
        {
            startDepth = new QtyTVDepth();
            step = new QtyTVDepth();
            endDepth = new QtyTVDepth();
        }

        #region properties

        public QtyTVDepth StartDepth
        {
            get { return startDepth; }
            set { startDepth = value; }
        }

        public QtyTVDepth Step
        {
            get { return step; }
            set { step = value; }
        }

        public QtyTVDepth EndDepth
        {
            get { return endDepth; }
            set { endDepth = value; }
        }

        public IList<Curve> Curves
        {
            get { return curves.AsReadOnly(); }
        }

        public double NullValue
        {
            get { return nullValue; }
            set { nullValue = value; }

        }
        #endregion


        /// <summary>
        /// add a curve to this lasModel if it's not exist yet
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="curveName"></param>
        /// <param name="curveType"></param>
        /// <returns></returns>
        public Curve AddCurve(string sessionKey,string curveName)
        {
            Curve cv = GetCurveByName(curveName);
            if (cv == null)
            {
                cv = new Curve();
                cv.TopDepth = (QtyTVDepth)this.StartDepth.Clone();
                cv.SampleInterval = (QtyLength)this.Step.Clone();
                cv.BottomDepth = (QtyTVDepth)this.EndDepth.Clone();
                cv.Name = curveName;
                cv.Type = GetOrCreateCurveType(sessionKey,curveName);
                cv.NullValue = nullValue;


                curves.Add(cv);
            }
            return cv;
        }

        public Curve GetCurveByName(string curveName)
        {
            foreach (Curve cv in curves)
            {
                if (cv.Name == curveName)
                    return cv;
            }

            return null;
        }


        protected CurveType GetOrCreateCurveType(string sessionKey,string typeName)
        {
            ////TODO: call NHibernate to load types
            ////delete the following block of code

            //foreach (CurveType type in curveTypes)
            //{
            //    if (type.Name == typeName)
            //        return type;
            //}

            //CurveType cType = new CurveType();
            //cType.Name = typeName;
            //curveTypes.Add(cType);
            //return cType;
            CurveType type = LogDataFacade.GetCurveType(sessionKey,typeName);
            return type;
        }
    }
}
