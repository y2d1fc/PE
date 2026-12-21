using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb.WellData.Interface;

namespace RWeb6.BO.WellData
{
	/// <summary>
	/// Represents well classification.
	/// </summary>
	/// <remarks>
	/// 16 Jan 2005 : Originally created by DI
	/// </remarks>
	public class WellClassification : BOBaseGuid, IWellClassification
	{	
		#region Private members

		private string className;
		private string description;
		private string classType;

		#endregion

		#region Constructor

		public WellClassification()
		{
		}

		#endregion

		#region Accessors

        [Primary(), DisplayName("Well Classification Name")]
		public string ClassName
		{
			get { return className; }
			set { className = value; }
		}
		        
		public string Description
		{
			get { return description; }
			set { description = value; }
		}
		
        [DisplayName("Well Classification Type")]
		public string ClassType
		{
			get { return classType; }
			set { classType = value; }
		}
		
		#endregion

		#region Public methods

		public override string ToString()
		{
			return className;
		}

		#endregion
	}

    ///// <summary>
    ///// Represents Well Classification type
    ///// </summary>
    //public enum WellClassificationType
    //{
    //    /// <summary>
    //    /// Purpose
    //    /// </summary>
    //    P,
    //    /// <summary>
    //    /// Status
    //    /// </summary>
    //    S,
    //    H
    //}
}
