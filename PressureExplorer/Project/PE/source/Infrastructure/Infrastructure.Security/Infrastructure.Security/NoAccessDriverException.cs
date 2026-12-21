using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    public class NoAccessDriverException : Exception 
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

        public NoAccessDriverException()
            : base()
        {
        }

        public NoAccessDriverException(string message)
            : base(message)
        {
        }

        public NoAccessDriverException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

        public NoAccessDriverException(string message, Exception innerException, Type persistType)
            : base(message, innerException)
        {
            this.persistType = persistType;
        }
    }
}
