using System;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represents an angle.
	/// </summary>
	[Serializable()]
	public class QtyAngle : QtyAngleBase
	{		
		#region Private members
		
		private double degreeValue;

		#endregion

		#region Constructor

		public QtyAngle()
		{
		}

		#endregion

		#region Accessors

        public override double? SIValue
		{
			get
			{
				siValue = DegreeToRadian(degreeValue);
				return siValue;
			}
			set
			{				
				base.SIValue = value;
				degreeValue = RadianToDegree(value.Value);
			}
		}

		#endregion
	}
}
