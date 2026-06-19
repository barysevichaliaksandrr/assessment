using Assessment.DataProcessor.Models;
using Microsoft.EntityFrameworkCore;

namespace Assessment.DataProcessor.Data;

public sealed class MeterReadingDbContext(DbContextOptions<MeterReadingDbContext> options) : DbContext(options)
{
    public DbSet<MeterReadingEntity> MeterReadings => Set<MeterReadingEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MeterReadingEntity>(entity =>
        {
            entity.ToTable("meter_readings");
            entity.HasKey(reading => reading.Id);
            entity.Property(reading => reading.Type).HasMaxLength(64).IsRequired();
            entity.Property(reading => reading.Name).HasMaxLength(128).IsRequired();
            entity.Property(reading => reading.Payload).HasColumnType("jsonb").IsRequired();
            entity.Property(reading => reading.Source).HasMaxLength(64).IsRequired();
            entity.HasIndex(reading => reading.IngestedAt);
            entity.HasIndex(reading => new { reading.Type, reading.Name });
        });
    }
}
