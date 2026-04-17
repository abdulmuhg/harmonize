using Harmonize.Application.DTOs;
using Harmonize.Domain.Entities;

namespace Harmonize.Application.Interfaces;

public interface IMigrationService
{
    Task<DryRunReport> DryRunAsync(DryRunRequest request, CancellationToken ct = default);
    Task<MigrationJob> ExecuteAsync(ExecuteMigrationRequest request, CancellationToken ct = default);
    Task<MigrationJob?> GetStatusAsync(Guid jobId, CancellationToken ct = default);
}
