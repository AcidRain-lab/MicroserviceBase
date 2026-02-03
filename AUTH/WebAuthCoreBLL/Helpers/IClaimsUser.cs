namespace WebAuthCoreBLL.Helpers
{
    /// <summary>
    /// Минимальный контракт данных пользователя для генерации Claims.
    /// Исключает зависимость ядра от конкретных DTO.
    /// </summary>
    public interface IClaimsUser
    {
        Guid Id { get; }
        string UserName { get; }
        string? RoleName { get; }
        
        /// <summary>
        /// RoleId из базы данных. Используется как первичный источник для определения роли.
        /// </summary>
        int RoleId { get; }
    }
}
