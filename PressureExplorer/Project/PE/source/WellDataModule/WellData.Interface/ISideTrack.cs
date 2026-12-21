using System;
using System.Collections;
using RWeb6.FW.Units;

namespace RWeb.WellData.Interface
{
    public interface ISideTrack
    {
        string WellType { get; set; }
        ISideTrack ParentHole { get; set; }
        IWell Well { get; set; }
        QtyMDepth KickOffMD { get; set; }
        IList SideTracks { get; set; }
        bool IsSideTrack { get; set; }
        Guid ID { get;}
    }
}
