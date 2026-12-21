using System;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb6.BO.Geography;


namespace RWeb6.BO.Geology
{
	/// <summary>
	/// Represents a basin.
	/// </summary>
	public class Basin : BOBaseID
	{
		#region Private members

		private Guid dataSourceID;
		private string basinName;
		private string basinShortName;		
		private Country country;
		private string geographicArea;

		#endregion

		#region Constructor

		public Basin()
		{
            // country = new Country();
		}

		#endregion

		#region Accessors

		public Guid DataSourceID
		{
			get { return dataSourceID; }
			set { dataSourceID = value; }
		}
        [Primary(),DisplayName("Basin Name"),Browsable(true)]
		public string BasinName
		{
			get { return basinName; }
			set { basinName = value; }
		}
        [DisplayName("Basin Short Name"), Browsable(true)]
        public string BasinShortName
		{
			get { return basinShortName; }
			set { basinShortName = value; }
		}

        //[Follow(), Browsable(true)]
        [Primary(), DisplayName("Country"), Browsable(true), Reference(DisplayName = "CountryName")]
		public Country Country
		{
			get { return country; }
			set { country = value; }
		}
		public string GeographicArea
		{
			get { return geographicArea; }
			set { geographicArea = value; }
		}

		#endregion

		public override bool Equals(object obj)
		{
			if(obj.GetType() != typeof(Basin))
			{
				return false;
			}

			Basin b = (Basin) obj;
			if(b.ID == base.ID && b.DataSourceID == dataSourceID)
			{
				return true;
			}

			return false;			
		}

		public override int GetHashCode()
		{
			return base.ID;
		}

		public override string ToString()
		{
			return basinName;
		}
	}
}
