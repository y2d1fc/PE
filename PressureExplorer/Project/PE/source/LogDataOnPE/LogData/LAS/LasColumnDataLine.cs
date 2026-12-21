
using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasColumnDataLine : LasNode
    {
        private double[] values;

        public double[] Values
        {
            get { return values; }
            set { values = value; }
        }


        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
        }
    }
}
