using Aprovo.Contracts.Dtos;

namespace Aprovo.Services.Server;

public interface IApprovalsService
{
    Task<Result<List<ApprovalsPendingRowDto>>> PendingAsync(CancellationToken ct);
    Task<Result> ApproveAsync(int id, string supervisorId, CancellationToken ct);
}
