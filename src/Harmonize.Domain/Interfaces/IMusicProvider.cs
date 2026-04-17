using Harmonize.Domain.Entities;

namespace Harmonize.Domain.Interfaces;

public interface IMusicProvider
{
    string ProviderName { get; }
    Task<IReadOnlyList<Playlist>> GetPlaylistsAsync(string accessToken, CancellationToken ct = default);
    Task<Playlist> GetPlaylistWithTracksAsync(string accessToken, string playlistId, CancellationToken ct = default);
    Task<string> CreatePlaylistAsync(string accessToken, string name, CancellationToken ct = default);
    Task AddTrackToPlaylistAsync(string accessToken, string playlistId, string trackProviderId, CancellationToken ct = default);
    Task<Track?> SearchTrackAsync(string accessToken, string title, string artist, CancellationToken ct = default);
}
