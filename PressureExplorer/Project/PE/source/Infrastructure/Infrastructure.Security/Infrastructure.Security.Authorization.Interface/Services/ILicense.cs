using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Infrastructure.Security.Authorization.Interface.Services
{
    public interface ILicense
    {
       // void Authorize(RWebPermission p);
        void CheckLicense();
    }
}
