using FluentAssertions;
using Harmonize.Infrastructure.Matching;

namespace Harmonize.Infrastructure.Tests.Matching;

public class LevenshteinCalculatorTests
{
    private readonly LevenshteinCalculator _sut = new();

    [Fact]
    public void Similarity_IdenticalStrings_Returns1()
    {
        _sut.Similarity("Bohemian Rhapsody", "Bohemian Rhapsody").Should().Be(1.0);
    }

    [Fact]
    public void Similarity_CompletelyDifferentStrings_Returns0()
    {
        _sut.Similarity("abc", "xyz").Should().Be(0.0);
    }

    [Fact]
    public void Similarity_EmptyStrings_Returns1()
    {
        _sut.Similarity("", "").Should().Be(1.0);
    }

    [Fact]
    public void Similarity_OneEmptyString_Returns0()
    {
        _sut.Similarity("hello", "").Should().Be(0.0);
    }

    [Fact]
    public void Similarity_MinorTypo_ReturnsHighScore()
    {
        // Single character substitution — 1 edit out of 17 chars = 0.94 similarity
        var score = _sut.Similarity("Bohemian Rhapsody", "Bohemian Rhapzody");
        score.Should().BeGreaterThan(0.7);
    }

    [Fact]
    public void Similarity_IsCaseInsensitive()
    {
        _sut.Similarity("Queen", "queen").Should().Be(1.0);
    }
}
