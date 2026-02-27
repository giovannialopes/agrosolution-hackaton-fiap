using AgroSolutions.SensorIngestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.SensorIngestion.Infrastructure.Persistence;

public class SensorDbContext : DbContext
{
    public DbSet<SensorReading> SensorReadings => Set<SensorReading>();

    public SensorDbContext(DbContextOptions<SensorDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SensorReading>(entity =>
        {
            entity.ToTable("sensor_readings");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PlotId).IsRequired();
            entity.Property(e => e.SoilMoisture).IsRequired();
            entity.Property(e => e.Temperature).IsRequired();
            entity.Property(e => e.Precipitation).IsRequired();
            entity.Property(e => e.ReadingTimestamp).IsRequired();

            entity.HasIndex(e => e.PlotId);
            entity.HasIndex(e => e.ReadingTimestamp);
            entity.HasIndex(e => new { e.PlotId, e.ReadingTimestamp });
        });
    }
}
