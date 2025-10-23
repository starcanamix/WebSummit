namespace Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi
{
    public interface IStrapiProxyAuth
    {
        /// <summary>
        /// Authenticates the user with Strapi and retrieves a JWT token.
        /// If a valid token already exists and forceNewToken is false, the existing token is reused.
        /// Otherwise, a new token is requested via a login POST request.
        /// </summary>
        /// <param name="forceNewToken">Indicates whether to force retrieval of a new token</param>
        /// <returns>The JWT token string if authentication is successful; otherwise, null.</returns>
        Task<string?> AuthenticateAsync(bool forceNewToken);
    }
}