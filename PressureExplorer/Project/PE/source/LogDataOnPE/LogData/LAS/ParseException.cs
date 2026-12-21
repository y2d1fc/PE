using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    class ParseException : System.Exception
    {
        public ParseException(string msg) : base("field to parse the las file: " + msg)
        {
        }


    }
}
