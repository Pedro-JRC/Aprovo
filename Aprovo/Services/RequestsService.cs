using Aprovo.Data;
using Aprovo.Models;
using Aprovo.Contracts.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Services.Server;

public class RequestsService(ApplicationDbContext db) : IRequestsService
{
    public async Task<Result<int>> CreateAsync(string technicianId, CreateRequestDto dto, CancellationToken ct)
    {
        if (dto.Items.Count == 0) return Result<int>.Fail("Debe agregar al menos un equipo.");
        var req = new Request
        {
            TechnicianId = technicianId,
            Notes = dto.Notes,
            Status = RequestStatus.PendingSupervisorApproval,
            CreatedAt = DateTimeOffset.UtcNow,
            Items = dto.Items.Select(i => new RequestItem { Description = i.Description, Quantity = i.Quantity }).ToList()
        };
        db.Requests.Add(req);
        await db.SaveChangesAsync(ct);
        return Result<int>.Ok(req.Id);
    }

    public async Task<Result<List<RequestsMineItemDto>>> MineAsync(string technicianId, CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.TechnicianId == technicianId)
            .OrderByDescending(r => r.Id)
            .Select(r => new RequestsMineItemDto { Id = r.Id, Status = r.Status.ToString(), CreatedAt = r.CreatedAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<RequestsMineItemDto>>.Ok(list);
    }

    public async Task<Result<RequestDetailDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        var req = await db.Requests.Include(r => r.Items).FirstOrDefaultAsync(r => r.Id == id, ct);
        if (req is null) return Result<RequestDetailDto>.Fail("No encontrado");
        var dto = new RequestDetailDto
        {
            Id = req.Id,
            Status = req.Status.ToString(),
            Notes = req.Notes,
            Items = req.Items.Select(i => new RequestDetailItemDto
            {
                Id = i.Id,
                Description = i.Description,
                Quantity = i.Quantity,
                InstitutionalCode = i.InstitutionalCode,
                SerialNumber = i.SerialNumber
            }).ToList()
        };
        return Result<RequestDetailDto>.Ok(dto);
    }

    public async Task<Result> MarkPickedUpAsync(int id, string technicianId, CancellationToken ct)
    {
        var req = await db.Requests.FindAsync([id], ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.Ready) return Result.Fail("Estado inválido");
        if (req.TechnicianId != technicianId) return Result.Fail("No autorizado");
        req.PickedUpAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.PickedUpTesting;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result> EnterCodesAsync(int id, string technicianId, List<EnterCodeDto> items, CancellationToken ct)
    {
        var req = await db.Requests.Include(r => r.Items).FirstOrDefaultAsync(r => r.Id == id, ct);
        if (req is null) return Result.Fail("No encontrado");
        if (req.Status != RequestStatus.PickedUpTesting) return Result.Fail("Estado inválido");
        if (req.TechnicianId != technicianId) return Result.Fail("No autorizado");
        var dict = req.Items.ToDictionary(i => i.Id);
        foreach (var it in items)
        {
            if (dict.TryGetValue(it.ItemId, out var entity))
            {
                entity.InstitutionalCode = it.InstitutionalCode;
                entity.SerialNumber = it.SerialNumber;
            }
        }
        req.CodesEnteredAt = DateTimeOffset.UtcNow;
        req.Status = RequestStatus.CodesEntered;
        await db.SaveChangesAsync(ct);
        return Result.Ok();
    }

    public async Task<Result<List<ReadyMineRowDto>>> ReadyMineAsync(string technicianId, CancellationToken ct)
    {
        var list = await db.Requests.Where(r => r.TechnicianId == technicianId && r.Status == RequestStatus.Ready)
            .OrderBy(r => r.ReadyAt)
            .Select(r => new ReadyMineRowDto { Id = r.Id, ReadyAt = r.ReadyAt, Notes = r.Notes })
            .ToListAsync(ct);
        return Result<List<ReadyMineRowDto>>.Ok(list);
    }

    public async Task<Result<int>> CreateV2Async(string technicianId, CreateRequestV2Dto dto, CancellationToken ct)
    {
        if (dto.Tickets.Count == 0) return Result<int>.Fail("Debe agregar al menos un ticket.");
        var req = new Request
        {
            TechnicianId = technicianId,
            Description = dto.Description,
            Status = RequestStatus.PendingSupervisorApproval,
            CreatedAt = DateTimeOffset.UtcNow
        };
        foreach (var t in dto.Tickets)
        {
            var ticket = new RequestTicket { TicketNumber = t.TicketNumber };
            foreach (var it in t.Items)
            {
                var hasEquip = it.EquipmentId.HasValue;
                var desc = string.IsNullOrWhiteSpace(it.Description) ? null : it.Description?.Trim();
                if (!hasEquip && string.IsNullOrEmpty(desc))
                {
                    return Result<int>.Fail("Cada equipo debe tener Equipo seleccionado o Descripción.");
                }
                var item = new RequestItem
                {
                    Description = desc ?? "(sin descripción)",
                    Quantity = it.Quantity,
                    EquipmentId = it.EquipmentId,
                    Request = req // asegurar FK RequestId no nula
                };
                ticket.Items.Add(item);
            }
            req.Tickets.Add(ticket);
        }
        db.Requests.Add(req);
        await db.SaveChangesAsync(ct);
        return Result<int>.Ok(req.Id);
    }
}
