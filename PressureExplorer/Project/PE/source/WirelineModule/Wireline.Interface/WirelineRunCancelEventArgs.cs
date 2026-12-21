using System;
using System.ComponentModel;

namespace RWeb.Wireline.Interface
{
    public class WirelineRunCancelEventArgs : CancelEventArgs
    {
        private readonly Guid _runID;
        //private ISession session;
        private string sessionKey;
        private int maxRun;

        public WirelineRunCancelEventArgs(IWirelineRun wirelineRun)
        {
            this._runID = (wirelineRun == null ? Guid.Empty :wirelineRun.ID);
        }

        public WirelineRunCancelEventArgs(Guid wirelineRunID)
        {
            this._runID = wirelineRunID;
        }

        //public WirelineRunCancelEventArgs(IWirelineRun wirelineRun, ISession session, int maxRun)
        public WirelineRunCancelEventArgs(IWirelineRun wirelineRun, string sessionKey, int maxRun)
        {
            this._runID = (wirelineRun == null ? Guid.Empty : wirelineRun.ID);
            this.sessionKey = sessionKey;
            this.maxRun = maxRun;
        }

        public Guid WirelineRunID
        {
            get { return _runID; }
        }

        //public ISession Session
        //{
        //    get { return session; }
        //}

        public string SessionKey
        {
            get { return sessionKey; }
        }

        public int MaxRun 
        {
            get { return maxRun; }
        }
    }
}
