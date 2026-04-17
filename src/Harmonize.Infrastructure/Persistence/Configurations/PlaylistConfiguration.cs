using Harmonize.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Harmonize.Infrastructure.Persistence.Configurations;

public class PlaylistConfiguration : IEntityTypeConfiguration<Playlist>
{
    public void Configure(EntityTypeBuilder<Playlist> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(500).IsRequired();
        builder.Property(p => p.ProviderId).HasMaxLength(500).IsRequired();
        builder.Property(p => p.ProviderName).HasMaxLength(100).IsRequired();
        builder.Property(p => p.OwnerId).HasMaxLength(500).IsRequired();
        builder.HasMany(p => p.Tracks).WithOne().OnDelete(DeleteBehavior.Cascade);
    }
}
