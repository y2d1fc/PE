using System;
using System.Windows.Forms;
using System.IO;
using System.Security.Permissions;
using System.Security;

namespace RWeb6.FW.Administration
{

    public static class RWebSettings
    {
        #region Variable

        private static string _commonAppDataPath;

        #endregion

        #region Constructor

        static RWebSettings()
        {
            string userAppDataPath = string.Concat(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Path.DirectorySeparatorChar, Application.CompanyName, Path.DirectorySeparatorChar, Application.ProductName, Path.DirectorySeparatorChar);

            if (Directory.Exists(userAppDataPath))
            {
                _commonAppDataPath = userAppDataPath;
            }
            else
            {
                string allUserAppDataPath = string.Concat(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), Path.DirectorySeparatorChar, Application.CompanyName, Path.DirectorySeparatorChar, Application.ProductName, Path.DirectorySeparatorChar);

                if (Directory.Exists(allUserAppDataPath) && canWriteToFolder(allUserAppDataPath))
                {
                    _commonAppDataPath = allUserAppDataPath;
                }
                else
                {
                    Directory.CreateDirectory(userAppDataPath);
                    _commonAppDataPath = userAppDataPath;
                }
             }
        }

        #endregion

        #region Property

        /// <summary>
        /// Gets the path for the common application data folder.
        /// Follow the preference at install. If the user select All Users then the location of the folder is in CommonApplicationData/[CompanyName]/[ProductName]/ 
        /// and If the user select Just Me or the user doesn't have write permission to the CommonApplicationData folder then the location of the folder is in ApplicationData/[CompanyName]/[ProductName]
        /// </summary>
        public static string CommonAppDataPath
        {
            get
            {
                return _commonAppDataPath;
            }
        }

        #endregion

        #region Method

        private static bool canWriteToFolder(string folderPath)
        {
  
            FileIOPermission filePermission = new FileIOPermission(FileIOPermissionAccess.Write | FileIOPermissionAccess.Read, folderPath);
            
            try
            {
                filePermission.Demand();
            }
            catch (SecurityException)
            {
                return false;
            }

            return true;
        }

        #endregion
    }
}
