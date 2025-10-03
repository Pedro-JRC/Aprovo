namespace Aprovo.Client.Shared;

public class RequestDetailExt
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public DateTimeOffset? SearchingAt { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }
    public DateTimeOffset? PickedUpAt { get; set; }
    public DateTimeOffset? CodesEnteredAt { get; set; }
    public DateTimeOffset? ExitReadyAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public List<Ticket> Tickets { get; set; } = new();

    public class Ticket
    {
        public string TicketNumber { get; set; } = string.Empty;
        public List<TicketItem> Items { get; set; } = new();
    }
    public class TicketItem
    {
        public int ItemId { get; set; }
        public string? EquipmentName { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string? InstitutionalCode { get; set; }
        public string? SerialNumber { get; set; }
    }
}
