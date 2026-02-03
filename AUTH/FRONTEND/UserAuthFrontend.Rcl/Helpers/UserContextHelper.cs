using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using WebLoginBLL.Services;

namespace UserAuthFrontend.Rcl.Helpers
{
    public static class UserContextHelper
    {
        public static Guid? GetCurrentUserId(IServiceProvider sp)
        {
            var accessor = sp.GetRequiredService<IHttpContextAccessor>();
            var http = accessor.HttpContext;

            var sid = http?.Session?.GetString("ActiveLoginedUserId");
            if (Guid.TryParse(sid, out var id) && id != Guid.Empty)
                return id;

            var user = http?.User;
            var raw =
                user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                user?.FindFirst("sub")?.Value ??
                user?.FindFirst("uid")?.Value;

            if (Guid.TryParse(raw, out id) && id != Guid.Empty)
            {
                http?.Session?.SetString("ActiveLoginedUserId", id.ToString());
                http?.Session?.SetString("ClearedOnce", "true");
                return id;
            }
            return null;
        }

        public static Guid? GetCurrentUserId(this ControllerBase controller)
            => GetCurrentUserId(controller.HttpContext.RequestServices);

        public static string? GetCurrentUserName(this ControllerBase controller)
            => GetCurrentUserName(controller.HttpContext);

        public static string? GetCurrentUserName(HttpContext? http)
        {
            var name = http?.User?.Identity?.Name;
            if (!string.IsNullOrWhiteSpace(name)) return name;

            return http?.User?.FindFirst("preferred_username")?.Value
                ?? http?.User?.FindFirst(ClaimTypes.Email)?.Value
                ?? http?.User?.FindFirst(ClaimTypes.Name)?.Value
                ?? null;
        }

        public static string? GetCurrentUserName(IServiceProvider sp)
        {
            var accessor = sp.GetRequiredService<IHttpContextAccessor>();
            return GetCurrentUserName(accessor.HttpContext);
        }

        public static string? GetCurrentUserFullName(HttpContext? http)
        {
            if (http?.User == null) return null;

            var firstName = http.User.FindFirstValue(ClaimTypes.GivenName);
            var lastName = http.User.FindFirstValue(ClaimTypes.Surname);

            var fullName = $"{firstName} {lastName}".Trim();

            return !string.IsNullOrWhiteSpace(fullName) ? fullName : GetCurrentUserName(http);
        }

        public static string? GetCurrentUserFullName(this ControllerBase controller)
            => GetCurrentUserFullName(controller.HttpContext);

        public static string GetCurrentFormattedUtcTime(string format = "yyyy-MM-dd HH:mm:ss")
            => DateTime.UtcNow.ToString(format);

        public static async Task<int?> GetUserCountryIdByHttpContextAsync(this HttpContext http)
        {
            if (http == null) return null;
            try
            {
                var userName = http.User?.Identity?.Name;
                if (string.IsNullOrWhiteSpace(userName)) return null;

                var userService = http.RequestServices.GetRequiredService<UserService>();
                return await userService.GetCountryIdByUsernameAsync(userName);
            }
            catch
            {
                return null;
            }
        }

        public static async Task<int?> GetUserCountryIdByHttpContextAsync(IServiceProvider sp)
        {
            var accessor = sp.GetRequiredService<IHttpContextAccessor>();
            return await accessor.HttpContext.GetUserCountryIdByHttpContextAsync();
        }

        public static Task<int?> GetUserCountryIdByHttpContextAsync(HttpContext http, IServiceProvider _)
            => GetUserCountryIdByHttpContextAsync(http);
    }
}