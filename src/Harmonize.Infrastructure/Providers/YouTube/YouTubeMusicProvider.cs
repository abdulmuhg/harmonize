using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Xml;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Interfaces;

namespace Harmonize.Infrastructure.Providers.YouTube;

public class YouTubeMusicProvider(HttpClient httpClient) : IMusicProvider
{
    private const string BaseUrl = "https://www.googleapis.com/youtube/v3";
    public string ProviderName => "youtube";

    public async Task<IReadOnlyList<Playlist>> GetPlaylistsAsync(string accessToken, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var playlists = new List<Playlist>();
        string? pageToken = null;

        do
        {
            var url = $"{BaseUrl}/playlists?part=snippet&mine=true&maxResults=50{(pageToken is not null ? $"&pageToken={pageToken}" : "")}";
            var response = await httpClient.GetFromJsonAsync<YouTubePlaylistListResponse>(url, ct)
                ?? throw new InvalidOperationException("Null response from YouTube playlists endpoint");

            foreach (var item in response.Items)
                playlists.Add(Playlist.Create(item.Snippet.Title, item.Id, ProviderName, item.Snippet.ChannelId));

            pageToken = response.NextPageToken;
        } while (pageToken is not null);

        return playlists;
    }

    public async Task<Playlist> GetPlaylistWithTracksAsync(string accessToken, string playlistId, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var playlistUrl = $"{BaseUrl}/playlists?part=snippet&id={playlistId}";
        var playlistResponse = await httpClient.GetFromJsonAsync<YouTubePlaylistListResponse>(playlistUrl, ct)
            ?? throw new InvalidOperationException($"Playlist {playlistId} not found on YouTube");

        var playlistItem = playlistResponse.Items.FirstOrDefault()
            ?? throw new InvalidOperationException($"Playlist {playlistId} not found");

        var playlist = Playlist.Create(playlistItem.Snippet.Title, playlistItem.Id, ProviderName, playlistItem.Snippet.ChannelId);

        string? pageToken = null;
        do
        {
            var url = $"{BaseUrl}/playlistItems?part=snippet&playlistId={playlistId}&maxResults=50{(pageToken is not null ? $"&pageToken={pageToken}" : "")}";
            var itemsResponse = await httpClient.GetFromJsonAsync<YouTubePlaylistItemsResponse>(url, ct)
                ?? throw new InvalidOperationException("Null playlist items response");

            var videoIds = itemsResponse.Items.Select(i => i.Snippet.ResourceId.VideoId).ToList();
            var tracks = await GetTracksForVideosAsync(videoIds, ct);
            foreach (var track in tracks)
                playlist.AddTrack(track);

            pageToken = itemsResponse.NextPageToken;
        } while (pageToken is not null);

        return playlist;
    }

    public async Task<string> CreatePlaylistAsync(string accessToken, string name, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var body = new { snippet = new { title = name, description = "Created by Harmonize" }, status = new { privacyStatus = "private" } };
        var response = await httpClient.PostAsJsonAsync($"{BaseUrl}/playlists?part=snippet,status", body, ct);
        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<YouTubePlaylistItem>(cancellationToken: ct)
            ?? throw new InvalidOperationException("Null response when creating YouTube playlist");
        return created.Id;
    }

    public async Task AddTrackToPlaylistAsync(string accessToken, string playlistId, string trackProviderId, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var body = new
        {
            snippet = new
            {
                playlistId,
                resourceId = new { kind = "youtube#video", videoId = trackProviderId }
            }
        };
        var response = await httpClient.PostAsJsonAsync($"{BaseUrl}/playlistItems?part=snippet", body, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<Track?> SearchTrackAsync(string accessToken, string title, string artist, CancellationToken ct = default)
    {
        SetAuthHeader(accessToken);
        var query = Uri.EscapeDataString($"{title} {artist} official audio");
        var searchResponse = await httpClient.GetFromJsonAsync<YouTubeSearchResponse>(
            $"{BaseUrl}/search?part=id&type=video&q={query}&videoCategoryId=10&maxResults=1", ct);

        var videoId = searchResponse?.Items.FirstOrDefault()?.Id.VideoId;
        if (videoId is null) return null;

        var tracks = await GetTracksForVideosAsync([videoId], ct);
        return tracks.FirstOrDefault();
    }

    private async Task<List<Track>> GetTracksForVideosAsync(List<string> videoIds, CancellationToken ct)
    {
        if (videoIds.Count == 0) return [];

        var ids = string.Join(",", videoIds);
        var response = await httpClient.GetFromJsonAsync<YouTubeVideoListResponse>(
            $"{BaseUrl}/videos?part=snippet,contentDetails&id={ids}", ct);

        return response?.Items.Select(v =>
            Track.Create(
                v.Snippet.Title,
                v.Snippet.ChannelTitle,
                ParseIsoDuration(v.ContentDetails.Duration),
                v.Id,
                ProviderName)).ToList() ?? [];
    }

    private static int ParseIsoDuration(string isoDuration)
    {
        try { return (int)XmlConvert.ToTimeSpan(isoDuration).TotalMilliseconds; }
        catch { return 0; }
    }

    private void SetAuthHeader(string accessToken)
        => httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
}
