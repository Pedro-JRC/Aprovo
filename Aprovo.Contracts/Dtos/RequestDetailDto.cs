namespace Aprovo.Contracts.Dtos;

public class RequestDetailDto
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<RequestDetailItemDto> Items { get; set; } = new();
}

public class RequestDetailItemDto
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string? InstitutionalCode { get; set; }
    public string? SerialNumber { get; set; }
}
