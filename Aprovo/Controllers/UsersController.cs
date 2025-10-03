using System.ComponentModel.DataAnnotations;
using Aprovo.Authorization;
using Aprovo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Permissions.Admin_Users_Manage)]
public class UsersController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public record CreateUserDto([Required, EmailAddress] string Email, [Required] string Password, string? FullName, string[]? Roles);

    [AllowAnonymous]
    [IgnoreAntiforgeryToken]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var user = new ApplicationUser { UserName = dto.Email, Email = dto.Email, EmailConfirmed = true, FullName = dto.FullName };
        var res = await _userManager.CreateAsync(user, dto.Password);
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));

        var roles = (dto.Roles ?? Array.Empty<string>()).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        foreach (var role in roles)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));
            await _userManager.AddToRoleAsync(user, role);
        }

        return Ok(new { user.Id, user.Email, Roles = roles });
    }

    public record RoleDto([Required] string Role);

    [HttpPost("{userId}/roles")]
    public async Task<IActionResult> AddRole([FromRoute] string userId, [FromBody] RoleDto dto)
    {
        if (!await _roleManager.RoleExistsAsync(dto.Role))
            await _roleManager.CreateAsync(new IdentityRole(dto.Role));
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();
        var res = await _userManager.AddToRoleAsync(user, dto.Role);
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));
        return NoContent();
    }

    [HttpDelete("{userId}/roles/{role}")]
    public async Task<IActionResult> RemoveRole([FromRoute] string userId, [FromRoute] string role)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();
        var res = await _userManager.RemoveFromRoleAsync(user, role);
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));
        return NoContent();
    }

    public record PermissionDto([Required] string Permission);

    [HttpPost("{userId}/permissions")]
    public async Task<IActionResult> AddPermission([FromRoute] string userId, [FromBody] PermissionDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();
        var res = await _userManager.AddClaimAsync(user, new System.Security.Claims.Claim("permission", dto.Permission));
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));
        return NoContent();
    }

    [HttpDelete("{userId}/permissions/{permission}")]
    public async Task<IActionResult> RemovePermission([FromRoute] string userId, [FromRoute] string permission)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();
        var claims = await _userManager.GetClaimsAsync(user);
        var claim = claims.FirstOrDefault(c => c.Type == "permission" && c.Value == permission);
        if (claim is null) return NotFound();
        var res = await _userManager.RemoveClaimAsync(user, claim);
        if (!res.Succeeded) return ValidationProblem(string.Join("; ", res.Errors.Select(e => e.Description)));
        return NoContent();
    }
}
