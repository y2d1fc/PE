using System;
using RWeb6.FW.Persistence;

namespace RWeb.Infrastructure.Security.Authentication.Interface
{
    /// <summary>
    /// Custom exception for empty credential, inherits RWeb6Exception
    /// </summary>
    /// <remarks>
    /// 19 Dec 2005 : Originally created by DI
    /// </remarks>
    public class EmptyCredentialException : RWeb6Exception 
    {
        public EmptyCredentialException()
            : base("User name and pasword should not be empty.")
        {
        }
    }
}
