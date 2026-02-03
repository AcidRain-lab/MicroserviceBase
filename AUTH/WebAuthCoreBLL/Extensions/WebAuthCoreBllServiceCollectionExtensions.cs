using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using AlexSecurity;
using WebAuthCoreBLL.Helpers;
using WebAuthCoreBLL.SecureByRoleClasses;

namespace WebAuthCoreBLL.Extensions
{
    public static class WebAuthCoreBllServiceCollectionExtensions
    {
        /// <summary>
        /// Регистрирует все сервисы WebAuthCoreBLL: настройки JWT/Auth, политики авторизации, AlxPermissionService.
        /// </summary>
        public static IServiceCollection AddWebAuthCoreBll(this IServiceCollection services, IConfiguration configuration)
        {
            // Настройки аутентификации/JWT
            services.Configure<AuthenticationSettings>(configuration.GetSection("AuthenticationSettings"));
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            // ALX Permissions: централизованная служба проверки прав
            services.AddScoped<AlxPermissionService>();

            // Политики авторизации (RequireAdmin, RequireChef, RequireClient и т.д.)
            services.ConfigureAuthorizationPolicies();

            return services;
        }

        /// <summary>
        /// Упрощённая регистрация без конфигурации (если настройки JWT/Auth уже зарегистрированы).
        /// </summary>
        public static IServiceCollection AddWebAuthCoreBll(this IServiceCollection services)
        {
            services.AddScoped<AlxPermissionService>();
            services.ConfigureAuthorizationPolicies();

            return services;
        }
    }
}