using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using AlexSecurity;
using WebLoginBLL.Services;

namespace UserAuthFrontend.Rcl.Controllers.MVC.User
{
    /// <summary>
    /// Роутинг пользователя после логина (RCL).
    /// Определяет куда направить пользователя по его роли.
    /// </summary>
    [Authorize(Policy = "CookiePolicy")]
    [Route("User")]
    public class UserRoutingController : Controller
    {
        private readonly UserService _userService;
        private readonly ILogger<UserRoutingController> _logger;

        public UserRoutingController(
            UserService userService,
            ILogger<UserRoutingController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet("RouteAfterLogin/{id:guid?}")]
        [AllowAnonymous]
        public async Task<IActionResult> RouteAfterLogin(Guid? id)
        {
            try
            {
                if (User?.Identity?.IsAuthenticated != true)
                {
                    ClearSessionSafely();
                    return RedirectToAction("LoginBasic", "Auth");
                }

                var effectiveId = id ?? GetCurrentUserId() ?? Guid.Empty;
                if (effectiveId == Guid.Empty)
                {
                    ClearSessionSafely();
                    return RedirectToAction("LoginBasic", "Auth");
                }

                var user = await _userService.GetUserByIdAsync(effectiveId);
                if (user == null)
                {
                    ClearSessionSafely();
                    return RedirectToAction("AccessDenied", "Auth");
                }

                var role = GetEffectiveRole();
                _logger.LogInformation("Routing user {Id} with role {Role}", effectiveId, role);

                await SaveUserCountryInfoAsync(user.Id);

                return RouteByRole(user.Id, role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in RouteAfterLogin");
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet("ReRoute/{id:guid?}")]
        public IActionResult ReRoute(Guid? id)
        {
            if (User?.Identity?.IsAuthenticated != true)
            {
                ClearSessionSafely();
                return RedirectToAction("LoginBasic", "Auth");
            }
            return RedirectToAction(nameof(RouteAfterLogin), new { id });
        }

        #region Routing Logic

        protected virtual IActionResult RouteByRole(Guid userId, string role)
        {
            var normalizedRole = AlxRoleMapper.NormalizeRoleName(role);

            return normalizedRole switch
            {
                AlxRoles.ItemCategoriesAdmin => RedirectToAction("Index", "ItemsDuplicates"),
                AlxRoles.Administrator => RedirectToAction("AdminIndex", "Home"),
                AlxRoles.UserCook => RedirectToAction("Dashboard", "UserCook", new { userId }),
                AlxRoles.Client or AlxRoles.Registered => RedirectToAction("Dashboard", "UserClient", new { userId }),
                AlxRoles.Guest => RedirectToLoginWithClear(),
                _ => RedirectToAction("Index", "Home")
            };
        }

        private IActionResult RedirectToLoginWithClear()
        {
            ClearSessionSafely();
            return RedirectToAction("LoginBasic", "Auth");
        }

        #endregion

        #region Helpers

        protected Guid? GetCurrentUserId()
        {
            var idStr = HttpContext.Session.GetString("ActiveLoginedUserId");
            if (Guid.TryParse(idStr, out var g)) return g;

            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(claim, out g) ? g : null;
        }

        protected string GetEffectiveRole()
        {
            var claimRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            if (!string.IsNullOrWhiteSpace(claimRole)) return claimRole.Trim();

            var sessionRole = HttpContext.Session.GetString("UserRole");
            if (!string.IsNullOrWhiteSpace(sessionRole)) return sessionRole.Trim();

            return AlxRoles.Guest;
        }

        protected void ClearSessionSafely()
        {
            try
            {
                if (HttpContext?.Session?.IsAvailable == true)
                    HttpContext.Session.Clear();
            }
            catch { /* ignore */ }
        }

        protected async Task SaveUserCountryInfoAsync(Guid userId)
        {
            try
            {
                var countryInfo = await _userService.GetUserCountryInfoAsync(userId);
                if (HttpContext?.Session?.IsAvailable == true)
                {
                    HttpContext.Session.SetString("UserCountryId", countryInfo.CountryId.ToString());
                    HttpContext.Session.SetString("UserCountryName", countryInfo.CountryName ?? string.Empty);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to save country info");
            }
        }

        #endregion
    }
}