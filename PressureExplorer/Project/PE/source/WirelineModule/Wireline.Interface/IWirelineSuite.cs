using System;
using System.Collections;
using RWeb.WellData.Interface;

namespace RWeb.Wireline.Interface
{
    public interface IWirelineSuite
    {
        Guid ID { get; }
        IList WirelineRuns { get;set;}
        ISideTrack SideTrack {get;set;}
    }
}
