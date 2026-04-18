using FluentAssertions;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Infrastructure.Matching;
using NSubstitute;

namespace Harmonize.Infrastructure.Tests.Matching;

public class FuzzyMetadataMatchStrategyTests
{
    private readonly IMusicProvider _provider = Substitute.For<IMusicProvider>();
    private readonly FuzzyMetadataMatchStrategy _sut = new(new LevenshteinCalculator());

    [Fact]
    public async Task TryMatchAsync_ExactTitleAndArtist_ReturnsHighScore()
    {
        var source = Track.Create("Bohemian Rhapsody", "Queen", 355000, "sp:1", "spotify");
        var candidate = Track.Create("Bohemian Rhapsody", "Queen", 354000, "yt:1", "youtube");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(candidate);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeTrue();
        result.Strategy.Should().Be(MatchStrategy.FuzzyMetadata);
        result.Score.Should().BeGreaterThan(0.8);
    }

    [Fact]
    public async Task TryMatchAsync_DurationDiffMoreThan5Seconds_ReturnsNoMatch()
    {
        var source = Track.Create("Comfortably Numb", "Pink Floyd", 382000, "sp:2", "spotify");
        var candidate = Track.Create("Comfortably Numb", "Pink Floyd", 487000, "yt:2", "youtube");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(candidate);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeFalse();
    }

    [Fact]
    public async Task TryMatchAsync_DurationWithin5Seconds_DoesNotFilterOut()
    {
        var source = Track.Create("Song", "Artist", 240000, "sp:3", "spotify");
        var candidate = Track.Create("Song", "Artist", 244000, "yt:3", "youtube");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(candidate);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeTrue();
    }

    [Fact]
    public async Task TryMatchAsync_NoSearchResult_ReturnsNoMatch()
    {
        var source = Track.Create("Obscure Track", "Unknown Artist", 200000, "sp:4", "spotify");
        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Track?)null);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeFalse();
        result.Strategy.Should().Be(MatchStrategy.NoMatch);
    }

    [Fact]
    public async Task TryMatchAsync_LowFuzzyScore_ReturnsNoMatch()
    {
        // "Hello World" vs "Completely Different" — combined score well below 0.7
        var source = Track.Create("Hello World", "Artist A", 240000, "sp:5", "spotify");
        var candidate = Track.Create("Completely Different", "Artist A", 241000, "yt:5", "youtube");

        _provider.SearchTrackAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(candidate);

        var result = await _sut.TryMatchAsync(source, _provider, "token");

        result.IsMatch.Should().BeFalse();
        result.Strategy.Should().Be(MatchStrategy.NoMatch);
    }
}
