using System;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Represents a value converter from one unit to another.
	/// </summary>
	[Serializable]
	public class UnitConversion
	{
		#region Private members

		private string refCustomaryUnitOfMeasure;
		private string refSIUnitOfMeasure;
		private double factorA;
		private double factorB;
		private double factorC;
		private double factorD;
		private int unitID;

		#endregion

		#region Constructor

		internal UnitConversion()
		{
		}	

		#endregion

		#region Accessors

		public string RefCustomaryUnitOfMeasure
		{
			get { return refCustomaryUnitOfMeasure; }
			set { refCustomaryUnitOfMeasure = value; }
		}

		public string RefSIUnitOfMeasure
		{
			get { return refSIUnitOfMeasure; }
			set { refSIUnitOfMeasure = value; }
		}

		public double FactorA
		{
			get { return factorA; }
			set { factorA = value; }
		}

		public double FactorB
		{
			get { return factorB; }
			set { factorB = value; }
		}

		public double FactorC
		{
			get { return factorC; }
			set { factorC = value; }
		}

		public double FactorD
		{
			get { return factorD; }
			set { factorD = value; }
		}

		public int UnitID
		{
			get { return unitID; }
			set { unitID = value; }
		}	

		#endregion
	
		#region Public methods

		/// <summary>
		/// Convert a value from SI to certain unit using the following formula: 
		/// x = (a - cy)/(dy - b), where x is the value in any unit and y value in si
		/// </summary>
		/// <param name="value"></param>
		/// <returns></returns>
        public double? FromSI(double? value)
        {
            return (factorA - factorC * value) / (factorD * value - factorB);
        }

        public double? ToSI(double? value)
        {
            return (factorA + factorB * value) / (factorC + factorD * value);
        }

		#endregion
	}
}
