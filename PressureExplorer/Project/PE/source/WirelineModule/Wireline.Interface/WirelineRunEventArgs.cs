using System;
using System.Collections.Generic;
using RWeb.Wireline.Interface;
//sing RWeb.FormationPressure.Interface;

namespace RWeb.Wireline.Interface
{
    public class WirelineRunEventArgs:EventArgs
    {
        private readonly Guid wirelineRunID;
        private readonly Guid suiteID;
        
        private static readonly WirelineRunEventArgs emtyEventArgs = new WirelineRunEventArgs();

        private WirelineRunEventArgs()
        {
            wirelineRunID = Guid.Empty;
            suiteID = Guid.Empty;
        }

        public WirelineRunEventArgs(IWirelineRun run)
        {
            this.wirelineRunID = (run == null ? Guid.Empty : run.ID);
        }

        public WirelineRunEventArgs(IWirelineSuite suite)
        {
            this.suiteID = (suite == null ? Guid.Empty : suite.ID);
        }

        public  static WirelineRunEventArgs EmptyArgs
        {
            get { return emtyEventArgs;}
        }

        public Guid SuiteID
        {
            get { return suiteID; }
        }

        public Guid WirelineRunID
        {
            get { return wirelineRunID; }
        }

        //YFC 20140414 -- Diremark karena tidak terpakai
        //private System.Collections.IList pressureData;
        ///// <summary>
        ///// Pressure data for given Run.
        ///// </summary>
        //public System.Collections.IList PressureData
        //{
        //    get { return this.pressureData; }
        //    set { this.pressureData = value; }
        //}
    }
}