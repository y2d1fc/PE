using System.Collections;
using RWeb.WellData.Interface;

namespace RWeb.Wireline.Interface
{
    public interface IWirelineFacade
    {
        IList GetAllWirelineRunsByWell(string sessionKey, IWell well);
        //IList GetAllDiaryByWirelineRun(IWirelineRun wirelineRun);
    }
}
