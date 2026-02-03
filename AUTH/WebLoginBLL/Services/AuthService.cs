using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAuthCoreBLL.Helpers;

namespace WebLoginBLL.Services
{
    /// <summary>
    /// Сервис, отвечающий за аутентификацию пользователя:
    /// - генерация JWT
    /// - установка куки
    /// - работа с сессией
    /// </summary>
    public class AuthService
    {
        private readonly JwtSettings _jwtSettings;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(IOptions<JwtSettings> jwtSettings, IHttpContextAccessor httpContextAccessor)
        {
            _jwtSettings = jwtSettings?.Value ?? throw new ArgumentNullException(nameof(jwtSettings));
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }

        /// <summary>
        /// Генерация JWT-токена для пользователя
        /// </summary>
        /// <param name="user">Пользователь, реализующий IClaimsUser</param>
        public string GenerateJwtToken(IClaimsUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            var claims = ClaimsFactory.CreateUserClaims(user);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        /// <summary>
        /// Устанавливает cookie-авторизацию и данные сессии
        /// </summary>
        public async Task SetCookieAuthentication(IClaimsUser user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            var claims = ClaimsFactory.CreateUserClaims(user);

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await _httpContextAccessor.HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity)
            );

            SessionHelper.SetUserSession(_httpContextAccessor.HttpContext.Session, user);
        }

        /// <summary>
        /// Очищает авторизационные куки и сессию
        /// </summary>
        public async Task Logout()
        {
            if (_httpContextAccessor.HttpContext == null)
                throw new InvalidOperationException("HTTP context is not available.");

            SessionHelper.ClearUserSession(_httpContextAccessor.HttpContext.Session);

            await _httpContextAccessor.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        /// <summary>
        /// Проверка соответствия пароля хешу
        /// </summary>
        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                throw new ArgumentException("Password or stored hash cannot be null or empty.");

            return SecurePasswordHasher.Verify(password, storedHash);
        }

        /// <summary>
        /// Получает ID текущего пользователя из Claims
        /// </summary>
        public string GetCurrentUserId()
        {
            var claimsPrincipal = _httpContextAccessor.HttpContext?.User;
            var userId = claimsPrincipal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException("User is not authorized.");
            }

            return userId;
        }
    }
}
