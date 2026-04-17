using Harmonize.Domain.Entities;
using Harmonize.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Harmonize.Infrastructure.Persistence.Repositories;

public class MigrationJobRepository(HarmonizeDbContext db) : IMigrationJobRepository
{
    public async Task<MigrationJob?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await db.MigrationJobs.Include(j => j.AuditLog).FirstOrDefaultAsync(j => j.Id == id, ct);

    public async Task AddAsync(MigrationJob job, CancellationToken ct = default)
    {
        await db.MigrationJobs.AddAsync(job, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(MigrationJob job, CancellationToken ct = default)
    {
        db.MigrationJobs.Update(job);
        await db.SaveChangesAsync(ct);
    }
}
