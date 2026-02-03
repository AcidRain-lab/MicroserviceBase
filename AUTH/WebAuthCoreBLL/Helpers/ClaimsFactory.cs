using System.Security.Claims;
using System.Collections.Generic;
using AlexSecurity;

namespace WebAuthCoreBLL.Helpers
{
    /// <summary>
    /// Создаёт claims для cookie/JWT без зависимости от конкретных DTO.
    /// </summary>
    public static class ClaimsFactory
    {
        /// <summary>
        /// Универсальная генерация Claims на базе интерфейса.
        /// </summary>
        public static List<Claim> CreateUserClaims(IClaimsUser user)
        {
            // Приоритет: RoleId → RoleName → Guest
            string role;
            
            if (user.RoleId != 0)
            {
                // Первичный источник: RoleId из БД
                role = AlxRoleMapper.NormalizeRoleId(user.RoleId);
            }
            else if (!string.IsNullOrWhiteSpace(user.RoleName))
            {
                // Fallback: RoleName (уже может быть нормализован)
                role = AlxRoleMapper.NormalizeRoleName(user.RoleName);
            }
            else
            {
                role = AlxRoles.Guest;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, role)
            };

            // Добавляем базовую роль Registered для всех "продвинутых" ролей
            if (role != AlxRoles.Guest && role != AlxRoles.Registered)
            {
                claims.Add(new Claim(ClaimTypes.Role, AlxRoles.Registered));
            }

            return claims;
        }
    }
}
