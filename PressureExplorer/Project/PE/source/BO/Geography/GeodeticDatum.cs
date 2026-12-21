using System;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents a geodetic datum.
	/// </summary>
	public class GeodeticDatum : BOBaseID
	{
		#region Private members

		private string datum;
		private GeodeticEllipsoid ellipsoid;

		#endregion

		#region Constructor

		public GeodeticDatum()
		{
		}

		#endregion

		#region Accessors

		public string Datum
		{
			get { return datum; }
			set { datum = value; }
		}
			
		public GeodeticEllipsoid Ellipsoid
		{
			get { return ellipsoid; }
			set { ellipsoid = value; }
		}

		#endregion

		public override string ToString()
		{
			return datum;
		}
	}
}
