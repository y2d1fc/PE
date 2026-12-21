using System.Collections;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.FW.Persistence;
using System.Collections.Generic;
using RWeb.WellData.Interface;

namespace RWeb6.BO.Contractors
{
    /// <summary>
    /// Summary description for ContractorsFacade.
    /// </summary>
    public class ContractorsFacade
    {
        private readonly CollectionLoader colLoader = new CollectionLoader();
        private readonly ObjectLoader objLoader = new ObjectLoader();
        private readonly ObjectSaver objSaver = new ObjectSaver();
        private readonly CommandFactory commandFactory = new CommandFactory();

        public IList GetAllContrator(string sessionKey, string contractorTypeName)
        {
            IList list = new ArrayList();
            foreach (ContractorTypeLink contractorTypeLink in GetAllContratorTypeLink(sessionKey, contractorTypeName))
            {
                list.Add(contractorTypeLink.Contractor);
            }
            return list;
        }

        public IList GetAllContrator(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Contractor), "ContractorName");
        }

        public IList GetAllContratorType(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(ContractorType), "ContractorTypeName");
        }

        public IList GetAllContratorTypeLink(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(ContractorTypeLink), "ContractorType");
        }

        public IList GetAllContratorTypeLink(string sessionKey, string contractorTypeName)
        {
            //return colLoader.LoadCollection(typeof(ContractorTypeLink), "ContractorType", GetContractorType(contractorTypeName));
            return colLoader.LoadCollection(sessionKey, typeof(ContractorTypeLink), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
             {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("ContractorType" , GetContractorType(sessionKey, contractorTypeName)))},
                 new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "Contractor") }
            );
        }

        public IList GetAllContratorDataTypeLink(string sessionKey, ContractorTypeLink contractorTypeLink)
        {
            return colLoader.LoadCollection(sessionKey, typeof(ContractorData), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
             {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("ContractorTypeLink.ID" , contractorTypeLink.ID))},
                 new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "ContractorTypeLink.ID") }
            );
        }
    
        public IList GetAllContratorTypeLink(string sessionKey, Contractor contractor)
        {
            return colLoader.LoadCollection(sessionKey, typeof(ContractorTypeLink), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
             {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("Contractor.ID" , contractor.ID))},
                 new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "Contractor") }
             );
        }

        public Contractor GetContractor(string sessionKey, string contractorName)
        {
            return (Contractor)objLoader.Load(sessionKey, typeof(Contractor), "ContractorName", contractorName);
        }

        public ContractorType GetContractorType(string sessionKey, string contractorTypeName)
        {
            return (ContractorType)objLoader.Load(sessionKey, typeof(ContractorType), "ContractorTypeName", contractorTypeName);
        }

        public ContractorTypeLink GetContractorTypeLink(string sessionKey, string contractorName, string contractorTypeName)
        {
            Contractor objContractor = GetContractor(sessionKey, contractorName);

            if (objContractor == null)
                return null;

            ContractorType objContractorType = GetContractorType(sessionKey, contractorTypeName);

            if (objContractorType == null)
                return null;

            return (ContractorTypeLink)objLoader.Load(sessionKey, typeof(ContractorTypeLink), "Contractor", objContractor, "ContractorType", objContractorType);
        }

        public Contractor Save(string sessionKey, Contractor contractor)
        {
            return (Contractor)objSaver.Save(sessionKey, contractor);
        }

        public ContractorTypeLink Save(string sessionKey, ContractorTypeLink contractorTypeLink)
        {
            return (ContractorTypeLink)objSaver.Save(sessionKey, contractorTypeLink);
        }

        public void Delete(string sessionKey, Contractor contractor)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, contractor);
        }

        public void Delete(string sessionKey, ContractorTypeLink contractorTypeLink)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, contractorTypeLink);
        }

        public void Delete(string sessionKey, ContractorType contractorType)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, contractorType);
        }

        public void Refresh(string sessionKey, Contractor contractor)
        {
            objLoader.RefreshObject(sessionKey, contractor);
        }

        #region ContractorData

        public IList GetContractorData(string sessionKey, ISideTrack sidetrack)
        {
            return colLoader.LoadCollection(sessionKey, typeof(ContractorData), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
            {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("SideTrack.ID" , ((BOBaseGuid) sidetrack).ID))},
                 new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "Sequence") }
            );
        }

        public ContractorData Save(string sessionKey, ContractorData contractorData)
        {
            return (ContractorData)objSaver.Save(sessionKey, contractorData);
        }

        public void Refresh(string sessionKey, ContractorData contractorData)
        {
            objLoader.RefreshObject(sessionKey, contractorData);
        }

        public void Delete(string sessionKey, ContractorData contractorData)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, contractorData);
        }

        #endregion
    }
}
