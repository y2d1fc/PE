using System;
using System.Collections;
using System.ComponentModel;
using RWeb6.FW.Units;
using RWeb6.BO.Geology;
using RWeb6.BO.Wireline;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb.FormationPressure.Interface;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.FormationPressure
{
    [UnitPreferenceConfigurable]
    public class SampleType : BOBaseGuid, IFormationPressureData
    {
        private string stCodeType;
        private string stDesc;

        [Description("ST Code Type")]
        [DisplayName("ST Code Type")]
        public string STCodeType
        {
            get { return stCodeType; }
            set
            {
                stCodeType = value;
                OnPropertyChanged("MiniPretestNumber");
            }
        }

        [Description("ST Description")]
        [DisplayName("ST Description")]
        public string STDesc
        {
            get { return stDesc; }
            set
            {
                stDesc = value;
                OnPropertyChanged("STDesc");
            }
        }

        
    }


}
