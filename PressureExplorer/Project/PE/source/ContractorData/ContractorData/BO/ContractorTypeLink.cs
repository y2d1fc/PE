using System;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using System.Collections;
using System.Collections.Generic;

namespace RWeb6.BO.Contractors
{
    /// <summary>
    /// Represents a link between contractor and contractor type.
    /// </summary>
    public class ContractorTypeLink : BOBaseGuid, IDeleteable
    {
        //private ContractorTypeLink contractorTypeLinkID;
        private ContractorType contractorType;
        private Contractor contractor;

        public ContractorTypeLink()
        {
        }

        [Primary(), Browsable(true), DisplayName("Company"), Reference(DisplayName = "ContractorName"),ReadOnly(true)]
        public Contractor Contractor
        {
            get 
            { 
                return contractor; 
            }
            set 
            { 
                contractor = value; 
            }
        }
        
        [Primary(), Browsable(true), DisplayName("Service"), Reference(FacadeType = typeof(ContractorTypeLink), MethodName = "GetContractorType"),ReadOnly(true) ]
        public ContractorType ContractorType
        {
            get 
            { 
                return contractorType; 
            }
            set 
            { 
                contractorType = value; 
            }
        }
        
        public IList GetContractorType(string sessionKey)
        {
            ContractorsFacade f = new ContractorsFacade();
            
            IList items;
            IList list = new ArrayList();
            
            if (this.Contractor == null)
            {
                items = f.GetAllContratorType(sessionKey);
                foreach (ContractorType ct in items)
                {
                    list.Add(new KeyValuePair<object, object>(ct.ContractorTypeName, ct));
                }
            }
            else
            {
                items = f.GetAllContratorTypeLink(sessionKey, this.Contractor);
                foreach (ContractorTypeLink ctl in items)
                {
                    list.Add(new KeyValuePair<object, object>(ctl.ContractorType.ContractorTypeName, ctl.ContractorType));
                }
            }
            
            return list;
        }

        public override string ToString()
        {
            return contractor + ", " + contractorType;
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
