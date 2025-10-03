namespace Aprovo.Contracts.Dtos;

public class CreateRequestV2Dto
{
    public string? Description { get; set; }
    public List<CreateRequestTicketDto> Tickets { get; set; } = new();
}

public class CreateRequestTicketDto
{
    public string TicketNumber { get; set; } = string.Empty;
    public List<CreateRequestTicketItemDto> Items { get; set; } = new();
}

public class CreateRequestTicketItemDto
{
    public int? EquipmentId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; } = 1;
}
