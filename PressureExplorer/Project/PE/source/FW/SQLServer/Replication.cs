using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;

using System.Data.SqlClient;    //ARS-20120719 ex ARS-20120718
using Microsoft.SqlServer.Management.Smo.Agent; //ARS-20120719 ex ARS-20120718
//using Microsoft.SqlServer.Replication;  //ARS-20120719 ex ARS-20120718
//add reference to PDSIDataSyncNET.dll;
using RWeb.Infrastructure.Interface;

namespace RWeb6.FW.SQLServer
{
    public class Replication : IDisposable
    {
        Microsoft.SqlServer.Management.Smo.Server server;

                //ARS-20120719 ex ARS-20120718
        public Replication(string connectionString)
        {
            object serverName;
            object userName;
            object password;

            SqlConnectionStringBuilder csb = new SqlConnectionStringBuilder(connectionString);
            csb.TryGetValue("Server", out serverName);
            csb.TryGetValue("User Id", out userName);
            csb.TryGetValue("Password", out password);

            setServer(serverName.ToString(), userName.ToString(), password.ToString());
        }

        //ARS-20120719 ex ARS-20120718
        private void setServer(string serverInstance, string userName, string password)
        {
            ServerConnection cn = new ServerConnection(serverInstance, userName, password);
            //server = new Microsoft.SqlServer.Management.Smo.Server(new ServerConnection(serverInstance, userName, password));
            server = new Microsoft.SqlServer.Management.Smo.Server(cn);
        }

        public Replication(string serverInstance, string userName, string password)
        {
            setServer(serverInstance, userName, password);
        }

        //ARS-20120719 ex ARS-20120718
        public bool IsSyncAvailable(string databaseName)
        {
            bool result = false;
            try
            {
                string sSQL = "SELECT * FROM sysmergesubscriptions ";
                sSQL += " WHERE db_name='" + databaseName + "'";
                sSQL += " and subid <> pubid";

                SqlConnection conn = new SqlConnection(server.ConnectionContext.ConnectionString + ";Initial Catalog=" + databaseName);
                conn.Open();
                SqlCommand cmd = new SqlCommand(sSQL, conn);
                SqlDataReader dr = cmd.ExecuteReader();
                result = dr.HasRows;

                conn.Close();
            }
            catch (Exception ex)
            {
                string errmsg = ex.Message;
            }
            return result;
        }

        //ARS-20120719 ex ARS-20120718
        public delegate void SyncErrorEventHandler(object sender, SyncErrorEventArgs e);
        public delegate void SyncProgressEventHandler(object sender, SyncProgressEventArgs e);
        public delegate void SyncCompletedEventHandler(object sender, SyncCompletedEventArgs e);

        public event SyncProgressEventHandler SyncProgress;
        public event SyncErrorEventHandler SyncError;
        public event SyncCompletedEventHandler SyncCompleted;

        public void Synchronize(string databaseName)
        {
            DataSync sync = new DataSync(databaseName, server.ConnectionContext.ConnectionString);

            sync.OnError += sync_OnError;
            sync.OnProgress += sync_OnProgress;
            sync.OnCompleted += sync_OnCompleted;

            try
            {
                sync.Start();
            }
            catch (Exception ex)
            {
                throw ex;
            }

            sync.OnError -= sync_OnError;
            sync.OnProgress -= sync_OnProgress;
            sync.OnCompleted -= sync_OnCompleted;

        }

        void sync_OnCompleted(ref string message)
        {
            if (SyncCompleted != null)
            {
                SyncCompleted(this, new SyncCompletedEventArgs(message));
            }
        }

        void sync_OnProgress(ref string message, ref bool cancel)
        {
            bool isCancel = false;

            if (SyncProgress != null)
            {
                SyncProgress(this, new SyncProgressEventArgs(message, 0, ref isCancel));
            }
            //send user cancelation action to datasync class
            cancel = isCancel;
        }

        void sync_OnError(ref string message, ref bool cancel)
        {
            bool isCancel = false;

            if (SyncError != null)
            {
                SyncError(this, new SyncErrorEventArgs(message, ref isCancel));
            }
            //send user cancelation action to datasync class
            cancel = isCancel;
        }

        //end of ARS-20120719 ex ARS-20120718

        #region IDisposable Members

        public void Dispose()
        {
            if (server != null)
            {
                if (server.ConnectionContext != null)
                {
                    if (server.ConnectionContext.SqlConnectionObject.State == System.Data.ConnectionState.Open)
                    {
                        server.ConnectionContext.Disconnect();
                    }
                    server = null;
                }
            }
        }

        #endregion
    }
}
