using System;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.Authentication.Interface
{
    /// <summary>
    /// Custom exception for invalid credential, inherits RWeb6Exception
    /// </summary>
    /// <remarks>
    /// 19 Dec 2005 : Originally created by DI
    /// </remarks>
    public class InvalidCredentialException : RWeb6Exception
    {        
        public InvalidCredentialException() 
            : base("Invalid user name or password.")
        {                        
        }

        public InvalidCredentialException(string message)
            : base(message)
        {
        }

        public InvalidCredentialException(string message, Exception innerException)
            : base(message, innerException)
        {
        }      
    }
}
