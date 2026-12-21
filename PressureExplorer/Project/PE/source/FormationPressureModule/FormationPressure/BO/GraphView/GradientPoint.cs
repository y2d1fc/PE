using System;

using RWeb6.FW.Units;
using RWeb6.FW.Persistence;

namespace RWeb6.BO.FormationPressure.GraphView
{
	/// <summary>
	/// Represents a GradientPoint.
	/// </summary>
	public class GradientPoint : BOBaseGuid
	{
		#region Private Member

		private Gradient gradient;
		private QtyPressure xcor;
		private QtyTVDepth ycor;
		private string pointID;
		
		#endregion

		#region Constructor

		internal GradientPoint()
		{
            // don't clone the parent object!!
            doNotCloneFields = new string[] { "gradient" };

			xcor = new QtyPressure();
			ycor = new QtyTVDepth();
		}

		#endregion

		#region Accessors

		public Gradient Gradient
		{
			get { return gradient; }
			set { gradient = value; }
		}

		public QtyPressure Xcor
		{
			get { return xcor; }
			set { xcor = value; }
		}

		public QtyTVDepth Ycor
		{
			get { return ycor; }
			set { ycor = value; }
		}

		public string PointID
		{
			get { return pointID; }
			set { pointID = value; }
		}

        public Guid FormationPressureDataID
        {
            get 
            {
                string id = PointID.Substring(1, PointID.Length - 1);
                return new Guid(id); 
            }
        }

		#endregion
	}
}
