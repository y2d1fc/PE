using System;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents a country.
	/// </summary>
	/// <remarks>
	/// 17 Jan 05 : Originally created by DI
	/// </remarks>
	public class Country : BOBase, IEquatable<Country>
	{
		#region Private members

		private string id;
		private string countryName;

		#endregion
		
		#region Constructor
		//Empty constructor
		public Country()
		{
		}

		//TODO: Consider intl country codes?

		#endregion
		
		#region Accessors
		//Standard accessors
        [Browsable(false)]
		public string ID
		{
			get { return id; }
			set { id = value; }
		}
		
        [Primary(),DisplayName("Country Name"),Browsable(true)]
		public string CountryName
		{
			get { return countryName; }
			set { countryName = value; }
		}

		#endregion

		#region Public methods
		public override string ToString()
		{
			return countryName;
		}


        public bool Equals(Country obj)
	    {
	        if (ReferenceEquals(null, obj)) return false;
	        if (ReferenceEquals(this, obj)) return true;
	        return Equals(obj.countryName, countryName) && Equals(obj.id, id);
	    }

	    public override bool Equals(object obj)
	    {
	        if (ReferenceEquals(null, obj)) return false;
	        if (ReferenceEquals(this, obj)) return true;
	        if (obj.GetType() != typeof (Country)) return false;
	        return Equals((Country) obj);
	    }

	    public override int GetHashCode()
	    {
	        unchecked
	        {
	            return ((countryName != null ? countryName.GetHashCode() : 0)*397) ^ (id != null ? id.GetHashCode() : 0);
	        }
	    }

	    public static bool operator ==(Country left, Country right)
	    {
	        return Equals(left, right);
	    }

	    public static bool operator !=(Country left, Country right)
	    {
	        return !Equals(left, right);
	    }

		#endregion

	    
	}
}
