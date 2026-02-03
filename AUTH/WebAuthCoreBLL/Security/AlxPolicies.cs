namespace AlexSecurity
{
    public static class AlxPolicies
    {
        // ===== Client Policies =====
        public const string CanViewDishes = "CanViewDishes";
        public const string CanViewMenus = "CanViewMenus";
        public const string CanRequestChef = "CanRequestChef";
        public const string CanManageOwnMenus = "CanManageOwnMenus";
        public const string CanManageOwnProfile = "CanManageOwnProfile";

        // ===== Chef/Cook Policies =====
        public const string CanManageChefClients = "CanManageChefClients";
        public const string CanManageChefMenus = "CanManageChefMenus";
        public const string CanManageChefDishes = "CanManageChefDishes";
        public const string CanViewSharedDishes = "CanViewSharedDishes";
        public const string CanUseAiForDishes = "CanUseAiForDishes";
        public const string CanUseAiForProducts = "CanUseAiForProducts";
        public const string CanManageChefAssets = "CanManageChefAssets";
        public const string CanManageShopping = "CanManageShopping";
        public const string CanManageDashboards = "CanManageDashboards";

        // ===== Courier Policies =====
        public const string CanDeliverOrders = "CanDeliverOrders";
        public const string CanViewDeliveryRoutes = "CanViewDeliveryRoutes";

        // ===== Order Management =====
        public const string CanManageOrders = "CanManageOrders";
        public const string CanViewOrders = "CanViewOrders";

        // ===== Admin Policies =====
        public const string CanManageUsers = "CanManageUsers";
        public const string CanDeleteUsers = "CanDeleteUsers";
        public const string CanAdminCatalog = "CanAdminCatalog";
        public const string CanAdminSystem = "CanAdminSystem";

        // ===== Reports =====
        public const string CanViewReports = "CanViewReports";
        public const string CanExportReports = "CanExportReports";

        // ===== AI & Web Search Policies =====
        /// <summary>
        /// Доступ до використання AI профілів (вибір через partial, запуск)
        /// </summary>
        public const string CanUseAiProfiles = "CanUseAiProfiles";
        
        /// <summary>
        /// Доступ до створення/редагування AI профілів
        /// </summary>
        public const string CanManageAiProfiles = "CanManageAiProfiles";
        
        /// <summary>
        /// Доступ до Web Search (DuckDuckGo, Google, Gemini)
        /// </summary>
        public const string CanUseWebSearch = "CanUseWebSearch";
        
        /// <summary>
        /// Управління сайтами постачальників
        /// </summary>
        public const string CanManageSupplierSites = "CanManageSupplierSites";
        
        /// <summary>
        /// Доступ до AI Chat
        /// </summary>
        public const string CanUseAiChat = "CanUseAiChat";
    }
}