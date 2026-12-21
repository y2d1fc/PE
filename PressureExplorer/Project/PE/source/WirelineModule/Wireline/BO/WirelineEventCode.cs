using RWeb6.FW.Persistence;
using RWeb.Wireline.Interface;

namespace RWeb6.BO.Wireline
{
	/// <summary>
	/// Summary description for WirelineEventCode.
	/// </summary>
	public class WirelineEventCode : BOBaseGuid, IWirelineEventCode
	{
		#region Private Members
		private WirelineLogCode wirelineLogCode;
		private short seq;
		private string eventDesc;
		#endregion

        #region Constructor

        public WirelineEventCode()
		{
			//
			// TODO: Add constructor logic here
			//
        }

        #endregion

        #region Accessors
        public WirelineLogCode WirelineLogCode
        {
            set { wirelineLogCode = value; }
            get { return wirelineLogCode; }
        }

		public short Sequence
		{
			set { seq = value; }
			get { return seq; }
		}

		public string EventDescription
		{
			set { eventDesc = value; }
			get { return eventDesc; }
		}
		#endregion
	}
}
