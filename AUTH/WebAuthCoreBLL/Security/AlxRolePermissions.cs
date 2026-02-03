namespace AlexSecurity
{
    public static class AlxRolePermissions
    {
        public static AlxPermission ForRole(string role)
        {
            switch ((role ?? string.Empty).Trim().ToLowerInvariant())
            {
                case AlxRoles.Administrator:
                    // Повний доступ
                    return AlxPermission.All | AlxPermission.AdminChefs;

                case AlxRoles.ItemCategoriesAdmin:
                    // Каталог + AI + Web Search
                    return AlxPermission.AdminCatalog 
                         | AlxPermission.UseAiForDishes 
                         | AlxPermission.UseAiForProducts 
                         | AlxPermission.AdminSystem       // Включає AI можливості
                         | AlxPermission.ViewDishes 
                         | AlxPermission.ViewMenus 
                         | AlxPermission.ViewSharedDishes
                         | AlxPermission.ManageOwnProfile;

                case AlxRoles.UserCook:
                    // Повар: AI для страв, управління клієнтами, Web Search
                    return AlxPermission.ViewDishes | AlxPermission.ViewMenus | AlxPermission.ViewSharedDishes |
                           AlxPermission.ManageChefClients | AlxPermission.ManageChefMenus | AlxPermission.ManageChefDishes |
                           AlxPermission.ManageChefAssets | AlxPermission.UseAiForDishes | AlxPermission.UseAiForProducts |
                           AlxPermission.ManageShopping | AlxPermission.ManageDashboards | AlxPermission.ManageOwnDishes |
                           AlxPermission.ManageOwnMenus | AlxPermission.ViewOwnMenus | AlxPermission.CreateOwnMenus |
                           AlxPermission.EditOwnMenus | AlxPermission.DeleteOwnMenus |
                           AlxPermission.CreateSelfChef | AlxPermission.ViewSharedChefs | AlxPermission.CreateClients |
                           AlxPermission.LinkChefClients | AlxPermission.CreateUserFromOwnClient;

                case AlxRoles.Courier:
                    return AlxPermission.ViewDishes | AlxPermission.ViewMenus | AlxPermission.ViewSharedDishes |
                           AlxPermission.ManageOwnProfile | AlxPermission.ManageShopping;

                case AlxRoles.UserClient:
                    return AlxPermission.ViewDishes | AlxPermission.ViewMenus | AlxPermission.ViewSharedDishes |
                           AlxPermission.RequestChef | AlxPermission.ManageOwnMenus | AlxPermission.ManageOwnProfile |
                           AlxPermission.ViewAssignedChefMenus | AlxPermission.ViewOwnMenus |
                           AlxPermission.CreateOwnMenus | AlxPermission.EditOwnMenus;

                case AlxRoles.Registered:
                    return AlxPermission.ViewSharedDishes | AlxPermission.ManageOwnProfile;

                case AlxRoles.Guest:
                    return AlxPermission.ViewSharedDishes;

                default:
                    return AlxPermission.None;
            }
        }

        /// <summary>
        /// Перевіряє чи роль має доступ до AI функцій
        /// </summary>
        public static bool HasAiAccess(string role)
        {
            var normalized = (role ?? string.Empty).Trim().ToLowerInvariant();
            return normalized == AlxRoles.Administrator 
                || normalized == AlxRoles.ItemCategoriesAdmin  // ← Є!
                || normalized == AlxRoles.UserCook;
        }

        /// <summary>
        /// Перевіряє чи роль має доступ до управління AI профілями
        /// </summary>
        public static bool CanManageAiProfiles(string role)
        {
            var normalized = (role ?? string.Empty).Trim().ToLowerInvariant();
            return normalized == AlxRoles.Administrator 
                || normalized == AlxRoles.ItemCategoriesAdmin
                || normalized == AlxRoles.UserCook;  // ← Додано!
        }

        /// <summary>
        /// Перевіряє чи роль має доступ до Web Search
        /// </summary>
        public static bool HasWebSearchAccess(string role)
        {
            var normalized = (role ?? string.Empty).Trim().ToLowerInvariant();
            return normalized == AlxRoles.Administrator 
                || normalized == AlxRoles.ItemCategoriesAdmin 
                || normalized == AlxRoles.UserCook;
        }
    }
}