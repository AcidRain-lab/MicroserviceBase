using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace AlexSecurity
{
    public sealed class AlxPermissionHandler : AuthorizationHandler<AlxPermissionRequirement>
    {
        private readonly AlxPermissionService _permissionService;

        public AlxPermissionHandler(AlxPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AlxPermissionRequirement requirement)
        {
            if (_permissionService.PrincipalHas(context.User, requirement.Required))
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}