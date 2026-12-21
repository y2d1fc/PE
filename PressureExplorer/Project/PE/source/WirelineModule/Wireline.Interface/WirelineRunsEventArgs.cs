using System;
using System.Collections.Generic;

namespace RWeb.Wireline.Interface
{
    public class WirelineRunsEventArgs : EventArgs
    {
        private readonly IList<Guid> runIDs = new List<Guid>();

        public IList<Guid> RunIDs
        {
            get { return runIDs; }
        }

        public WirelineRunsEventArgs()
        {
            //empty Constructor
        }

        public WirelineRunsEventArgs(System.Collections.IList WirelineRuns)
        {
            foreach (IWirelineRun run in WirelineRuns)
            {
                if(run.ID != Guid.Empty)
                    runIDs.Add(run.ID);
            }
        }

        public void addRunIDs(IWirelineRun run)
        {
            if(run != null && run.ID != Guid.Empty)
                runIDs.Add(run.ID);
        }

        public void addRunIDs(Guid runID)
        {
            if(runID!=Guid.Empty)
                runIDs.Add(runID);
        }
    }
}