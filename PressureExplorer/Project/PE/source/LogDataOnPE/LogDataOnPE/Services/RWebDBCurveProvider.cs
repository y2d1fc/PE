using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;
using RWeb6.BO.LogData;
using Microsoft.Practices.CompositeUI.Services;
using Microsoft.Practices.CompositeUI;
using RWeb.WellData.Interface;

namespace RWeb.LogDataOnPE.Services
{
    [Service(typeof(IDBCurveProvider))]
    public class RWebDBCurveProvider : IDBCurveProvider
    {
        #region IDBCurveProvider Members

        //YFC 20140627
        public List<RWeb6.BO.LogData.Curve> GetAvailableCurve(string sessionKey,ISideTrack hole, List<string> curveTypes, IList<Guid> curveId)
        {
            List<Curve> curves = new List<Curve>();
            IList curvesCollection = LogDataFacade.LoadCurves(sessionKey,hole, curveTypes);
            foreach (Curve c in curvesCollection)
            {
                foreach (Guid cId in curveId)
                {
                    if (c.CurveID == cId)
                        curves.Add(c);
                }
            }

            return curves;

        }

        #endregion
    }
}
