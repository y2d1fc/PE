using System;
using System.Reflection;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represent a measure for length.
	/// </summary>
    [Serializable()]
    public class QtyLength : QtyBase
	{
		public QtyLength()
		{
		}

        public override double? GetValue(string unitName)
		{
			// TODO: unit should be in correct unit category
			// Unit unit = UnitFactory.CreateUnit(unitName);			
			return base.GetValue (unitName);
		}
	
	}
}
