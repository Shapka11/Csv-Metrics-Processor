using Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class MetricsDbContext : DbContext
{
    public MetricsDbContext(DbContextOptions<MetricsDbContext> options) : base(options) { }

    public DbSet<MeasurementEntity> Measurements { get; set; }

    public DbSet<StatisticsEntity> Statistics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StatisticsEntity>().ToTable("Results");
        modelBuilder.Entity<MeasurementEntity>().ToTable("Values");

        modelBuilder.Entity<MeasurementEntity>()
            .HasIndex(m => m.FileName);

        modelBuilder.Entity<StatisticsEntity>()
            .HasIndex(s => s.FileName);

        modelBuilder.Entity<MeasurementEntity>()
            .Property(m => m.Date)
            .HasColumnType("timestamp with time zone");
    }
}