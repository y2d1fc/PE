using System;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represents a unit measurement.
	/// </summary>
	[Serializable]
	public class Unit : BOBaseID
	{
		#region Private members

		//private int unitID;
		private UnitCategory unitCategory;
		private string unitName;
		private string unitLongName;
		private bool isSI;
		private UnitConversion unitConversion;

		#endregion
		
		#region Constructor

		internal Unit() 
		{
            doNotCloneFields = new string []{"unitCategory"};
		}

		#endregion

		#region Accessors

		/*public int UnitID
		{
			get { return unitID; }
			set { unitID = value; }
		}*/

		public UnitCategory UnitCategory
		{
			get { return unitCategory; }
			set { unitCategory = value; }
		}

		public string UnitName
		{
			get { return unitName; }
			set { unitName = value; }
		}

		public string UnitLongName
		{
			get { return unitLongName; }
			set { unitLongName = value; }
		}

		public bool IsSI
		{
			get { return isSI; }
			set { isSI = value; }
		}

		public UnitConversion UnitConversion
		{
			get { return unitConversion; }
			set { unitConversion = value; }
		}

		#endregion

		#region Public methods

        public double? FromSI(double? value)
        {
            if(isSI)
			{
				return value;
			}
            return unitConversion.FromSI(value);
        }

	    public double? ToSI(double? value)
	    {
	        if(isSI)
			{
				return value;
			}
	        return unitConversion.ToSI(value);
	    }

	    public static explicit operator string(Unit unit)
        {
            return unit.UnitName;
        }

		public override string ToString()
		{
			return UnitName;
		}

		#endregion
	}
}
