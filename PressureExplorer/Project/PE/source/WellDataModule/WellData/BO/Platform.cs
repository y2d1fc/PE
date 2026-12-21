using System;
using System.Collections;
using RWeb6.FW.Units;
using RWeb6.BO.Geography;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb.WellData.Interface;

namespace RWeb6.BO.WellData
{
	/// <summary>
	/// Represents a platform.
	/// </summary>
	public class Platform : BOBaseGuid, IPlatform
	{
		#region Private members

		private string platformName;
		private string platformCode;
		private string platformSize;
		private string platformType;
		private Country country;
		private string blockNumber;
		private int totalSlots;
		private IPlatformSlot primarySlot;
		private QtyLength waterDepth;
		private string remark;
        private DateTime? dateCreated;
		private Guid creator;		
		private DateTime? dateModified;		
		private Guid modifier;
		private IList platformSlots;
		
		#endregion

		#region Constructor
		
		public Platform()
		{
		}

		#endregion

		#region Accessors

        [Primary(), DisplayName("Platform Name")]
		public string PlatformName
		{
			get { return platformName; }
			set { platformName = value; }
		}

        [Primary(), DisplayName("Platform Code")]
		public string PlatformCode
		{
			get { return platformCode; }
			set { platformCode = value; }
		}
		public string PlatformSize
		{
			get { return platformSize; }
			set { platformSize = value; }
		}
		public string PlatformType
		{
			get { return platformType; }
			set { platformType = value; }
		}
		public Country Country
		{
			get { return country; }
			set { country = value; }
		}
		public string BlockNumber
		{
			get { return blockNumber; }
			set { blockNumber = value; }
		}
		public int TotalSlots
		{
			get { return totalSlots; }
			set { totalSlots = value; }
		}
		public IPlatformSlot PrimarySlot
		{
			get { return primarySlot; }
			set { primarySlot = value; }
		}
		public QtyLength WaterDepth
		{
			get { return waterDepth; }
			set { waterDepth = value; }
		}
		public string Remark
		{
			get { return remark; }
			set { remark = value; }
		}
		public DateTime? DateCreated
		{
			get { return dateCreated; }
			set { dateCreated = value; }
		}		
		public Guid Creator
		{
			get { return creator; }
			set { creator = value; }
		}
		public DateTime? DateModified
		{
			get { return dateModified; }
			set { dateModified = value; }
		}
		public Guid Modifier
		{
			get { return modifier; }
			set { modifier = value; }
		}

		public IList PlatformSlots
		{
			get { return platformSlots; }
			set { platformSlots = value; }
		}

		#endregion

        #region Overriden Methods

        public override string ToString()
		{
			return platformName;
        }

        #endregion
    }
}
