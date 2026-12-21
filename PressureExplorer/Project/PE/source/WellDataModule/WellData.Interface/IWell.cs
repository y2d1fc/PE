using System;
using System.Collections;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb.WellData.Interface
{    
    public interface IWell 
    {
        string WellName { get; set; }
        IList SideTracks { get; set; }
        IProject Project { get; set; }
        IWellElevation WellElevation { get; set; }
        //DataSource DataSource { get; set; }
        IWellClassification Purpose { get; set; }
        QtyHeight RigKBAboveDatum { get; set; }
        QtyHeight RigRTAboveDatum { get; set;}
        DateTime? DateOnLocation { get; set;}
        DateTime? SpudDate { get; set;}
        Guid ID { get; }
    }
}
