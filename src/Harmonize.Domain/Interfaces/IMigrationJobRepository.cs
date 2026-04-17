using Harmonize.Domain.Entities;

namespace Harmonize.Domain.Interfaces;

public interface IMigrationJobRepository
{
    Task<MigrationJob?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(MigrationJob job, CancellationToken ct = default);
    Task UpdateAsync(MigrationJob job, CancellationToken ct = default);
}
