using System.ComponentModel.DataAnnotations;

namespace Aprovo.Models;

public class WebPushSubscription
{
    public int Id { get; set; }
    [Required] public string UserId { get; set; } = string.Empty;
    [Required] public string Endpoint { get; set; } = string.Empty;
    [Required] public string P256dh { get; set; } = string.Empty;
    [Required] public string Auth { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
