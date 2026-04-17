using Harmonize.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Harmonize.Infrastructure.Persistence.Configurations;

public class TrackConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Title).HasMaxLength(500).IsRequired();
        builder.Property(t => t.Artist).HasMaxLength(500).IsRequired();
        builder.Property(t => t.Album).HasMaxLength(500);
        builder.Property(t => t.Isrc).HasMaxLength(12);
        builder.Property(t => t.ProviderId).HasMaxLength(500).IsRequired();
        builder.Property(t => t.ProviderName).HasMaxLength(100).IsRequired();
        builder.HasIndex(t => t.Isrc);
    }
}
