using System;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;

namespace RWeb6.BO.WellData
{
	/// <summary>
	/// Represents a well elevation.
	/// </summary>
	public class WellElevation : BOBaseGuid, IWellElevation
	{
		#region Private members

		private Guid dataSourceID;
		private string elevationType;
		private string elevationCode;

		#endregion

		#region Constructor

		public WellElevation()
		{
		}

		#endregion

		#region Accessors

        [Browsable(false)]
		public Guid DataSourceID
		{
			get { return dataSourceID; }
			set { dataSourceID = value; }
		}

        [Primary(), DisplayName("Elevation Type")]
		public string ElevationType
		{
			get { return elevationType; }
			set { elevationType = value; }
		}

        [Primary(), DisplayName("Elevation Code")]
		public string ElevationCode
		{
			get { return elevationCode; }
			set { elevationCode = value; }
		}

		#endregion

		public override string ToString()
		{
			return elevationType;
		}

	}
}
