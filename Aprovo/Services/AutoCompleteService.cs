using Aprovo.Data;
using Aprovo.Models;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Services;

public class AutoCompleteService : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(1);
    private readonly TimeSpan _delay = TimeSpan.FromHours(1);

    public AutoCompleteService(IServiceProvider sp)
    {
        _sp = sp;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var cutoff = DateTimeOffset.UtcNow - _delay;
                var candidates = await db.Requests
                    .Where(r => r.Status == RequestStatus.ExitReady && r.ExitReadyAt != null && r.ExitReadyAt <= cutoff)
                    .ToListAsync(stoppingToken);
                foreach (var r in candidates)
                {
                    r.Status = RequestStatus.Completed;
                    r.CompletedAt = DateTimeOffset.UtcNow;
                }
                if (candidates.Count > 0)
                {
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch
            {
                // swallow errors; could log
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}
