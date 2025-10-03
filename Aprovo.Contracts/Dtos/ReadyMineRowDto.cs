namespace Aprovo.Contracts.Dtos;

public class ReadyMineRowDto
{
    public int Id { get; set; }
    public DateTimeOffset? ReadyAt { get; set; }
    public string? Notes { get; set; }
}
