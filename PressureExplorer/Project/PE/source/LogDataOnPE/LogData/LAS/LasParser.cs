using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace RWeb6.BO.LogData.LAS
{
    public class LasParser
    {
        /// <summary>
        /// populate a curve object with the LAS data from the stream
        /// </summary>
        /// <param name="las"></param>
        /// <param name="curve"></param>
        public static void Parse(StreamReader las, Curve curve)
        {
            if (curve == null)
                throw new ArgumentNullException("curve", "the curve cannot be null");
        

        }
    }
}
