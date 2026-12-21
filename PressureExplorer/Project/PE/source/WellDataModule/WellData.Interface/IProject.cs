using System;
using System.Collections;
using RWeb.Infrastructure.Interface;

namespace RWeb.WellData.Interface
{
    public interface IProject
    {
        Guid ID { get;}
        string ProjectName { get; set; }
        string ProjectOwner { get; set; }
        string AccountCode { get; set; }
        UnitSystem DefaultUnitSystem { get;}
        IList Wells { get; set; }
    }
}
