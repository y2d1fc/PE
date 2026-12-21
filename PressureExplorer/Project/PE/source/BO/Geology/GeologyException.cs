using System;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Geology
{
    public class GeologyException : RWeb6Exception
    {
        public GeologyException()
			: base()
		{}

		public GeologyException(string message)
			: base(message)
		{}

		public GeologyException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
    }
}
