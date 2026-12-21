using System;
using System.Runtime.Serialization;

namespace RWeb6.FW.Persistence
{
    /// <summary>
    /// Base class for RWeb6 exceptions
    /// </summary>
    /// <remarks>
    /// 19 Dec 2005 : Originally created by DI
    /// </remarks>
    [Serializable]
    public class RWeb6Exception: ApplicationException 
    {
        public RWeb6Exception()
        {
        }

        public RWeb6Exception(string message) 
            : base(message)
        {                        
        }

        public RWeb6Exception(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected RWeb6Exception(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {

        }
    }
}
