using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.LogData;
using RWeb6.BO.WellData;
using RWeb.WellData.Interface;

namespace RWeb.LogDataOnPE.Services
{
    public interface IDBCurveProvider
    {
        List<Curve> GetAvailableCurve(string sessionKey,ISideTrack hole, List<string> curveTypes, IList<Guid> curveId);
    }
}
