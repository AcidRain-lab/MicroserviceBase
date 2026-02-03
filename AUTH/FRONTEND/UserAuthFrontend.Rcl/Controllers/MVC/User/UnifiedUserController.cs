using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;
using WebLoginBLL.DTO;
using WebLoginBLL.Services;

namespace UserAuthFrontend.Rcl.Controllers.MVC.User
{
    /// <summary>
    /// Единый контроллер CRUD для пользователей (RCL).
    /// Заменяет UserCoreController, UserCrudController, UserCoreBaseController.
    /// </summary>
    [Authorize(Policy = "CookiePolicy")]
    [Route("UnifiedUser/{action=Index}/{id?}")]  // Изменено с [controller] на UnifiedUser
    public class UnifiedUserController : Controller
    {
        private readonly UserService _userService;
        private readonly RoleService _roleService;
        private readonly CountryService _countryService;

        public UnifiedUserController(
            UserService userService,
            RoleService roleService,
            CountryService countryService)
        {
            _userService = userService;
            _roleService = roleService;
            _countryService = countryService;
        }

        #region CRUD Operations

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin,administrator")]
        public async Task<IActionResult> Index(string? roleFilter = null)
        {
            var users = await _userService.GetAllUsersAsync();

            if (!string.IsNullOrEmpty(roleFilter) && roleFilter != "All")
            {
                var actualRoleNames = roleFilter switch
                {
                    "Client" => new[] { "User", "client" },
                    "Admin" => new[] { "Admin", "Chef", "administrator" },
                    "Chef" => new[] { "Admin", "usercook" },
                    _ => new[] { roleFilter }
                };

                users = users.Where(u =>
                    actualRoleNames.Any(role => string.Equals(u.RoleName, role, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            ViewBag.RoleFilter = roleFilter ?? "All";
            return View("~/Views/UserCrud/Index.cshtml", users);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin,administrator,client,usercook,courier")]
        public async Task<IActionResult> Details(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return View("~/Views/UserCrud/Details.cshtml", user);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,administrator")]
        public async Task<IActionResult> Add()
        {
            await LoadLookupsAsync();
            return View("~/Views/UserCrud/Add.cshtml", new UserDTO
            {
                CountryId = await _countryService.GetDefaultCountryIdAsync(),
                IsActive = true
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,administrator")]
        public async Task<IActionResult> Add(UserDTO user, string? confirmPassword = null)
        {
            PrepareModelState();
            
            if (!ValidatePasswords(user.Password, confirmPassword))
                ModelState.AddModelError(nameof(user.Password), "Passwords do not match.");

            if (user.CountryId == 0)
                user.CountryId = await _countryService.GetDefaultCountryIdAsync();

            await CheckDuplicatesAsync(user);

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                return View("~/Views/UserCrud/Add.cshtml", user);
            }

            var (success, message) = await _userService.CreateUserAsync(user);
            if (success)
            {
                TempData["Message"] = message;
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = message;
            await LoadLookupsAsync();
            return View("~/Views/UserCrud/Add.cshtml", user);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Admin,administrator,client,usercook,courier")]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (!CanEdit(id)) return Forbid();

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = $"User {id} not found.";
                return RedirectToAction(nameof(Index));
            }

            user.Password = string.Empty;
            await LoadLookupsAsync();
            
            var isSuperAdmin = User.IsInRole("SuperAdmin") || User.IsInRole("administrator");
            ViewBag.IsRoleReadOnly = !isSuperAdmin;
            ViewBag.IsActiveReadOnly = !isSuperAdmin;
            
            return View("~/Views/UserCrud/Edit.cshtml", user);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin,administrator,client,usercook,courier")]
        public async Task<IActionResult> Edit(UserDTO user, string? confirmPassword = null, bool changePassword = false)
        {
            if (!CanEdit(user.Id)) return Forbid();

            PrepareModelState();

            if (changePassword && !string.IsNullOrEmpty(user.Password) && !ValidatePasswords(user.Password, confirmPassword))
                ModelState.AddModelError(nameof(user.Password), "Passwords do not match.");

            if (!changePassword)
                user.Password = null;

            var isSuperAdmin = User.IsInRole("SuperAdmin") || User.IsInRole("administrator");
            
            // Если не SuperAdmin, сохраняем оригинальные RoleId и IsActive
            if (!isSuperAdmin)
            {
                var userFromDb = await _userService.GetUserByIdAsync(user.Id);
                if (userFromDb != null)
                {
                    user.RoleId = userFromDb.RoleId;
                    user.IsActive = userFromDb.IsActive;
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync();
                ViewBag.IsRoleReadOnly = !isSuperAdmin;
                ViewBag.IsActiveReadOnly = !isSuperAdmin;
                return View("~/Views/UserCrud/Edit.cshtml", user);
            }

            var (success, message) = await _userService.UpdateUserAsync(user);
            if (success)
            {
                TempData["Message"] = message;
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = message;
            await LoadLookupsAsync();
            ViewBag.IsRoleReadOnly = !isSuperAdmin;
            ViewBag.IsActiveReadOnly = !isSuperAdmin;
            return View("~/Views/UserCrud/Edit.cshtml", user);
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,administrator")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var (success, message) = await _userService.DeleteUserAsync(id);
            TempData[success ? "Message" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,administrator")]
        public async Task<IActionResult> DeleteTotal(Guid id)
        {
            var (success, message, rowsDeleted) = await _userService.DeleteUserTotalCascadeAsync(id);
            TempData[success ? "Message" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,administrator")]
        public async Task<IActionResult> DeleteUserOnly(Guid id)
        {
            var (success, message, rowsDeleted) = await _userService.DeleteUserOnlyAsync(id);
            TempData[success ? "Message" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,administrator")]
        public async Task<IActionResult> GetRelatedDataInfo(Guid id)
        {
            var info = await _userService.GetUserRelatedDataInfoAsync(id);
            return Json(info);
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

        private bool CanEdit(Guid targetId)
        {
            if (User.IsInRole("SuperAdmin") || User.IsInRole("administrator") || User.IsInRole("Admin"))
                return true;
            
            var currentId = GetCurrentUserId();
            return currentId.HasValue && currentId.Value == targetId;
        }

        private static bool ValidatePasswords(string? password, string? confirm)
            => string.IsNullOrEmpty(password) || string.Equals(password, confirm);

        private void PrepareModelState()
        {
            ModelState.Remove(nameof(UserDTO.Password));
        }

        private async Task CheckDuplicatesAsync(UserDTO user, Guid? excludeId = null)
        {
            if (!string.IsNullOrWhiteSpace(user.UserName))
            {
                var byName = await _userService.GetUserByUsernameAsync(user.UserName);
                if (byName != null && byName.Id != excludeId)
                    ModelState.AddModelError(nameof(user.UserName), $"Username '{user.UserName}' already exists.");
            }

            var all = await _userService.GetAllUsersAsync();
            var filtered = excludeId.HasValue ? all.Where(u => u.Id != excludeId) : all;

            if (!string.IsNullOrWhiteSpace(user.Email) && filtered.Any(u => u.Email == user.Email))
                ModelState.AddModelError(nameof(user.Email), $"Email '{user.Email}' already exists.");

            if (!string.IsNullOrWhiteSpace(user.Phone) && filtered.Any(u => u.Phone == user.Phone))
                ModelState.AddModelError(nameof(user.Phone), $"Phone '{user.Phone}' already exists.");
        }

        private async Task LoadLookupsAsync()
        {
            ViewBag.Roles = await _roleService.GetAllRolesAsync();
            ViewBag.Countries = await _countryService.GetAllAsync();
        }

        #endregion
    }
}