using System;
using System.Collections.Generic;
using System.Text;
using RWeb.WellData.Interface;

namespace RWeb.WellData.Interface
{
    public interface IWellDiary
    {
        IWell Well{ get; set; }
        DateTime? EventDate{ get; set; }
        DateTime? EventTime { get; set; }
        string EventDescription { get; set; }

    }
}
