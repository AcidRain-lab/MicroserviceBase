using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Wangkanai.Detection.Services;
using AlexSecurity;

namespace WebAuthCoreBLL.SecureByRoleClasses
{
    public class LayoutByRoleAttribute : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Controller is not Controller controller) return;

            var http = context.HttpContext;
            var user = http.User;
            var session = http.Session;
            var isAuth = user?.Identity?.IsAuthenticated == true;

            // Получаем роль из Claims
            bool hasItemCatAdmin = isAuth && user.IsInRole(AlxRoles.ItemCategoriesAdmin);
            bool hasAdmin = isAuth && user.IsInRole(AlxRoles.Administrator);
            bool hasChef = isAuth && user.IsInRole(AlxRoles.UserCook);
            bool hasClient = isAuth && user.IsInRole(AlxRoles.UserClient);
            bool hasRegistered = isAuth && user.IsInRole(AlxRoles.Registered);

            // Дополнительно проверяем сессию
            var sessionRole = session?.GetString("UserRole");
            if (!string.IsNullOrWhiteSpace(sessionRole))
            {
                var norm = AlxRoleMapper.NormalizeRoleName(sessionRole);
                hasItemCatAdmin = hasItemCatAdmin || norm == AlxRoles.ItemCategoriesAdmin;
                hasAdmin = hasAdmin || norm == AlxRoles.Administrator;
                hasChef = hasChef || norm == AlxRoles.UserCook;
                hasClient = hasClient || norm == AlxRoles.UserClient;
                hasRegistered = hasRegistered || norm == AlxRoles.Registered;
            }

            // Определяем итоговую роль (приоритет: ItemCatAdmin > Admin > Chef > Client > Registered > Guest)
            string roleName =
                hasItemCatAdmin ? AlxRoles.ItemCategoriesAdmin :
                hasAdmin ? AlxRoles.Administrator :
                hasChef ? AlxRoles.UserCook :
                hasClient ? AlxRoles.UserClient :
                hasRegistered ? AlxRoles.Registered :
                AlxRoles.Guest;

            // Определяем устройство
            var detector = http.RequestServices.GetService(typeof(IDetectionService)) as IDetectionService;
            bool isMobileOrTablet = detector?.Device.Type == Wangkanai.Detection.Models.Device.Mobile
                                 || detector?.Device.Type == Wangkanai.Detection.Models.Device.Tablet
                                 || http.Request.Cookies["forceMobileLayout"] == "1";

            // Получаем имя пользователя
            var userName = session?.GetString("ActiveLoginedUser")
                        ?? user?.Identity?.Name
                        ?? "Guest";

            // === ЗАПОЛНЯЕМ ВСЕ НЕОБХОДИМЫЕ ViewBag СВОЙСТВА ===
            // Эти свойства используются в Layout-файлах
            
            // Основные свойства аутентификации
            controller.ViewBag.IsAuthenticated = isAuth && roleName != AlxRoles.Guest;
            controller.ViewBag.CurrentUserName = userName;
            controller.ViewBag.CurrentUserRole = roleName;
            controller.ViewBag.UserRole = roleName; // для совместимости
            
            // Display свойства из AlxRoleDisplayNames
            controller.ViewBag.CurrentUserRoleDisplayName = AlxRoleDisplayNames.GetDisplayName(roleName);
            controller.ViewBag.CurrentUserRoleCssClass = AlxRoleDisplayNames.GetCssClass(roleName);
            controller.ViewBag.CurrentUserRoleIcon = AlxRoleDisplayNames.GetIcon(roleName);
            
            // Флаги ролей
            controller.ViewBag.IsAdmin = hasAdmin || hasItemCatAdmin || hasChef;
            controller.ViewBag.IsSuperAdmin = hasAdmin;
            controller.ViewBag.IsChef = hasChef;
            controller.ViewBag.IsClient = hasClient || hasRegistered;
            controller.ViewBag.IsGuest = !isAuth || roleName == AlxRoles.Guest;
            
            // UserId (если есть)
            var userId = session?.GetString("ActiveLoginedUserId");
            if (Guid.TryParse(userId, out var userGuid))
            {
                controller.ViewBag.CurrentUserId = userGuid;
            }

            // Устанавливаем Layout
            controller.ViewData["Layout"] = GetLayoutForRole(roleName, isMobileOrTablet);
        }

            private static string GetLayoutForRole(string roleName, bool isMobileOrTablet)
        {
            // Mobile layouts
            if (isMobileOrTablet)
            {
                return roleName switch
                {
                    AlxRoles.Administrator => "_LayoutSuperAdminMobile",
                    AlxRoles.UserCook => "_LayoutUserCookMobile",
                    AlxRoles.ItemCategoriesAdmin => "_LayoutItemCategoriesAdminMobile",
                    AlxRoles.UserClient => "_LayoutUserClientMobile",
                    AlxRoles.Registered => "_LayoutUserClientMobile",
                    _ => "_LayoutMobile"
                };
            }
            
            // Desktop layouts
            return roleName switch
            {
                AlxRoles.Administrator => "_LayoutSuperAdmin",
                AlxRoles.UserCook => "_LayoutUserCook",
                AlxRoles.ItemCategoriesAdmin => "_LayoutItemCategoriesAdmin",
                AlxRoles.UserClient => "_LayoutUserClient",
                AlxRoles.Registered => "_LayoutUserClient",
                AlxRoles.Guest => "_Layout",
                _ => "_Layout"
            };
        }
    }
}