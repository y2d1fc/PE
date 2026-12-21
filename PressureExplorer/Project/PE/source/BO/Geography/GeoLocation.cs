using System;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents a geographic location.
	/// </summary>
	public class GeoLocation
	{
		#region Private members

		private Latitude latitude;
		private Longitude longitude;
		private GeodeticDatum geodeticDatum;
		private GeodeticEllipsoid geodeticEllipsoid;

		#endregion

		#region Constructor

		public GeoLocation()
		{			
		}

		#endregion

		#region Accessors

		public Latitude Latitude
		{
			get { return latitude; }
			set { latitude = value; }
		}
	
		public Longitude Longitude
		{
			get { return longitude; }
			set { longitude = value; }
		}

		public GeodeticDatum GeodeticDatum
		{
			get { return geodeticDatum; }
			set { geodeticDatum = value; }
		}

		public GeodeticEllipsoid GeodeticEllipsoid
		{
			get { return geodeticEllipsoid; }
			set { geodeticEllipsoid = value; }
		}

		#endregion

		public override string ToString()
		{
			return latitude.ToString() + ", " + longitude.ToString() + ", " + geodeticEllipsoid.ToString() + ", " + geodeticDatum.ToString();
		}
	}
}
