using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Aprovo.Authorization;

public class PermissionRequirement(string permission) : IAuthorizationRequirement
{
    public string Permission { get; } = permission;
}

public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
{
    private readonly RoleManager<IdentityRole> _roleManager;
    public PermissionHandler(RoleManager<IdentityRole> roleManager)
    {
        _roleManager = roleManager;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
    {
        // User specific claim
        if (context.User.HasClaim(c => c.Type == "permission" && c.Value == requirement.Permission))
        {
            context.Succeed(requirement);
            return;
        }

        // Role claims from DB only
        var roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToHashSet();
        foreach (var role in roles)
        {
            var r = await _roleManager.FindByNameAsync(role);
            if (r is null) continue;
            var claims = await _roleManager.GetClaimsAsync(r);
            if (claims.Any(c => c.Type == "permission" && c.Value == requirement.Permission))
            {
                context.Succeed(requirement);
                return;
            }
        }
    }
}

public static class AuthorizationExtensions
{
    public static IServiceCollection AddPermissionPolicies(this IServiceCollection services)
    {
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();
        services.AddAuthorization(options =>
        {
            foreach (var perm in AllPermissions())
            {
                options.AddPolicy(perm, policy => policy.AddRequirements(new PermissionRequirement(perm)));
            }
        });
        return services;
    }

    private static IEnumerable<string> AllPermissions()
    {
        yield return Permissions.Requests_Create;
        yield return Permissions.Requests_View;
        yield return Permissions.Requests_Approve;
        yield return Permissions.Requests_SetSearching;
        yield return Permissions.Requests_SetReady;
        yield return Permissions.Requests_PickupAndTest;
        yield return Permissions.Requests_EnterCodes;
        yield return Permissions.Requests_MarkExitReady;
        yield return Permissions.Requests_MarkCompleted;
        yield return Permissions.Admin_Users_Manage;
        yield return Permissions.Equipment_Manage;
    }
}
