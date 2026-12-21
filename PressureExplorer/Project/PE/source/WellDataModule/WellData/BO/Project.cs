using System;
using System.Collections;
using System.ComponentModel;
using RWeb.Infrastructure.Interface;
using RWeb6.FW.Persistence;
using RWeb6.FW.Administration;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;

namespace RWeb6.BO.WellData
{
	/// <summary>
	/// Domain class for well project, inherits BOBaseGuid
	/// </summary>
	/// <remarks>
	/// 07 Dec 2005 : Originally created by DI
	/// 16 Jan 2005 : Change parent from BOBase to BOBaseGuid
	/// </remarks>
	//internal class Project : BOBaseGuid, IProject
  public class Project : BOBaseGuid, IProject, IObjectDeletable
	{
		#region Private members

		private string projectName;
		private string projectUnitsID;
		private Logo logo;
		private string projectOwner;
		private Guid projectDatumID;
		private Guid projectSpheriodID;
		private string accountCode;
		private string projectRemarks;
		private DateTime? dateCreated;
		private DateTime? dateModified;
		private Guid createdBy;
		private Guid modifiedBy;
		private IList wells = new ArrayList();

		#endregion

		#region Accessors 
	
		[Primary(), DisplayName("Project Name"), Description("Project")]
		public string ProjectName
		{
			get { return projectName; }
			set 
            {
                projectName = StringTruncate(value, 50); 
            }
		}        

        [Browsable(false)]
		public string ProjectUnitsID
		{
			get { return projectUnitsID; }
			set 
            {
                projectUnitsID = StringTruncate(value, 50); 
            }
		}

        [Browsable(false), Description("Default Unit System")]
        public UnitSystem DefaultUnitSystem
        {
            get
            {
                switch (projectUnitsID)
                {
                    case "ImperialUnits_Id":
                        return UnitSystem.IMPERIAL;
                    case "MetricUnits_Id":
                        return UnitSystem.METRIC;
                    case "APIUnits_Id":
                        return UnitSystem.API;
                    case "CustomUnits_Id":
                        return UnitSystem.CUSTOM;
                    default:
                        return null;
                }
            }
        }
    
        [Browsable(false)]
		public Logo Logo
		{
			get { return logo; }
			set { logo = value; }
		}

        [Browsable(true), DisplayName("Project Owner")]
		public string ProjectOwner
		{
			get { return projectOwner; }
			set 
            {
                projectOwner = StringTruncate(value, 50); 
            }
		}        

        [Browsable(false)]
		public Guid ProjectDatumID
		{
			get { return projectDatumID; }
			set { projectDatumID = value; }
		}

        [Browsable(false)]
		public Guid ProjectSpheriodID
		{
			get { return projectSpheriodID; }
			set { projectSpheriodID = value; }
		}

        [Browsable(true), DisplayName("Account Code")]
		public string AccountCode
		{
			get { return accountCode; }
			set 
            {
                accountCode = StringTruncate(value, 25); 
            }
		}

        [Browsable(true), DisplayName("Project Remarks")]
		public string ProjectRemarks
		{
			get { return projectRemarks; }
			set { projectRemarks = value; }
		}

        [Browsable(true), DisplayName("Date Created")]
		public DateTime? DateCreated
		{
			get { return dateCreated; }
			set { dateCreated = value; }
		}

        [Browsable(true), DisplayName("Date Modified")]
		public DateTime? DateModified
		{
			get { return dateModified; }
			set { dateModified = value; }
		}

        [Browsable(false)]
		public Guid CreatedBy
		{
			get { return createdBy; }
			set { createdBy = value; }
		}   
		[Browsable(false)]
		public Guid ModifiedBy
		{
			get { return modifiedBy; }
			set { modifiedBy = value; }
		}
		[Browsable(false)]
		public IList Wells
		{
			get { return wells; }
			set { wells = value; }
		}

		#endregion

		#region Public methods

		public override string ToString()
		{
			return projectName;
		}

		#endregion

    #region IObjectDeletable Members

    public bool CanBeDeleted()
    {
      return Wells.Count == 0;
    }

    public void CascadeDelete(string sessionKey)
    {
      //We don't allow cascade delete through Project!
      throw new Exception("The method or operation is not implemented.");
    }

    #endregion
  }
}
