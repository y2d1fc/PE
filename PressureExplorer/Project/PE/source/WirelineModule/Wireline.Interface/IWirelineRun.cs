using System;
using System.Collections;

namespace RWeb.Wireline.Interface
{
    public interface IWirelineRun
    {
        string RunNumber { get; set; }
        Guid ID { get;}
        
    }
}
