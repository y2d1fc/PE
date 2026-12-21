using System;
using System.Security;
using Microsoft.Practices.CompositeUI;


namespace RWeb.Infrastructure.Security.Authorization.Interface.Services
{
  /// <summary>
  /// An abstraction for authorization.
  /// </summary>
  public interface IAuthorizer
  {
    void Demand(string module, string permission);
    void Demand(string module, string permission, Guid wellID);
    void Demand(string module, string permission, object contextObject);

    bool HasPermission(string module, string permission);
    bool HasPermission(string module, string permission, Guid wellID);
    bool HasPermission(string module, string permission, object contextObject);
  }
}
