using System.ComponentModel.DataAnnotations;

namespace Aprovo.Contracts.Dtos;

public class CreateRequestDto
{
    [Required]
    public List<CreateRequestItemDto> Items { get; set; } = new();
    public string? Notes { get; set; }
}

public class CreateRequestItemDto
{
    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}
