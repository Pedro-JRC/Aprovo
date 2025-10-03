using Aprovo.Contracts.Dtos;
using Aprovo.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EquipmentController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string sort = "name", [FromQuery] string dir = "asc", [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var qry = db.Equipment.AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            qry = qry.Where(e => EF.Functions.Like(e.Name, $"%{term}%") || (e.Description != null && EF.Functions.Like(e.Description, $"%{term}%")));
        }
        var total = await qry.CountAsync(ct);
        var asc = string.Equals(dir, "asc", StringComparison.OrdinalIgnoreCase);
        qry = (sort?.ToLower()) switch
        {
            "name" => asc ? qry.OrderBy(e => e.Name) : qry.OrderByDescending(e => e.Name),
            _ => asc ? qry.OrderBy(e => e.Id) : qry.OrderByDescending(e => e.Id)
        };
        var items = await qry.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new EquipmentDto { Id = e.Id, Name = e.Name, Description = e.Description })
            .ToListAsync(ct);
        return Ok(new EquipmentPagedResult { Items = items, Total = total });
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken ct)
    {
        q = (q ?? string.Empty).Trim();
        if (q.Length < 2) return Ok(new List<EquipmentSearchResultDto>());
        var results = await db.Equipment
            .Where(e => EF.Functions.Like(e.Name, $"%{q}%"))
            .OrderBy(e => e.Name)
            .Take(20)
            .Select(e => new EquipmentSearchResultDto { Id = e.Id, Name = e.Name, Description = e.Description })
            .ToListAsync(ct);
        return Ok(results);
    }

    [Authorize(Policy = Aprovo.Authorization.Permissions.Equipment_Manage)]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EquipmentCreateDto dto, CancellationToken ct)
    {
        var name = (dto.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name)) return ValidationProblem("El nombre es obligatorio");
        if (await db.Equipment.AnyAsync(e => e.Name == name, ct)) return Conflict("Ya existe un equipo con ese nombre");
        var entity = new Aprovo.Models.Equipment { Name = name, Description = dto.Description?.Trim() };
        db.Equipment.Add(entity);
        await db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new EquipmentDto { Id = entity.Id, Name = entity.Name, Description = entity.Description });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
    {
        var e = await db.Equipment.FindAsync([id], ct);
        if (e is null) return NotFound();
        return Ok(new EquipmentDto { Id = e.Id, Name = e.Name, Description = e.Description });
    }

    [Authorize(Policy = Aprovo.Authorization.Permissions.Equipment_Manage)]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] EquipmentUpdateDto dto, CancellationToken ct)
    {
        var e = await db.Equipment.FindAsync([id], ct);
        if (e is null) return NotFound();
        var name = (dto.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name)) return ValidationProblem("El nombre es obligatorio");
        if (await db.Equipment.AnyAsync(x => x.Name == name && x.Id != id, ct)) return Conflict("Ya existe un equipo con ese nombre");
        e.Name = name;
        e.Description = dto.Description?.Trim();
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    [Authorize(Policy = Aprovo.Authorization.Permissions.Equipment_Manage)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var e = await db.Equipment.FindAsync([id], ct);
        if (e is null) return NotFound();
        var inUse = await db.RequestItems.AnyAsync(ri => ri.EquipmentId == id, ct);
        if (inUse) return Conflict("No se puede eliminar: el equipo está en uso");
        db.Equipment.Remove(e);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}
