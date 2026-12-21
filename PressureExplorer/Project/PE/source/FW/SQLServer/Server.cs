using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SqlServer.Management.Smo;
using Microsoft.SqlServer.Management.Smo.RegisteredServers;
using System.Data;

namespace RWeb6.FW.SQLServer
{
  public class Server
  {
    public List<string> GetSQLServerInstanceList()
    {
        List<string> serverList = new List<string>();

        //ARS-20120725 add try..catch to avoid unexpected error
        try
        {
            DataTable dtServers = SmoApplication.EnumAvailableSqlServers(false);

            foreach (DataRow rowServers in dtServers.Rows)
            {
                serverList.Add(rowServers["Name"].ToString());
            }
        }
        catch (Exception ex)
        {
            string errmsg = ex.Message;
        }

      return serverList;
    }

  }
}
