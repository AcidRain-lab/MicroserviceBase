using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using WebLoginBLL.DTO;
using WebLoginBLL.Services;
using AlexSecurity;

namespace UserAuthFrontend.Rcl.Controllers.MVC.User
{
    [AllowAnonymous]
    public class AutoLoginController : Controller
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;

        public AutoLoginController(AuthService authService, UserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpGet]
        [Route("/AutoLogin")]
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
                    return Redirect($"/User/RouteAfterLogin?id={userId}");
                return RedirectToAction("ClearAndLogin", "Auth");
            }

            var loginModel = new LoginDTO { UserName = "", Password = "" };

            try
            {
                var user = await _userService.ValidateUserAsync(loginModel.UserName, loginModel.Password);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Auto-login failed. Check demo credentials.";
                    return RedirectToAction("ClearAndLogin", "Auth");
                }

                await _authService.SetCookieAuthentication(user);

                // Роль берём из RoleId (приоритет) или RoleName
                var normalizedRole = user.RoleId != 0 
                    ? AlxRoleMapper.NormalizeRoleId(user.RoleId) 
                    : AlxRoleMapper.NormalizeRoleName(user.RoleName);
                    
                HttpContext.Session.SetString("UserRole", normalizedRole);
                HttpContext.Session.SetString("ActiveLoginedUserId", user.Id.ToString());
                HttpContext.Session.SetString("ActiveLoginedUser", user.FullName ?? user.UserName ?? "User");
                HttpContext.Session.SetString("ClearedOnce", "true");

                return Redirect($"/User/RouteAfterLogin?id={user.Id}");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Auto-login error: {ex.Message}";
                return RedirectToAction("ClearAndLogin", "Auth");
            }
        }
    }
}
