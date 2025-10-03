using Aprovo.Contracts.Dtos;

namespace Aprovo.Services.Server;

public interface IRequestsService
{
    Task<Result<int>> CreateAsync(string technicianId, CreateRequestDto dto, CancellationToken ct);
    Task<Result<int>> CreateV2Async(string technicianId, CreateRequestV2Dto dto, CancellationToken ct);
    Task<Result<List<RequestsMineItemDto>>> MineAsync(string technicianId, CancellationToken ct);
    Task<Result<RequestDetailDto>> GetByIdAsync(int id, CancellationToken ct);
    Task<Result> MarkPickedUpAsync(int id, string technicianId, CancellationToken ct);
    Task<Result> EnterCodesAsync(int id, string technicianId, List<EnterCodeDto> items, CancellationToken ct);
    Task<Result<List<ReadyMineRowDto>>> ReadyMineAsync(string technicianId, CancellationToken ct);
}
