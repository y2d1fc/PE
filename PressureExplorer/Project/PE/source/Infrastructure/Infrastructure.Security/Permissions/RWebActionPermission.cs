using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.Permissions
{
    public class RWebActionPermission : RWebPermission
    {
        public RWebActionPermission(int permissionId, string name)
            : base(permissionId, name)
        {
        }
    }
}
