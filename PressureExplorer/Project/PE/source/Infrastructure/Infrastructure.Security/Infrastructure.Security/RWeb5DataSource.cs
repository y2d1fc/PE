using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
  public class RWeb5DataSource
  {
    public static string DataSourceID
    {
      get
      {
        return RWeb5Setting.GetDataSource();
      }
    }
  }
}
