using Microsoft.Extensions.Configuration;

namespace Inovatec.WebSummit.Common.Config
{
    public static class ConfigProvider
    {
        #region ConnectionStrings

        public static string ConnectionString { get; private set; } = string.Empty;

        #endregion

        #region EmailSettings

        public static string Email { get; private set; } = string.Empty;
        public static string Password { get; private set; } = string.Empty;
        public static string SmtpUrl { get; private set; } = string.Empty;
        public static int SmtpPort { get; private set; } = 0;
        public static string FrontendUrl { get; private set; } = string.Empty;

        #endregion

        #region JWT

        public static string JwtKey { get; private set; } = string.Empty;
        public static int JwtExpire { get; private set; } = 0;

        #endregion

        #region Strapi

        public static string StrapiUrl { get; private set; } = string.Empty;
        public static string StrapiEmail { get; private set; } = string.Empty;
        public static string StrapiPassword { get; private set; } = string.Empty;
        public static string StrapiScheme { get; private set; } = string.Empty;
        public static string StrapiAuthHeaderKey { get; private set; } = string.Empty;
        public static string StrapiContentType { get; private set; } = string.Empty;
        #endregion

        public static int TimerInterval { get; private set; } = 0;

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

            #region EmailSettings

            Email = configuration["EmailSettings:Email"] ?? string.Empty;
            Password = configuration["EmailSettings:Password"] ?? string.Empty;
            SmtpUrl = configuration["EmailSettings:SmtpUrl"] ?? string.Empty;
            SmtpPort = int.Parse(configuration["EmailSettings:SmtpPort"] ?? "0");
            FrontendUrl = configuration["FrontendUrl"] ?? string.Empty;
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

            #region Strapi

            StrapiUrl = configuration["StrapiConfiguration:BaseUrl"]!;
            StrapiScheme = configuration["StrapiConfiguration:Scheme"]!;
            StrapiAuthHeaderKey = configuration["StrapiConfiguration:AuthHeaderKey"]!;
            StrapiEmail = configuration["StrapiConfiguration:Email"]!;
            StrapiPassword = configuration["StrapiConfiguration:Password"]!;
            StrapiContentType = configuration["StrapiConfiguration:ContentType"]!;

            #endregion

            TimerInterval = int.Parse(configuration["Notifications:LectureCheckIntervalInMinutes"]!);

            _isConfigurationSetUp = true;
        }
    }
}