using System;

namespace RWeb6.FW.Persistence
{
	/// <summary>
	/// Summary description for BOBaseID.
	/// </summary>
	[Serializable]
	public abstract class BOBaseID : BOBase
	{
		private int id;

		public int ID
		{
			get { return id; }
			set { id = value; }
		}

    }
}
