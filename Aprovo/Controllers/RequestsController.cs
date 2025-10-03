using System.ComponentModel.DataAnnotations;
using Aprovo.Authorization;
using Aprovo.Models;
using Aprovo.Services.Server;
using Aprovo.Contracts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequestsController : ControllerBase
{
    private readonly IRequestsService _svc;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHubContext<Aprovo.Hubs.RequestsHub> _hub;

    public RequestsController(IRequestsService svc, UserManager<ApplicationUser> userManager, IHubContext<Aprovo.Hubs.RequestsHub> hub)
    {
        _svc = svc;
        _userManager = userManager;
        _hub = hub;
    }

    [Authorize(Policy = Permissions.Requests_Create)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequestV2Dto dto, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.CreateV2Async(user.Id, dto, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.User(user.Id).SendAsync("request-created", res.Value, cancellationToken: ct);
        var push = HttpContext.RequestServices.GetRequiredService<Aprovo.Services.PushService>();
        await push.SendToUserAsync(user.Id, "Solicitud creada", $"Solicitud #{res.Value} creada", ct);
        return CreatedAtAction(nameof(GetById), new { id = res.Value }, new { id = res.Value });
    }

    [Authorize(Policy = Permissions.Requests_View)]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.MineAsync(user.Id, ct);
        return Ok(res.Value);
    }

    [Authorize(Policy = Permissions.Requests_View)]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
    {
        var res = await _svc.GetByIdAsync(id, ct);
        if (!res.Succeeded) return NotFound();
        return Ok(res.Value);
    }

    public class EnterCodeBody
    {
        [Required] public List<EnterCodeDto> Items { get; set; } = new();
    }

    [Authorize(Policy = Permissions.Requests_PickupAndTest)]
    [HttpPost("{id:int}/mark-pickedup")]
    public async Task<IActionResult> MarkPickedUp([FromRoute] int id, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.MarkPickedUpAsync(id, user.Id, ct);
        if (!res.Succeeded) return Forbid();
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var push = HttpContext.RequestServices.GetRequiredService<Aprovo.Services.PushService>();
        await push.SendToUserAsync(user.Id, "Retiro marcado", $"Solicitud #{id} en pruebas", ct);
        return NoContent();
    }

    [Authorize(Policy = Permissions.Requests_EnterCodes)]
    [HttpPost("{id:int}/enter-codes")]
    public async Task<IActionResult> EnterCodes([FromRoute] int id, [FromBody] List<EnterCodeDto> items, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.EnterCodesAsync(id, user.Id, items, ct);
        if (!res.Succeeded) return ValidationProblem(res.Error);
        await _hub.Clients.All.SendAsync("request-updated", id, cancellationToken: ct);
        var push = HttpContext.RequestServices.GetRequiredService<Aprovo.Services.PushService>();
        await push.SendToUserAsync(user.Id, "Códigos ingresados", $"Solicitud #{id} actualizada", ct);
        return NoContent();
    }

    [Authorize(Policy = Permissions.Requests_PickupAndTest)]
    [HttpGet("ready-mine")]
    public async Task<IActionResult> ReadyMine(CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var res = await _svc.ReadyMineAsync(user.Id, ct);
        return Ok(res.Value);
    }

    [Authorize(Policy = Permissions.Requests_View)]
    [HttpGet("{id:int}/detail-ext")]
    public async Task<IActionResult> GetDetailExt([FromRoute] int id, [FromServices] Aprovo.Data.ApplicationDbContext db, CancellationToken ct)
    {
        var r = await db.Requests
            .Include(x => x.Tickets).ThenInclude(t => t.Items).ThenInclude(i => i.Equipment)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (r is null) return NotFound();
        return Ok(new
        {
            r.Id,
            Status = r.Status.ToString(),
            r.Notes,
            r.Description,
            r.CreatedAt,
            r.ApprovedAt,
            r.SearchingAt,
            r.ReadyAt,
            r.PickedUpAt,
            r.CodesEnteredAt,
            r.ExitReadyAt,
            r.CompletedAt,
            Tickets = r.Tickets
                .OrderBy(t => t.TicketNumber)
                .Select(t => new {
                    t.TicketNumber,
                    Items = t.Items
                        .OrderBy(i => i.Equipment != null ? i.Equipment.Name : i.Description)
                        .Select(i => new {
                            ItemId = i.Id,
                            EquipmentName = i.Equipment != null ? i.Equipment.Name : null,
                            i.Description,
                            i.Quantity,
                            i.InstitutionalCode,
                            i.SerialNumber
                        })
                })
        });
    }
}
