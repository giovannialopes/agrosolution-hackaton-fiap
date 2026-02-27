using AgroSolutions.Property.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroSolutions.Property.Infrastructure.Persistence;

public class PropertyDbContext : DbContext
{
    public DbSet<RuralProperty> Properties => Set<RuralProperty>();
    public DbSet<Plot> Plots => Set<Plot>();

    public PropertyDbContext(DbContextOptions<PropertyDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RuralProperty>(entity =>
        {
            entity.ToTable("rural_properties");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(500).IsRequired();
            entity.Property(e => e.TotalAreaHectares).IsRequired();
            entity.Property(e => e.OwnerId).IsRequired();

            entity.HasIndex(e => e.OwnerId);

            entity.HasMany(e => e.Plots)
                .WithOne()
                .HasForeignKey(p => p.PropertyId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(e => e.Plots).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Plot>(entity =>
        {
            entity.ToTable("plots");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name).HasMaxLength(150).IsRequired();
            entity.Property(e => e.CropType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.AreaHectares).IsRequired();

            entity.HasIndex(e => e.PropertyId);
        });
    }
}
