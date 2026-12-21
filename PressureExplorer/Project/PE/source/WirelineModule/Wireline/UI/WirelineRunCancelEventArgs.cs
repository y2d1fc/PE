using System.ComponentModel;
using RWeb6.BO.Wireline;

namespace RWeb.Wireline.UI
{
    public class WirelineRunCancelEventArgs : CancelEventArgs
    {
        private readonly WirelineRun run;

        public WirelineRunCancelEventArgs(WirelineRun run)
        {
            this.run = run;
        }

        public WirelineRun WirelineRun
        {
            get { return run; }
        }
    }
}