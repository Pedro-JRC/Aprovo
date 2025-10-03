using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aprovo.Models;

public class Request
{
    public int Id { get; set; }

    [Required]
    public string TechnicianId { get; set; } = default!;

    public string? SupervisorId { get; set; }
    public string? WarehouseUserId { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public RequestStatus Status { get; set; } = RequestStatus.PendingSupervisorApproval;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ApprovedAt { get; set; }
    public DateTimeOffset? SearchingAt { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }
    public DateTimeOffset? PickedUpAt { get; set; }
    public DateTimeOffset? CodesEnteredAt { get; set; }
    public DateTimeOffset? ExitReadyAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public ICollection<RequestItem> Items { get; set; } = new List<RequestItem>();
    public ICollection<RequestTicket> Tickets { get; set; } = new List<RequestTicket>();
}
