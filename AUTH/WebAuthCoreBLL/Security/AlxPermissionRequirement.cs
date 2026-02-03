using Microsoft.AspNetCore.Authorization;

namespace AlexSecurity
{
    public sealed class AlxPermissionRequirement : IAuthorizationRequirement
    {
        public AlxPermissionRequirement(AlxPermission required) => Required = required;

        public AlxPermission Required { get; }
    }
}