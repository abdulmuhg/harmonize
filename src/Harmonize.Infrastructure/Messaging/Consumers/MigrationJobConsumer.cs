using Harmonize.Domain.Entities;
using Harmonize.Domain.Interfaces;
using Harmonize.Infrastructure.Messaging.Messages;
using Harmonize.Infrastructure.Providers;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Harmonize.Infrastructure.Messaging.Consumers;

public class MigrationJobConsumer(
    IMigrationJobRepository jobRepository,
    ProviderFactory providerFactory,
    IMatchEngine matchEngine,
    ILogger<MigrationJobConsumer> logger) : IConsumer<MigrationJobRequestedMessage>
{
    public async Task Consume(ConsumeContext<MigrationJobRequestedMessage> context)
    {
        var msg = context.Message;
        var job = await jobRepository.GetByIdAsync(msg.JobId, context.CancellationToken);
        if (job is null)
        {
            logger.LogWarning("Migration job {JobId} not found", msg.JobId);
            return;
        }

        var sourceProvider = providerFactory.GetProvider(msg.SourceProvider);
        var targetProvider = providerFactory.GetProvider(msg.TargetProvider);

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
    }
}
