using Harmonize.Application.DTOs;
using Harmonize.Application.Interfaces;
using Harmonize.Application.Messaging;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Interfaces;
using MassTransit;

namespace Harmonize.Application.Services;

public class MigrationService(
    IProviderFactory providerFactory,
    IMatchEngine matchEngine,
    IMigrationJobRepository jobRepository,
    IBus bus,
    ICacheService cacheService) : IMigrationService
{
    private const string LockKeyPrefix = "migration:lock:";
    private static readonly TimeSpan MigrationLockDuration = TimeSpan.FromMinutes(30);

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

    public async Task<string> ExecuteMigrationAsync(ExecuteMigrationRequest request, CancellationToken ct = default)
    {
        var lockKey = $"{LockKeyPrefix}{request.UserId}";
        bool acquired = await cacheService.AcquireLockAsync(lockKey, MigrationLockDuration, ct);
        if (!acquired)
            throw new InvalidOperationException("A migration is already in progress for this user");

        var job = MigrationJob.Create(request.UserId, request.SourceProvider, request.TargetProvider, request.SourcePlaylistId);
        await jobRepository.AddAsync(job, ct);
        try
        {
            await bus.Publish(new MigrationJobRequestedMessage(
                job.Id, request.UserId, request.SourceProvider, request.TargetProvider,
                request.SourcePlaylistId, request.SourceAccessToken, request.TargetAccessToken), ct);
        }
        catch
        {
            await cacheService.ReleaseLockAsync(lockKey, ct);
            throw;
        }
        return job.Id.ToString();
    }

    public Task<MigrationJob?> GetJobStatusAsync(string jobId, CancellationToken ct = default)
    {
        if (!Guid.TryParse(jobId, out var id))
            return Task.FromResult<MigrationJob?>(null);
        return jobRepository.GetByIdAsync(id, ct);
    }
}
