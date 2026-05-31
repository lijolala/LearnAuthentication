using Microsoft.AspNetCore.Authorization;
using MultiPersonaApp.Services;

namespace MultiPersonaApp.Authorization
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission) => Permission = permission;
    }

    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly AuthorizationConfigService _configService;

        public PermissionHandler(AuthorizationConfigService configService)
        {
            _configService = configService;
        }

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            var roleClaim = context.User.FindFirst(System.Security.Claims.ClaimTypes.Role);
            if (roleClaim != null && _configService.HasPermission(roleClaim.Value, requirement.Permission))
            {
                context.Succeed(requirement);
            }
            return Task.CompletedTask;
        }
    }
}
