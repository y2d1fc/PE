using System.Collections;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Geography
{
	/// <summary>
	/// Summary description for GeographyFacade.
	/// </summary>
	public class GeographyFacade
	{
        public IList GetAllCountries(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(Country), "CountryName");
        }

        public Country GetCountryByName(string sessionKey, string countryName)
        {
            ObjectLoader loader = new ObjectLoader();
            Country country = (Country)loader.Load(sessionKey, typeof(Country), "CountryName", countryName);

            return country;
        }
    }
}
