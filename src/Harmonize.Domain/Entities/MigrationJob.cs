using Harmonize.Domain.Enums;

namespace Harmonize.Domain.Entities;

public class MigrationJob
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string SourceProvider { get; private set; } = string.Empty;
    public string TargetProvider { get; private set; } = string.Empty;
    public string SourcePlaylistId { get; private set; } = string.Empty;
    public string? TargetPlaylistId { get; private set; }
    public MigrationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public int TotalTracks { get; private set; }
    public int MatchedTracks { get; private set; }
    public int FailedTracks { get; private set; }
    private readonly List<MigrationAuditEntry> _auditLog = new();
    public IReadOnlyList<MigrationAuditEntry> AuditLog => _auditLog.AsReadOnly();

    private MigrationJob() { }

    public static MigrationJob Create(string userId, string sourceProvider, string targetProvider, string sourcePlaylistId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceProvider);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetProvider);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePlaylistId);

        return new MigrationJob
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SourceProvider = sourceProvider,
            TargetProvider = targetProvider,
            SourcePlaylistId = sourcePlaylistId,
            Status = MigrationStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Start(int totalTracks)
    {
        if (Status != MigrationStatus.Pending)
            throw new InvalidOperationException($"Cannot start a job with status {Status}. Job must be Pending.");

        Status = MigrationStatus.InProgress;
        TotalTracks = totalTracks;
    }

    public void RecordSuccess(MigrationAuditEntry entry)
    {
        _auditLog.Add(entry);
        MatchedTracks++;
    }

    public void RecordFailure(MigrationAuditEntry entry)
    {
        _auditLog.Add(entry);
        FailedTracks++;
    }

    public void Complete(string targetPlaylistId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(targetPlaylistId);

        TargetPlaylistId = targetPlaylistId;
        Status = MigrationStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail()
    {
        Status = MigrationStatus.Failed;
        CompletedAt = DateTime.UtcNow;
    }
}
