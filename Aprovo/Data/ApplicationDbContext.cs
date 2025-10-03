using Aprovo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Aprovo.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole, string>(options)
{
    public DbSet<Request> Requests => Set<Request>();
    public DbSet<RequestItem> RequestItems => Set<RequestItem>();
    public DbSet<RequestTicket> RequestTickets => Set<RequestTicket>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<WebPushSubscription> WebPushSubscriptions => Set<WebPushSubscription>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Request>(cfg =>
        {
            cfg.HasMany(r => r.Items)
               .WithOne(i => i.Request!)
               .HasForeignKey(i => i.RequestId)
               .OnDelete(DeleteBehavior.Restrict);
            cfg.HasMany(r => r.Tickets)
               .WithOne(t => t.Request!)
               .HasForeignKey(t => t.RequestId)
               .OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<RequestTicket>(cfg =>
        {
            cfg.HasIndex(t => new { t.RequestId, t.TicketNumber }).IsUnique();
            cfg.Property(t => t.TicketNumber).HasMaxLength(32).IsRequired();
        });
        builder.Entity<RequestItem>(cfg =>
        {
            cfg.HasOne(i => i.Ticket)
               .WithMany(t => t.Items)
               .HasForeignKey(i => i.RequestTicketId)
               .OnDelete(DeleteBehavior.SetNull);
            cfg.HasOne(i => i.Equipment)
               .WithMany()
               .HasForeignKey(i => i.EquipmentId)
               .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
