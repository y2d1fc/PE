using System;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.Geology
{
	/// <summary>
	/// Summary description for UserSet.
	/// </summary>
	public class UserSet : BOBaseID
	{
		private Guid dataSourceID;
		private string userSetName;
		private string userSetDescription;

		public UserSet()
		{
		}
		

		public Guid DataSourceID
		{
			get { return dataSourceID; }
			set { dataSourceID = value; }
		}
		public string UserSetName
		{
			get { return userSetName; }
			set { userSetName = value; }
		}
		public string UserSetDescription
		{
			get { return userSetDescription; }
			set { userSetDescription = value; }
		}

		public override bool Equals(object obj)
		{
			if(obj.GetType() != typeof(UserSet))
			{
				return false;
			}

			UserSet u = (UserSet) obj;
			if(u.ID == base.ID && u.DataSourceID == dataSourceID)
			{
				return true;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return ID;
		}

		public override string ToString()
		{
			return userSetName;
		}
	}
}
