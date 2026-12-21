using System;

namespace RWeb6.FW.Units
{
	/// <summary>
	/// Summary description for QtyAngleBase.
	/// </summary>
    [Serializable()]
	public abstract class QtyAngleBase : QtyBase
	{
		protected const int DegreeDecimalRounding = 8;
		protected const int MinuteDecimalRounding = 8;
		protected const int SecondDecimalRounding = 6;
		protected const double Pi = 3.1415926535;

		public QtyAngleBase()
		{
		}

		#region Accessors

		public int Degree
		{
			get { return GetDegreePart(); }
			set { siValue = CalculateDegree(value, Minute, Second); }
		}
		public int Minute
		{
			get { return GetMinutePart(); }
			set { siValue = CalculateDegree(Degree, value, Second); }
		}
		public double Second
		{
			get	{ return GetSecondPart(); }
			set 
			{ 
				double second = Math.Round(value, SecondDecimalRounding);
				siValue = CalculateDegree(Degree, Minute, second); 
			}
		}		

		#endregion

		#region Public methods

		//public abstract double CalculateDegree(int degree, int minute, double second);
		public static double CalculateDegree(int degree, int minute, double second)
		{			
			return (degree + Convert.ToDouble(minute) / 60 + second / 3600);
		}

		public static double DegreeToRadian(double degree)
		{
			return degree * Pi / 180;
		}

		public double GetSecondPart()
		{
			int degreePart = GetDegreePart();
			double second = ((siValue.GetValueOrDefault() - degreePart) * 60 - GetMinutePart()) * 60;
			second = Math.Round(second, SecondDecimalRounding);
			return second;
		}

		public int GetDegreePart()
		{
			int degreePart = (int) Math.Round(siValue.GetValueOrDefault(), DegreeDecimalRounding);
			return degreePart;
		}

		public int GetMinutePart()
		{			
			int degreePart = GetDegreePart();
			double minute = (siValue.GetValueOrDefault() - degreePart) * 60;
			int minutePart = (int) Math.Round(minute, MinuteDecimalRounding);
			return minutePart;			
		}

		public static double RadianToDegree(double radian)
		{
			return radian * 180 / Pi;
		}
		
		#endregion
	}
}
