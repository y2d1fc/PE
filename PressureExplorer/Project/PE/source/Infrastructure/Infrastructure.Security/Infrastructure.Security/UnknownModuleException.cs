using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
  public class UnknownModuleException : RWeb6Exception
  {
    public UnknownModuleException(string module)
      : base("Unknown Module: '" + module + "'.")
    {
    }
  }
}
