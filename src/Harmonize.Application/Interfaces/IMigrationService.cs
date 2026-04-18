using Harmonize.Application.DTOs;
using Harmonize.Domain.Entities;

namespace Harmonize.Application.Interfaces;

public interface IMigrationService
{
    Task<DryRunReport> DryRunAsync(DryRunRequest request, CancellationToken ct = default);
    Task<string> ExecuteMigrationAsync(ExecuteMigrationRequest request, CancellationToken ct = default);
    Task<MigrationJob?> GetJobStatusAsync(string jobId, CancellationToken ct = default);
}
