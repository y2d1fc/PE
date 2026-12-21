using System;
using System.IO;
using System.Text;
using RWeb6.FW.Administration;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Represents RWeb 5 settings
    /// </summary>
    public class RWeb5Setting
    {
        #region Private constants

        private const string SettingFile = "RWeb6Config.adtg";
        private const string RWebApplication = "R-WEB SQL";
        private const string RWebSetting = "Settings";
        private const string ConnectionStringKey = "Connection String";

        private const string LicenseServerKey = "LicenseServer";    //ARS-20120503

        private const string RWebPreferenceSetting = "Preferences"; //ARS-20150430

        #endregion

        #region Constructor

        private RWeb5Setting()
        {
        }

        #endregion

        #region Encapsulate some common settings

        public static string GetConnectionString()
        {
            return GetSetting(RWebApplication, RWebSetting, ConnectionStringKey);
        }

        internal static string GetLicenseFolder()
        {
            //ARS-20120503 ex ARS-20120430
            //return GetSetting(RWebApplication, RWebSetting, "LicenseServer");

            string licenseFolder = string.Empty;

            try
            {
                licenseFolder = GetSetting(RWebApplication, RWebSetting, LicenseServerKey);
            }
            catch
            {
                //
            }

            if (licenseFolder == string.Empty)
            
            {
                //licenseFolder = AppDomain.CurrentDomain.BaseDirectory;
                setSetting(RWebApplication, RWebSetting, LicenseServerKey, licenseFolder);
            }
            
            
    
            return licenseFolder;
        }

        internal static string GetDataSource()
        {
            return GetSetting(RWebApplication, RWebSetting, "DataSource");
        }

        //TODO: added by wahyu, to update connection string in the setting file
        public static void SetConnectionString(string connString)
        {
            string strEncryptedConnString = RWeb5Cryptography.Encrypt(connString);
            setSetting(RWebApplication, RWebSetting, ConnectionStringKey, strEncryptedConnString);
        }

        //ARS-20120513 ex ARS-30120430
        public static void SetLicenseFolder(string value)
        {
            setSetting(RWebApplication, RWebSetting, LicenseServerKey, value);
        }

        #endregion

        #region Generic setting reader

        internal static string GetSetting(string application, string section, string key)
        {
            object setting = getSetting(application, section, key);
            Byte[] val = (Byte[])setting;

            UnicodeEncoding enc = new UnicodeEncoding();
            string settingValue = enc.GetString(val);

            // Connection string is encrypted, need to decrypt it first before encode it
            if (key == ConnectionStringKey)
            {
                settingValue = RWeb5Cryptography.Decrypt(settingValue);
            }

            //if (RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5 != null)
            //{
            //    settingValue = RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5;
            //}
            return settingValue;
        }

        private static object getSetting(string application, string section, string key)
        {
            // Open RWeb settings
            ADODB.Recordset settings = new ADODB.Recordset();
            string settingsPath = getSettingFilePath();
            if (!File.Exists(settingsPath))
            {
              if (!Directory.Exists(Path.GetDirectoryName(settingsPath)))
              {
                Directory.CreateDirectory(Path.GetDirectoryName(settingsPath));
              }

                //Commented by FN: no need to throw exception. Automatically create new configuration file, if the configuration file is not exist
                //throw new RWeb5SecurityException("Settings file cannot be found in user application folder.");

                File.WriteAllBytes(settingsPath, Properties.Resources.RWeb6Config);
            }

            settings.Open(settingsPath, Type.Missing, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, -1);

            // Filter for requested setting
            settings.Filter = "AppName = '" + application + "' AND Section = '" + section + "' AND Key = '" + key + "'";

            object settingValue = new byte[0];  //ARS-20120503 ex ARS-20120430
            if (settings.RecordCount == 0)
            {
                setSetting(application, section, key, "");
                //throw new RWeb5SecurityException("License folder cannot be found.");
            }
            else
                settingValue = settings.Fields["Setting"].Value;

            //settings.Close();
            return settingValue;
        }

        /// <summary>
        /// Get file path to RWeb5 setting file.
        /// </summary>
        /// <returns></returns>
        private static string getSettingFilePath()
        {
            return RWebSettings.CommonAppDataPath + SettingFile;//Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\RWEB\" + SettingFile;//return RWebSettings.CommonAppDataPath + SettingFile;
        }

        #endregion

        #region Generic setting writer

        // added by wahyu
        private static void setSetting(string app, string section, string key, string constringObj)
        {
            ADODB.Recordset ado = new ADODB.Recordset();
            string settingsPath = getSettingFilePath();
            if (!File.Exists(settingsPath))
            {
                throw new FileNotFoundException("Setting file cannot be found!");
            }
            ado.Open(settingsPath, Type.Missing, ADODB.CursorTypeEnum.adOpenKeyset, ADODB.LockTypeEnum.adLockOptimistic, -1);

            ado.Filter = "AppName = '" + app + "' AND Section = '" + section + "' AND Key = '" + key + "'";
            if (ado.RecordCount == 0)
            {
                //ARS-20120503 ex ARS-20120430
                //if no record, then create a new one
                // add new setting

                ado.Filter = 0;
                ado.AddNew("AppName", app);
                ado.Fields["Section"].Value = section;
                ado.Fields["Key"].Value = key;

                //throw new Exception("No license folder.");
            }


            //ARS-20120503 ex ARS-20120430
            //why always delete all records?
            //while (!ado.EOF)
            //{
            //    ado.Delete(ADODB.AffectEnum.adAffectCurrent);
            //    ado.MoveNext();
            //}

            //// add new setting
            //ado.AddNew("AppName", app);
            //ado.Fields["Section"].Value = section;
            //ado.Fields["Key"].Value = key;
            ado.Fields["Setting"].AppendChunk(constringObj);

            ado.Filter = 0;
            ado.Save(settingsPath, ADODB.PersistFormatEnum.adPersistADTG);
        }

        #endregion

        #region Preference Setting Reader/Writer
        //ARS-20150430: method for get/set preference value

        public static string GetPreferenceSetting(string key)
        {
            return GetSetting(RWebApplication, RWebPreferenceSetting, key);
        }

        public static void SetPreferenceSetting(string key, string value)
        {
            setSetting(RWebApplication, RWebPreferenceSetting, key, value);
        }


        #endregion

    }
}
