using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Domain.ValueObjects;

namespace Harmonize.Infrastructure.Matching;

public class FuzzyMetadataMatchStrategy(LevenshteinCalculator levenshtein)
{
    private const double MinScoreThreshold = 0.7;
    private const int DurationToleranceMs = 5000;

    public async Task<MatchResult> TryMatchAsync(
        Track source,
        IMusicProvider targetProvider,
        string targetAccessToken,
        CancellationToken ct = default)
    {
        var candidate = await targetProvider.SearchTrackAsync(targetAccessToken, source.Title, source.Artist, ct);

        if (candidate is null)
            return new MatchResult(null, MatchStrategy.NoMatch, 0, false);

        if (Math.Abs(source.DurationMs - candidate.DurationMs) > DurationToleranceMs)
            return new MatchResult(null, MatchStrategy.NoMatch, 0, false);

        double titleScore = levenshtein.Similarity(source.Title, candidate.Title);
        double artistScore = levenshtein.Similarity(source.Artist, candidate.Artist);
        double combinedScore = (titleScore * 0.6) + (artistScore * 0.4);

        if (combinedScore < MinScoreThreshold)
            return new MatchResult(null, MatchStrategy.NoMatch, combinedScore, false);

        return new MatchResult(candidate, MatchStrategy.FuzzyMetadata, combinedScore, true);
    }
}
