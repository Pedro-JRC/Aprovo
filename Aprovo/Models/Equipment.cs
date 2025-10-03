using System.ComponentModel.DataAnnotations;

namespace Aprovo.Models;

public class Equipment
{
    public int Id { get; set; }
    [Required, MaxLength(200)] public string Name { get; set; } = string.Empty;
    [MaxLength(500)] public string? Description { get; set; }
}
