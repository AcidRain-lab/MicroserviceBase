using System;
using System.ComponentModel.DataAnnotations;
using WebAuthCoreBLL.Helpers;
using AlexSecurity;

namespace WebLoginBLL.DTO
{
    public enum UserGender
    {
        Male = 1,
        Female = 2,
        Unknown = 3
    }

    public class UserDTO : IClaimsUser
    {
        [Key]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Please provide a username.")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a password.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide an email address.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a phone number.")]
        public string Phone { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        private int _roleId;
        private string? _roleName;

        /// <summary>
        /// ALX RoleId (dbo.Users.RoleId). Setting this updates RoleName via AlxRoleMapper.
        /// </summary>
        public int RoleId
        {
            get => _roleId;
            set
            {
                _roleId = value;
                _roleName = AlxRoleMapper.ToName(value);
            }
        }

        /// <summary>
        /// Normalized ALX role name (lowercase). Aliases (e.g., "client") normalize to "userclient".
        /// </summary>
        public string? RoleName
        {
            get => _roleName;
            set => _roleName = AlxRoleMapper.NormalizeRoleName(value);
        }

        // Country
        public int CountryId { get; set; }
        public string? CountryName { get; set; }

        // Geolocation
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }

        public int? PolyLanguageId { get; set; }
        public int? PreferredLanguageId { get; set; }

        public bool IsShared { get; set; }

        // Новый enum-пол (default Male = 1)
        [Display(Name = "Gender")]
        public UserGender Gender { get; set; } = UserGender.Male;

        public string FullName
        {
            get
            {
                var first = string.IsNullOrWhiteSpace(FirstName) ? null : FirstName.Trim();
                var last = string.IsNullOrWhiteSpace(LastName) ? null : LastName.Trim();
                if (first == null && last == null) return UserName ?? string.Empty;
                if (first != null && last != null) return first + " " + last;
                return first ?? last ?? string.Empty;
            }
        }

        /// <summary>
        /// Convenience: human-readable role display name for UI.
        /// </summary>
        public string RoleDisplayName => AlxRoleDisplayNames.GetDisplayName(RoleName);

        /// <summary>
        /// Convenience: CSS class for role badge.
        /// </summary>
        public string RoleCssClass => AlxRoleDisplayNames.GetCssClass(RoleName);

        /// <summary>
        /// Convenience: Bootstrap icon class for role.
        /// </summary>
        public string RoleIcon => AlxRoleDisplayNames.GetIcon(RoleName);

        Guid IClaimsUser.Id => Id;
        string IClaimsUser.UserName => UserName;
        string? IClaimsUser.RoleName => RoleName;
        int IClaimsUser.RoleId => RoleId;
    }
}