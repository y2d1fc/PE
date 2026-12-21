using System;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;

namespace RWeb6.BO.Contractors
{
    /// <summary>
    /// Represents contractor type.
    /// </summary>
    public class ContractorType : BOBaseGuid, IDeleteable
    {
        #region Private members
        //private ContractorType contractorTypeID;
        private string contractorTypeName;

        #endregion

        #region Constructor

        public ContractorType()
        {
        }

        #endregion

        #region Accessor

        [Primary(), DisplayName("Contractor Service"), Browsable(true)]
        public string ContractorTypeName
        {
            get 
            { 
                return contractorTypeName; 
            }
            set 
            { 
                contractorTypeName = value; 
            }
        }

        #endregion

        public override string ToString()
        {
            return contractorTypeName;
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
                throw new Exception(this.ContractorTypeName + " currently being used.");
            }
        }

        #endregion
    }
}

