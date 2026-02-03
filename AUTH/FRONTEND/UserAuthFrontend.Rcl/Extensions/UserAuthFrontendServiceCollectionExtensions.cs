using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WebAuthCoreBLL.Extensions;
using WebLoginBLL.Extensions;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class UserAuthFrontendServiceCollectionExtensions
    {
        /// <summary>
        /// Регистрирует все сервисы авторизации (Auth/User/Role/Country/Permissions) и добавляет MVC части из RCL.
        /// </summary>
        public static IServiceCollection AddUserAuthFrontendRcl(this IServiceCollection services, IConfiguration configuration)
        {
            // Регистрация WebAuthCoreBLL (JWT/Auth настройки, политики, AlxPermissionService)
            services.AddWebAuthCoreBll(configuration);

            // Регистрация WebLoginBLL (Auth/User/Role/Country/PasswordResetToken/AutoMapper)
            services.AddWebLoginBll();

            // Добавляем MVC-part из данного RCL (Controllers/Views)
            services.AddControllersWithViews()
                .AddApplicationPart(typeof(UserAuthFrontend.Rcl.Helpers.UserContextHelper).Assembly);

            return services;
        }

        /// <summary>
        /// Маршрутизация Area для фронтенда авторизации (примеры контроллеров: UserCrud, Role, Auth).
        /// </summary>
        public static IEndpointRouteBuilder MapUserAuthFrontendArea(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapAreaControllerRoute(
                name: "AuthFrontend_default",
                areaName: "Auth",
                pattern: "Auth/{controller=Auth}/{action=LoginBasic}/{id?}");

            endpoints.MapAreaControllerRoute(
                name: "RoleFrontend_default",
                areaName: "Role",
                pattern: "Role/{controller=Role}/{action=Index}/{id?}");

            endpoints.MapAreaControllerRoute(
                name: "UserCrudFrontend_default",
                areaName: "UserCrud",
                pattern: "UserCrud/{controller=UserCrud}/{action=Index}/{id?}");

            return endpoints;
        }
    }
}