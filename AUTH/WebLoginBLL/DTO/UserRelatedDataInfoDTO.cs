namespace WebLoginBLL.DTO
{
    /// <summary>
    /// »нформаци€ о данных, св€занных с пользователем (дл€ предупреждени€ при удалении)
    /// </summary>
    public class UserRelatedDataInfoDTO
    {
        public Guid UserId { get; set; }
        
        /// <summary>ќбщее количество св€занных клиентов</summary>
        public int ClientsCount { get; set; }
        
        /// <summary>≈сть ли системный клиент IsMyself</summary>
        public bool HasMyselfClient { get; set; }
        
        /// <summary> оличество клиентов, которых обслуживает (как Chef/Admin)</summary>
        public int OwnedClientsCount { get; set; }
        
        public int OrdersCount { get; set; }
        public int TransactionsCount { get; set; }
        public int MenusCount { get; set; }
        public int ShoppingListsCount { get; set; }
        public int AiProfilesCount { get; set; }
        public int MessagesCount { get; set; }

        public bool HasAnyData => 
            ClientsCount > 0 || OrdersCount > 0 || TransactionsCount > 0 || 
            MenusCount > 0 || ShoppingListsCount > 0 || AiProfilesCount > 0 || MessagesCount > 0;
    }
}