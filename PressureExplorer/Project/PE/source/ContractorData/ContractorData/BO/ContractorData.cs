using System;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.Contractors
{
    public class ContractorData : BOBaseGuid, IDeleteable
    {
        private ISideTrack sideTrack;
        private ContractorTypeLink contractorTypeLink;
        private int sequence;
        private string equipmentName;
        private string equipmentNumber;

        [Follow, DisplayName("SideTrack"), Browsable(false)]
        public ISideTrack SideTrack
        {
            get { return sideTrack; }
            set { sideTrack = value; }
        }
        [Follow, DisplayName("Contractor TypeLink"), Browsable(true)]
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.ContractorData)]
        public ContractorTypeLink ContractorTypeLink
        {
            get 
            { 
                return contractorTypeLink; 
            }
            set 
            { 
                contractorTypeLink = value; 
            }
        }

        [DisplayName("Sequence"), Browsable(false)]
        public int Sequence
        {
            get { return sequence; }
            set { sequence = value; }
        }
        [DisplayName("Equipment Name"), Browsable(true), Category("Equipment")]
        public string EquipmentName
        {
            get { return equipmentName; }
            set { equipmentName = value; }
        }
        [DisplayName("Equipment Number"), Browsable(true), Category("Equipment")]
        public string EquipmentNumber
        {
            get { return equipmentNumber; }
            set { equipmentNumber = value; }
        }
      
        #region IDeleteable Members

        public void Delete()
        {
            string sessionkey = Guid.NewGuid().ToString();
            this.Delete(sessionkey);
            SessionManager.GetInstance().CloseSession(sessionkey);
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
                throw new Exception("Object couldn't be deleted.");
            }
          
        }

        #endregion
    }
}
