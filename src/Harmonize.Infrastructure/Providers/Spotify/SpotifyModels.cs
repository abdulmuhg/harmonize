using System.Text.Json.Serialization;

namespace Harmonize.Infrastructure.Providers.Spotify;

public record SpotifyPlaylistsResponse(
    [property: JsonPropertyName("items")] List<SpotifyPlaylistItem> Items,
    [property: JsonPropertyName("next")] string? Next);

public record SpotifyPlaylistItem(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("owner")] SpotifyOwner Owner);

public record SpotifyOwner(
    [property: JsonPropertyName("id")] string Id);

public record SpotifyPlaylistTracksResponse(
    [property: JsonPropertyName("items")] List<SpotifyTrackItem> Items,
    [property: JsonPropertyName("next")] string? Next);

public record SpotifyTrackItem(
    [property: JsonPropertyName("track")] SpotifyTrack? Track);

public record SpotifyTrack(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("duration_ms")] int DurationMs,
    [property: JsonPropertyName("artists")] List<SpotifyArtist> Artists,
    [property: JsonPropertyName("album")] SpotifyAlbum? Album,
    [property: JsonPropertyName("external_ids")] SpotifyExternalIds? ExternalIds);

public record SpotifyArtist(
    [property: JsonPropertyName("name")] string Name);

public record SpotifyAlbum(
    [property: JsonPropertyName("name")] string Name);

public record SpotifyExternalIds(
    [property: JsonPropertyName("isrc")] string? Isrc);

public record SpotifySearchResponse(
    [property: JsonPropertyName("tracks")] SpotifySearchTracks? Tracks);

public record SpotifySearchTracks(
    [property: JsonPropertyName("items")] List<SpotifyTrack> Items);
