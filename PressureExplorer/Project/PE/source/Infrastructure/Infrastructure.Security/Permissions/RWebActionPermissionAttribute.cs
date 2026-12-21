using System;
using System.Collections.Generic;
using System.Text;
using System.Security;
using System.Security.Permissions;

namespace RWeb.Infrastructure.Security.Permissions
{
    /// <summary>
    /// Represents permission attribute for RWeb methods.
    /// </summary>
    [AttributeUsageAttribute(AttributeTargets.All, AllowMultiple = true)]
    public sealed class RWebActionPermissionAttribute : CodeAccessSecurityAttribute
    {
        #region Fields

        private string name;
        private int permissionId;
        private Type permissionType;

        #endregion

        #region Constructor

        public RWebActionPermissionAttribute(SecurityAction action)
            : base(action)
        {
        }

        #endregion

        #region Accessors

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int PermissionId
        {
            get { return permissionId; }
            set { permissionId = value; }
        }

        public Type PermissionType
        {
            get { return permissionType; }
            set { permissionType = value; }
        }

        #endregion

        public override IPermission CreatePermission()
        {
            RWebActionPermission p = new RWebActionPermission(permissionId, name);
            return p;
        }
    }
}
