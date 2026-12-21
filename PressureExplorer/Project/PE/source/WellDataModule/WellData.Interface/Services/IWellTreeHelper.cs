using System;

namespace RWeb.WellData.Interface
{
    public interface IWellTreeHelper
    {
        Guid ActiveProject { get; set; }
        Guid ActiveSidetrack { get; set; }
        Guid ActiveWell { get; set; }
    }
}
