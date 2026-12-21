using System;
using RWeb6.FW.Units;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents a longitude of a location.
	/// </summary>
	public class Longitude : QtyAngle
	{
		public Longitude()
		{
		}

        [Primary(), DisplayName("EastWest"),Browsable(false)]
		public string EastWest
		{
			get { return siValue < 0 ? "W" : "E"; }			
		}

        [Primary(), Browsable(true), DisplayName("Target Longitude")]
        public string TargetLongitude
        {
            get { return ToString(); }
        }

		public override string ToString()
		{
            char deg = (char)(176);
			return Degree.ToString() + deg.ToString() + Minute.ToString() + "' " + Second.ToString() + "\" " + EastWest;
		}
	}
}
