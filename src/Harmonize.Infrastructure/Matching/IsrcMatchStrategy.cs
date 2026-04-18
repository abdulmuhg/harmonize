using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Domain.ValueObjects;

namespace Harmonize.Infrastructure.Matching;

public class IsrcMatchStrategy
{
    public async Task<MatchResult> TryMatchAsync(
        Track source,
        IMusicProvider targetProvider,
        string targetAccessToken,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(source.Isrc))
            return new MatchResult(null, MatchStrategy.NoMatch, 0, false);

        var match = await targetProvider.SearchTrackAsync(targetAccessToken, source.Isrc, source.Artist, ct);

        if (match is null)
            return new MatchResult(null, MatchStrategy.NoMatch, 0, false);

        return new MatchResult(match, MatchStrategy.IsrcExact, 1.0, true);
    }
}
