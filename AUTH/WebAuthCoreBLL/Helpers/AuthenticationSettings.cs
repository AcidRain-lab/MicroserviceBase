namespace WebAuthCoreBLL.Helpers
{
    public class AuthenticationSettings
    {
        public bool EnableJwt { get; set; }
        public bool EnableCookies { get; set; }
        public string ServerName { get; set; }
        public bool UseSecureCookies { get; set; }
        public bool RequireHttps { get; set; } // Новое свойство
    }
}
