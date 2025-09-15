using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.DAL.Context;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Inovatec.WebSummit.Common.Constants;

namespace Inovatec.WebSummit.ServiceInitializer
{
    public static class ServiceInitializer
    {
        public static void InitializeServices(this IServiceCollection services)
        {
            InitializeUI(services);
            InitializeBL(services);
            InitializeDAL(services);
            InitializeOtherServices(services);
        }
        private static void InitializeUI(IServiceCollection services)
        {
          
        }
        private static void InitializeBL(IServiceCollection services)
        {
           
        }

        private static void InitializeDAL(IServiceCollection services)
        {
            services.AddDbContext<WebSummitDbContext>(options =>
            {
                options.UseSqlServer(ConfigProvider.ConnectionString);
            }, ServiceLifetime.Transient, ServiceLifetime.Transient);
           
        }

        private static void InitializeOtherServices(IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy(ConfigConst.MyAllowSpecificOrigins,
                                 policy =>
                                 {
                                     policy.WithOrigins(ConfigProvider.AllowUrls)
                                        .AllowAnyHeader()
                                        .AllowAnyMethod()
                                        .AllowCredentials();
                                 });
            });
        }
    }
}
