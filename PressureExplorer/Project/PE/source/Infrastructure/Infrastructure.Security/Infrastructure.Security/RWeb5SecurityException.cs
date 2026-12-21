using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    [Serializable]
    public class RWeb5SecurityException : RWeb6Exception
    {
        #region Constructor

        public RWeb5SecurityException()
        {
        }

        public RWeb5SecurityException(string message)
            : base(message)
        {
        }

        public RWeb5SecurityException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected RWeb5SecurityException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}
