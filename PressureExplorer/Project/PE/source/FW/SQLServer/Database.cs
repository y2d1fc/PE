using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Common;
using log4net;



/*
    for SQL2008 support when populate database, updated reference are:
    version 9:
    Microsoft.SqlServer.ConnectionInfo
    Microsoft.SqlServer.Smo
    Microsoft.SqlServer.SmoEnum
    Microsoft.SqlServer.SqlEnum
    Microsoft.SqlServer.WmiEnum

    version 10:
    Microsoft.SqlServer.ConnectionInfo
    Microsoft.SqlServer.Management.Sdk.Sfc
    Microsoft.SqlServer.Smo
    Microsoft.SqlServer.SmoExtended
    Microsoft.SqlServer.SqlEnum
    Microsoft.SqlServer.SqlWmiManagement
    Microsoft.SqlServer.WmiEnum
*/

namespace RWeb6.FW.SQLServer
{
    public class Database : IDisposable
    {
        public const string MASTER_DATABASE = "master";
        const string SYS_ADMIN_ROLE = "sysadmin";
        private static ILog logger = LogManager.GetLogger(typeof(Database));

        public delegate void CompleteEventHandler(object sender, CompleteEventArgs e);
        public delegate void PercentCompleteEventHandler(object sender, PercentCompleteEventArgs e);

        public event PercentCompleteEventHandler PercentCompleteMessage;
        public event CompleteEventHandler CompleteMessage;

        Microsoft.SqlServer.Management.Smo.Server server;

        public string ServerName
        {
          get
          {
            return server.Name;
          }
        }

        public string Version
        {
          get
          {
            return server.ConnectionContext.ServerVersion.Major + "." + server.ConnectionContext.ServerVersion.Minor + "." + server.ConnectionContext.ServerVersion.BuildNumber;
          }
        }

        public Database(string serverInstance, string userName, string password)
        {
            ServerConnection cn = new ServerConnection(serverInstance, userName, password);
            //server = new Microsoft.SqlServer.Management.Smo.Server(new ServerConnection(serverInstance, userName, password));
            server = new Microsoft.SqlServer.Management.Smo.Server(cn);
        }

    #region Restore Database
    public void Restore(string targetDatabaseName, string BackupFileName)
    {
      Microsoft.SqlServer.Management.Smo.Database database;
      database = server.Databases[targetDatabaseName];

      if (database == null)
      {
        throw new InvalidDatabaseException(targetDatabaseName);
      }
      else
      {
        if (System.IO.File.Exists(BackupFileName))
        {
          Restore restore = new Restore();
          server.ConnectionContext.Connect();

          restore.Devices.AddDevice(BackupFileName, DeviceType.File);
          restore.ReplaceDatabase = true;
          restore.PercentCompleteNotification = 10;
          restore.PercentComplete += new Microsoft.SqlServer.Management.Smo.PercentCompleteEventHandler(Restore_PercentComplete);
          restore.Complete += new ServerMessageEventHandler(Restore_Complete);
          restore.Database = targetDatabaseName;

          restore.RelocateFiles.Add(new RelocateFile(database.FileGroups[0].Files[0].Name, database.FileGroups[0].Files[0].FileName));
          restore.RelocateFiles.Add(new RelocateFile(database.LogFiles[0].Name, database.LogFiles[0].FileName));

          server.KillAllProcesses(database.Name);
          server.ConnectionContext.SqlConnectionObject.ChangeDatabase(MASTER_DATABASE);
          restore.SqlRestore(server);

          database = server.Databases[targetDatabaseName];
          database.SetOnline();

        }
        else
        {
          throw new System.IO.FileNotFoundException("File not found", BackupFileName);
        }
      }
    }

    void Restore_Complete(object sender, Microsoft.SqlServer.Management.Common.ServerMessageEventArgs e)
    {
      if (CompleteMessage != null)
        CompleteMessage(sender, new CompleteEventArgs(e.Error.ToString()));
    }

    void Restore_PercentComplete(object sender, Microsoft.SqlServer.Management.Smo.PercentCompleteEventArgs e)
    {
      if (PercentCompleteMessage != null)
        PercentCompleteMessage(sender, new PercentCompleteEventArgs(e.Error.ToString(), e.Percent));
    }
    #endregion

    #region Backup Database
    public void Backup(string databaseName, string FileName)
    {
      //Backing-up to special folders (eg. My Documents, Desktop) will require elevated privilages.
      //The SQL Server service (Computer Management->Services->SQL Server (instance name)) must be running
      //using a valid 'real' user account (eg. Administrator) instead of the default Local System Account.
      Backup backup = new Backup();

      backup.Action = BackupActionType.Database;

      backup.Database = databaseName;
      backup.Devices.Add(new BackupDeviceItem(FileName, DeviceType.File));

      backup.Initialize = true;
      backup.Checksum = true;
      backup.ContinueAfterError = true;
      backup.Incremental = false;
      backup.LogTruncation = BackupTruncateLogType.Truncate;
      backup.PercentComplete += new Microsoft.SqlServer.Management.Smo.PercentCompleteEventHandler(backup_PercentComplete);
      backup.Complete += new Microsoft.SqlServer.Management.Common.ServerMessageEventHandler(backup_Complete);
      backup.LogTruncation = BackupTruncateLogType.Truncate;

      backup.SqlBackup(server);
    }

    void backup_Complete(object sender, Microsoft.SqlServer.Management.Common.ServerMessageEventArgs e)
    {
      if (CompleteMessage != null)
      {
        CompleteMessage(sender, new CompleteEventArgs(e.Error.ToString()));
      }
    }

    void backup_PercentComplete(object sender, Microsoft.SqlServer.Management.Smo.PercentCompleteEventArgs e)
    {
      if (PercentCompleteMessage != null)
      {
        PercentCompleteMessage(sender, new PercentCompleteEventArgs(e.Error.ToString(), e.Percent));
      }

    }
    #endregion

    public void Create(string databaseName, string dataFileLocation, string dataFileName, string logFileLocation, string logFileName)
    {
      server.Refresh();
      if (server.Databases[databaseName] == null)
      {
        Microsoft.SqlServer.Management.Smo.Database db;
        db = new Microsoft.SqlServer.Management.Smo.Database();
        db.Name = databaseName;
        db.Parent = server;
        FileGroup fg = new FileGroup();
        fg.Name = "PRIMARY";
        fg.Parent = db;
        DataFile dt = new DataFile(fg, dataFileName, dataFileLocation);
        dt.Growth = 10;
        dt.GrowthType = FileGrowthType.Percent;
        fg.Files.Add(dt);
        db.FileGroups.Add(fg);
        LogFile lg = new LogFile(db, logFileName, logFileLocation);
        lg.Growth = 10;
        lg.GrowthType = FileGrowthType.Percent;
        db.LogFiles.Add(lg);
        db.Create();
      }
      else
      {
        throw new DatabaseAlreadyExistsException(databaseName);
      }
    }

    public void CreateNewUser(string newUserName, string newPassword)
    {
      server.Refresh();
      Login newLogin = server.Logins[newUserName];

      if (newLogin == null)
      {
        newLogin = new Login(server, newUserName);
        newLogin.LoginType = LoginType.SqlLogin;
        newLogin.Create(newPassword);
        newLogin.AddToRole(SYS_ADMIN_ROLE);

      }
      else
      {
        throw new UserAlreadyExistsException(newUserName);
      }
    }

    public bool AuthenticateUser(string UserName, string Password)
    {
      server.Refresh();
      Login newLogin = server.Logins[UserName];

      if (newLogin == null)
      {
        return false;
      }
      else
      {
        try
        {
          newLogin.ChangePassword(Password, Password);
          return true;
        }
        catch (Exception ex)
        {
          logger.Error(ex.Message, ex);
          return false;
        }
      }
    }

    public bool IsUserExists(string UserName)
    {
      server.Refresh();
      Login newLogin = server.Logins[UserName];
      return (newLogin != null);
    }

    public List<string> GetDatabases()
    {
      server.Refresh();
      List<string> arrDatabaseNames = new List<string>();

      foreach (Microsoft.SqlServer.Management.Smo.Database database in server.Databases)
      {
        if (database.IsSystemObject == false)
        {
          arrDatabaseNames.Add(database.Name);
        }
      }
      return arrDatabaseNames;
    }

    public bool AuthenticateConnection()
    {
      bool isAuthorized = false;
      try
      {
        server.ConnectionContext.Connect();
        isAuthorized = true;
      }
      catch 
      {
        isAuthorized = false;
      }

      return isAuthorized;
    }

    public string GetMasterDBLogPath()
    {
      return server.Information.MasterDBLogPath;
    }

    public string GetMasterDBPath()
    {
      return server.Information.MasterDBPath;
    }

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

    public string BackupDirectory
    {
      get
      {
        return server.Settings.BackupDirectory;
      }
    }

  }
}
