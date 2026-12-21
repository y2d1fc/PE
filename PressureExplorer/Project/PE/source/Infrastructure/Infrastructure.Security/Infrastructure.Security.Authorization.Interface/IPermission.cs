using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.Authorization.Interface
{
  public interface IPermission
  {
    Guid? WellID
    {
      get;
      //set;
    }
  }
}
