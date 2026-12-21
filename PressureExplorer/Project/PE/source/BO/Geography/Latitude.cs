using System;
using RWeb6.FW.Units;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents a latitude of a location.
	/// </summary>
	public class Latitude : QtyAngle
	{
		public Latitude()
		{
		}

        [Primary(), DisplayName("NorthSouth"),Browsable(false)]
        public string NorthSouth
		{
			get { return siValue < 0 ? "S" : "N"; }			
		}

        [Primary(), Browsable(true), DisplayName("Target Latitude")]
        public string TargetLatitude
        {
            get { return ToString(); }
        }

        public override string ToString()
		{
            char deg = (char)(176);
			return Degree.ToString() + deg.ToString() + Minute.ToString() + "' " + Second.ToString() + "\" " + NorthSouth;
		}
    
	}
}
