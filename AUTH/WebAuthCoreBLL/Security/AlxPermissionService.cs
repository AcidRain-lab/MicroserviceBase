using System;
using System.Linq;
using System.Security.Claims;

namespace AlexSecurity
{
    public sealed class AlxPermissionService
    {
        public bool PrincipalHas(ClaimsPrincipal principal, AlxPermission required)
        {
            if (principal == null) return false;

            if (principal.IsInRole(AlxRoles.Administrator))
                return true;

            var roles = principal.Claims
                .Where(c => c.Type == ClaimTypes.Role)
                .Select(c => c.Value)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var granted = roles.Aggregate(AlxPermission.None, (acc, r) => acc | AlxRolePermissions.ForRole(r));
            return (granted & required) == required;
        }
    }
}