using System;

namespace AlexSecurity
{
    [Flags]
    public enum AlxPermission
    {
        None = 0,

        // View permissions
        ViewDishes = 1 << 0,
        ViewMenus = 1 << 1,
        ViewSharedDishes = 1 << 8,

        // User permissions
        RequestChef = 1 << 2,
        ManageOwnMenus = 1 << 3,
        ManageOwnProfile = 1 << 4,

        // Chef permissions
        ManageChefClients = 1 << 5,
        ManageChefMenus = 1 << 6,
        ManageChefDishes = 1 << 7,
        ManageChefAssets = 1 << 10,
        UseAiForDishes = 1 << 9,
        UseAiForProducts = 1 << 31,  // Максимальний біт для int
        ManageShopping = 1 << 11,
        ManageDashboards = 1 << 12,

        // Admin permissions
        AdminUsers = 1 << 13,
        AdminCatalog = 1 << 14,
        AdminSystem = 1 << 15,
        DeleteUsers = 1 << 16,
        ManageMenu = 1 << 17,

        // Ownership-based
        ManageOwnDishes = 1 << 18,
        ViewAllDishes = 1 << 19,

        // Меню
        ViewOwnMenus = 1 << 20,
        CreateOwnMenus = 1 << 21,
        EditOwnMenus = 1 << 22,
        DeleteOwnMenus = 1 << 23,
        ViewAssignedChefMenus = 1 << 24,

        // UserCook scenarios
        CreateSelfChef = 1 << 25,
        ViewSharedChefs = 1 << 26,
        AdminChefs = 1 << 27,
        LinkChefClients = 1 << 28,
        CreateClients = 1 << 29,
        CreateUserFromOwnClient = 1 << 30,

        // === NEW: AI & Web Search (використовуємо вільні біти) ===
        // Замість створення нових, перевикористовуємо AdminSystem для AI
        // АБО створюємо окрему політику

        All = ~0
    }

    // Додаткові AI-специфічні флаги (якщо потрібно)
    [Flags]
    public enum AlxAiPermission
    {
        None = 0,
        UseAiProfiles = 1 << 0,       // Доступ до AI профілів
        ManageAiProfiles = 1 << 1,    // Створення/редагування профілів
        UseWebSearch = 1 << 2,         // Доступ до Web Search
        ManageSupplierSites = 1 << 3,  // Управління сайтами постачальників
        UseAiChat = 1 << 4,            // Доступ до AI Chat
        All = ~0
    }
}