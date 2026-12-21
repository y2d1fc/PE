using System;
using System.Collections.Generic;
using System.Text;
using RWeb.WellData.Interface;
using RWeb.Wireline.Interface;
using RWeb6.FW.Units;

namespace RWeb.Diary.Interface
{
    public interface IDiary
    {
        IWell Well{ get; set; }
        DateTime? EventDate{ get; set; }
        DateTime? EventTime { get; set; }
        string EventDescription { get; set; }

        IWirelineRun WirelineRun{ get; set; }
        IWirelineEventCode WirelineEventCode{ get; set; }
        DateTime? EventDateTimeFrom{ get; set; }
        DateTime? EventTimeFrom{ get; set; }
        DateTime? EventDateTo{ get; set; }
        DateTime? EventTimeTo{ get; set; }
        //QtyElapsedTime ElapsedTime{ get; set; }
        string EventDesc{ get; set; }
    }
}
