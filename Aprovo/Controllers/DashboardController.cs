using Aprovo.Contracts.Dtos;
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
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] string? technicianId, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Unauthorized();
        var roles = (await _userManager.GetRolesAsync(user)).ToList();
        var dto = new DashboardDto
        {
            Me = new DashboardDto.UserInfo { Id = user.Id, Name = user.UserName, Roles = roles }
        };

        var start = (from ?? DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-13)));
        var end = (to ?? DateOnly.FromDateTime(DateTime.UtcNow.Date));
        if (end < start) end = start;
        var startDt = new DateTimeOffset(start.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var endDtInclusive = new DateTimeOffset(end.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero).AddDays(1);

        // Technician summary
        var mineQ = _db.Requests.Where(r => r.TechnicianId == user.Id);
        dto.Technician = new DashboardDto.TechnicianSummary
        {
            MineCount = await mineQ.CountAsync(ct),
            MineReadyCount = await mineQ.Where(r => r.Status == RequestStatus.Ready).CountAsync(ct),
            MineInProgressCount = await mineQ.Where(r => r.Status == RequestStatus.Searching || r.Status == RequestStatus.PickedUpTesting || r.Status == RequestStatus.CodesEntered || r.Status == RequestStatus.ExitReady).CountAsync(ct)
        };

        // Determine base scope (and allow admin filters)
        var isPrivileged = roles.Any(r => r is "Supervisor" or "Almacen" or "Admin");
        var baseQ = isPrivileged ? _db.Requests.AsQueryable() : mineQ;
        if (isPrivileged && !string.IsNullOrWhiteSpace(technicianId))
        {
            baseQ = baseQ.Where(r => r.TechnicianId == technicianId);
        }

        // Apply date window for aggregates
        var windowQ = baseQ.Where(r => r.CreatedAt >= startDt && r.CreatedAt < endDtInclusive);

        // Approvals (supervisor/admin)
        if (roles.Contains("Supervisor") || roles.Contains("Admin"))
        {
            dto.Approvals = new DashboardDto.ApprovalsSummary
            {
                PendingCount = await baseQ.Where(r => r.Status == RequestStatus.PendingSupervisorApproval).CountAsync(ct)
            };
        }

        // Warehouse (almacen/admin)
        if (roles.Contains("Almacen") || roles.Contains("Admin"))
        {
            dto.Warehouse = new DashboardDto.WarehouseSummary
            {
                ApprovedCount = await baseQ.Where(r => r.Status == RequestStatus.Approved).CountAsync(ct),
                SearchingCount = await baseQ.Where(r => r.Status == RequestStatus.Searching).CountAsync(ct),
                ExitReadyCount = await baseQ.Where(r => r.Status == RequestStatus.ExitReady).CountAsync(ct)
            };
        }

        // Status counts (inside window)
        dto.StatusCounts = await windowQ
            .GroupBy(r => r.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status.ToString(), x => x.Count, ct);

        // Average times (in hours) using SQL DateDiff within scope (not constrained to window to keep meaningful sample)
        var avgApproval = await baseQ.Where(r => r.ApprovedAt != null)
            .Select(r => (double?)EF.Functions.DateDiffHour(r.CreatedAt, r.ApprovedAt!.Value))
            .AverageAsync(ct);
        var avgSearchingToReady = await baseQ.Where(r => r.ReadyAt != null && r.SearchingAt != null)
            .Select(r => (double?)EF.Functions.DateDiffHour(r.SearchingAt!.Value, r.ReadyAt!.Value))
            .AverageAsync(ct);
        var avgReadyToCompleted = await baseQ.Where(r => r.CompletedAt != null && r.ReadyAt != null)
            .Select(r => (double?)EF.Functions.DateDiffHour(r.ReadyAt!.Value, r.CompletedAt!.Value))
            .AverageAsync(ct);
        dto.AvgApprovalHours = avgApproval;
        dto.AvgSearchingToReadyHours = avgSearchingToReady;
        dto.AvgReadyToCompletedHours = avgReadyToCompleted;

        // Time series per day (Created and Completed) within window
        var raw = await baseQ
            .Where(r => (r.CreatedAt >= startDt && r.CreatedAt < endDtInclusive) || (r.CompletedAt != null && r.CompletedAt >= startDt && r.CompletedAt < endDtInclusive))
            .Select(r => new { r.CreatedAt, r.CompletedAt })
            .ToListAsync(ct);
        var days = Enumerable.Range(0, (end.ToDateTime(TimeOnly.MinValue) - start.ToDateTime(TimeOnly.MinValue)).Days + 1)
            .Select(d => start.AddDays(d)).ToList();
        var series = new List<DashboardDto.SeriesPoint>(days.Count);
        foreach (var d in days)
        {
            var dStart = new DateTimeOffset(d.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            var dEnd = dStart.AddDays(1);
            var created = raw.Count(x => x.CreatedAt >= dStart && x.CreatedAt < dEnd);
            var completed = raw.Count(x => x.CompletedAt != null && x.CompletedAt >= dStart && x.CompletedAt < dEnd);
            series.Add(new DashboardDto.SeriesPoint { Date = d, Created = created, Completed = completed });
        }
        dto.Series = series;

        // Recent requests (inside window)
        dto.RecentRequests = await windowQ
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .Select(r => new DashboardDto.RecentRequestItem
            {
                Id = r.Id,
                Status = r.Status.ToString(),
                CreatedAt = r.CreatedAt,
                Notes = r.Notes
            }).ToListAsync(ct);

        return Ok(dto);
    }
}
