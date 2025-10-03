using Aprovo.Data;
using Aprovo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PushController(ApplicationDbContext db, UserManager<ApplicationUser> users, IConfiguration config) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("public-key")]
    public IActionResult PublicKey()
    {
        var key = config["Vapid:PublicKey"] ?? string.Empty;
        return Ok(new { publicKey = key });
    }

    public record SubscribeDto(string Endpoint, string P256dh, string Auth);

    [HttpPost("subscribe")]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeDto dto, CancellationToken ct)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var exists = await db.WebPushSubscriptions.AnyAsync(s => s.UserId == user.Id && s.Endpoint == dto.Endpoint, ct);
        if (!exists)
        {
            db.WebPushSubscriptions.Add(new WebPushSubscription { UserId = user.Id, Endpoint = dto.Endpoint, P256dh = dto.P256dh, Auth = dto.Auth });
            await db.SaveChangesAsync(ct);
        }
        return NoContent();
    }

    [HttpPost("unsubscribe")]
    public async Task<IActionResult> Unsubscribe([FromBody] string endpoint, CancellationToken ct)
    {
        var user = await users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var subs = await db.WebPushSubscriptions.Where(s => s.UserId == user.Id && s.Endpoint == endpoint).ToListAsync(ct);
        if (subs.Count > 0)
        {
            db.WebPushSubscriptions.RemoveRange(subs);
            await db.SaveChangesAsync(ct);
        }
        return NoContent();
    }
}
