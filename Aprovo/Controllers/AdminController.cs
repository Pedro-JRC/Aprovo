using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Aprovo.Authorization;
using Aprovo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Permissions.Admin_Users_Manage)]
public class AdminController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly RoleManager<IdentityRole> _roles;

    public AdminController(UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles)
    {
        _users = users; _roles = roles;
    }

    public record UserDto(string Id, string? UserName, string? Email, string[] Roles, string[] DirectPermissions, string[] RolePermissions, string[] EffectivePermissions);
    public record RoleDto(string Id, string Name, string[] Permissions);
    public record PermissionDto(string Key, string Label, string Group);

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var list = _users.Users.ToList();
        var result = new List<UserDto>();
        foreach (var u in list)
        {
            var roles = (await _users.GetRolesAsync(u)).ToArray();
            var claims = await _users.GetClaimsAsync(u);
            var direct = claims.Where(c => c.Type == "permission").Select(c => c.Value).Distinct().ToArray();
            var rolePerms = new HashSet<string>();
            foreach (var rname in roles)
            {
                var r = await _roles.FindByNameAsync(rname);
                if (r is null) continue;
                var rclaims = await _roles.GetClaimsAsync(r);
                foreach (var c in rclaims.Where(c => c.Type == "permission")) rolePerms.Add(c.Value);
            }
            var effective = direct.Union(rolePerms).Distinct().ToArray();
            result.Add(new UserDto(u.Id, u.UserName, u.Email, roles, direct, rolePerms.ToArray(), effective));
        }
        return Ok(result);
    }

    public class CreateUserRequest
    {
        [Required] public string UserName { get; set; } = string.Empty;
        [Required] public string Email { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
        public string[] Roles { get; set; } = Array.Empty<string>();
        public string[] Permissions { get; set; } = Array.Empty<string>();
    }

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest req)
    {
        var user = new ApplicationUser { UserName = req.UserName, Email = req.Email };
        var res = await _users.CreateAsync(user, req.Password);
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));
        if (req.Roles.Length > 0)
        {
            await _users.AddToRolesAsync(user, req.Roles);
        }
        if (req.Permissions.Length > 0)
        {
            foreach (var p in req.Permissions) await _users.AddClaimAsync(user, new Claim("permission", p));
        }
        return Created($"/api/admin/users/{user.Id}", new { user.Id });
    }

    public class SetUserRolesRequest { public string[] Roles { get; set; } = Array.Empty<string>(); }
    [HttpPost("users/{id}/roles")]
    public async Task<IActionResult> SetUserRoles([FromRoute] string id, [FromBody] SetUserRolesRequest req)
    {
        var user = await _users.FindByIdAsync(id); if (user is null) return NotFound();
        var existing = await _users.GetRolesAsync(user);
        var toRemove = existing.Where(r => !req.Roles.Contains(r)).ToArray();
        var toAdd = req.Roles.Where(r => !existing.Contains(r)).ToArray();
        if (toRemove.Length > 0) await _users.RemoveFromRolesAsync(user, toRemove);
        if (toAdd.Length > 0) await _users.AddToRolesAsync(user, toAdd);
        return NoContent();
    }

    public class SetUserPermissionsRequest { public string[] Permissions { get; set; } = Array.Empty<string>(); }
    [HttpPost("users/{id}/permissions")]
    public async Task<IActionResult> SetUserPermissions([FromRoute] string id, [FromBody] SetUserPermissionsRequest req)
    {
        var user = await _users.FindByIdAsync(id); if (user is null) return NotFound();
        var claims = await _users.GetClaimsAsync(user);
        var existing = claims.Where(c => c.Type == "permission").Select(c => c.Value).ToHashSet();
        // remove
        foreach (var c in claims.Where(c => c.Type == "permission"))
            if (!req.Permissions.Contains(c.Value)) await _users.RemoveClaimAsync(user, c);
        // add
        foreach (var p in req.Permissions)
            if (!existing.Contains(p)) await _users.AddClaimAsync(user, new Claim("permission", p));
        return NoContent();
    }

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = _roles.Roles.ToList();
        var result = new List<RoleDto>();
        foreach (var r in roles)
        {
            var claims = await _roles.GetClaimsAsync(r);
            var perms = claims.Where(c => c.Type == "permission").Select(c => c.Value).ToArray();
            result.Add(new RoleDto(r.Id, r.Name!, perms));
        }
        return Ok(result);
    }

    public class CreateRoleRequest { [Required] public string Name { get; set; } = string.Empty; }
    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest req)
    {
        if (await _roles.RoleExistsAsync(req.Name)) return Conflict($"Role {req.Name} exists");
        var res = await _roles.CreateAsync(new IdentityRole(req.Name));
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));
        return Created($"/api/admin/roles/{req.Name}", new { Name = req.Name });
    }

    public class SetRolePermissionsRequest { public string[] Permissions { get; set; } = Array.Empty<string>(); }
    [HttpPost("roles/{name}/permissions")]
    public async Task<IActionResult> SetRolePermissions([FromRoute] string name, [FromBody] SetRolePermissionsRequest req)
    {
        var role = await _roles.FindByNameAsync(name); if (role is null) return NotFound();
        var claims = await _roles.GetClaimsAsync(role);
        var existing = claims.Where(c => c.Type == "permission").Select(c => c.Value).ToHashSet();
        // remove
        foreach (var c in claims.Where(c => c.Type == "permission"))
            if (!req.Permissions.Contains(c.Value)) await _roles.RemoveClaimAsync(role, c);
        // add
        foreach (var p in req.Permissions)
            if (!existing.Contains(p)) await _roles.AddClaimAsync(role, new Claim("permission", p));
        return NoContent();
    }

    [HttpGet("permissions")]
    public IActionResult GetPermissions()
    {
        var list = new List<PermissionDto>
        {
            new(Permissions.Requests_Create, "Crear solicitudes", "Solicitudes"),
            new(Permissions.Requests_View, "Ver solicitudes", "Solicitudes"),
            new(Permissions.Requests_Approve, "Aprobar solicitudes", "Solicitudes"),
            new(Permissions.Requests_SetSearching, "Poner en búsqueda", "Almacén"),
            new(Permissions.Requests_SetReady, "Marcar equipos listos", "Almacén"),
            new(Permissions.Requests_PickupAndTest, "Retiro y pruebas", "Técnico"),
            new(Permissions.Requests_EnterCodes, "Ingresar códigos", "Técnico"),
            new(Permissions.Requests_MarkExitReady, "Marcar salida lista", "Almacén"),
            new(Permissions.Requests_MarkCompleted, "Marcar completada", "Almacén"),
            new(Permissions.Equipment_Manage, "Administrar equipos", "Inventario"),
            new(Permissions.Admin_Users_Manage, "Administrar usuarios y permisos", "Administración"),
        };
        return Ok(list);
    }
}
