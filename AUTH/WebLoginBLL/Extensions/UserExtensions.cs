using DAL.Models;

namespace WebLoginBLL.Extensions
{
    public static class UserExtensions
    {
        public static string GetFullName(this User user)
        {
            if (user == null) return string.Empty;
            var parts = new[] { user.FirstName, user.LastName }
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToArray();
            return parts.Length == 0 ? user.UserName ?? string.Empty : string.Join(" ", parts);
        }
    }
}