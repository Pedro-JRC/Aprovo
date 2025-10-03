using Aprovo.Authorization;
using Aprovo.Models;
using Aprovo.Services.Server;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Aprovo.Data;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = Permissions.Requests_Approve)]
public class ApprovalsController : ControllerBase
{
    private readonly IApprovalsService _svc;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHubContext<Aprovo.Hubs.RequestsHub> _hub;
    private readonly ApplicationDbContext _db;
    private readonly Aprovo.Services.PushService _push;

    public ApprovalsController(IApprovalsService svc, UserManager<ApplicationUser> userManager, IHubContext<Aprovo.Hubs.RequestsHub> hub, ApplicationDbContext db, Aprovo.Services.PushService push)
    {
        _svc = svc;
        _userManager = userManager;
        _hub = hub;
        _db = db;
        _push = push;
    }

    [HttpGet("pending")]
    public async Task<IActionResult> Pending(CancellationToken ct)
    {
        var res = await _svc.PendingAsync(ct);
        return Ok(res.Value);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<IActionResult> Approve([FromRoute] int id, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.ApproveAsync(id, user.Id, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var req = await _db.Requests.FindAsync([id], ct);
        if (req is not null && !string.IsNullOrEmpty(req.TechnicianId))
            await _push.SendToUserAsync(req.TechnicianId, "Solicitud aprobada", $"Solicitud #{id} aprobada", ct);
        return NoContent();
    }
}
