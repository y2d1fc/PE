using System;
using System.Collections.Generic;
using RWeb.Wireline.Interface;

namespace RWeb.Wireline.Interface
{
    public class LWDRunEventArgs :EventArgs
    {
        private readonly Guid lwdRunID;

        private static readonly LWDRunEventArgs emtyEventArgs = new LWDRunEventArgs();

        private LWDRunEventArgs()
        {
            lwdRunID = Guid.Empty;
        }

        public LWDRunEventArgs(ILWDRun run)
        {
            this.lwdRunID = (run == null ? Guid.Empty : run.ID);
        }

        public static LWDRunEventArgs EmptyArgs
        {
            get { return emtyEventArgs;}
        }

        public Guid LWDRunID
        {
            get { return lwdRunID; }
        }
    }
}
