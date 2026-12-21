
using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;
using RWeb6.FW.Administration;
using RWeb6.FW.License.Interface.Services;
using PDSILicense_PE;   //ARS-20120922 ex ARS-20120430

//ARS-20120519 ex ARS-20120430
//this class is not a real services since the service attribute is not implemented
//this class is only for showing license info at splash screen
namespace RWeb.Infrastructure.Security.RWeb6Security
{
    public class RWeb5LicenserService : IRWebLicenser
    {

        private RWebLicense license = null;
        private bool developmentMode;

        public RWeb5LicenserService()
        {

            license = RWeb5LicensingFacade.Instance.GetLicense();

            this.developmentMode = File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "{FC5398A9-64F8-48fc-A117-AD47509AFAD5}"));
        }

        #region IRWebLicenser Members

        public int CheckLicense(string modulename)
        {
            return this.GetRemainingDays(modulename);
        }

        public int GetRemainingDays(string modulename)
        {
            if (this.developmentMode)
            {
                return 1;
            }

            if (license != null)
                return license.LimitRemaining;
            else
                return 0;
        }

        public int MaxMachines
        {
            get
            {
                if (this.developmentMode)
                {
                    return 1;
                }

                return license.MaxUsers;
            }
        }

        #endregion
    }
}
