
//ARS-20120510 ex ARS-20120430

using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    [Serializable]
    public class RWeb5LicenseException : RWeb6Exception
   {
        #region Constructor

        public RWeb5LicenseException()
        {
        }

        public RWeb5LicenseException(string message)
            : base(message)
        {
        }

        public RWeb5LicenseException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected RWeb5LicenseException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}
