
//ARS-20120509 ex ARS-20120430

using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Security.Authorization.Interface.Services;

using CrypKeyNET6;
using PDSILicense_PE;   //ARS-20120922 ex ARS-20120430
using System.Windows.Forms;
using System.IO;

using PDSIAuthLog;  //ARS-20130122

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Handle RWeb5 Crypkey licensing scheme
    /// adapt from Authorize module in Rweb5 VB6 project
    /// </summary>
    public class RWeb5LicensingFacade
    {
        private PDSILicense_PE.RWebLicenseManager licenseManager;
        private PDSILicense_PE.RWebLicense license;
        private bool isCrypkyInitialized = false;

        private static System.Timers.Timer licenseChecker = new System.Timers.Timer(65535);
        private static RWeb5LicensingFacade _me;

        private bool developmentMode;

        //ARS-20130122
        private string licensePath;
        private string authLogFilePath;
        private string rwebUserName;

        #region Constructor & Destructor
		
        private RWeb5LicensingFacade()
        {
            licenseManager = null;
            license = null;

            this.developmentMode = File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "{FC5398A9-64F8-48fc-A117-AD47509AFAD5}"));

            if (!developmentMode)
                licenseChecker.Elapsed += licenseChecker_Elapsed;

            licensePath = this.getLicensePath();
            authLogFilePath = licensePath;

            if (!authLogFilePath.StartsWith("\\"))
            {
                string commonAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
                commonAppDataPath = Path.Combine(commonAppDataPath, System.Windows.Forms.Application.CompanyName);
                commonAppDataPath = Path.Combine(commonAppDataPath, System.Windows.Forms.Application.ProductName);

                if (!System.IO.Directory.Exists(commonAppDataPath))
                    System.IO.Directory.CreateDirectory(commonAppDataPath);

                authLogFilePath = commonAppDataPath;
            }

            rwebUserName = RWeb5SecurityFacade.GetCurrentUser().UserName;

            AuthenticationLogClass authLog = new AuthenticationLogClass();
            authLog.CloseAuthLogRecords(authLogFilePath, rwebUserName);
            authLog.CreateAuthLogRecord(authLogFilePath, rwebUserName);
            

        }

        ~RWeb5LicensingFacade()
        {
            AuthenticationLogClass authLog = new AuthenticationLogClass();
            authLog.CloseAuthLogRecords(authLogFilePath, rwebUserName);

            isCrypkyInitialized = false;
            licenseChecker.Stop();

            if (!developmentMode)
                licenseChecker.Elapsed -= licenseChecker_Elapsed;

            EndCrypkey();

            
        }
  
	    #endregion       

        #region Event Listener

        static void licenseChecker_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {

            licenseChecker.Stop();
            //////Instance.StopTimer();

            //TODO: put rwebauth check code here
            //int decrement = 0;
            //int intAuth = 0;
            //intAuth = Instance.licenseManager.GetAuthorization(ref decrement);

            LicenseChecking dlc = new LicenseChecking(doLicenseChecking);
            IAsyncResult iftAr = dlc.BeginInvoke(new AsyncCallback(doLicenseCheckingComplete), null);
            
            //AsyncCallback callBack = new AsyncCallback(doLicenseChecking);

            //licenseChecker.Start();
            //////Instance.StartTimer();

        }

        #endregion

        #region Accessor

        public static RWeb5LicensingFacade Instance
        {
            get
            {
                if (_me == null)
                    _me = new RWeb5LicensingFacade();

                return _me;
            }
        }

        #endregion

        #region Public Methods

        public RWebLicense GetLicense()
        {
            if (!isCrypkyInitialized)
                this.InitializeCrypkey();

            return licenseManager.GetLicense();
        }

        /// <summary>
        /// decrement license limit
        /// </summary>
        /// <returns></returns>
        public bool Authorize()
        {
            if (developmentMode)
                return getAuthorization(0);
            else
                return getAuthorization(1);
        }


        public bool IsAuthorized()
        {
            return getAuthorization(0);
        }

        /// <summary>
        /// to change license 
        /// </summary>
        public void ReAuthorize()
        {
            licenseChecker.Stop();

            licenseManager.Authorize();
            bool bAuthChange = licenseManager.AuthorizationChanged;

            if (bAuthChange)
            {
                //call GetLicense everytime we need current license information
                license = licenseManager.GetLicense();

                //initialize = OK, save LicenseServer path to RWebSetting
                RWeb5Setting.SetLicenseFolder(license.LicenseFolder);

                EndCrypkey();

                string errMsg = "License changes detected, this application will now close.  Please restart application and log in.";
                //throw new RWeb5LicenseException(errMsg);
                MessageBox.Show(errMsg, "Licensing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Environment.Exit(0);
            }

            licenseChecker.Start();
        }

        public void StartLicenseChecking()
        {
            licenseChecker.Start();
        }

        #endregion

        #region Internal Methods

        internal bool InitializeCrypkey()
        {
            string debugmsg = string.Empty;

            try
            {
                string filePath = getLicensePath();
                string licensePath = string.Empty;

                if (filePath.Trim() == string.Empty)
                    licensePath = AppDomain.CurrentDomain.BaseDirectory;    //standalone license
                else
                    licensePath = filePath;

                string localFolderPath = AppDomain.CurrentDomain.BaseDirectory;  // System.IO.Path.GetDirectoryName(filePath);

                debugmsg = "licenseManager = new RWebLicenseManagerClass();";

                licenseManager = new RWebLicenseManagerClass();
                licenseManager.set_LocalExeFolder(ref localFolderPath);

                int lngInit = licenseManager.Init(LicenseManagerTypeEnum.lmtClient, licensePath);

                if (lngInit != 0)
                {
                    if (lngInit == -1)   //not initialized
                    {
                        if (filePath.Trim() != localFolderPath.Trim())  //if using network license fail, then try to use local license
                        {
                            licensePath = localFolderPath;
                            lngInit = licenseManager.Init(LicenseManagerTypeEnum.lmtClient, licensePath);

                            if (lngInit != 0)
                            {
                                EndCrypkey();
                                string msg = licenseManager.LastErrorMessage;
                                throw new RWeb5LicenseException("Authorization initialization failed", new Exception(msg));
                            }
                        }

                        ////while (!licenseManager.AuthorizationChanged)
                        ////{
                        ////    licenseManager.Authorize();

                        ////    if (licenseManager.AuthorizationCancelled)
                        ////        throw new RWeb5LicenseException("Authorization cancelled by user");
                        ////    //Environment.Exit(-1);
                        ////}
                        //////authorization success
                    }
                    else
                    {
                        RWebLicenseError err = licenseManager.LastError;
                        string sMsg = err.Description;
                        int lErr = err.ErrorCode;

                        if (lErr == -209 || lErr == -27)
                            sMsg += "\n\nMake sure the crp32002.ngn file is located in your license directory.";
                        else if (lErr == -21)
                            sMsg += "\n\nObtain a newer License Manager program.";
                        else if (lErr == -24)       //ARS-20120922 ex ARS-20120430
                            sMsg += "\n\nLicensing Service is not installed or started";

                        EndCrypkey();
                        throw new RWeb5LicenseException("An error has occured in the licensing protection software." + sMsg);
                    }
                    //string msg = "An error has occured in the licensing protection software. Please note the following error:\n" + license.ExplainErr(CrypKeyNET6.CKExplainEnum.CKAuthError, (int)result) + @"\nError Number:" + ((int)result).ToString();
                    //string msg = "An error has occured in the licensing protection software. Please note the following error:\n" +  @"\nError Number:" + ((int)result).ToString();
                    //throw new RWeb5SecurityException(msg);
                }
                
                //save the latest use setting in rwebsetting.adtg
                //license = licenseManager.GetLicense();
                //RWeb5Setting.SetLicenseFolder(license.LicenseFolder);

                //licenseChecker.Start;
                isCrypkyInitialized = true;
            }
            catch (RWeb5LicenseException ex)
            {
                //ARS-20120823 ex ARS-20120430
                EndCrypkey();
                MessageBox.Show(ex.Message, "License Exception", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                throw ex;
            }

            catch (Exception ex)
            {
                EndCrypkey();
                string errmsg = ex.Message;
                throw new RWeb5LicenseException("License initialization was failed:\n" + ex.Message, ex);
            }

            //license = licenseManager.GetLicense();
            return true;
        }

        internal void EndCrypkey()
        {
            license = null;
            isCrypkyInitialized = false;

            try
            {

                if (licenseManager != null)
                {
                    licenseManager.Dispose();
                    licenseManager = null;
                }
            }
            catch
            {

            }
        }

        #endregion

        #region Private Methods

        private bool getAuthorization(int decrement)
        {
            try
            {
                string sMsg = string.Empty;
                int nAuthResult = 0;    //CKAuthErrorEnum.CKAuthOk;

                RWebLicenseError licenseError;

                licenseChecker.Stop();

                //int decrement = 0;
                nAuthResult = licenseManager.GetAuthorization(ref decrement);   //no license decrement, because it's only license check

                if (nAuthResult != 0)   //CKAuthErrorEnum.CKAuthOk
                {
                    if (nAuthResult > 0)    //user has to wait in queue
                        return false;

                    if (licenseManager.AuthorizationCancelled)
                        return false;

                    licenseError = licenseManager.LastError;

                    if (nAuthResult == -4)  //CKAuthErrorEnum.CKAuthNotPresent
                        return false;
                    else if (nAuthResult == -19)    //CKAuthErrorEnum.CKAuthNetworkNotAllowed
                    {
                        sMsg = "A network license has not been issued or network privileges have not been granted to the license server that you are attempting to connect to.";
                        throw new RWeb5LicenseException(sMsg);
                    }
                    else
                    {
                        if (licenseError != null)
                        {
                            sMsg = licenseError.Description;
                            throw new RWeb5LicenseException("Authorization failure, " + sMsg);
                        }
                    }

                    return false;
                }

                license = licenseManager.GetLicense();
                RWeb5Setting.SetLicenseFolder(license.LicenseFolder);

                licenseChecker.Start();
            }
            catch (Exception ex)
            {
                string errmsg = ex.Message;
                licenseChecker.Start();

            }

            return true;
        }

        private string getLicensePath()
        {
            // What about floating license??
            //TODO: change this RWEB.EXE into SHELL.EXE
            return RWeb5Setting.GetLicenseFolder(); //+ @"\RWEB.EXE";
        }


        #endregion

        #region License checking with async method

        private delegate void LicenseChecking();

        static void doLicenseChecking()
        {
            //int decrement = 0;
            //int intAuth = 0;
            //intAuth = Instance.licenseManager.GetAuthorization(ref decrement);

            //if (intAuth != 0)
            //{
            //    string errMsg = Instance.licenseManager.LastErrorMessage;
            //}

            
            bool isAuthorized = Instance.IsAuthorized();
            if (!isAuthorized)
                Environment.Exit(0);
                //throw new RWeb5LicenseException("Cannot authorize Pressure Explorer, license was expired or removed.");
        }

        // The following method is called when each asynchronous operation completes.
        static void doLicenseCheckingComplete(IAsyncResult result)
        {
            licenseChecker.Start();
        }

        #endregion

    }
}
