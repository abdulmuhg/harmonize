using FluentAssertions;
using Harmonize.Application.DTOs;
using Harmonize.Application.Interfaces;
using Harmonize.Application.Messaging;
using Harmonize.Application.Services;
using Harmonize.Domain.Entities;
using Harmonize.Domain.Enums;
using Harmonize.Domain.Interfaces;
using Harmonize.Domain.ValueObjects;
using MassTransit;
using NSubstitute;

namespace Harmonize.Application.Tests.Services;

public class MigrationServiceTests
{
    private readonly IMusicProvider _sourceProvider = Substitute.For<IMusicProvider>();
    private readonly IMusicProvider _targetProvider = Substitute.For<IMusicProvider>();
    private readonly IMatchEngine _matchEngine = Substitute.For<IMatchEngine>();
    private readonly IMigrationJobRepository _repo = Substitute.For<IMigrationJobRepository>();
    private readonly IBus _bus = Substitute.For<IBus>();
    private readonly ICacheService _cacheService = Substitute.For<ICacheService>();
    private readonly IProviderFactory _providerFactory = Substitute.For<IProviderFactory>();
    private readonly MigrationService _sut;

    public MigrationServiceTests()
    {
        _sourceProvider.ProviderName.Returns("spotify");
        _targetProvider.ProviderName.Returns("youtube");
        _sut = new MigrationService(_providerFactory, _matchEngine, _repo, _bus, _cacheService);
    }

    [Fact]
    public async Task DryRunAsync_AllTracksMatched_ReturnsFullMatchReport()
    {
        var track1 = Track.Create("Song A", "Artist A", 200000, "sp:1", "spotify");
        var track2 = Track.Create("Song B", "Artist B", 180000, "sp:2", "spotify");
        var playlist = Playlist.Create("My Playlist", "sp:pl1", "spotify", "user1");
        playlist.AddTrack(track1);
        playlist.AddTrack(track2);

        var request = new DryRunRequest("user1", "spotify", "youtube", "sp:pl1", "src_token", "tgt_token");
        _providerFactory.GetProvider(request.SourceProvider).Returns(_sourceProvider);
        _providerFactory.GetProvider(request.TargetProvider).Returns(_targetProvider);

        _sourceProvider.GetPlaylistWithTracksAsync("src_token", "sp:pl1", Arg.Any<CancellationToken>())
            .Returns(playlist);

        var matchedTrack = Track.Create("Song A", "Artist A", 199000, "yt:1", "youtube");
        _matchEngine.FindMatchAsync(Arg.Any<Track>(), _targetProvider, "tgt_token", Arg.Any<CancellationToken>())
            .Returns(new MatchResult(matchedTrack, MatchStrategy.FuzzyMetadata, 0.95, true));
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

        var request = new DryRunRequest("user1", "spotify", "youtube", "sp:pl2", "src_token", "tgt_token");
        _providerFactory.GetProvider(request.SourceProvider).Returns(_sourceProvider);
        _providerFactory.GetProvider(request.TargetProvider).Returns(_targetProvider);

        _sourceProvider.GetPlaylistWithTracksAsync("src_token", "sp:pl2", Arg.Any<CancellationToken>())
            .Returns(playlist);

        var matched = Track.Create("Known Song", "Famous Artist", 199000, "yt:1", "youtube");
        _matchEngine.FindMatchAsync(track1, _targetProvider, "tgt_token", Arg.Any<CancellationToken>())
            .Returns(new MatchResult(matched, MatchStrategy.FuzzyMetadata, 0.95, true));
        _matchEngine.FindMatchAsync(track2, _targetProvider, "tgt_token", Arg.Any<CancellationToken>())
            .Returns(new MatchResult(null, MatchStrategy.NoMatch, 0, false));
        var report = await _sut.DryRunAsync(request);

        report.TotalTracks.Should().Be(2);
        report.MatchableCount.Should().Be(1);
    }

    [Fact]
    public async Task ExecuteMigrationAsync_PublishesMessageAndReturnsJobId()
    {
        var request = new ExecuteMigrationRequest("user1", "spotify", "youtube", "sp:pl1", "src_token", "tgt_token");
        _cacheService.AcquireLockAsync(Arg.Any<string>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
            .Returns(true);

        var jobId = await _sut.ExecuteMigrationAsync(request);

        jobId.Should().NotBeNullOrEmpty();
        await _repo.Received(1).AddAsync(Arg.Is<MigrationJob>(j => j.UserId == "user1"), Arg.Any<CancellationToken>());
        await _bus.Received(1).Publish(Arg.Any<MigrationJobRequestedMessage>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteMigrationAsync_WhenLockNotAcquired_ThrowsInvalidOperation()
    {
        var request = new ExecuteMigrationRequest("user1", "spotify", "youtube", "sp:pl1", "src_token", "tgt_token");
        _cacheService.AcquireLockAsync(Arg.Any<string>(), Arg.Any<TimeSpan>(), Arg.Any<CancellationToken>())
            .Returns(false);

        var act = async () => await _sut.ExecuteMigrationAsync(request, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task GetJobStatusAsync_ExistingJob_ReturnsJob()
    {
        var jobId = Guid.NewGuid();
        var job = MigrationJob.Create("user1", "spotify", "youtube", "sp:pl1");
        _repo.GetByIdAsync(jobId, Arg.Any<CancellationToken>()).Returns(job);

        var result = await _sut.GetJobStatusAsync(jobId.ToString());

        result.Should().Be(job);
    }

    [Fact]
    public async Task GetJobStatusAsync_NonExistentJob_ReturnsNull()
    {
        _repo.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((MigrationJob?)null);

        var result = await _sut.GetJobStatusAsync(Guid.NewGuid().ToString());

        result.Should().BeNull();
    }
}
