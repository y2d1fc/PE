using System;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.Authentication.Interface
{
    public class CorruptedCredentialException : RWeb6Exception
    {
        public CorruptedCredentialException()
            : base("Credential data has been tampered.")
        {
        }
    }
}
