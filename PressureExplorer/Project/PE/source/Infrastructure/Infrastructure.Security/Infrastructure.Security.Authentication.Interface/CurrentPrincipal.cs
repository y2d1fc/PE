using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Principal;
using System.Threading;

namespace RWeb.Infrastructure.Security.Authentication.Interface
{
    public class Principal
    {
        public static IPrincipal CurrentPrincipal
        {
            get { return Thread.CurrentPrincipal; }
            set { Thread.CurrentPrincipal = value; }
        }
    }
}
