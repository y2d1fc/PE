using RWeb6.BO.Geography;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb.WellData.Interface;

namespace RWeb6.BO.WellData
{
	/// <summary>
	/// Represents a platform slot.
	/// </summary>
	public class PlatformSlot : BOBaseGuid, IPlatformSlot
	{
		#region Private members

		private IPlatform platform;
		private string slotName;
		private int slotNumber;
		private bool isPrimarySlot;
		private double offsetX;
		private double offsetY;
		private string slotType;
		private GeoLocation geoLocation;
		private int centralMeridian;
		private double northing;
		private double easting;
		private int utmZone;

		#endregion

		#region Constructor
		
		public PlatformSlot()
		{
		}

		#endregion

		#region Accessors

        [Follow()]
		public IPlatform Platform
		{
			get { return platform; }
			set { platform = value; }
		}

        [Primary(), DisplayName("Slot Name")]
		public string SlotName
		{
			get { return slotName; }
			set { slotName = value; }
		}

        [Primary(), DisplayName("Slot Number")]
		public int SlotNumber
		{ 
			get { return slotNumber; }
			set { slotNumber = value; }
		}

		public bool IsPrimarySlot
		{
			get { return isPrimarySlot; }
			set { isPrimarySlot = value; }
		}
		public double OffsetX
		{
			get { return offsetX; }
			set { offsetX = value; }
		}
		public double OffsetY
		{
			get { return offsetY; }
			set { offsetY = value; }
		}
		public string SlotType
		{
			get { return slotType; }
			set { slotType = value; }
		}
		public GeoLocation GeoLocation
		{
			get { return geoLocation; }
			set { geoLocation = value; }
		}
		public int CentralMeridian
		{
			get { return centralMeridian; }
			set { centralMeridian = value; }
		}
		public double Northing
		{
			get { return northing; }
			set { northing = value; }
		}
		public double Easting
		{
			get { return easting; }
			set { easting = value; }
		}
		public int UtmZone
		{
			get { return utmZone; }
			set { utmZone = value; }
		}	
	
		#endregion

        #region Public Overrided Methods

        public override string ToString()
		{
			return slotName;
        }

        #endregion
    }
}
