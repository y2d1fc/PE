using System;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Represents an address.
	/// </summary>
    public class Address : BOBase
	{
		#region Private members

		private string address1;
		private string address2;
		private string address3;
		private string state;
		private Country country;
		private string city;
		private string postCode;

		#endregion

		#region Constructor

		public Address()
		{
		}

		#endregion

		#region Accessors

        [Primary(), DisplayName("Address 1"), Browsable(true)]
		public string Address1
		{
			get { return address1; }
			set { address1 = value; }
		}
        [Primary(), DisplayName("Address 2"), Browsable(true)]
		public string Address2
		{
			get { return address2; }
			set { address2 = value; }
		}
        [Primary(), DisplayName("Address 3"), Browsable(true)]
		public string Address3
		{
			get { return address3; }
			set { address3 = value; }
		}
        [Primary(), DisplayName("State"), Browsable(true)]
		public string State
		{
			get { return state; }
			set { state = value; }
		}
        //[Primary(), DisplayName("Country"), Browsable(true)]
        //[Primary(), Browsable(true), Reference(DisplayName = "CountryName")]
        [Primary(), DisplayName("Country"), Browsable(true), Reference(DisplayName = "CountryName")]
		public Country Country
		{
			get { return country; }
			set { country = value; }
		}
        [Primary(), DisplayName("City"), Browsable(false)]
		public string City
		{
			get { return city; }
			set { city = value; }
		}
        [Primary(), DisplayName("Post Code"), Browsable(true)]
		public string PostCode
		{
			get { return postCode; }
			set { postCode  = value; }
		}

		#endregion
	}
}
