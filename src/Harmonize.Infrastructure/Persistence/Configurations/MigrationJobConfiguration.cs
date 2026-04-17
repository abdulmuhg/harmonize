using Harmonize.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Harmonize.Infrastructure.Persistence.Configurations;

public class MigrationJobConfiguration : IEntityTypeConfiguration<MigrationJob>
{
    public void Configure(EntityTypeBuilder<MigrationJob> builder)
    {
        builder.HasKey(j => j.Id);
        builder.Property(j => j.UserId).HasMaxLength(500).IsRequired();
        builder.Property(j => j.SourceProvider).HasMaxLength(100).IsRequired();
        builder.Property(j => j.TargetProvider).HasMaxLength(100).IsRequired();
        builder.Property(j => j.SourcePlaylistId).HasMaxLength(500).IsRequired();
        builder.Property(j => j.TargetPlaylistId).HasMaxLength(500);
        builder.Property(j => j.Status).HasConversion<string>().HasMaxLength(50);
        builder.HasMany(j => j.AuditLog).WithOne().HasForeignKey(a => a.MigrationJobId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(j => j.UserId);
        builder.HasIndex(j => j.Status);
    }
}
