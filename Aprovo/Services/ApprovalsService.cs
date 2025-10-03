using Aprovo.Data;
using Aprovo.Models;
using Aprovo.Contracts.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Services.Server;

public class ApprovalsService(ApplicationDbContext db) : IApprovalsService
{
    public async Task<Result<List<ApprovalsPendingRowDto>>> PendingAsync(CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.Status == RequestStatus.PendingSupervisorApproval)
            .OrderBy(r => r.CreatedAt)
            .Select(r => new ApprovalsPendingRowDto { Id = r.Id, CreatedAt = r.CreatedAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<ApprovalsPendingRowDto>>.Ok(list);
    }

    public async Task<Result> ApproveAsync(int id, string supervisorId, CancellationToken ct)
    {
        var req = await db.Requests.FindAsync([id], ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.PendingSupervisorApproval) return Result.Fail("Estado inválido");
        req.SupervisorId = supervisorId;
        req.ApprovedAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.Approved;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
