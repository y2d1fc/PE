using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Security.Permissions;
using RWeb6.FW.Persistence;


namespace RWeb.Infrastructure.Security.Permissions
{
    public abstract class RWebObjectPermission<T> : RWebPermission
        where T : BOBaseGuid
    {
        private bool read;
        private bool write;
        private T secureObject;

        protected RWebObjectPermission(int permissionId, string name, T secureObject,bool read, bool write)
            : base(permissionId, name)
        {
            this.secureObject = secureObject;
            this.read = read;
            this.write = write ;
        }

        public T SecureObject
        {
            get { return secureObject; }
            protected set { secureObject = value; }
        }

        public override void Demand()
        {
          //DEBUG
            //base.GetAuthorizer().Demand(this.PermissionId, secureObject.ID, read, write);
        }

    }
}
