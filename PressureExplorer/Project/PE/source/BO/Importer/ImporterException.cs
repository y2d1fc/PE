using System;
using System.Runtime.Serialization;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Importer
{
    /// <summary>
    /// Represents exception throws from RWeb6.BO.Importer namespace.
    /// </summary>
    [Serializable]
    public class ImporterException : RWeb6Exception
    {
        #region Constructors

        public ImporterException()
            : base()
        {
        }

        public ImporterException(string message)
            : base(message)
        {
        }

        public ImporterException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public ImporterException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }

        #endregion
    }
}
