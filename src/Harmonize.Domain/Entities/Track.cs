namespace Harmonize.Domain.Entities;

public class Track
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Artist { get; private set; } = string.Empty;
    public string? Album { get; private set; }
    public int DurationMs { get; private set; }
    public string? Isrc { get; private set; }
    public string ProviderId { get; private set; } = string.Empty;
    public string ProviderName { get; private set; } = string.Empty;

    private Track() { }

    public static Track Create(
        string title,
        string artist,
        int durationMs,
        string providerId,
        string providerName,
        string? album = null,
        string? isrc = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(artist);
        ArgumentException.ThrowIfNullOrWhiteSpace(providerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(providerName);

        return new Track
        {
            Id = Guid.NewGuid(),
            Title = title,
            Artist = artist,
            DurationMs = durationMs,
            ProviderId = providerId,
            ProviderName = providerName,
            Album = album,
            Isrc = isrc
        };
    }
}
