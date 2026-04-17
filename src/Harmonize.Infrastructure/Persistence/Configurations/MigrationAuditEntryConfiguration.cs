using Harmonize.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Harmonize.Infrastructure.Persistence.Configurations;

public class MigrationAuditEntryConfiguration : IEntityTypeConfiguration<MigrationAuditEntry>
{
    public void Configure(EntityTypeBuilder<MigrationAuditEntry> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.SourceTrackTitle).HasMaxLength(500).IsRequired();
        builder.Property(a => a.SourceTrackArtist).HasMaxLength(500).IsRequired();
        builder.Property(a => a.MatchedTrackProviderId).HasMaxLength(500);
        builder.Property(a => a.Strategy).HasConversion<string>().HasMaxLength(50);
        builder.Property(a => a.FailureReason).HasMaxLength(1000);
    }
}
