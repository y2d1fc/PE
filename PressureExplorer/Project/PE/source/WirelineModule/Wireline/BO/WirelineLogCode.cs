using RWeb6.FW.Persistence;

namespace RWeb6.BO.Wireline
{
	/// <summary>
	/// Summary description for WirelineLogCode.
	/// </summary>
	public class WirelineLogCode : BOBaseGuid
	{
		#region Private Members
		private string logDesc;
		#endregion

		public WirelineLogCode()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		#region Accessors
		public string LogDescription
		{
			set { logDesc = value; }
			get { return logDesc; }
		}
		#endregion
	}
}
