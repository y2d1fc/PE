using System;
using Microsoft.SqlServer.Management.Smo.Wmi;
using log4net;

namespace RWeb6.FW.SQLServer
{
  public class Agent
  {
    const string SQL_AGENT_PREFIX = "SQLAgent$";
    const string DEFAULT_INSTANCE_SQL_AGENT = "SQLSERVERAGENT";
    private static ILog logger = LogManager.GetLogger(typeof(Agent));

    public event System.Management.CompletedEventHandler ManagementStateChange;
  
    // Summary:
    //     The Microsoft.SqlServer.Management.Smo.Wmi.ServiceState enumeration contains
    //     values that are used to specify the status of the SQL Server service.
    public enum ServiceState
    {
      // Summary:
      //     The SQL Server service is stopped.
      Stopped = 1,
      //
      // Summary:
      //     The SQL Server service is waiting to start.
      StartPending = 2,
      //
      // Summary:
      //     The SQL Server service is waiting to stop.
      StopPending = 3,
      //
      // Summary:
      //     The SQL Server service is running.
      Running = 4,
      //
      // Summary:
      //     The SQL Server service is waiting to continue.
      ContinuePending = 5,
      //
      // Summary:
      //     The SQL Server service is waiting to pause.
      PausePending = 6,
      //
      // Summary:
      //     The SQL Server service is paused.
      Paused = 7,
      //
      // Summary:
      //     The status of the SQL Server service is unknown.
      Unknown = 8,
    }

    Service svc;

    /// <summary>
    /// private constructor, please use GetInstance method to instantiate object.
    /// </summary>
    /// <param name="svc"></param>
    private Agent(Service svc)
    {
      this.svc = svc;
      svc.ManagementStateChange += new System.Management.CompletedEventHandler(svc_ManagementStateChange);
    }

    ~Agent()
    {
      svc.ManagementStateChange -= new System.Management.CompletedEventHandler(svc_ManagementStateChange);
    }

    void svc_ManagementStateChange(object sender, System.Management.CompletedEventArgs e)
    {
      this.ManagementStateChange(sender, e);
    }

    public void Start()
    {
      svc.Start();
    }

    public void Refresh()
    {
      svc.Refresh();
    }

    public void Stop()
    {
      svc.Stop();
    }

    public ServiceState Status
    {
      get
      {
        return (ServiceState) System.Enum.Parse(typeof(ServiceState), svc.ServiceState.ToString());
      }
    }

    /// <summary>
    /// Factory method.
    /// </summary>
    /// <param name="SQLServerName"></param>
    /// <returns></returns>
    public static Agent GetInstance(string SQLServerName)
    {
      Array arr = SQLServerName.Split('\\');
      ManagedComputer mc = new ManagedComputer(arr.GetValue(0).ToString());
      Service svc;
      try
      {
        if (arr.Length == 1)
        {
          //default instance sql server
          svc = mc.Services[DEFAULT_INSTANCE_SQL_AGENT];
        }
        else
        {
          //named instance sql server
          svc = mc.Services[SQL_AGENT_PREFIX + arr.GetValue(1).ToString()];
        }
        if (svc == null)
        {
          return null;
        }
        else
        {
          return new Agent(svc);
        }
      }
      catch (Exception ex)
      {
        logger.Error(ex.Message, ex);
      }
      return null;
    }
  }
}
