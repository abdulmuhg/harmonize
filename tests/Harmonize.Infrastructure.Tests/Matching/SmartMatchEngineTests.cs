using FluentAssertions;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Infrastructure.Matching;
using NSubstitute;

namespace Harmonize.Infrastructure.Tests.Matching;

public class SmartMatchEngineTests
{
    private readonly IMusicProvider _provider = Substitute.For<IMusicProvider>();
    private readonly SmartMatchEngine _sut = new(new IsrcMatchStrategy(), new FuzzyMetadataMatchStrategy(new LevenshteinCalculator()));

    [Fact]
    public async Task FindMatchAsync_WithIsrc_UsesIsrcStrategyFirst()
    {
        var source = Track.Create("Bohemian Rhapsody", "Queen", 355000, "sp:1", "spotify", isrc: "GBBKS7400053");
        var isrcMatch = Track.Create("Bohemian Rhapsody", "Queen", 354000, "yt:1", "youtube", isrc: "GBBKS7400053");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(isrcMatch);

        var result = await _sut.FindMatchAsync(source, _provider, "token");

        result.Strategy.Should().Be(MatchStrategy.IsrcExact);
        result.IsMatch.Should().BeTrue();
    }

    [Fact]
    public async Task FindMatchAsync_IsrcFailsFuzzySucceeds_ReturnsFuzzyMatch()
    {
        var source = Track.Create("Hotel California", "Eagles", 391000, "sp:2", "spotify");
        var fuzzyMatch = Track.Create("Hotel California", "Eagles", 390000, "yt:2", "youtube");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(fuzzyMatch);

        var result = await _sut.FindMatchAsync(source, _provider, "token");

        result.Strategy.Should().Be(MatchStrategy.FuzzyMetadata);
        result.IsMatch.Should().BeTrue();
    }

    [Fact]
    public async Task FindMatchAsync_BothStrategiesFail_ReturnsNoMatch()
    {
        var source = Track.Create("Truly Obscure Track", "Unknown", 200000, "sp:3", "spotify");
        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Track?)null);

        var result = await _sut.FindMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeFalse();
        result.Strategy.Should().Be(MatchStrategy.NoMatch);
    }
}
