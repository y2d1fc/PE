using System;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Summary description for UnitNotFoundException.
	/// </summary>
	public class UnitNotFoundException : RWeb6Exception 
	{
		private const string ExceptionMessage = "Unit cannot be found.";

		public UnitNotFoundException()
			: base(ExceptionMessage)
		{}

		public UnitNotFoundException(Exception innerException)
			: base(ExceptionMessage, innerException)
		{}
	}
}
