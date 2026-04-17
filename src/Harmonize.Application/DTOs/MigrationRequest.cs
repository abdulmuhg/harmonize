namespace Harmonize.Application.DTOs;

public record DryRunRequest(
    string UserId,
    string SourceProvider,
    string TargetProvider,
    string SourcePlaylistId,
    string SourceAccessToken,
    string TargetAccessToken);

public record ExecuteMigrationRequest(
    string UserId,
    string SourceProvider,
    string TargetProvider,
    string SourcePlaylistId,
    string SourceAccessToken,
    string TargetAccessToken);
