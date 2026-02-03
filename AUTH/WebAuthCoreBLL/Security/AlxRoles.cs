using System;
using System.Collections.Generic;

namespace AlexSecurity
{
    /// <summary>
    /// Normalized role identifiers (lowercase, for internal comparisons).
    /// </summary>
    public static class AlxRoles
    {
            public const string Guest = "guest";
            public const string Registered = "registered";
            public const string UserClient = "userclient";
            public const string Client = UserClient; // legacy alias
            public const string UserCook = "usercook";
            public const string Courier = "courier";
            public const string Administrator = "administrator";
            public const string ItemCategoriesAdmin = "itemcategoriesadmin";
    }

    /// <summary>
    /// Role IDs as stored in the database (dbo.Users.RoleId).
    /// </summary>
    public static class AlxRoleIds
    {
        public const int Administrator = 1;
        public const int Client = 2;
        public const int SuperAdmin = 3;          // maps to Administrator
        public const int ItemCategoriesAdmin = 4;
        public const int UserCook = 10;
        public const int Courier = 20;
        public const int Registered = 30;
        public const int Guest = 40;
    }

    /// <summary>
    /// Human-readable display names for UI.
    /// </summary>
    public static class AlxRoleDisplayNames
    {
        private static readonly Dictionary<string, string> DisplayNames = new(StringComparer.OrdinalIgnoreCase)
        {
            { AlxRoles.Guest, "Guest" },
            { AlxRoles.Registered, "Registered" },
            { AlxRoles.UserClient, "Client" },
            { AlxRoles.UserCook, "Chef" },
            { AlxRoles.Courier, "Courier" },
            { AlxRoles.Administrator, "Administrator" },
            { AlxRoles.ItemCategoriesAdmin, "Catalog Admin" },
        };

        private static readonly Dictionary<string, string> CssClasses = new(StringComparer.OrdinalIgnoreCase)
        {
            { AlxRoles.Guest, "role-guest" },
            { AlxRoles.Registered, "role-client" },
            { AlxRoles.UserClient, "role-client" },
            { AlxRoles.UserCook, "role-chef" },
            { AlxRoles.Courier, "role-courier" },
            { AlxRoles.Administrator, "role-superadmin" },
            { AlxRoles.ItemCategoriesAdmin, "role-superadmin" },
        };

        private static readonly Dictionary<string, string> Icons = new(StringComparer.OrdinalIgnoreCase)
        {
            { AlxRoles.Guest, "bi-box-arrow-in-right" },
            { AlxRoles.Registered, "bi-person-badge" },
            { AlxRoles.UserClient, "bi-person-badge" },
            { AlxRoles.UserCook, "bi-egg-fried" },
            { AlxRoles.Courier, "bi-truck" },
            { AlxRoles.Administrator, "bi-shield-lock" },
            { AlxRoles.ItemCategoriesAdmin, "bi-diagram-3" },
        };

        /// <summary>
        /// Gets human-readable display name for a role.
        /// </summary>
        public static string GetDisplayName(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return "Guest";

            var normalized = AlxRoleMapper.NormalizeRoleName(role);
            return DisplayNames.TryGetValue(normalized, out var display)
                ? display
                : char.ToUpper(normalized[0]) + normalized[1..];
        }

        /// <summary>
        /// Gets CSS class for role badge styling.
        /// </summary>
        public static string GetCssClass(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return "role-guest";

            var normalized = AlxRoleMapper.NormalizeRoleName(role);
            return CssClasses.TryGetValue(normalized, out var css)
                ? css
                : "role-guest";
        }

        /// <summary>
        /// Gets Bootstrap icon class for role.
        /// </summary>
        public static string GetIcon(string? role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return "bi-person";

            var normalized = AlxRoleMapper.NormalizeRoleName(role);
            return Icons.TryGetValue(normalized, out var icon)
                ? icon
                : "bi-person";
        }
    }
}