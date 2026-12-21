using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace RWeb.LogDataOnPE.Interface
{
    public class CurveCancelEventArgs : CancelEventArgs
    {
        private readonly Guid curveID;

        public CurveCancelEventArgs(Guid curveID)
        {
            this.curveID = curveID;
        }

        public Guid CurveID
        {
            get { return curveID; }
        }
    }
}
