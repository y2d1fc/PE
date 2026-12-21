using System;
using System.Collections;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents a geodetic ellipsoid.
	/// </summary>
	public class GeodeticEllipsoid : BOBaseID
	{
		#region Private members

		private double majorSemiAxis;
		private double minorSemiAxis;
		private string ellipsoid;
		private IList geodeticDatums;

		#endregion

		#region Constructor

		public GeodeticEllipsoid()
		{
		}

		#endregion

		#region Accessors

		public double MajorSemiAxis
		{
			get { return majorSemiAxis; }
			set { majorSemiAxis = value; }
		}

		public double MinorSemiAxis
		{
			get { return minorSemiAxis; }
			set { minorSemiAxis = value; }
		}

		public string Ellipsoid
		{
			get { return ellipsoid; }
			set { ellipsoid = value; }
		}

		public IList GeodeticDatums
		{
			get { return geodeticDatums; }
			set { geodeticDatums = value; }
		}

		#endregion

		public override string ToString()
		{
			return ellipsoid;
		}

	}
}
