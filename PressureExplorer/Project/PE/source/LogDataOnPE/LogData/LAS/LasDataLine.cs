using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public abstract class LasDataLine : LasNode
    {
        public abstract LasSection Section{get;set;}

        /// <summary>
        /// Contruct the LasDataLine object base on one line of text
        /// </summary>
        /// <param name="data"></param>
        public abstract void Initialize(string data);


        //UNDONE: dump the data form the object model to standard las format text file
        ///// <summary>
        ///// Convert the data to las format string and append it to the string builder
        ///// </summary>
        ///// <param name="builder"></param>
        //public abstract void Dump(StringBuilder builder);

    }
}
