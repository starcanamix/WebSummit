using Inovatec.WebSummit.BL;
using Inovatec.WebSummit.BL.ExternalSystems.Strapi;
using Inovatec.WebSummit.Common.Config;
using Inovatec.WebSummit.Common.Constants;
using Inovatec.WebSummit.Common.Services.EmailService;
using Inovatec.WebSummit.Common.Services.UserService;
using Inovatec.WebSummit.DAL.Context;
using Inovatec.WebSummit.DAL.UnitOfWork;
using Inovatec.WebSummit.InterfacesBL;
using Inovatec.WebSummit.InterfacesBL.ExternalSystems.Strapi;
using Inovatec.WebSummit.InterfacesDAL.UnitOfWork;
using Inovatec.WebSummit.InterfacesUI;
using Inovatec.WebSummit.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Inovatec.WebSummit.ServiceInitializer
{
    public static class ServiceInitializer
    {
        /// <summary>
        /// Registers all application services including UI, BL, DAL, and other shared services.
        /// </summary>
        /// <param name="services">The service collection used for dependency injection.</param>
        public static void InitializeServices(this IServiceCollection services)
        {
            InitializeUI(services);
            InitializeBL(services);
            InitializeDAL(services);
            InitializeOtherServices(services);
        }

        /// <summary>
        /// Registers UI layer services for dependency injection.
        /// </summary>
        /// <param name="services">The service collection used for dependency injection.</param>
        private static void InitializeUI(IServiceCollection services)
        {
            services.AddScoped<IAuthUI, AuthUI>();
            services.AddScoped<IUserUI, UserUI>();
            services.AddScoped<IChatUI, ChatUI>();
            services.AddScoped<IAgendaUI, AgendaUI>();
            services.AddScoped<INewsUI, NewsUI>();
            services.AddScoped<INotificationUI, NotificationUI>();
            services.AddScoped<ILectureFeedbackUI, LectureFeedbackUI>();
        }

        /// <summary>
        /// Registers business logic layer services for dependency injection.
        /// </summary>
        /// <param name="services">The service collection used for dependency injection.</param>
        private static void InitializeBL(IServiceCollection services)
        {
            services.AddScoped<IAuthBL, AuthBL>();
            services.AddScoped<IUserBL, UserBL>();
            services.AddScoped<IChatBL, ChatBL>();
            services.AddScoped<IStrapiBL, StrapiBL>();
            services.AddScoped<IAgendaBL, AgendaBL>();
            services.AddScoped<INewsBL, NewsBL>();
            services.AddScoped<INotificationBL, NotificationBL>();
            services.AddScoped<ILectureFeedbackBL, LectureFeedbackBL>();
        }

        /// <summary>
        /// Registers data access layer services including DbContext, Unit of Work, and related providers.
        /// </summary>
        /// <param name="services">The service collection used for dependency injection.</param>
        private static void InitializeDAL(IServiceCollection services)
        {
            services.AddDbContext<WebSummitDbContext>(options =>
            {
                options.UseSqlServer(ConfigProvider.ConnectionString);
            }, ServiceLifetime.Transient, ServiceLifetime.Transient);

            services.AddTransient<IWebSummitUnitOfWork, WebSummitUnitOfWork>();
            services.AddSingleton<IUnitOfWorkProvider, UnitOfWorkProvider>();
        }

        /// <summary>
        /// Registers shared services such as AutoMapper, CORS policies, HTTP context accessor, and user-related services.
        /// </summary>
        /// <param name="services">The service collection used for dependency injection.</param>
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
            services.AddTransient<IEmailService, EmailService>();
            services.AddSignalR();
            services.AddSingleton<IStrapiProxy, StrapiProxy>();
            services.AddSingleton<IStrapiProxyAuth, StrapiProxyAuth>();
            services.AddSignalR();
        }
    }
}