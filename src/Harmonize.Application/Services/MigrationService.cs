using Harmonize.Application.DTOs;
using Harmonize.Application.Interfaces;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Interfaces;

namespace Harmonize.Application.Services;

public class MigrationService(
    IProviderFactory providerFactory,
    IMatchEngine matchEngine,
    IMigrationJobRepository jobRepository) : IMigrationService
{
    public async Task<DryRunReport> DryRunAsync(DryRunRequest request, CancellationToken ct = default)
    {
        var sourceProvider = providerFactory.GetProvider(request.SourceProvider);
        var targetProvider = providerFactory.GetProvider(request.TargetProvider);

        var playlist = await sourceProvider.GetPlaylistWithTracksAsync(request.SourceAccessToken, request.SourcePlaylistId, ct);

        var results = new List<TrackMatchResult>();
        foreach (var track in playlist.Tracks)
        {
            var matchResult = await matchEngine.FindMatchAsync(track, targetProvider, request.TargetAccessToken, ct);
            results.Add(new TrackMatchResult(track, matchResult.MatchedTrack, matchResult.Strategy, matchResult.Score, matchResult.IsMatch));
        }

        return new DryRunReport(
            request.SourcePlaylistId,
            playlist.Name,
            request.SourceProvider,
            request.TargetProvider,
            results.Count,
            results.Count(r => r.IsMatch),
            results);
    }

    public async Task<MigrationJob> ExecuteAsync(ExecuteMigrationRequest request, CancellationToken ct = default)
    {
        var job = MigrationJob.Create(request.UserId, request.SourceProvider, request.TargetProvider, request.SourcePlaylistId);
        await jobRepository.AddAsync(job, ct);
        return job;
    }

    public Task<MigrationJob?> GetStatusAsync(Guid jobId, CancellationToken ct = default)
        => jobRepository.GetByIdAsync(jobId, ct);
}
