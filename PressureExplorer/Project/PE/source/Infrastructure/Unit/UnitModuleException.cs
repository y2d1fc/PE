using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Unit
{
     internal class UnitModuleException : ApplicationException
    {
        public UnitModuleException(string message): base(message)
        { 
        
        }

        public UnitModuleException(string message,Exception innerException): base(message,innerException)
        {

        }
    }
}
