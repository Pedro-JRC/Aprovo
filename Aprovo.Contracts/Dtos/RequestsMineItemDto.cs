namespace Aprovo.Contracts.Dtos;

public class RequestsMineItemDto
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public string? Notes { get; set; }
}
