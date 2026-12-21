using RWeb6.BO.Wireline;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// DataRun.
	/// </summary>
	public class DataRun : BOBaseGuid
	{
		#region Fields

		private View view;
		private WirelineRun wirelineRun;
        private LWDRun lwdRun; //YFC 20260409 == Add Run Base LWD

		#endregion

		#region Constructor

		internal DataRun()
		{
            doNotCloneFields = new string[] { "view", "wirelineRun" };
            //doNotCloneLWDFields = new string[] { "view", "lwdRun" }; //YFC 20260409 == Add Run Base LWD
        }

		#endregion
		
		#region Properties

		public View View
		{
			get { return view; }
			set { view = value; }
		}

        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.DataRuns)]
		public WirelineRun WirelineRun
		{
			get { return wirelineRun; }
			set { wirelineRun = value; }
		}

        //YFC 20260409 == Add Run Base LWD
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.DataLWDRuns)]
        public LWDRun LWDRun
        {
            get { return lwdRun; }
            set { lwdRun = value; }
        }

		#endregion
	}
}
