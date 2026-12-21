using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Security.Authorization.Interface.Services;

namespace RWeb.Infrastructure.Security.Authorization.Interface
{
  public class Authorizer
  {
    private static IAuthorizer instance;

    public static IAuthorizer Instance
    {
      get
      {
        return instance;
      }
      set
      {
        instance = value;
      }
    }

  }
}
