using Inovatec.WebSummit.BL;
using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.DAL.UnitOfWork;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Inovatec.WebSummit.ServiceInitializer;
using AutoMapper;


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
            services.AddScoped<IAuthUI, AuthUI>();
        }
        private static void InitializeBL(IServiceCollection services)
        {
            services.AddScoped<IAuthBL, AuthBL>();
        }

        private static void InitializeDAL(IServiceCollection services)
        {
            services.AddDbContext<WebSummitDbContext>(options =>
            {
                options.UseSqlServer(ConfigProvider.ConnectionString);
            }, ServiceLifetime.Transient, ServiceLifetime.Transient);
            services.AddTransient<IWebSummitUnitOfWork, WebSummitUnitOfWork>();
            services.AddSingleton<IUnitOfWorkProvider, UnitOfWorkProvider>();
        }

        private static void InitializeOtherServices(IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AutoMapping>();
            }, typeof(AutoMapping));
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
            services.AddHttpContextAccessor();
            services.AddTransient<IUserService, UserService>();
        }
    }
}
