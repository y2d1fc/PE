using System;
using System.Reflection;
using System.Configuration;
using System.IO;

namespace RWeb6.FW.Persistence
{
    public static class ConnectionStringProviderFactory
    {
        #region Variable
        private const string SETTING_KEY = "ConnectionStringProvider";
        private static IConnectionStringProvider connStringProvider;
        #endregion

        #region Static method

        public static IConnectionStringProvider GetConnectionStringProvider()
        {
            if (connStringProvider == null)
            {
                Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                if (config.AppSettings.Settings[SETTING_KEY] == null)
                {
                    throw new Exception("Connection String Provider setting not found");
                }

                string settingValue = config.AppSettings.Settings[SETTING_KEY].Value;
                String[] arrDBConnectionSettings = settingValue.Split(',');

                connStringProvider = GetConnectionStringProvider(arrDBConnectionSettings[0], arrDBConnectionSettings[1]);
                

                
            }

            return connStringProvider;
        }

        public static IConnectionStringProvider GetConnectionStringProvider(string assemblyName, string className)
        {
            if (connStringProvider != null && connStringProvider.GetType().FullName == className)
                return connStringProvider;

            string strInterfaceName = typeof(IConnectionStringProvider).Name;
            
            //TODO:Use method in Assembly Scanner (bcoz circular dependency, can't have reference to FW.Administration)
            Assembly asm;

            try
            {
                asm = Assembly.LoadFrom(string.Format(AppDomain.CurrentDomain.BaseDirectory + "\\{0}", assemblyName));
            }
            catch (FileNotFoundException ex)
            {
                throw new RWeb6Exception(string.Format("Assembly {0} not found in the Application folder!", assemblyName), ex);
            }

            Type dynamicType = null;

            if (!String.IsNullOrEmpty(className)) dynamicType = asm.GetType(className, false, false);

            if (dynamicType == null)
            {
                Type[] arrType = asm.GetTypes();

                foreach (Type type in arrType)
                {
                    if (type.GetInterface(strInterfaceName) != null)
                    {
                        dynamicType = type;
                        break;
                    }
                }
            }

            if (dynamicType != null)
                return connStringProvider = (IConnectionStringProvider)Activator.CreateInstance(dynamicType);
            else
                throw new RWeb6Exception(string.Format("Assembly {0} does not contain a class that implement {0} interface!", assemblyName));
        }

        #endregion
    }
}
