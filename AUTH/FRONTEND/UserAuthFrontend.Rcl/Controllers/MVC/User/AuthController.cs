using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Antiforgery;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebLoginBLL.DTO;
using WebLoginBLL.Services;
using AlexSecurity; // ILX Security: AlxRoles
using WebAuthCoreBLL.Helpers;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace UserAuthFrontend.Rcl.Controllers.MVC.User
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly AuthService _authService;
        private readonly UserService _userService;
        private readonly ILogger<AuthController> _logger;
        private readonly IConfiguration _configuration;
        private readonly AuthenticationSettings _authSettings;
        private readonly JwtSettings _jwtSettings;
        private readonly IDbContextFactory<DishesContext> _dbFactory;
        private readonly IAntiforgery _antiforgery;

        public AuthController(
            AuthService authService,
            UserService userService,
            ILogger<AuthController> logger,
            IConfiguration configuration,
            IOptions<AuthenticationSettings> authOptions,
            IOptions<JwtSettings> jwtOptions,
            IDbContextFactory<DishesContext> dbFactory,
            IAntiforgery antiforgery)
        {
            _authService = authService;
            _userService = userService;
            _logger = logger;
            _configuration = configuration;
            _authSettings = authOptions?.Value ?? new AuthenticationSettings();
            _jwtSettings = jwtOptions?.Value ?? new JwtSettings();
            _dbFactory = dbFactory;
            _antiforgery = antiforgery;
        }

        /// <summary>
        /// Проверяет доступность сессии
        /// </summary>
        private bool IsSessionAvailable()
        {
            try
            {
                return HttpContext?.Session?.IsAvailable == true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Безопасная инициализация сессии
        /// </summary>
        private void EnsureSessionInitialized()
        {
            try
            {
                if (!IsSessionAvailable()) return;
                
                // Пишем тестовое значение для инициализации сессии
                HttpContext.Session.SetString("_init", DateTime.UtcNow.Ticks.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Session initialization failed");
            }
        }

        // Облегчённая очистка: не трогаем antiforgery cookies.
        private async Task ClearAuthStateAsync()
        {
            try
            {
                try { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); } catch { }
                try { await _authService.Logout(); } catch { }

                // Очищаем сессию только если она доступна
                if (IsSessionAvailable())
                {
                    try { HttpContext.Session.Clear(); } catch { }
                }

                // Удаляем только явные auth cookies
                var cookieKeys = HttpContext.Request?.Cookies?.Keys?.ToList() ?? new List<string>();
                foreach (var key in cookieKeys)
                {
                    if (key.StartsWith(".AspNetCore.Cookies", StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith(".AspNetCore.Session", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            HttpContext.Response.Cookies.Delete(key, new CookieOptions
                            {
                                Path = "/",
                                HttpOnly = true,
                                Secure = HttpContext.Request.IsHttps,
                                SameSite = SameSiteMode.Lax
                            });
                        }
                        catch { }
                    }
                }
                await Task.Delay(25);
            }
            catch { /* ignore */ }
        }

        // Полная очистка для Logout (оставляем, но НЕ удаляем antiforgery)
        private async Task ClearAllStateForLogoutAsync()
        {
            await ClearAuthStateAsync();
        }

        // Полная очистка всех cookies и состояния
        private async Task ClearAllStateAsync()
        {
            try
            {
                // 1) Выход из всех схем аутентификации
                try { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); } catch { }
                try { await _authService.Logout(); } catch { }

                // 2) Полная очистка сессии (только если доступна)
                if (IsSessionAvailable())
                {
                    try { HttpContext.Session.Clear(); } catch { }
                }

                // 3) Удаление ВСЕХ чувствительных cookies
                var cookieKeys = HttpContext.Request?.Cookies?.Keys?.ToList() ?? new List<string>();
                foreach (var key in cookieKeys)
                {
                    if (key.StartsWith(".AspNetCore.", StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("__Host-", StringComparison.OrdinalIgnoreCase) ||
                        key.Contains("Antiforgery", StringComparison.OrdinalIgnoreCase) ||
                        key.Equals("XSRF-TOKEN", StringComparison.OrdinalIgnoreCase))
                    {
                        try
                        {
                            HttpContext.Response.Cookies.Delete(key, new CookieOptions
                            {
                                Path = "/",
                                HttpOnly = true,
                                Secure = HttpContext.Request.IsHttps,
                                SameSite = SameSiteMode.Lax
                            });
                        }
                        catch { }
                    }
                }

                // 4) Небольшая задержка для применения изменений
                await Task.Delay(100);
            }
            catch { /* ignore */ }
        }

        // НОВЫЙ промежуточный экшен для очистки и редиректа
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> ClearAndLogin()
        {
            // Полностью очищаем всё состояние
            await ClearAuthStateAsync();

            // Помечаем, что очистка выполнена
            TempData["StateCleared"] = "true";

            // Если бренд "Shop", редиректим на главную (GuestShop layout), а не на форму логина
            var productName = _configuration["GlobalBranding:ProductName"];
            if (string.Equals(productName, "Shop", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            // Редиректим на чистую форму логина
            return RedirectToAction(nameof(LoginBasic));
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> LoginBasic()
        {
            try
            {
                // Сначала инициализируем сессию
                EnsureSessionInitialized();

                // Если пришли не через ClearAndLogin и сессия доступна, делаем очистку
                if (TempData["StateCleared"] as string != "true" && IsSessionAvailable())
                {
                    await ClearAuthStateAsync();
                }

                // Генерация antiforgery токена — обёрнуто в try-catch
                try
                {
                    _antiforgery.GetAndStoreTokens(HttpContext);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Antiforgery token generation failed, will retry on next request");
                }

                // Гарантируем установку роли гостя до рендера формы (только если сессия доступна)
                if (IsSessionAvailable())
                {
                    if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserRole")))
                        HttpContext.Session.SetString("UserRole", AlxRoles.Guest);
                }

                TrySessionProbe();

                if (ShouldShowDiagnostics())
                    ViewBag.AuthDiagnostics = await BuildDiagnosticsAsync("GET LoginBasic (light clear)");

                return View(new LoginDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LoginBasic GET");
                
                // Если произошла ошибка — пробуем показать форму без диагностики
                return View(new LoginDTO());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> LoginBasic(LoginDTO model)
        {
            if (!ModelState.IsValid)
            {
                if (ShouldShowDiagnostics())
                    ViewBag.AuthDiagnostics = await BuildDiagnosticsAsync("Model invalid", postedData: model);
                return View(model);
            }

            try
            {
                var account = await _userService.GetUserByUsernameAsync(model.UserName);
                if (account == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    if (ShouldShowDiagnostics())
                        ViewBag.AuthDiagnostics = await BuildDiagnosticsAsync("User not found", postedData: model);
                    return View(model);
                }

                if (account.IsActive != true)
                {
                    ModelState.AddModelError(string.Empty, "Account is inactive. Contact administrator.");
                    if (ShouldShowDiagnostics())
                        ViewBag.AuthDiagnostics = await BuildDiagnosticsAsync("Inactive account", postedData: model);
                    return View(model);
                }

                var user = await _userService.ValidateUserAsync(model.UserName, model.Password);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    if (ShouldShowDiagnostics())
                        ViewBag.AuthDiagnostics = await BuildDiagnosticsAsync("Password mismatch", postedData: model);
                    return View(model);
                }

                await _authService.SetCookieAuthentication(user);

                if (IsSessionAvailable())
                {
                    // Берём роль из RoleName, если есть, иначе из RoleId
                    var normalizedRole = !string.IsNullOrWhiteSpace(user.RoleName)
                        ? AlxRoleMapper.NormalizeRoleName(user.RoleName)
                        : AlxRoleMapper.NormalizeRoleId(user.RoleId);

                    HttpContext.Session.SetString("UserRole", normalizedRole);
                    HttpContext.Session.SetString("ActiveLoginedUserId", user.Id.ToString());
                    HttpContext.Session.SetString("ActiveLoginedUser", user.FullName ?? user.UserName ?? "User");
                    HttpContext.Session.SetString("ClearedOnce", "true");
                }

                return Redirect($"/User/RouteAfterLogin?id={user.Id}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "LOGIN ERROR for user {UserName}", model.UserName);
                TempData["ErrorMessage"] = $"Internal error: {ex.Message}";
                if (ShouldShowDiagnostics())
                    ViewBag.AuthDiagnostics = await BuildDiagnosticsAsync("Exception: " + ex.Message, ex, model);
                return View(model);
            }
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public async Task<IActionResult> Logout()
        {
            await ClearAllStateForLogoutAsync();

            // Редирект на промежуточный экшен для гарантированной очистки
            return RedirectToAction(nameof(ClearAndLogin));
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        [HttpGet]
        public async Task<IActionResult> Diagnostics()
        {
            if (!ShouldShowDiagnostics()) return NotFound();
            var info = await BuildDiagnosticsAsync("Manual diagnostics endpoint");
            return Json(info);
        }

        private bool ShouldShowDiagnostics() =>
            _configuration.GetValue<bool>("Auth:ShowDiagnostics");

        private Dictionary<string, string[]> CollectModelState()
        {
            var dict = new Dictionary<string, string[]>();
            if (ViewData?.ModelState == null) return dict;
            foreach (var kv in ViewData.ModelState)
            {
                if (kv.Value.Errors.Count > 0)
                {
                    dict[kv.Key] = kv.Value.Errors
                        .Select(e => !string.IsNullOrEmpty(e.ErrorMessage)
                            ? e.ErrorMessage
                            : e.Exception?.Message ?? "Unknown error")
                        .ToArray();
                }
            }
            return dict;
        }

        private async Task<object> BuildDiagnosticsAsync(string? note, Exception? ex = null, LoginDTO? postedData = null)
        {
            var ms = CollectModelState();
            object? formData = null;
            if (HttpContext.Request.Method == "POST" && postedData != null)
            {
                formData = new
                {
                    UserName = postedData.UserName,
                    HasPassword = !string.IsNullOrEmpty(postedData.Password)
                };
            }
            else if (HttpContext.Request.Method == "POST" && HttpContext.Request.HasFormContentType)
            {
                try
                {
                    formData = new
                    {
                        UserName = HttpContext.Request.Form["UserName"].ToString(),
                        HasPassword = !string.IsNullOrEmpty(HttpContext.Request.Form["Password"])
                    };
                }
                catch
                {
                    formData = "Unable to read form data";
                }
            }

            string[]? sessionKeys = null;
            if (IsSessionAvailable())
            {
                sessionKeys = new[]
                {
                    "UserRole=" + HttpContext.Session.GetString("UserRole"),
                    "ActiveLoginedUserId=" + HttpContext.Session.GetString("ActiveLoginedUserId"),
                    "ActiveLoginedUser=" + HttpContext.Session.GetString("ActiveLoginedUser"),
                    "ClearedOnce=" + HttpContext.Session.GetString("ClearedOnce")
                };
            }

            var diag = new
            {
                Note = note,
                TimeUtc = DateTime.UtcNow,
                Environment = _configuration["ASPNETCORE_ENVIRONMENT"],
                Method = HttpContext.Request.Method,
                Path = HttpContext.Request.Path.Value,
                PostedData = formData,
                ModelStateErrors = ms,
                Session = new
                {
                    Available = IsSessionAvailable(),
                    Keys = sessionKeys ?? Array.Empty<string>()
                },
                Exception = ex?.ToString()
            };
            return diag;
        }

        private async Task<object> TestDbConnectivityAsync()
        {
            try
            {
                await using var ctx = await _dbFactory.CreateDbContextAsync();
                var canConnect = await ctx.Database.CanConnectAsync();
                int userCount = 0;
                try { userCount = await ctx.Users.CountAsync(); } catch { }
                return new
                {
                    CanConnect = canConnect,
                    Provider = ctx.Database.ProviderName,
                    UserCount = userCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DB connectivity test failed");
                return new { CanConnect = false, Error = ex.Message };
            }
        }

        private void TrySessionProbe()
        {
            if (!IsSessionAvailable())
            {
                _logger.LogWarning("Session not available during probe");
                return;
            }

            try
            {
                HttpContext.Session.SetString("TestSession", "OK");
                var value = HttpContext.Session.GetString("TestSession");
                if (string.IsNullOrEmpty(value))
                    TempData["ErrorMessage"] = "Сессия НЕ работает. Проверь app.UseSession() и куки.";

                if (!_authSettings.RequireHttps && !HttpContext.Request.IsHttps)
                    TempData["InfoMessage"] = "Работаете по HTTP. Для продакшена включите HTTPS.";
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Session probe failed");
            }
        }
    }
}