using DAL.Models;
using Microsoft.EntityFrameworkCore;
using AlexSecurity;
using WebLoginBLL.DTO;

namespace WebLoginBLL.Services
{
    public class RoleService
    {
        private readonly DishesContext _context;

        public RoleService(DishesContext context)
        {
            _context = context;
        }

        public Task<IEnumerable<RoleDTO>> GetAllRolesAsync()
        {
            var roles = new[]
            {
                new RoleDTO { Id = AlxRoleIds.Administrator, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Administrator), Description = "System Administrator" },
                new RoleDTO { Id = AlxRoleIds.UserCook,     Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.UserCook),        Description = "Chef/Cook" },
                new RoleDTO { Id = AlxRoleIds.Client,       Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.UserClient),      Description = "Client" },
                new RoleDTO { Id = AlxRoleIds.Courier,      Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Courier),         Description = "Courier" },
                new RoleDTO { Id = AlxRoleIds.ItemCategoriesAdmin, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.ItemCategoriesAdmin), Description = "Catalog Administrator" },
                new RoleDTO { Id = AlxRoleIds.Registered,   Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Registered),      Description = "Registered User" },
                new RoleDTO { Id = AlxRoleIds.Guest,        Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Guest),           Description = "Guest" },
            }.AsEnumerable();

            return Task.FromResult(roles);
        }

        public Task<RoleDTO?> GetRoleByIdAsync(int id)
        {
            var normalized = AlxRoleMapper.ToName(id);
            if (string.IsNullOrWhiteSpace(normalized))
                return Task.FromResult<RoleDTO?>(null);

            var dto = new RoleDTO
            {
                Id = id,
                Name = AlxRoleDisplayNames.GetDisplayName(normalized),
                Description = GetDescriptionByName(normalized)
            };

            return Task.FromResult<RoleDTO?>(dto);
        }

        public async Task<IEnumerable<UserDTO>> GetUsersInRoleAsync(int roleId)
        {
            var users = await _context.Users
                .Where(u => u.RoleId == roleId)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    Phone = u.Phone ?? string.Empty,
                    FirstName = u.FirstName ?? string.Empty,
                    LastName = u.LastName ?? string.Empty,
                    IsActive = u.IsActive,             // bool? -> bool
                    RoleId = u.RoleId,
                    RoleName = AlxRoleMapper.ToName(u.RoleId),
                    CountryId = u.CountryId ?? 0,            // int? -> int
                    Latitude = u.Latitude,
                    Longitude = u.Longitude,
                    PolyLanguageId = u.PolyLanguageId,       // int? -> int? (ok)
                    PreferredLanguageId = u.PreferredLanguageId, // int? -> int? (ok)
                    IsShared = u.IsShared ?? false,          // bool? -> bool
                    Gender = (UserGender)(u.Gender ?? (int)UserGender.Unknown) // int? -> enum
                })
                .ToListAsync();

            return users;
        }

        private static string GetDescriptionByName(string normalizedName) => normalizedName switch
        {
            AlxRoles.Administrator => "System Administrator",
            AlxRoles.UserCook => "Chef/Cook",
            AlxRoles.UserClient => "Client",
            AlxRoles.Courier => "Courier",
            AlxRoles.ItemCategoriesAdmin => "Catalog Administrator",
            AlxRoles.Registered => "Registered User",
            AlxRoles.Guest => "Guest",
            _ => "Role"
        };
    }
}