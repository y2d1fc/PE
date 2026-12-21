using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure
{
    [Serializable]
    public class FormationPressureException : RWeb6Exception
    {
        public FormationPressureException()
        {
        }

        public FormationPressureException(string message) 
            : base(message)
        {                        
        }

        public FormationPressureException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        protected FormationPressureException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
