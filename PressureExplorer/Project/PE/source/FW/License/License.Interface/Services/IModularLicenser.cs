using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.FW.License.Interface.Services
{
    public interface IModularLicenser
    {
        void CheckLicense(string modulename);
        void ExtendLicense(string licensekey,string modulename);
    }
}
