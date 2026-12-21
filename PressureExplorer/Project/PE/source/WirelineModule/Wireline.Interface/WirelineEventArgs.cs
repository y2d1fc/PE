using System;

namespace RWeb.Wireline.Interface
{
    public class WirelineEventArgs : EventArgs
    {
        private IWirelineRun wirelineRun;

        public IWirelineRun WirelineRun
        {
            get { return wirelineRun; }
            set { wirelineRun = value; }
        }
    }
}
