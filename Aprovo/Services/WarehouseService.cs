using Aprovo.Data;
using Aprovo.Models;
using Aprovo.Contracts.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Services.Server;

public class WarehouseService(ApplicationDbContext db) : IWarehouseService
{
    public async Task<Result<List<WarehouseApprovedRowDto>>> ApprovedAsync(CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.Status == RequestStatus.Approved)
            .OrderBy(r => r.CreatedAt)
            .Select(r => new WarehouseApprovedRowDto { Id = r.Id, CreatedAt = r.CreatedAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<WarehouseApprovedRowDto>>.Ok(list);
    }

    public async Task<Result> SetSearchingAsync(int id, string warehouseUserId, CancellationToken ct)
    {
        var req = await db.Requests.FindAsync([id], ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.Approved) return Result.Fail("Estado inválido");
        req.WarehouseUserId = warehouseUserId;
        req.SearchingAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.Searching;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<List<WarehouseSearchingRowDto>>> SearchingAsync(CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.Status == RequestStatus.Searching)
            .OrderBy(r => r.SearchingAt)
            .Select(r => new WarehouseSearchingRowDto { Id = r.Id, SearchingAt = r.SearchingAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<WarehouseSearchingRowDto>>.Ok(list);
    }

    public async Task<Result> SetReadyAsync(int id, CancellationToken ct)
    {
        var req = await db.Requests.FindAsync([id], ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.Searching) return Result.Fail("Estado inválido");
        req.ReadyAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.Ready;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<List<WarehouseCodesEnteredRowDto>>> CodesEnteredAsync(CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.Status == RequestStatus.CodesEntered)
            .OrderBy(r => r.CodesEnteredAt)
            .Select(r => new WarehouseCodesEnteredRowDto { Id = r.Id, CodesEnteredAt = r.CodesEnteredAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<WarehouseCodesEnteredRowDto>>.Ok(list);
    }

    public async Task<Result> MarkExitReadyAsync(int id, CancellationToken ct)
    {
        var req = await db.Requests.FindAsync([id], ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.CodesEntered) return Result.Fail("Estado inválido");
        req.ExitReadyAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.ExitReady;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<List<WarehouseExitReadyRowDto>>> ExitReadyAsync(CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.Status == RequestStatus.ExitReady)
            .OrderBy(r => r.ExitReadyAt)
            .Select(r => new WarehouseExitReadyRowDto { Id = r.Id, ExitReadyAt = r.ExitReadyAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<WarehouseExitReadyRowDto>>.Ok(list);
    }

    public async Task<Result> MarkCompletedAsync(int id, CancellationToken ct)
    {
        var req = await db.Requests.FindAsync([id], ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.ExitReady) return Result.Fail("Estado inválido");
        req.CompletedAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.Completed;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
