using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Security.Authorization.Interface;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
  public class RWeb5AuthorizationException : AuthorizationException
  {
    #region Fields
    private string userName;
    private string permissionName;
    private string moduleName;
    private Guid? wellID;
    #endregion

    #region Properties
    public string PermissionName
    {
      get { return permissionName; }
      set { permissionName = value; }
    }
    
    public string ModuleName
    {
      get { return moduleName; }
      set { moduleName = value; }
    }
    
    public Guid? WellID
    {
      get { return wellID; }
      set { wellID = value; }
    }

    public string UserName
    {
      get { return userName; }
      set { userName = value; }
    }
    #endregion

    public RWeb5AuthorizationException()
      : base("Permission error.")
    {
    }

    public RWeb5AuthorizationException(string message, string userName, string moduleName, string permissionName)
      : base(message)
    {
      this.userName = userName;
      this.moduleName = moduleName;
      this.permissionName = permissionName;
    }

    public RWeb5AuthorizationException(string message, string userName, string moduleName, string permissionName, Guid wellID)
      : this(message, userName, moduleName, permissionName)
    {
      this.wellID = wellID;
    }

    public RWeb5AuthorizationException(string message, Exception innerException)
      : base(message, innerException)
    {

    }
    

  }
}
