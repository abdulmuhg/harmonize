using System.Net.Http.Headers;
using System.Net.Http.Json;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Interfaces;

namespace Harmonize.Infrastructure.Providers.Spotify;

public class SpotifyMusicProvider(HttpClient httpClient) : IMusicProvider
{
    public string ProviderName => "spotify";

    public async Task<IReadOnlyList<Playlist>> GetPlaylistsAsync(string accessToken, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var playlists = new List<Playlist>();
        string? nextUrl = "https://api.spotify.com/v1/me/playlists?limit=50";

        while (nextUrl is not null)
        {
            var response = await httpClient.GetFromJsonAsync<SpotifyPlaylistsResponse>(nextUrl, ct)
                ?? throw new InvalidOperationException("Null response from Spotify playlists endpoint");

            playlists.AddRange(response.Items.Select(item =>
                Playlist.Create(item.Name, item.Id, ProviderName, item.Owner.Id)));

            nextUrl = response.Next;
        }

        return playlists;
    }

    public async Task<Playlist> GetPlaylistWithTracksAsync(string accessToken, string playlistId, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var playlistResponse = await httpClient.GetFromJsonAsync<SpotifyPlaylistItem>(
            $"https://api.spotify.com/v1/playlists/{playlistId}?fields=id,name,owner", ct)
            ?? throw new InvalidOperationException($"Playlist {playlistId} not found on Spotify");

        var playlist = Playlist.Create(playlistResponse.Name, playlistResponse.Id, ProviderName, playlistResponse.Owner.Id);

        string? nextUrl = $"https://api.spotify.com/v1/playlists/{playlistId}/tracks?limit=100";
        while (nextUrl is not null)
        {
            var tracksResponse = await httpClient.GetFromJsonAsync<SpotifyPlaylistTracksResponse>(nextUrl, ct)
                ?? throw new InvalidOperationException("Null tracks response");

            foreach (var item in tracksResponse.Items.Where(i => i.Track is not null))
            {
                var t = item.Track!;
                var track = Track.Create(
                    t.Name,
                    t.Artists.FirstOrDefault()?.Name ?? "Unknown Artist",
                    t.DurationMs,
                    t.Id,
                    ProviderName,
                    t.Album?.Name,
                    t.ExternalIds?.Isrc);
                playlist.AddTrack(track);
            }
            nextUrl = tracksResponse.Next;
        }

        return playlist;
    }

    public async Task<string> CreatePlaylistAsync(string accessToken, string name, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var meResponse = await httpClient.GetFromJsonAsync<SpotifyMeResponse>(
            "https://api.spotify.com/v1/me", ct);
        var userId = meResponse?.Id ?? throw new InvalidOperationException("Could not fetch Spotify user ID");

        var body = new { name, @public = false };
        var response = await httpClient.PostAsJsonAsync($"https://api.spotify.com/v1/users/{userId}/playlists", body, ct);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<SpotifyPlaylistItem>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Null response when creating Spotify playlist");
        return created.Id;
    }

    public async Task AddTrackToPlaylistAsync(string accessToken, string playlistId, string trackProviderId, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var body = new { uris = new[] { $"spotify:track:{trackProviderId}" } };
        var response = await httpClient.PostAsJsonAsync($"https://api.spotify.com/v1/playlists/{playlistId}/tracks", body, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<Track?> SearchTrackAsync(string accessToken, string title, string artist, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var query = Uri.EscapeDataString($"track:{title} artist:{artist}");
        var response = await httpClient.GetFromJsonAsync<SpotifySearchResponse>(
            $"https://api.spotify.com/v1/search?q={query}&type=track&limit=1", ct);

        var track = response?.Tracks?.Items.FirstOrDefault();
        if (track is null) return null;

        return Track.Create(
            track.Name,
            track.Artists.FirstOrDefault()?.Name ?? "Unknown Artist",
            track.DurationMs,
            track.Id,
            ProviderName,
            track.Album?.Name,
            track.ExternalIds?.Isrc);
    }

    private void SetAuthHeader(string accessToken)
        => httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
}

file record SpotifyMeResponse(
    [property: System.Text.Json.Serialization.JsonPropertyName("id")] string Id);
