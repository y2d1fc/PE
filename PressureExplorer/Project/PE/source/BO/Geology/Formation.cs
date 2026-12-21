using System;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using System.Collections;

namespace RWeb6.BO.Geology
{
	/// <summary>
	/// Represents a formation.
	/// </summary>
    public class Formation : BOBaseID, IDeleteable
	{
		private int basinID;
		private Guid dataSourceID;
		private string formationName;
		private string preferredName;
		private string oldName;
		private int? agsoID;
		private string currency;
        
        //private bool currency;
        //[DisplayName("Currency"), Browsable(true), ReadOnlyAttribute(true)]
        //public bool Currency
        //{
        //    get
        //    {
        //        return currency;
        //    }
        //    set
        //    {
        //        currency = value;
        //    }
        //}

		private string status;
		private string minimumAge;
		private string maximumAge;
		private string parentUnit;
		private string overlyingUnit;
		private string underlyingUnit;
		private string comments;

		public Formation()
		{
            agsoID = new int?();
		}

        [DisplayName("Basin ID"), Browsable(false)]
		public int BasinID
		{
			get { return basinID; }
			set { basinID = value; }
		}

        [DisplayName("DataSource ID"), Browsable(false)]
		public Guid DataSourceID
		{
			get { return dataSourceID; }
			set { dataSourceID = value; }
		}

        [Primary(), DisplayName("Formation Name"), Browsable(true),Reference(MethodName = "GetFormationStatus")]
		public string FormationName
		{
			get { return formationName; }
			set { formationName = value; }
		}

        [DisplayName("Preferred Name"), Browsable(true)]
		public string PreferredName
		{
			get { return preferredName; }
			set { preferredName = value; }
		}

        [DisplayName("Old Name"), Browsable(true)]
		public string OldName
		{
			get { return oldName; }
			set { oldName = value; }
		}


        [DisplayName("AgsoID"), Browsable(true)]
        public int? AgsoID
		{
			get { return agsoID; }
			set { agsoID = value; }
		}

        [Browsable(false)]
        public string Currency
        {
            get
            {
                return currency;
            }
            set
            {
                currency = value;
            }
        }

        [DisplayName("Currency"), Browsable(true)]
        public bool CurrencyOnGrid
        {
            get
            {
                return (currency == "1" || currency == "Y");
            }
            set {
                currency = value ? "1" : "0";
            }
        }

        [Browsable(false)]
		public string Status
		{
			get 
            { 
                return status; 
            }
			set 
            {
                status = value.ToLower();
            }
		}

        [DisplayName("Status"), Browsable(true), Reference()]
        public RWeb6.BO.Geology.FormationEnum.FormationStatus StatusOnGrid
        {
            get 
            {
                return FormationEnum.FormationStatus.Briefly_Described;
                //if (status == "informal")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Informal;
                //}
                //else if (status == "described")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Described;
                //}
                //else if (status == "briefly described")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Briefly_Described;
                //}
                //else if (status == "probably misspelt")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Probably_Misspelt;
                //}
                //else if (status == "defined")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Defined;
                //}
                //else if (status == "fully described")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Fully_Described;
                //}
                //else if (status == "redefined")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Redefined;
                //}
                //else if (status == "reserved")
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Reserved;
                //}
                //else
                //{
                //    return RWeb6.BO.Geology.FormationEnum.FormationStatus.Mentioned;
                //}
                //else
                //{
                //    return null;
                //}
                
            }
            set 
            {
                //if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Informal)
                //{
                //    status = "Informal";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Described)
                //{
                //    status = "Described";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Briefly_Described)
                //{
                //    status = "Briefly_Described";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Probably_Misspelt)
                //{
                //    status = "Probably_Misspelt";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Defined)
                //{
                //    status = "Defined";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Fully_Described)
                //{
                //    status = "Fully_Described";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Redefined)
                //{
                //    status = "Redefined";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Reserved)
                //{
                //    status = "Reserved";
                //}
                //else if (value == RWeb6.BO.Geology.FormationEnum.FormationStatus.Mentioned)
                //{
                //    status = "Mentioned";
                //}
                //else
                //{
                //    status = string.Empty;
                //}

            }
        }
    
        [DisplayName("Age Min"), Browsable(true)]
		public string MinimumAge
		{
			get { return minimumAge; }
			set { minimumAge = value; }
		}

        [DisplayName("Age Max"), Browsable(true)]
		public string MaximumAge
		{
			get { return maximumAge; }
			set { maximumAge = value; }
		}

        [DisplayName("Parent Unit"), Browsable(true)]
		public string ParentUnit
		{
			get { return parentUnit; }
			set { parentUnit = value; }
		}

        [DisplayName("Overlying Unit"), Browsable(true)]
		public string OverlyingUnit
		{
			get { return overlyingUnit; }
			set { overlyingUnit = value; }
		}

        [DisplayName("Underlying Unit"), Browsable(true)]
		public string UnderlyingUnit
		{
			get { return underlyingUnit; }
			set { underlyingUnit = value; }
		}

        [DisplayName("Comments"), Browsable(true)]
		public string Comments
		{
			get { return comments; }
			set { comments = value; }
		}

		public override string ToString()
		{
			return formationName;
		}

		public override bool Equals(object obj)
		{
			if(obj.GetType() != typeof(Formation))
			{
				return false;
			}

			Formation f = (Formation) obj;
			if(f.ID == base.ID && f.BasinID == basinID && f.DataSourceID == dataSourceID)
			{
				return true;
			}

			return false;
		}

        public IList GetFormationStatus()
        {
            IList list = new ArrayList();
            list.Add("Informal");
            list.Add("Described");
            list.Add("Briefly Described");
            list.Add("Probably Misspelt");
            list.Add("Defined");
            list.Add("Fully_Described");
            list.Add("Redefined");
            list.Add("Reserved");
            list.Add("Mentioned");

            return list;

        }

		public override int GetHashCode()
		{
            return int.Parse(base.ID.ToString() + basinID);
		}

        #region IDeleteable Members

        public void Delete()
        {
            String sessionKey = Guid.NewGuid().ToString();
            this.Delete(sessionKey);
            SessionManager.GetInstance().CloseSession(sessionKey);
        }

        public void Delete(string sessionKey)
        {
            try
            {
                GeologyFacade pf = new GeologyFacade();
                pf.Delete(sessionKey,this);
            }
            catch (Exception)
            {
                throw new Exception("Object couldn't be deleted.");
            }
        }

        #endregion
    }
}
