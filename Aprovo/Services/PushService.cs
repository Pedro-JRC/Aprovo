using Aprovo.Data;
using Microsoft.EntityFrameworkCore;
using WebPush;

namespace Aprovo.Services;

public class PushService
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;

    public PushService(ApplicationDbContext db, IConfiguration config)
    {
        _db = db; _config = config;
    }

    public async Task SendToUserAsync(string userId, string title, string body, CancellationToken ct = default)
    {
        var pub = _config["Vapid:PublicKey"];
        var priv = _config["Vapid:PrivateKey"];
        var sub = _config["Vapid:Subject"] ?? "mailto:admin@example.com";
        if (string.IsNullOrWhiteSpace(pub) || string.IsNullOrWhiteSpace(priv)) return;

        var client = new WebPushClient();
        var vapid = new VapidDetails(sub, pub, priv);
        var payload = System.Text.Json.JsonSerializer.Serialize(new { title, body });
        var subs = await _db.WebPushSubscriptions.Where(s => s.UserId == userId).ToListAsync(ct);
        foreach (var s in subs)
        {
            try
            {
                var pushSub = new PushSubscription(s.Endpoint, s.P256dh, s.Auth);
                await client.SendNotificationAsync(pushSub, payload, vapid);
            }
            catch
            {
                // ignored; could mark invalid
            }
        }
    }
}
