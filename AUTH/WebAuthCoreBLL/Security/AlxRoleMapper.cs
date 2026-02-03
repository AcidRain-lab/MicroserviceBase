using System;
using System.Collections.Generic;

namespace AlexSecurity
{
    /// <summary>
    /// Maps legacy role names and RoleIds to normalized AlxRoles constants.
    /// </summary>
    public static class AlxRoleMapper
    {
        private static readonly Dictionary<int, string> RoleIdToName = new()
        {
            { AlxRoleIds.Administrator, AlxRoles.Administrator },
            { AlxRoleIds.Client, AlxRoles.UserClient },
            { AlxRoleIds.SuperAdmin, AlxRoles.Administrator },
            { AlxRoleIds.ItemCategoriesAdmin, AlxRoles.ItemCategoriesAdmin },
            { AlxRoleIds.UserCook, AlxRoles.UserCook },
            { AlxRoleIds.Courier, AlxRoles.Courier },
            { AlxRoleIds.Registered, AlxRoles.Registered },
            { AlxRoleIds.Guest, AlxRoles.Guest },
        };

        private static readonly Dictionary<string, int> NameToRoleId = new(StringComparer.OrdinalIgnoreCase)
        {
            { AlxRoles.Administrator, AlxRoleIds.Administrator },
            { AlxRoles.UserClient, AlxRoleIds.Client },
            { AlxRoles.ItemCategoriesAdmin, AlxRoleIds.ItemCategoriesAdmin },
            { AlxRoles.UserCook, AlxRoleIds.UserCook },
            { AlxRoles.Courier, AlxRoleIds.Courier },
            { AlxRoles.Registered, AlxRoleIds.Registered },
            { AlxRoles.Guest, AlxRoleIds.Guest },
        };

        private static readonly Dictionary<string, string> LegacyNameMap = new(StringComparer.OrdinalIgnoreCase)
        {
            // Administrator aliases
            { "admin", AlxRoles.Administrator },
            { "administrator", AlxRoles.Administrator },
            { "superadmin", AlxRoles.Administrator },      // LEGACY
            { "super_admin", AlxRoles.Administrator },
            { "super-admin", AlxRoles.Administrator },
            { "systemadmin", AlxRoles.Administrator },

            // Client aliases  
            { "client", AlxRoles.UserClient },
            { "userclient", AlxRoles.UserClient },
            { "user", AlxRoles.UserClient },

            // Cook/Chef aliases
            { "chef", AlxRoles.UserCook },
            { "cook", AlxRoles.UserCook },
            { "usercook", AlxRoles.UserCook },
            { "user_cook", AlxRoles.UserCook },

            // Other roles
            { "courier", AlxRoles.Courier },
            { "delivery", AlxRoles.Courier },
            { "itemcategoriesadmin", AlxRoles.ItemCategoriesAdmin },
            { "catalogadmin", AlxRoles.ItemCategoriesAdmin },
            { "registered", AlxRoles.Registered },
            { "guest", AlxRoles.Guest },
            { "", AlxRoles.Guest },
        };

        /// <summary>
        /// Converts RoleId to normalized role name.
        /// </summary>
        public static string ToName(int roleId) => NormalizeRoleId(roleId);

        /// <summary>
        /// Converts role name to RoleId for database storage.
        /// </summary>
        public static int ToId(string? roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return AlxRoleIds.Registered;

            // Сначала нормализуем имя роли
            var normalized = NormalizeRoleName(roleName);

            // Ищем в маппинге
            if (NameToRoleId.TryGetValue(normalized, out var roleId))
                return roleId;

            // Fallback: Registered
            return AlxRoleIds.Registered;
        }

        /// <summary>
        /// Normalizes a role name (string) to AlxRoles constant.
        /// Handles both string names and numeric RoleIds as strings.
        /// </summary>
        public static string NormalizeRoleName(string? roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return AlxRoles.Guest;

            var trimmed = roleName.Trim();

            // Попробуем распарсить как число (RoleId из БД)
            if (int.TryParse(trimmed, out var roleId))
            {
                return NormalizeRoleId(roleId);
            }

            // Поиск в маппинге legacy имён
            if (LegacyNameMap.TryGetValue(trimmed, out var mapped))
                return mapped;

            // Fallback: вернуть как есть в нижнем регистре
            return trimmed.ToLowerInvariant();
        }

        /// <summary>
        /// Normalizes a RoleId (int) to AlxRoles constant.
        /// </summary>
        public static string NormalizeRoleId(int roleId)
        {
            if (RoleIdToName.TryGetValue(roleId, out var roleName))
                return roleName;

            return AlxRoles.Guest;
        }

        /// <summary>
        /// Gets normalized role from either string name or numeric id.
        /// </summary>
        public static string GetNormalizedRole(object? roleValue)
        {
            return roleValue switch
            {
                null => AlxRoles.Guest,
                int id => NormalizeRoleId(id),
                string name => NormalizeRoleName(name),
                _ => AlxRoles.Guest
            };
        }
    }
}