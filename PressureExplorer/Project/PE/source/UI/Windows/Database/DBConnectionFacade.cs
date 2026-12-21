using System;
using RWeb6.FW.Persistence;
using System.Windows.Forms;
using RWeb.Infrastructure.Security.Authentication.Interface;

namespace RWeb6.UI.Windows.Database
{
    /// <summary>
    /// Facade To Select Database Connection
    /// </summary>
    public static class DBConnectionFacade
    {
        public static void SetDatabaseConnection(DatabaseNotSetEventArgs eventArgs)
        {
            DialogResult result = showDBConnectionDialog();

            if (!eventArgs.Handled)
                eventArgs.Handled = (result == DialogResult.OK);
            else
            {
                if (result == DialogResult.OK)
                {
                    Application.Restart();
                }

                Environment.Exit(0);
            }
        }

        public static void SetDatabaseConnection()
        {
            if (showDBConnectionDialog() == DialogResult.OK)
            {
                const string msg = "Database connection has been changed. The application needs to be restarted for the change to take effect.\nDo you wish to restart the application now?";

                if (MessageBox.Show(msg, "Database Connection", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Application.Restart();
                    Environment.Exit(0);
                }
            }
        }

        private static DialogResult showDBConnectionDialog()
        {
            IConnectionStringProvider connStringProvider = ConnectionStringProviderFactory.GetConnectionStringProvider();

            switch (connStringProvider.SupportedDatabaseType)
            {
                case DatabaseType.MsAccess | DatabaseType.MsSql2000:
                    return ConnectionTypeSelector.ShowConnectionSelectorDialog();
                case DatabaseType.MsSql2000:
                    return SQLSelector.ShowSqlSelectorDialog();
                case DatabaseType.MsAccess:
                    return AccessSelector.ShowAccessSelectorDialog();
                default:
                    throw new Exception("The method or operation is not implemented.");
            }
        }
    }
}
