using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Domain.ValueObjects;

namespace Harmonize.Infrastructure.Matching;

public class SmartMatchEngine(IsrcMatchStrategy isrcStrategy, FuzzyMetadataMatchStrategy fuzzyStrategy) : IMatchEngine
{
    public async Task<MatchResult> FindMatchAsync(
        Track sourceTrack,
        IMusicProvider targetProvider,
        string targetAccessToken,
        CancellationToken ct = default)
    {
        var isrcResult = await isrcStrategy.TryMatchAsync(sourceTrack, targetProvider, targetAccessToken, ct);
        if (isrcResult.IsMatch) return isrcResult;

        var fuzzyResult = await fuzzyStrategy.TryMatchAsync(sourceTrack, targetProvider, targetAccessToken, ct);
        if (fuzzyResult.IsMatch) return fuzzyResult;

        return new MatchResult(null, MatchStrategy.NoMatch, 0, false);
    }
}
