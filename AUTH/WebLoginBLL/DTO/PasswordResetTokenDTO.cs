namespace WebLoginBLL.DTO
{

    public class PasswordResetTokenDTO
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Token { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? UsedAt { get; set; }
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }

        // Дополнительные свойства для UI
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
        public TimeSpan TimeUntilExpiry => ExpiresAt - DateTime.UtcNow;

    }

}