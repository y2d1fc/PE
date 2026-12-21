using System;
using FW.Persistence.Interface;
using RWeb6.BO.Geography;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;

namespace RWeb6.BO.Contractors
{
    /// <summary>
    /// Represents a contractor.
    /// </summary>
    public class Contractor : BOBaseGuid, IDeleteable
    {
        #region Private members


        //private Contractor contractorID;
        private string contractorName;
        private Address address;
        private string comments;


        #endregion

        #region Constructor

        public Contractor()
        {
        }

        #endregion

        #region Accessors

        //[Primary(), DisplayName("Contractors Auto"), Browsable(false)]
        //public Contractor ContractorID
        //{
        //    get { return contractorID; }
        //    set { contractorID = value; }
        //}

        [Primary(), DisplayName("Contractor Name"), Browsable(true)]
        public string ContractorName
        {
            get { return contractorName; }
            set { contractorName = value; }
        }

        [Follow(), DisplayName("Address"), Browsable(true), ReadOnly(false)]
        public Address Address
        {
            get 
            {
                if (address == null)
                {
                    address = new Address();
                }

                return address; 
            }
            set 
            { 
                address = value; 
            }
        }

        [DisplayName("Comments"), Browsable(true)]
        public string Comments
        {
            get { return comments; }
            set { comments = value; }
        }

        #endregion

        public override string ToString()
        {
            return contractorName;
        }


        #region IDeleteable Members

        public void Delete()
        {
            string sessionKey = Guid.NewGuid().ToString();
            this.Delete(sessionKey);
            SessionManager.GetInstance().CloseSession(sessionKey);
        }
        public void Delete(string sessionKey)
        {
            try
            {
                ContractorsFacade pf = new ContractorsFacade();
                pf.Delete(sessionKey, this);
            }
            catch (Exception)
            {
                throw new Exception(this.ContractorName +" currently being used.");
            }
        }

        #endregion
    }
}
