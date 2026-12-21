using System;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;

namespace RWeb6.BO.Wireline
{
	/// <summary>
	/// Summary description for WirelineTool.
	/// </summary>
	public class WirelineTool :BOBaseGuid
	{
		#region Private Members
		private WirelineRun wirelineRun;
		private string toolType;
		private string probeType;
		private string toolConfig;
		private QtyLength probeDiameter;
		private string quartzGaugeType;
		private string strainGaugeType;
		private string comments;
		#endregion

		public WirelineTool()
		{
			//
			// TODO: Add constructor logic here
			//
		}

        

		#region Accessors
        
		public WirelineRun WirelineRun
		{
			set { wirelineRun = value; }
			get { return wirelineRun; }
		}

        [Primary(), DisplayName("Tool Type")]
		public string ToolType 
		{
			set { toolType = value; }
			get { return toolType; }
		}

		public string ProbeType
		{
			set { probeType = value; }
			get { return probeType; }
		}

		public string ToolConfiguration
		{
			set { toolConfig = value; }
			get { return toolConfig; }
		}

		public QtyLength ProbeDiameter
		{
			set { probeDiameter = value; }
			get { return probeDiameter; }
		}

		public string QuartzGaugeType
		{
			set { quartzGaugeType = value; }
			get { return quartzGaugeType; }
		}

		public string StrainGaugeType
		{
			set { strainGaugeType = value; }
			get { return strainGaugeType; }
		}

		public string Comments
		{
			set { comments = value; }
			get { return comments; }
        }

        [WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid WellID
        {
            get
            {
                return WirelineRun.WellID;
            }
        }
		#endregion
	}
}
