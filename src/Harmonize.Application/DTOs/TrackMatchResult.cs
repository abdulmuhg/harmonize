using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;

namespace Harmonize.Application.DTOs;

public record TrackMatchResult(
    Track SourceTrack,
    Track? MatchedTrack,
    MatchStrategy Strategy,
    double Score,
    bool IsMatch);
