using Harmonize.Domain.Enums;

namespace Harmonize.Domain.Entities;

public class MigrationAuditEntry
{
    public Guid Id { get; private set; }
    public Guid MigrationJobId { get; private set; }
    public string SourceTrackTitle { get; private set; } = string.Empty;
    public string SourceTrackArtist { get; private set; } = string.Empty;
    public string? MatchedTrackProviderId { get; private set; }
    public MatchStrategy Strategy { get; private set; }
    public double Score { get; private set; }
    public bool Success { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private MigrationAuditEntry() { }

    public static MigrationAuditEntry ForSuccess(
        Guid jobId, string sourceTitle, string sourceArtist,
        string matchedProviderId, MatchStrategy strategy, double score)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceTitle);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceArtist);
        ArgumentException.ThrowIfNullOrWhiteSpace(matchedProviderId);

        return new MigrationAuditEntry
        {
            Id = Guid.NewGuid(),
            MigrationJobId = jobId,
            SourceTrackTitle = sourceTitle,
            SourceTrackArtist = sourceArtist,
            MatchedTrackProviderId = matchedProviderId,
            Strategy = strategy,
            Score = score,
            Success = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static MigrationAuditEntry ForFailure(
        Guid jobId, string sourceTitle, string sourceArtist, string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceTitle);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceArtist);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        return new MigrationAuditEntry
        {
            Id = Guid.NewGuid(),
            MigrationJobId = jobId,
            SourceTrackTitle = sourceTitle,
            SourceTrackArtist = sourceArtist,
            Strategy = MatchStrategy.NoMatch,
            Score = 0,
            Success = false,
            FailureReason = reason,
            CreatedAt = DateTime.UtcNow
        };
    }
}
