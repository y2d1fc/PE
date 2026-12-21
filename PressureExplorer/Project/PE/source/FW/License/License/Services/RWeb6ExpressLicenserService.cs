//AS-20140612 Remove DeployLX
//#define USE_DEPLOYLX

using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;
using RWeb6.FW.Administration;
using RWeb6.FW.License.Interface.Services;

#if USE_DEPLOYLX
using DeployLX.Licensing.v4;
#endif

namespace RWeb6.FW.License.Services
{
    [Service(typeof(IRWebLicenser))]
    public class RWeb6ExpressLicenserService:IRWebLicenser
    {
        #region Private Members

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const char SEPERATOR_CHAR = ':';
        private const string SALT = "RW";
        private const string LicenseFileName = "client-license.lic";
        private static readonly DateTime baseDate = new DateTime(2000, 1, 1);

#if USE_DEPLOYLX
        private LicenseHelper licenseHelper;
#endif

        private bool developmentMode;

        #endregion

        public RWeb6ExpressLicenserService()
        {

#if USE_DEPLOYLX
            this.licenseHelper = new LicenseHelper(RWebSettings.CommonAppDataPath);
#endif
            this.developmentMode = File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "{FC5398A9-64F8-48fc-A117-AD47509AFAD5}"));
        }

        #region IRWeb6ExpressLicenser Members

#if USE_DEPLOYLX

        public int CheckLicense(string moduleName)
        {
            return this.GetRemainingDays(moduleName);
        }

        public int GetRemainingDays(string moduleName)
        {
            if (this.developmentMode)
            {
                return 1;
            }
            
            // Check existence of license file
            string licenseFilePath = getLicenseFilePath();
            if (!File.Exists(licenseFilePath))
            {
                throw new RWeb6LicenseException("A valid license could not be obtained.\nPlease contact support@r-web.com for assistance.");
            }

            this.licenseHelper.Required();
            return this.licenseHelper.DaysRemaining;
        }

        public int MaxMachines
        {
            get 
            {
                if (this.developmentMode)
                {
                    return 1;
                }
                return this.licenseHelper.MaxMachines; 
            }
        }

        private static string getLicenseFilePath()
        {
            return Path.Combine(RWebSettings.CommonAppDataPath, LicenseFileName);
        }

#else
        //This method should check the license and prompt the user to renew if not valid.
        //If the user fails to provide a valid license an exception will be thrown.
        //If all is well the remaining days are returned.
        //Note: 0 is valid.
        public int CheckLicense(string modulename)
        {
            //Loop until valid license found or exit
            while (true)
            {
                log.Info("Checking license for module: " + modulename);
                int remainingDays = -1;
                try
                {
                    remainingDays = GetRemainingDays(modulename);
                    //No exception - so license found
                    if (remainingDays >= 0)
                    {
                        //All is well - return days left
                        return remainingDays;
                    }
                }
                //License missing or invalid
                catch (RWeb6LicenseException ex)
                {
                    log.Error("License error: " + ex.Message, ex);
                }

                //At this point ask for a new license.
                LicenseDialog dialog = new LicenseDialog();
                dialog.ModuleName = modulename;
                dialog.SiteKey = HardwareInfoRetrieval.GetSiteKey();
                //dialog.Status = "License Expired";
                DialogResult result = dialog.ShowDialog();

                //Did they cancel?
                if (result == DialogResult.Cancel && result!=DialogResult.OK)
                {
                    log.Warn("No valid license found for module: " + modulename);
                    throw new RWeb6LicenseException("No valid license found for module: " + modulename);
                }

                //Save new license
                string encrypted = dialog.LicenseKey;
                if (encrypted == null || encrypted.Equals(""))
                {
                    log.Warn("No valid license found for module: " + modulename);
                    throw new RWeb6LicenseException("No valid license found for module: " + modulename);
                }
                try
                {
                    string fileName = GetLicenseFilePath(modulename);
                    if (File.Exists(fileName))
                    {
                        File.Delete(fileName);
                    }

                    StreamWriter file = new StreamWriter(GetLicenseFilePath(modulename));
                    file.WriteLine(encrypted);
                    file.Close();
                }
                catch (IOException ex)
                {
                    log.Warn("Error saving new license file: " + ex.Message);
                    throw new RWeb6LicenseException("Error saving new license file: " + ex.Message, ex);
                }
            }
        }

        //This method checks the license but does not ask for a new one.
        //It will return a negative number for an expired license and throw an exception for a missing one.
        public int GetRemainingDays(string modulename)
        {
            string licenseFileName = GetLicenseFilePath(modulename);
            if (!File.Exists(licenseFileName))
            {
                log.Warn("License not found: " + licenseFileName);
                throw new RWeb6LicenseException("License not found: " + licenseFileName);
            }

            //OK file exists - read it.
            string encrypted = "";
            try
            {
                StreamReader myFile = new StreamReader(licenseFileName);
                encrypted = myFile.ReadLine();
                myFile.Close();
            }
            catch (IOException ex)
            {
                log.Warn("Problem reading license file: " + ex.Message);
                throw new RWeb6LicenseException("Problem reading license file: " + ex.Message, ex);
            }

            return GetRemainingDays(encrypted, modulename);
        }

        public int MaxMachines
        {
            get
            {
                if (this.developmentMode)
                {
                    return 1;
                }
                //return this.licenseHelper.MaxMachines;
                return 1;
            }
        }

        private static string GetLicenseFilePath(string modulename)
        {
            //use path of application data that is shared among all user
            return string.Format(RWebSettings.CommonAppDataPath + "{0}.rwl", modulename);
        }

        public int GetRemainingDays(string encryptedlicense, string modulename)
        {
            //Decrypt the string
            string decrypted = "";
            try
            {
                string siteCode = HardwareInfoRetrieval.GetSiteKey();
                decrypted = XTEAEncryption.XTEAEncryption.DecryptText(encryptedlicense, siteCode, SALT);
            }
            catch (Exception ex)
            {
                log.Warn("Unable to decrypt license file: " + ex.Message);
                throw new RWeb6LicenseException("Unable to decrypt license file: " + ex.Message, ex);
            }

            //Now we have decrypted check the module name part.
            string[] parts = decrypted.Split(SEPERATOR_CHAR);
            if (parts.Length!=2 || !parts[0].Equals(modulename))
            {
                log.Warn("License does not apply to this module: " + modulename);
                throw new RWeb6LicenseException("License does not apply to this module: " + modulename);
            }

            //Extract the date part as expiry date
            //string dayNumberString = pasrts[1];
            string dayNumberString = parts[1];

            int dayNumber = 0;
            try
            {
                dayNumber = Convert.ToInt32(dayNumberString);
            }
            catch (FormatException ex)
            {
                log.Warn("Invalid expiry date in license: " + dayNumberString);
                throw new RWeb6LicenseException("Invalid expiry date in license: " + dayNumberString, ex);
            }

            //Convert to a real date and return remaining days.
            DateTime expiryDate = baseDate.AddDays(dayNumber);
            TimeSpan remaining = expiryDate - DateTime.Now;
            return remaining.Days;
        }
#endif
        #endregion
    }
}

