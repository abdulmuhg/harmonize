using Harmonize.Domain.Entities;
using Harmonize.Domain.ValueObjects;

namespace Harmonize.Domain.Interfaces;

public interface IMatchEngine
{
    Task<MatchResult> FindMatchAsync(
        Track sourceTrack,
        IMusicProvider targetProvider,
        string targetAccessToken,
        CancellationToken ct = default);
}
