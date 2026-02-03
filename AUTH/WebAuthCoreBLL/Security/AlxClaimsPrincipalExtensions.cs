using System.Security.Claims;

namespace AlexSecurity
{
    public static class AlxClaimsPrincipalExtensions
    {
        public static bool HasPermission(this ClaimsPrincipal principal, AlxPermission permission, AlxPermissionService permissionService)
        {
            return permissionService.PrincipalHas(principal, permission);
        }
    }
}