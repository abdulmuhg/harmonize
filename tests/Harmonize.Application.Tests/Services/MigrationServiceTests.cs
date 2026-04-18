using FluentAssertions;
using Harmonize.Application.DTOs;
using Harmonize.Application.Interfaces;
using Harmonize.Application.Services;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Domain.ValueObjects;
using Harmonize.Infrastructure.Providers;
using NSubstitute;

namespace Harmonize.Application.Tests.Services;

public class MigrationServiceTests
{
    private readonly IMusicProvider _sourceProvider = Substitute.For<IMusicProvider>();
    private readonly IMusicProvider _targetProvider = Substitute.For<IMusicProvider>();
    private readonly IMatchEngine _matchEngine = Substitute.For<IMatchEngine>();
    private readonly IMigrationJobRepository _repo = Substitute.For<IMigrationJobRepository>();
    private readonly ProviderFactory _factory;
    private readonly MigrationService _sut;

    public MigrationServiceTests()
    {
        _sourceProvider.ProviderName.Returns("spotify");
        _targetProvider.ProviderName.Returns("youtube");
        _factory = new ProviderFactory(new[] { _sourceProvider, _targetProvider });
        _sut = new MigrationService(_factory, _matchEngine, _repo);
    }

    [Fact]
    public async Task DryRunAsync_AllTracksMatched_ReturnsFullMatchReport()
    {
        var track1 = Track.Create("Song A", "Artist A", 200000, "sp:1", "spotify");
        var track2 = Track.Create("Song B", "Artist B", 180000, "sp:2", "spotify");
        var playlist = Playlist.Create("My Playlist", "sp:pl1", "spotify", "user1");
        playlist.AddTrack(track1);
        playlist.AddTrack(track2);

        _sourceProvider.GetPlaylistWithTracksAsync("src_token", "sp:pl1", Arg.Any<CancellationToken>())
            .Returns(playlist);

        var matchedTrack = Track.Create("Song A", "Artist A", 199000, "yt:1", "youtube");
        _matchEngine.FindMatchAsync(Arg.Any<Track>(), _targetProvider, "tgt_token", Arg.Any<CancellationToken>())
            .Returns(new MatchResult(matchedTrack, MatchStrategy.FuzzyMetadata, 0.95, true));

        var request = new DryRunRequest("user1", "spotify", "youtube", "sp:pl1", "src_token", "tgt_token");
        var report = await _sut.DryRunAsync(request);

        report.TotalTracks.Should().Be(2);
        report.MatchableCount.Should().Be(2);
        report.Results.Should().AllSatisfy(r => r.IsMatch.Should().BeTrue());
    }

    [Fact]
    public async Task DryRunAsync_SomeTracksUnmatched_ReportsPartialSuccess()
    {
        var track1 = Track.Create("Known Song", "Famous Artist", 200000, "sp:1", "spotify");
        var track2 = Track.Create("Obscure Track", "Unknown", 120000, "sp:2", "spotify");
        var playlist = Playlist.Create("Mix", "sp:pl2", "spotify", "user1");
        playlist.AddTrack(track1);
        playlist.AddTrack(track2);

        _sourceProvider.GetPlaylistWithTracksAsync("src_token", "sp:pl2", Arg.Any<CancellationToken>())
            .Returns(playlist);

        var matched = Track.Create("Known Song", "Famous Artist", 199000, "yt:1", "youtube");
        _matchEngine.FindMatchAsync(track1, _targetProvider, "tgt_token", Arg.Any<CancellationToken>())
            .Returns(new MatchResult(matched, MatchStrategy.FuzzyMetadata, 0.95, true));
        _matchEngine.FindMatchAsync(track2, _targetProvider, "tgt_token", Arg.Any<CancellationToken>())
            .Returns(new MatchResult(null, MatchStrategy.NoMatch, 0, false));

        var request = new DryRunRequest("user1", "spotify", "youtube", "sp:pl2", "src_token", "tgt_token");
        var report = await _sut.DryRunAsync(request);

        report.TotalTracks.Should().Be(2);
        report.MatchableCount.Should().Be(1);
    }

    [Fact]
    public async Task ExecuteAsync_CreatesJobAndPersistsIt()
    {
        var request = new ExecuteMigrationRequest("user1", "spotify", "youtube", "sp:pl1", "src_token", "tgt_token");

        var job = await _sut.ExecuteAsync(request);

        job.Status.Should().Be(MigrationStatus.Pending);
        job.UserId.Should().Be("user1");
        await _repo.Received(1).AddAsync(Arg.Is<MigrationJob>(j => j.UserId == "user1"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetStatusAsync_ExistingJob_ReturnsJob()
    {
        var jobId = Guid.NewGuid();
        var job = MigrationJob.Create("user1", "spotify", "youtube", "sp:pl1");
        _repo.GetByIdAsync(jobId, Arg.Any<CancellationToken>()).Returns(job);

        var result = await _sut.GetStatusAsync(jobId);

        result.Should().Be(job);
    }

    [Fact]
    public async Task GetStatusAsync_NonExistentJob_ReturnsNull()
    {
        _repo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((MigrationJob?)null);

        var result = await _sut.GetStatusAsync(Guid.NewGuid());

        result.Should().BeNull();
    }
}
