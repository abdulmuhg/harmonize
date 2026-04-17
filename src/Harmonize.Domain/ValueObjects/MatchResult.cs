using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;

namespace Harmonize.Domain.ValueObjects;

public record MatchResult(
    Track? MatchedTrack,
    MatchStrategy Strategy,
    double Score,
    bool IsMatch);
