using System;
using RWeb6.FW.Administration;
using RWeb6.FW.Persistence;
using System.Data.Common;
using System.IO;

using Microsoft.Win32;  //ARS

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Represents connection string provider for R-Web 5.
    /// </summary>
    public class RWeb5ConnectionStringProvider : IConnectionStringProvider
    {

        private static readonly string defaultDB = string.Format(RWebSettings.CommonAppDataPath + "{0}", "RWEB_Samplex.mdb");   //ARS-20120505, change RWEB_Sample to RWEB_Samplex so to make sure the mdb file could not be found

        private static readonly string defaultConstring = string.Format(@"Provider=MSDataShape;Data Provider=Microsoft.Jet.OLEDB.4.0;Data Source= {0};Persist Security Info=True;Jet OLEDB:Database Password=power;", defaultDB);
     
        #region IConnectionStringProvider Members

        public string ConnectionString
        {
            get
            {
                //string cs = RWeb5Setting.GetConnectionString();

                string cs;

                //YFC 20260519 == Update Connection Factory dengan parameter passing rweb5
                if (RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5 != null)
                    cs = RWeb.Infrastructure.Interface.CommandLineParser.ConnectionStringRWEB5;
                else
                    cs = RWeb5Setting.GetConnectionString();

                DbConnectionStringBuilder csb = new DbConnectionStringBuilder();
                csb.ConnectionString = cs;

                object database;

                    if (csb.ConnectionString.ToUpper().IndexOf(("Initial Catalog").ToUpper()) > 0)
                    {
                        csb.TryGetValue("Initial Catalog", out database);

                        if (database != null)   // must be sql server
                        {
                            return cs;
                        }
                    }

                    //ARS-Access Driver Bug
                    if (!accessDriverAvailable())
                    {
                        //throw new NoAccessDriverException();

                        bool handled = Module.accessDriverNotAvailable();
                        if (handled)
                        {
                            return ConnectionString;
                        }
                        Environment.Exit(0);
                    }

                    csb.TryGetValue("Data Source", out database);

                    if (database == null || !File.Exists(database.ToString()))
                    {
                        if (File.Exists(defaultDB))
                        {
                            RWeb5Setting.SetConnectionString(defaultConstring);
                            return defaultConstring;
                        }
                        bool handled = Module.connectionStringNotSet();
                        if (handled)
                        {
                            return ConnectionString;
                        }

                        Environment.Exit(0);
                    }
                return cs;                
            }
        }

        public DatabaseType SupportedDatabaseType
        {
            get {
                //ARS-20120328 - no PE use sqlserver only
                return DatabaseType.MsSql2000; 
                //return DatabaseType.MsSql2000 | DatabaseType.MsAccess;
                //return DatabaseType.MsAccess;
            }
        }

        #endregion

        //ARS-Access Driver Bug
        private void getAllDriversList()
        {
            RegistryKey rootKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\ODBC\ODBCINST.INI", false);

            string[] drivers = rootKey.GetSubKeyNames();
        }

        private bool accessDriverAvailable()
        {
            RegistryKey rootKey = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\ODBC\ODBCINST.INI", false);

            string[] drivers = rootKey.GetSubKeyNames();
            foreach (string d in drivers)
            {
                if (d.ToUpper().Contains(("Microsoft Access Driver").ToUpper()))
                {
                    return true;
                }
            }
            return false;

        }

        private bool accessApplicationAvailable()
        {
            RegistryKey rootKey = Registry.ClassesRoot.OpenSubKey(@"Access.Application\CurVer", false);

            if (rootKey == null) return false;

            string value = rootKey.GetValue("").ToString();
            //int verNum = int.Parse(value.Substring(value.IndexOf("Access.Application.")));

            return value.Contains("Access.Application");
        }
    }
}
