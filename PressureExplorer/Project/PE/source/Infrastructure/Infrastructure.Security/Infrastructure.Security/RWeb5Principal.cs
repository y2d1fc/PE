using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Principal;
using System.Threading;


namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// Represents a principal for RWeb5 security scheme.
    /// </summary>
    public class RWeb5Principal : IPrincipal
    {
        #region Field

        private IIdentity id;

        #endregion

        #region Constructor

        public RWeb5Principal(IIdentity id)
        {
            this.id = id;
        }

        #endregion

        #region IPrincipal Members

        public IIdentity Identity
        {
            get { return id; }
        }

        public bool IsInRole(string role)
        {
            RWeb5User u = id as RWeb5User;

            // Only understand RWeb5user
            if (u == null)
            {
                return false;
            }

            // TODO: Perform checking using RWeb5 user group (Wellsite, etc.)?
            return true;
        }

        #endregion
    }
}
