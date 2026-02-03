using Microsoft.AspNetCore.Http;
using System.Reflection;
using AlexSecurity;

namespace WebAuthCoreBLL.Helpers
{
    public static class SessionHelper
    {
        public static void SetUserSession(ISession session, IClaimsUser user)
        {
            session.SetString("ActiveLoginedUserId", user.Id.ToString());

            // Display name
            string displayName = user.UserName;
            try
            {
                var fullNameProp = user.GetType().GetProperty("FullName", BindingFlags.Public | BindingFlags.Instance);
                var fullName = fullNameProp?.GetValue(user) as string;
                if (!string.IsNullOrWhiteSpace(fullName))
                    displayName = fullName.Trim();
            }
            catch { }

            session.SetString("ActiveLoginedUser", displayName);
            
            // Роль: приоритет RoleId → RoleName
            string normalizedRole;
            if (user.RoleId != 0)
            {
                normalizedRole = AlxRoleMapper.NormalizeRoleId(user.RoleId);
            }
            else
            {
                normalizedRole = AlxRoleMapper.NormalizeRoleName(user.RoleName);
            }
            
            session.SetString("UserRole", normalizedRole);
        }

        public static void ClearUserSession(ISession session)
        {
            session.Remove("ActiveLoginedUserId");
            session.Remove("ActiveLoginedUser");
            session.Remove("UserRole");
        }
    }
}
