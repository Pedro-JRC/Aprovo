using Aprovo.Authorization;
using Aprovo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Aprovo.Data;

public static class Seed
{
    private class SeedUser
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public string[] Permissions { get; set; } = Array.Empty<string>();
    }

    public static async Task InitializeAsync(IServiceProvider sp, IConfiguration config)
    {
        using var scope = sp.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await db.Database.MigrateAsync();

        // Roles
        string[] roles = [RoleNames.Admin, RoleNames.Tecnico, RoleNames.Supervisor, RoleNames.Almacen];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Assign permission claims to roles per RolePermissionMap
        foreach (var kv in RolePermissionMap.Map)
        {
            var roleName = kv.Key; var perms = kv.Value.Distinct().ToArray();
            var role = await roleManager.FindByNameAsync(roleName);
            if (role is null) continue;
            var existing = await roleManager.GetClaimsAsync(role);
            foreach (var p in perms)
            {
                if (!existing.Any(c => c.Type == "permission" && c.Value == p))
                    await roleManager.AddClaimAsync(role, new Claim("permission", p));
            }
        }

        // Admin
        var adminEmail = config["Admin:Email"];
        var adminPassword = config["Admin:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true, FullName = "Administrador" };
                var res = await userManager.CreateAsync(admin, adminPassword);
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, RoleNames.Admin);
                }
            }
            else
            {
                // Ensure admin is in Admin role
                if (!await userManager.IsInRoleAsync(admin, RoleNames.Admin))
                    await userManager.AddToRoleAsync(admin, RoleNames.Admin);
            }
        }

        // Seed users from configuration
        var usersSection = config.GetSection("Seed:Users");
        if (usersSection.Exists())
        {
            var items = usersSection.Get<SeedUser[]>() ?? Array.Empty<SeedUser>();
            foreach (var su in items)
            {
                if (string.IsNullOrWhiteSpace(su.Email) || string.IsNullOrWhiteSpace(su.Password)) continue;
                var user = await userManager.FindByEmailAsync(su.Email);
                if (user is null)
                {
                    user = new ApplicationUser { UserName = su.Email, Email = su.Email, EmailConfirmed = true, FullName = su.FullName };
                    var created = await userManager.CreateAsync(user, su.Password);
                    if (!created.Succeeded) continue;
                }
                // Roles
                foreach (var r in su.Roles.Distinct())
                {
                    if (!await roleManager.RoleExistsAsync(r))
                        await roleManager.CreateAsync(new IdentityRole(r));
                    if (!await userManager.IsInRoleAsync(user, r))
                        await userManager.AddToRoleAsync(user, r);
                }
                // Permissions (user-specific)
                if (su.Permissions?.Length > 0)
                {
                    var existingClaims = await userManager.GetClaimsAsync(user);
                    foreach (var p in su.Permissions.Distinct())
                    {
                        if (!existingClaims.Any(c => c.Type == "permission" && c.Value == p))
                            await userManager.AddClaimAsync(user, new System.Security.Claims.Claim("permission", p));
                    }
                }
            }
        }
    }
}
