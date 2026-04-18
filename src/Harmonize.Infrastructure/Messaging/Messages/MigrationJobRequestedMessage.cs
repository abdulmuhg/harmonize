namespace Harmonize.Infrastructure.Messaging.Messages;

public record MigrationJobRequestedMessage(
    Guid JobId,
    string UserId,
    string SourceProvider,
    string TargetProvider,
    string SourcePlaylistId,
    string SourceAccessToken,
    string TargetAccessToken);
