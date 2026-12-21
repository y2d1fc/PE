using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Interface
{
    public class SecurityException: Exception
    {
        public SecurityException(string s):base(s){}

        public SecurityException(string s, Exception innerException) : base(s, innerException) { }

    }
}
