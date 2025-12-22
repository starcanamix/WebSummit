using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Helper;
using Inovatec.WebSummit.Common.Helper.ExternalSystems;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Models.ExternalSystems.Strapi;

namespace Inovatec.WebSummit.BL.ExternalSystems.Strapi
{
    public class StrapiProxyAuth : IStrapiProxyAuth
    {
        #region Endpoints

        private const string LoginEndpoint = "auth/local";

        #endregion

        #region Token

        private static string? Token = null;
        private static readonly object lockObj = new();

        #endregion

        #region Implementations

        /// <inheritdoc cref="IStrapiProxyAuth.AuthenticateAsync(bool)"/>
        public async Task<string?> AuthenticateAsync(bool forceNewToken)
        {
            lock (lockObj)
            {
                if (!forceNewToken && Token != null && !JwtTokenHelper.IsTokenExpired(Token))
                {
                    return Token;
                }
            }

            string payload = GetLoginPayload();
            HttpResponseMessage? response = await ExternalServiceHttpCommunication.SendRequestAsync($"{ConfigProvider.StrapiUrl}/{LoginEndpoint}", HttpMethod.Post, payload, ConfigProvider.StrapiContentType);
            
            if (response?.IsSuccessStatusCode ?? false)
            {
                string content = await response.Content.ReadAsStringAsync();
                string jwt = JsonHelper.DeserializeObject<StrapiLoginResponse>(content).Jwt;
#pragma warning disable S2696 // Instance members should not write to "static" fields
                lock (lockObj)
                {
                    Token = jwt;
                }
#pragma warning restore S2696 // Instance members should not write to "static" fields
                return jwt;
            }
            return null;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Constructs the login payload required for authenticating with Strapi.
        /// Uses configured email and password to build the request body.
        /// </summary>
        /// <returns>A serialized JSON string containing the login credentials.</returns>
        private static string GetLoginPayload()
        {
            StrapiLoginRequest slr = new StrapiLoginRequest() { identifier = ConfigProvider.StrapiEmail, password = ConfigProvider.StrapiPassword};
            return JsonHelper.SerializeObject(slr);
        }

        #endregion
    }
}