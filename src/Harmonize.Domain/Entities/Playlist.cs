namespace Harmonize.Domain.Entities;

public class Playlist
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string ProviderId { get; private set; } = string.Empty;
    public string ProviderName { get; private set; } = string.Empty;
    public string OwnerId { get; private set; } = string.Empty;
    private readonly List<Track> _tracks = new();
    public IReadOnlyList<Track> Tracks => _tracks.AsReadOnly();

    private Playlist() { }

    public static Playlist Create(string name, string providerId, string providerName, string ownerId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(providerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(providerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerId);

        return new Playlist
        {
            Id = Guid.NewGuid(),
            Name = name,
            ProviderId = providerId,
            ProviderName = providerName,
            OwnerId = ownerId
        };
    }

    public void AddTrack(Track track) => _tracks.Add(track);
}
