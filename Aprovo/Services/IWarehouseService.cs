using Aprovo.Contracts.Dtos;

namespace Aprovo.Services.Server;

public interface IWarehouseService
{
    Task<Result<List<WarehouseApprovedRowDto>>> ApprovedAsync(CancellationToken ct);
    Task<Result> SetSearchingAsync(int id, string warehouseUserId, CancellationToken ct);
    Task<Result<List<WarehouseSearchingRowDto>>> SearchingAsync(CancellationToken ct);
    Task<Result> SetReadyAsync(int id, CancellationToken ct);
    Task<Result<List<WarehouseCodesEnteredRowDto>>> CodesEnteredAsync(CancellationToken ct);
    Task<Result> MarkExitReadyAsync(int id, CancellationToken ct);
    Task<Result<List<WarehouseExitReadyRowDto>>> ExitReadyAsync(CancellationToken ct);
    Task<Result> MarkCompletedAsync(int id, CancellationToken ct);
}
