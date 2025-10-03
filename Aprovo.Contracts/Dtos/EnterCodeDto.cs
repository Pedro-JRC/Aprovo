using System.ComponentModel.DataAnnotations;

namespace Aprovo.Contracts.Dtos;

public class EnterCodeDto
{
    [Required] public int ItemId { get; set; }
    [MaxLength(100)] public string? InstitutionalCode { get; set; }
    [MaxLength(100)] public string? SerialNumber { get; set; }
}
