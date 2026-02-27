using AgroSolutions.Alert.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using AlertEntity = AgroSolutions.Alert.Domain.Entities.Alert;

namespace AgroSolutions.Alert.Infrastructure.Persistence;

public class AlertDbContext : DbContext
{
    public DbSet<AlertEntity> Alerts => Set<AlertEntity>();
    public DbSet<SensorSnapshot> SensorSnapshots => Set<SensorSnapshot>();

    public AlertDbContext(DbContextOptions<AlertDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AlertEntity>(entity =>
        {
            entity.ToTable("alerts");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PlotId).IsRequired();
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.Severity).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();

            entity.HasIndex(e => e.PlotId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.PlotId, e.Type, e.Status });
        });

        modelBuilder.Entity<SensorSnapshot>(entity =>
        {
            entity.ToTable("sensor_snapshots");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PlotId).IsRequired();
            entity.Property(e => e.SoilMoisture).IsRequired();
            entity.Property(e => e.Temperature).IsRequired();
            entity.Property(e => e.Precipitation).IsRequired();
            entity.Property(e => e.ReadingTimestamp).IsRequired();

            entity.HasIndex(e => e.PlotId);
            entity.HasIndex(e => new { e.PlotId, e.ReadingTimestamp });
        });
    }
}
