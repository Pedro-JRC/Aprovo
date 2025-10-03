using System.ComponentModel.DataAnnotations;

namespace Aprovo.Models;

public class RequestItem
{
    public int Id { get; set; }

    public int RequestId { get; set; }
    public Request? Request { get; set; }

    public int? RequestTicketId { get; set; }
    public RequestTicket? Ticket { get; set; }

    public int? EquipmentId { get; set; }
    public Equipment? Equipment { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; } = 1;

    // Filled in after testing
    [MaxLength(100)]
    public string? InstitutionalCode { get; set; }

    [MaxLength(100)]
    public string? SerialNumber { get; set; }
}
