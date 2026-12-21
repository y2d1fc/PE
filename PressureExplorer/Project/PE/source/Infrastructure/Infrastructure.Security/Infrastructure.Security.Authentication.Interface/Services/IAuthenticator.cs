
namespace RWeb.Infrastructure.Security.Authentication.Interface.Services
{
    /// <summary>
    /// Interface to be implemented by all Authenticator class
    /// </summary>
    /// <remarks>
    /// 12 Dec 2005 : Originally created by DI
    /// </remarks>
    public interface IAuthenticator
    {
        /// <summary>
        /// Authenticate user against certain credential
        /// </summary>
        void Authenticate(string sessionKey);
    }
}
