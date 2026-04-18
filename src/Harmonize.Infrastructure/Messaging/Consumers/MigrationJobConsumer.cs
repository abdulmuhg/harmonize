using Harmonize.Application.Interfaces;
using Harmonize.Application.Messaging;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Harmonize.Infrastructure.Messaging.Consumers;

public class MigrationJobConsumer(
    IMigrationJobRepository jobRepository,
    IProviderFactory providerFactory,
    IMatchEngine matchEngine,
    ICacheService cacheService,
    ILogger<MigrationJobConsumer> logger) : IConsumer<MigrationJobRequestedMessage>
{
    private const string LockKeyPrefix = "migration:lock:";

    public async Task Consume(ConsumeContext<MigrationJobRequestedMessage> context)
    {
        var msg = context.Message;
        var job = await jobRepository.GetByIdAsync(msg.JobId, context.CancellationToken);
        if (job is null)
        {
            throw new InvalidOperationException($"Migration job {msg.JobId} not found");
        }

        if (job.Status == MigrationStatus.Failed || job.Status == MigrationStatus.Completed)
        {
            logger.LogWarning("Job {JobId} is already in terminal state {Status}, skipping", job.Id, job.Status);
            return;
        }

        var sourceProvider = providerFactory.GetProvider(msg.SourceProvider);
        var targetProvider = providerFactory.GetProvider(msg.TargetProvider);
        var lockKey = $"{LockKeyPrefix}{msg.UserId}";

        try
        {
            var playlist = await sourceProvider.GetPlaylistWithTracksAsync(msg.SourceAccessToken, msg.SourcePlaylistId, context.CancellationToken);
            job.Start(playlist.Tracks.Count);
            await jobRepository.UpdateAsync(job, context.CancellationToken);

            var targetPlaylistId = await targetProvider.CreatePlaylistAsync(msg.TargetAccessToken, playlist.Name, context.CancellationToken);

            foreach (var track in playlist.Tracks)
            {
                var matchResult = await matchEngine.FindMatchAsync(track, targetProvider, msg.TargetAccessToken, context.CancellationToken);

                if (matchResult.IsMatch && matchResult.MatchedTrack is not null)
                {
                    await targetProvider.AddTrackToPlaylistAsync(msg.TargetAccessToken, targetPlaylistId, matchResult.MatchedTrack.ProviderId, context.CancellationToken);
                    job.RecordSuccess(MigrationAuditEntry.ForSuccess(
                        job.Id, track.Title, track.Artist,
                        matchResult.MatchedTrack.ProviderId, matchResult.Strategy, matchResult.Score));
                }
                else
                {
                    job.RecordFailure(MigrationAuditEntry.ForFailure(
                        job.Id, track.Title, track.Artist, "No match found across ISRC and fuzzy strategies"));
                }

                await jobRepository.UpdateAsync(job, context.CancellationToken);
            }

            job.Complete(targetPlaylistId);
            await jobRepository.UpdateAsync(job, context.CancellationToken);
            logger.LogInformation("Migration job {JobId} completed. Matched: {Matched}/{Total}", job.Id, job.MatchedTracks, job.TotalTracks);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Migration job {JobId} failed", job.Id);
            job.Fail();
            await jobRepository.UpdateAsync(job, context.CancellationToken);
            throw;
        }
        finally
        {
            await cacheService.ReleaseLockAsync(lockKey, context.CancellationToken);
        }
    }
}
