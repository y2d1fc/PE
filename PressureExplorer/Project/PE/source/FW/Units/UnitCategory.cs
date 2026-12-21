using System;
using System.Collections;
using System.Xml.Serialization;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represents a category for unit measurement.
	/// </summary>
	[Serializable]
	public class UnitCategory : BOBaseID
	{
		#region Private members

		private string unitCategoryName;
		private IList units = new ArrayList();

		#endregion

		#region Constructor

		internal UnitCategory()
		{
		}

		#endregion

		#region Accessors

		public string UnitCategoryName
		{
			get { return unitCategoryName; }
			set { unitCategoryName = value; }
		}

    [XmlIgnore]
		public IList Units
		{
			get { return units; }
			set { units = value; }
		}

		#endregion
		
		#region Public methods

		public override string ToString()
		{
			return unitCategoryName;
		}

		#endregion
	}
}
