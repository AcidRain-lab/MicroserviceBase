using AutoMapper;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using WebLoginBLL.DTO;

namespace WebLoginBLL.Services
{
    public class PasswordResetTokenService
    {
        private readonly DishesContext _context;
        private readonly IMapper _mapper;

        public PasswordResetTokenService(DishesContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PasswordResetTokenDTO> CreateTokenAsync(Guid userId, string email, string? ipAddress = null, string? userAgent = null)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId cannot be empty.", nameof(userId));

            var dbName = _context.Database.GetDbConnection().Database;
            var userExists = await _context.Users.AsNoTracking().AnyAsync(u => u.Id == userId);
            if (!userExists)
                throw new InvalidOperationException($"Cannot create password reset token. User {userId} does not exist in database '{dbName}'.");

            var existingTokens = await _context.PasswordResetTokens
                .Where(t => t.UserId == userId && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var t in existingTokens)
            {
                t.IsUsed = true;
                t.UsedAt = DateTime.UtcNow;
            }

            var resetToken = new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Email = email,
                Token = GenerateSecureToken(),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                IsUsed = false,
                IpAddress = ipAddress,
                UserAgent = userAgent
            };

            _context.PasswordResetTokens.Add(resetToken);
            await _context.SaveChangesAsync();

            return _mapper.Map<PasswordResetTokenDTO>(resetToken);
        }

        public async Task<PasswordResetTokenDTO?> ValidateTokenAsync(string token)
        {
            var resetToken = await _context.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow);

            return resetToken != null ? _mapper.Map<PasswordResetTokenDTO>(resetToken) : null;
        }

        public async Task<bool> UseTokenAsync(string token)
        {
            var resetToken = await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.Token == token && !t.IsUsed && t.ExpiresAt > DateTime.UtcNow);

            if (resetToken == null) return false;

            resetToken.IsUsed = true;
            resetToken.UsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task CleanupExpiredTokensAsync()
        {
            var expiredTokens = await _context.PasswordResetTokens
                .Where(t => t.ExpiresAt < DateTime.UtcNow || t.IsUsed)
                .ToListAsync();

            _context.PasswordResetTokens.RemoveRange(expiredTokens);
            await _context.SaveChangesAsync();
        }

        private static string GenerateSecureToken()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[32];
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        }
    }
}