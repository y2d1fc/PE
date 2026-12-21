using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Practices.CompositeUI;
using System.Windows.Forms;
using RWeb6.FW.License.Interface.Services;

namespace RWeb6.FW.License
{
    [Service(typeof(IModularLicenser))]
    public class ModularLicenserService:IModularLicenser
    {

        #region IModularLicenser Members

        public void CheckLicense(string modulename)
        {
            MessageBox.Show("Method Check Modular License");
        }

        public void ExtendLicense(string licensekey,string modulename)
        {
            MessageBox.Show("Extend Modular License");
        }

        #endregion
    }
}
