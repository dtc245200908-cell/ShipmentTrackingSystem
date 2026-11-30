using Microsoft.EntityFrameworkCore;
using Tracking.Domain.Entities;

namespace Tracking.Infrastructure.Data;

public class TrackingDbContext : DbContext
{
    public TrackingDbContext(DbContextOptions<TrackingDbContext> options)
        : base(options)
    {
    }

    public DbSet<Shipment> Shipments => Set<Shipment>();

    public DbSet<ShipmentEvent> ShipmentEvents => Set<ShipmentEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("shipments");

            entity.HasKey(s => s.TrackingCode);

            entity.Property(s => s.TrackingCode)
                .HasMaxLength(14)
                .IsRequired();

            entity.Property(s => s.SenderName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(s => s.RecipientName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(s => s.Status)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(s => s.CurrentLocation)
                .HasMaxLength(200);

            entity.Property(s => s.CreatedAt)
                .IsRequired();

            entity.HasMany(s => s.Events)
                .WithOne(e => e.Shipment)
                .HasForeignKey(e => e.TrackingCode)
                .HasPrincipalKey(s => s.TrackingCode)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ShipmentEvent>(entity =>
        {
            entity.ToTable("shipment_events");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.TrackingCode)
                .HasMaxLength(14)
                .IsRequired();

            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(e => e.Location)
                .HasMaxLength(200);

            entity.Property(e => e.OccurredAt)
                .IsRequired();

            entity.HasIndex(e => new
            {
                e.TrackingCode,
                e.OccurredAt
            });
        });
    }
}
