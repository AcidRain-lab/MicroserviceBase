using AlexSecurity;
using System.Security.Claims;
using WebAuthCoreBLL.Helpers;
using WebLoginBLL.DTO;

namespace WebLoginBLL.Helpers
{
    /// <summary>
    /// Адаптер для UserDTO: дополнительные claims, специфичные для логина.
    /// Расположен в WebLoginBLL, чтобы не создавать обратную зависимость.
    /// </summary>
    public static class ClaimsFactoryExtensions
    {
        public static List<Claim> CreateClaims(UserDTO user)
        {
            var normalizedRole = AlxRoleMapper.NormalizeRoleName(user.RoleName);

            return new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Role, normalizedRole),
                new Claim("OriginalRole", user.RoleName ?? string.Empty)
            };
        }

        /// <summary>
        /// Использует универсальную фабрику ядра на базе интерфейса.
        /// </summary>
        public static List<Claim> CreateCoreClaims(UserDTO user)
        {
            // UserDTO реализует IClaimsUser, поэтому можно вызывать ядро напрямую.
            return ClaimsFactory.CreateUserClaims(user);
        }
    }
}