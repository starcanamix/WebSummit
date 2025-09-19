using Microsoft.Extensions.Configuration;

namespace Inovatec.WebSummit.Common.Config
{
    public static class ConfigProvider
    {
        #region ConnectionStrings

        public static string ConnectionString { get; private set; } = string.Empty;

        #endregion

        #region JWT

        public static string JwtKey { get; private set; } = string.Empty;
        public static int JwtExpire { get; private set; } = 0;

        #endregion

        #region CORS

        public static string AllowUrl { get; private set; } = string.Empty;
        public static string[] AllowUrls { get; private set; } = new string[1];

        #endregion

        private static bool _isConfigurationSetUp = false;

        /// <summary>
        /// Extension method for <see cref="IConfiguration"/> that initializes application-wide configuration values,
        /// including connection strings, JWT settings, and CORS policies.
        /// </summary>
        /// <param name="configuration">The <see cref="IConfiguration"/> instance containing configuration data.</param>
        public static void ConfigurationSetup(this IConfiguration configuration)
        {
            if (_isConfigurationSetUp)
            {
                return;
            }

            #region ConnectionStrings

            ConnectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

            #endregion


            #region JWT

            JwtKey = configuration["JWT:Key"] ?? string.Empty;
            JwtExpire = int.Parse(configuration["JWT:TokenLifetimeInHours"]!);

            #endregion

            #region CORS

            IConfigurationSection UrlsSection = configuration.GetSection("CORS:Urls");
            IEnumerable<IConfigurationSection> urlsArray = UrlsSection.GetChildren();
            AllowUrls = urlsArray.Select(url => url.Value ?? string.Empty).ToArray() ?? new string[1];

            #endregion

            _isConfigurationSetUp = true;
        }
    }
}