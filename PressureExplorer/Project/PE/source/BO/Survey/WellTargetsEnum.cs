using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.Survey
{
    public class WellTargetsEnum
    {
        public WellTargetsEnum() { }

        public enum TargetGeometry : int
        {
            Circle = 1,
            Polygon = 2
        }
        public enum TargetNorthSouth
        { 
            N,
            S
        }
        public enum TargetEastWest
        { 
            E,
            W
        }
        public enum WellTargetPath
        { 
            Vertical,
            Deviated
        }
            
    }
}
