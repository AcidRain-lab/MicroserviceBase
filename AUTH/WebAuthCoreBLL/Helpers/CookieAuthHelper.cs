using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WebAuthCoreBLL.Helpers
{
    public static class CookieAuthHelper
    {
        public static void ConfigureCookies(IServiceCollection services, IConfiguration configuration, bool requireHttps = false)
        {
            // Чтение флага UseSecureCookies из конфигурации (для обратной совместимости)
            // Если requireHttps передан явно, он имеет приоритет
            bool useSecure = requireHttps || configuration.GetSection("AuthenticationSettings").GetValue<bool>("UseSecureCookies");

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.HttpOnly = true;

                    // HTTPS Only или HTTP допускается
                    options.Cookie.SecurePolicy = useSecure
                        ? CookieSecurePolicy.Always   // для HTTPS
                        : CookieSecurePolicy.None;    // для HTTP

                    // SameSite режим
                    options.Cookie.SameSite = useSecure
                        ? SameSiteMode.None // разрешает передачу куки в сторонних доменах (нужно при HTTPS)
                        : SameSiteMode.Lax; // безопасный режим для HTTP

                    options.Cookie.IsEssential = true;

                    // Установка срока действия куки
                    options.ExpireTimeSpan = TimeSpan.FromHours(24);

                    // Пути для авторизации
                    options.LoginPath = "/Auth/LoginBasic";
                    options.LogoutPath = "/Auth/Logout";
                    options.AccessDeniedPath = "/Auth/AccessDenied";

                    // Обработчик перенаправления для API
                    options.Events.OnRedirectToLogin = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                        {
                            // Для API возвращаем 401 вместо перенаправления на страницу входа
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            return Task.CompletedTask;
                        }

                        // Для обычных запросов - стандартное перенаправление
                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };

                    // Добавляем такой же обработчик для доступа запрещен
                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        if (context.Request.Path.StartsWithSegments("/api"))
                        {
                            // Для API возвращаем 403 вместо перенаправления 
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            return Task.CompletedTask;
                        }

                        context.Response.Redirect(context.RedirectUri);
                        return Task.CompletedTask;
                    };
                });
        }
    }
}