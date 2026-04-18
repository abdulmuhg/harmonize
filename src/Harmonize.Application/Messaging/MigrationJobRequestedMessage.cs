namespace Harmonize.Application.Messaging;

public record MigrationJobRequestedMessage(
    Guid JobId,
    string UserId,
    string SourceProvider,
    string TargetProvider,
    string SourcePlaylistId,
    string SourceAccessToken,
    string TargetAccessToken);
