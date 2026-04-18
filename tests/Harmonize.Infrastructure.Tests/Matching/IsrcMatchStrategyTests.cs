using FluentAssertions;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Infrastructure.Matching;
using NSubstitute;

namespace Harmonize.Infrastructure.Tests.Matching;

public class IsrcMatchStrategyTests
{
    private readonly IMusicProvider _provider = Substitute.For<IMusicProvider>();
    private readonly IsrcMatchStrategy _sut = new();

    [Fact]
    public async Task TryMatchAsync_IsrcMatch_ReturnsSuccessWithScore1()
    {
        var source = Track.Create("Bohemian Rhapsody", "Queen", 355000, "spotify:1", "spotify", isrc: "GBBKS7400053");
        var matched = Track.Create("Bohemian Rhapsody", "Queen", 354000, "yt:abc", "youtube", isrc: "GBBKS7400053");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(matched);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeTrue();
        result.Strategy.Should().Be(MatchStrategy.IsrcExact);
        result.Score.Should().Be(1.0);
        result.MatchedTrack.Should().Be(matched);
    }

    [Fact]
    public async Task TryMatchAsync_NoIsrc_ReturnsNoMatchWithoutCallingApi()
    {
        var source = Track.Create("Some Song", "Artist", 200000, "spotify:2", "spotify");

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeFalse();
        result.Strategy.Should().Be(MatchStrategy.NoMatch);
        await _provider.DidNotReceive().SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task TryMatchAsync_IsrcNotFoundOnTarget_ReturnsNoMatch()
    {
        var source = Track.Create("Song", "Artist", 200000, "spotify:3", "spotify", isrc: "USVVV1234567");
        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Track?)null);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeFalse();
    }
}
