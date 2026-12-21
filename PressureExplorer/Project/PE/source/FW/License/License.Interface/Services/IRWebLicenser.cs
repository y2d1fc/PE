using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Xml;

namespace RWeb6.FW.License.Interface.Services
{
    public interface IRWebLicenser
    {
        int CheckLicense(string modulename);
        int GetRemainingDays(string modulename);
        int MaxMachines { get; }
    }
}
