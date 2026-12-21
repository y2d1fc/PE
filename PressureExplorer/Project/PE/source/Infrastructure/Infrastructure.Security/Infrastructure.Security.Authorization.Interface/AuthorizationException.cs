using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.Authorization.Interface
{
  public abstract class AuthorizationException : Exception
  {
    protected AuthorizationException(string message)
      : base(message)
    {
    }

    protected AuthorizationException(string message, Exception innerException)
      : base(message, innerException)
    {
    }
  }
}
