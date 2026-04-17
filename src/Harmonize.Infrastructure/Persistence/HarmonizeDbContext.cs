using Harmonize.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Harmonize.Infrastructure.Persistence;

public class HarmonizeDbContext(DbContextOptions<HarmonizeDbContext> options) : DbContext(options)
{
    public DbSet<MigrationJob> MigrationJobs => Set<MigrationJob>();
    public DbSet<MigrationAuditEntry> MigrationAuditEntries => Set<MigrationAuditEntry>();
    public DbSet<Playlist> Playlists => Set<Playlist>();
    public DbSet<Track> Tracks => Set<Track>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HarmonizeDbContext).Assembly);
    }
}
