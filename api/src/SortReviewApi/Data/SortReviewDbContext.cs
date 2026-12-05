using Microsoft.EntityFrameworkCore;
using SortReviewApi.Models;

namespace SortReviewApi.Data;

public class SortReviewDbContext(DbContextOptions<SortReviewDbContext> options) : DbContext(options)
{
    public DbSet<SortRecord> SortRecords => Set<SortRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SortRecord>(entity =>
        {
            // The CSV has no id column; (timestamp, image_id) is what makes a
            // fallback event unique, and is what import dedupes re-imports on.
            entity.HasIndex(r => new { r.Timestamp, r.ImageId }).IsUnique();

            // SQLite's EF Core provider can't translate ORDER BY on a
            // DateTimeOffset column server-side. Storing it as UTC ticks
            // (a plain long) sorts correctly and keeps ordering in SQL
            // instead of pulling every row into memory to sort client-side.
            entity.Property(r => r.Timestamp)
                .HasConversion(v => v.UtcTicks, v => new DateTimeOffset(v, TimeSpan.Zero));
            entity.Property(r => r.ReviewedAtUtc)
                .HasConversion(
                    v => v.HasValue ? v.Value.UtcTicks : (long?)null,
                    v => v.HasValue ? new DateTimeOffset(v.Value, TimeSpan.Zero) : null);

            entity.Property(r => r.ImageId).HasMaxLength(256);
            entity.Property(r => r.PredictedCategory).HasMaxLength(128);
            entity.Property(r => r.Bin).HasMaxLength(128);
            entity.Property(r => r.Source).HasMaxLength(64);
            entity.Property(r => r.CorrectedCategory).HasMaxLength(128);
            entity.Property(r => r.ReviewedBy).HasMaxLength(128);
        });
    }
}
