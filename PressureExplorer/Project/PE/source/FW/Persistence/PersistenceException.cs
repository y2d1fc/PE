using System;

namespace RWeb6.FW.Persistence
{
	/// <summary>
	/// Summary description for PersistenceException.
	/// </summary>
	public class PersistenceException : RWeb6Exception
	{
        private Type persistType;

        /// <summary>
        ///  error occur when persisting the type 
        /// </summary>
        public Type PersistType
        {
            get { return persistType; }
            set { persistType = value; }
        }


		public PersistenceException()
			: base()
		{}

		public PersistenceException(string message)
			: base(message)
		{}

		public PersistenceException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

        public PersistenceException(string message, Exception innerException, Type persistType)
            : base(message, innerException)
        {
            this.persistType = persistType;
        }
	}
}
