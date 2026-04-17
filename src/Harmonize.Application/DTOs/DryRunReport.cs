namespace Harmonize.Application.DTOs;

public record DryRunReport(
    string SourcePlaylistId,
    string SourcePlaylistName,
    string SourceProvider,
    string TargetProvider,
    int TotalTracks,
    int MatchableCount,
    IReadOnlyList<TrackMatchResult> Results);
