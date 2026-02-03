using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using WebAuthCoreBLL.Helpers;
using System.Linq;
using AlexSecurity;

namespace WebAuthCoreBLL.SecureByRoleClasses
{
    public class AuthorizeRolesAttribute : ActionFilterAttribute
    {
        private readonly string[] _roles;

        public AuthorizeRolesAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var httpContext = context.HttpContext;

            // Разрешаем гостям, если среди разрешенных ролей присутствует Guest (с учетом нормализации)
            if (_roles.Any(r => AlxRoleMapper.NormalizeRoleName(r) == AlxRoles.Guest))
            {
                return;
            }

            // Если есть заголовок Authorization, предполагаем JWT
            if (httpContext.Request.Headers.ContainsKey("Authorization"))
            {
                HandleJwtAuthorization(context);
            }
            else if (httpContext.User.Identity?.IsAuthenticated == true) // Если пользователь аутентифицирован, предполагаем Cookies
            {
                HandleCookieAuthorization(context);
            }
            else
            {
                // Если ни один механизм аутентификации не прошел
                context.Result = new RedirectToActionResult("LoginBasic", "Auth", null);
            }
        }

        private void HandleJwtAuthorization(ActionExecutingContext context)
        {
            var token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (!string.IsNullOrEmpty(token))
            {
                var jwtRole = JwtAuthHelper.GetRoleFromToken(token);

                if (!IsRoleAllowed(jwtRole))
                {
                    context.Result = new JsonResult(new { message = "Access denied for API." })
                    {
                        StatusCode = 403
                    };
                }
            }
            else
            {
                context.Result = new JsonResult(new { message = "Missing authorization token." })
                {
                    StatusCode = 401
                };
            }
        }

        private void HandleCookieAuthorization(ActionExecutingContext context)
        {
            var userRole = context.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (!IsRoleAllowed(userRole))
            {
                context.Result = new RedirectToActionResult("AccessDenied", "Auth", null);
            }
        }

        private bool IsRoleAllowed(string? userRole)
        {
            if (string.IsNullOrWhiteSpace(userRole))
                return false;

            var normalizedUserRole = AlxRoleMapper.NormalizeRoleName(userRole);
            var allowed = _roles.Select(AlxRoleMapper.NormalizeRoleName).ToHashSet();

            // Точное совпадение
            if (allowed.Contains(normalizedUserRole))
                return true;

            // Эквивалентности:
            // Registered <-> Client
            if (normalizedUserRole == AlxRoles.Registered && allowed.Contains(AlxRoles.Client))
                return true;

            if (normalizedUserRole == AlxRoles.Client && allowed.Contains(AlxRoles.Registered))
                return true;

            // Администратор покрывает Chef (UserCook) и ItemCategoriesAdmin
            if (normalizedUserRole == AlxRoles.Administrator &&
                (allowed.Contains(AlxRoles.UserCook) || allowed.Contains(AlxRoles.ItemCategoriesAdmin)))
                return true;

            return false;
        }
    }
}