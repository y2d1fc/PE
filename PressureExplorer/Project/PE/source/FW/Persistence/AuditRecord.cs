using System;

namespace RWeb6.FW.Persistence
{
	/// <summary>
	/// Represents an audit record.
	/// </summary>
	public class AuditRecord
	{
		#region Private members

		private Guid creator;
		private DateTime? createdDate;
		private Guid modifier;
		private DateTime? modifiedDate;

		#endregion

		#region Accessors

		public Guid Creator
		{
			get { return creator; }
			set { creator = value; }
		}
		public DateTime? CreatedDate
		{
			get { return createdDate; }
			set { createdDate = value; }
		}
		public Guid Modifier
		{
			get { return modifier; }
			set { modifier = value; }
		}
		public DateTime? ModifiedDate
		{
			get { return modifiedDate; }
			set { modifiedDate = value; }
		}

		#endregion
	}
}
