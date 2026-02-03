using Microsoft.Extensions.DependencyInjection;
using WebLoginBLL.Services;

namespace WebLoginBLL.Extensions
{
    public static class WebLoginBllServiceCollectionExtensions
    {
        public static IServiceCollection AddWebLoginBll(this IServiceCollection services)
        {
            // AutoMapper 16: НЕ создаем MapperConfiguration здесь.
            // Профиль подключается централизованно в WebSite.  

            // Регистрация сервисов WebLoginBLL
            services.AddScoped<AuthService>();
            services.AddScoped<UserService>();
            services.AddScoped<RoleService>();
            services.AddScoped<CountryService>();
            services.AddScoped<PasswordResetTokenService>();

            // CountryNameResolver — используется AutoMapper'ом, требует DishesContext (Scoped)
            services.AddScoped<CountryNameResolver>();

            return services;
        }
    }
}