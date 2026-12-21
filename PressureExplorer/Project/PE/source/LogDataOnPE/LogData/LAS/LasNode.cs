using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public abstract class LasNode
    {
        /// <summary>
        /// Read the data to a LasDocument object
        /// </summary>
        public abstract void ReadToLasDocumentObject(ILasVisitor visitor, object data);

    }
}
