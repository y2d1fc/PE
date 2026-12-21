using System;
using RWeb6.BO.Wireline;

namespace RWeb.Wireline.UI
{
    public class WirelineRunEventArgs:EventArgs
    {
        private readonly WirelineRun run;
        private readonly WirelineSuite suite;

        public WirelineRunEventArgs(WirelineRun run)
        {
            this.run = run;
        }
        public WirelineRunEventArgs(WirelineSuite suite)
        {
            this.suite = suite;
        }

        public WirelineSuite WirelineSuite
        {
            get { return suite; }
        }

        public WirelineRun WirelineRun
        {
            get { return run; }
        }
    }
}