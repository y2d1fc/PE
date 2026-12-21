using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.FW.License.Interface.Services
{
    public class RWeb6LicenseException : ApplicationException
    {
        public RWeb6LicenseException(string s, Exception ex)
            : base(s, ex)
        {
        }
        
        public RWeb6LicenseException(string s)
            : base(s)
        {
            
        }
    }
}
