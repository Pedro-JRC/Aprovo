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
[Authorize]
public class WarehouseController : ControllerBase
{
    private readonly IWarehouseService _svc;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHubContext<Aprovo.Hubs.RequestsHub> _hub;
    private readonly ApplicationDbContext _db;
    private readonly Aprovo.Services.PushService _push;

    public WarehouseController(IWarehouseService svc, UserManager<ApplicationUser> userManager, IHubContext<Aprovo.Hubs.RequestsHub> hub, ApplicationDbContext db, Aprovo.Services.PushService push)
    {
        _svc = svc;
        _userManager = userManager;
        _hub = hub;
        _db = db;
        _push = push;
    }

    [Authorize(Policy = Permissions.Requests_SetSearching)]
    [HttpGet("approved")]
    public async Task<IActionResult> Approved(CancellationToken ct)
    {
        var res = await _svc.ApprovedAsync(ct);
        return Ok(res.Value);
    }

    [Authorize(Policy = Permissions.Requests_SetSearching)]
    [HttpPost("{id:int}/set-searching")]
    public async Task<IActionResult> SetSearching([FromRoute] int id, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.SetSearchingAsync(id, user.Id, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var req = await _db.Requests.FindAsync([id], ct);
        if (req is not null && !string.IsNullOrEmpty(req.TechnicianId))
            await _push.SendToUserAsync(req.TechnicianId, "Solicitud en búsqueda", $"Solicitud #{id} en búsqueda", ct);
        return NoContent();
    }

    [Authorize(Policy = Permissions.Requests_SetReady)]
    [HttpGet("searching")]
    public async Task<IActionResult> Searching(CancellationToken ct)
    {
        var res = await _svc.SearchingAsync(ct);
        return Ok(res.Value);
    }

    [Authorize(Policy = Permissions.Requests_SetReady)]
    [HttpPost("{id:int}/set-ready")]
    public async Task<IActionResult> SetReady([FromRoute] int id, CancellationToken ct)
    {
        var res = await _svc.SetReadyAsync(id, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var req = await _db.Requests.FindAsync([id], ct);
        if (req is not null && !string.IsNullOrEmpty(req.TechnicianId))
            await _push.SendToUserAsync(req.TechnicianId, "Equipos listos", $"Solicitud #{id} lista para retiro", ct);
        return NoContent();
    }

    [Authorize(Policy = Permissions.Requests_MarkExitReady)]
    [HttpGet("codes-entered")]
    public async Task<IActionResult> CodesEntered(CancellationToken ct)
    {
        var res = await _svc.CodesEnteredAsync(ct);
        return Ok(res.Value);
    }

    [Authorize(Policy = Permissions.Requests_MarkExitReady)]
    [HttpPost("{id:int}/mark-exit-ready")]
    public async Task<IActionResult> MarkExitReady([FromRoute] int id, CancellationToken ct)
    {
        var res = await _svc.MarkExitReadyAsync(id, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var req = await _db.Requests.FindAsync([id], ct);
        if (req is not null && !string.IsNullOrEmpty(req.TechnicianId))
            await _push.SendToUserAsync(req.TechnicianId, "Salida lista", $"Solicitud #{id} lista para salida", ct);
        return NoContent();
    }

    [Authorize(Policy = Permissions.Requests_MarkCompleted)]
    [HttpGet("exit-ready")]
    public async Task<IActionResult> ExitReady(CancellationToken ct)
    {
        var res = await _svc.ExitReadyAsync(ct);
        return Ok(res.Value);
    }

    [Authorize(Policy = Permissions.Requests_MarkCompleted)]
    [HttpPost("{id:int}/mark-completed")]
    public async Task<IActionResult> MarkCompleted([FromRoute] int id, CancellationToken ct)
    {
        var res = await _svc.MarkCompletedAsync(id, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var req = await _db.Requests.FindAsync([id], ct);
        if (req is not null && !string.IsNullOrEmpty(req.TechnicianId))
            await _push.SendToUserAsync(req.TechnicianId, "Solicitud completada", $"Solicitud #{id} completada", ct);
        return NoContent();
    }
}
