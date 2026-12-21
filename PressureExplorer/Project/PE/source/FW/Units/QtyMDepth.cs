using System;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represents a measured depth.
	/// </summary>
    [Serializable]
	public class QtyMDepth : QtyLength
	{
		#region Private member

		private Datum.DatumType datum;
		private QtyHeight datumElevation;

		#endregion

		#region Constructor

		public QtyMDepth()
		{
		}

		#endregion

		#region Accessors

        public double? DepthRKB
		{
			get 
			{ 
				if(datum == Datum.DatumType.RKB)
				{
					return siValue;
				}
				else
				{
					throw new RWeb6Exception("Datum is not correct.");
				}
			}
			set 
			{
				siValue = value;
				datum = Datum.DatumType.RKB;
			}
		}

		public QtyHeight DatumElevation
		{
			get { return datumElevation; }
			set { datumElevation = value; }
		}

		#endregion
	}
}
