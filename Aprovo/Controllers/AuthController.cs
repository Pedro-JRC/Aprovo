using System.ComponentModel.DataAnnotations;
using Aprovo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Aprovo.Contracts.Dtos;
using Microsoft.AspNetCore.Antiforgery;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public AuthController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
    {
        _signInManager = signInManager;
        _userManager = userManager;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await _userManager.FindByNameAsync(request.UserName) ?? await _userManager.FindByEmailAsync(request.UserName);
        if (user is null) return Unauthorized();
        var result = await _signInManager.PasswordSignInAsync(user, request.Password, isPersistent: true, lockoutOnFailure: false);
        if (!result.Succeeded) return Unauthorized();
        return Ok();
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Ok();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var roles = await _userManager.GetRolesAsync(user);
        var perms = User.Claims.Where(c => c.Type == "permission").Select(c => c.Value).ToArray();
        return Ok(new { user.Id, user.UserName, user.Email, Roles = roles, Permissions = perms });
    }

    [AllowAnonymous]
    [HttpGet("csrf")]
    public IActionResult GetCsrf([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { headerName = "X-CSRF-TOKEN", token = tokens.RequestToken });
    }

    [HttpGet("whoami")]
    [AllowAnonymous]
    public async Task<IActionResult> WhoAmI([FromServices] IHostEnvironment env)
    {
        if (!env.IsDevelopment()) return NotFound();
        var user = await _userManager.GetUserAsync(User);
        var roles = user is not null ? await _userManager.GetRolesAsync(user) : Array.Empty<string>();
        return Ok(new
        {
            IsAuthenticated = User.Identity?.IsAuthenticated ?? false,
            Name = User.Identity?.Name,
            Roles = roles,
            Claims = User.Claims.Select(c => new { c.Type, c.Value }).ToArray()
        });
    }
}
