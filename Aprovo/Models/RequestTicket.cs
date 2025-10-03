using System.ComponentModel.DataAnnotations;

namespace Aprovo.Models;

public class RequestTicket
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public Request? Request { get; set; }

    [Required, MaxLength(32)]
    public string TicketNumber { get; set; } = string.Empty;

    public ICollection<RequestItem> Items { get; set; } = new List<RequestItem>();
}
