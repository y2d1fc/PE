using System;
using System.Reflection;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Summary description for UnitPreferenceNotFoundException.
	/// </summary>
	public class UnitPreferenceNotFoundException : RWeb6Exception
	{
    PropertyInfo propertyInfo;
		private const string ExceptionMessage = "UnitPreference cannot be found.";
        //private PropertyInfo propertyInfo;

		public UnitPreferenceNotFoundException()
			: base(ExceptionMessage)
		{}					

		public UnitPreferenceNotFoundException(Exception innerException)
			: base(ExceptionMessage, innerException)
		{}

        public UnitPreferenceNotFoundException(PropertyInfo pi)
            : base(ExceptionMessage)
        {
          propertyInfo = pi;
        }

        public PropertyInfo PropertyInfo
        {
            get { return propertyInfo; }
        }
	}
}
