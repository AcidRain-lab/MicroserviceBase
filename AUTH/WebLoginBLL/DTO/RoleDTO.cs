using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using AlexSecurity;

namespace WebLoginBLL.DTO
{
    public class RoleDTO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Please provide a role name.")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        /// <summary>
        /// Gets the normalized role identifier (e.g., "administrator", "usercook").
        /// </summary>
        public string NormalizedName => AlxRoleMapper.ToName(Id);

        /// <summary>
        /// Gets the human-readable display name (e.g., "Administrator", "Chef").
        /// </summary>
        public string DisplayName => AlxRoleDisplayNames.GetDisplayName(NormalizedName);
    }

    /// <summary>
    /// Helper class for role selection in UI dropdowns.
    /// </summary>
    public static class RoleDTOHelper
    {
        /// <summary>
        /// Gets all available roles for dropdown selection.
        /// </summary>
        public static IEnumerable<RoleDTO> GetAllRoles()
        {
            yield return new RoleDTO { Id = AlxRoleIds.Administrator, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Administrator), Description = "Full system access" };
            yield return new RoleDTO { Id = AlxRoleIds.UserCook, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.UserCook), Description = "Chef/Cook role" };
            yield return new RoleDTO { Id = AlxRoleIds.Client, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Client), Description = "Client role" };
            yield return new RoleDTO { Id = AlxRoleIds.Courier, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Courier), Description = "Delivery courier" };
            yield return new RoleDTO { Id = AlxRoleIds.ItemCategoriesAdmin, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.ItemCategoriesAdmin), Description = "Catalog administrator" };
            yield return new RoleDTO { Id = AlxRoleIds.Registered, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Registered), Description = "Registered user" };
            yield return new RoleDTO { Id = AlxRoleIds.Guest, Name = AlxRoleDisplayNames.GetDisplayName(AlxRoles.Guest), Description = "Guest (read-only)" };
        }

        /// <summary>
        /// Gets RoleDTO by role id.
        /// </summary>
        public static RoleDTO? GetById(int roleId)
        {
            return GetAllRoles().FirstOrDefault(r => r.Id == roleId);
        }

        /// <summary>
        /// Gets RoleDTO by normalized role name.
        /// </summary>
        public static RoleDTO? GetByName(string? roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return null;
                
            var id = AlxRoleMapper.ToId(roleName);
            return GetById(id);
        }
    }
}
