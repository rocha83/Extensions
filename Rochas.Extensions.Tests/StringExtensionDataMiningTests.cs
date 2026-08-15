using FluentAssertions;
using Rochas.Extensions;

namespace Rochas.Extensions.Tests;

public class StringExtensionDataMiningTests
{
    // ------------------------------------------------------------------
    // FilterSpecialChars
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void FilterSpecialChars_NullOrEmpty_ReturnsEmpty(string? input)
    {
        var result = input.FilterSpecialChars();

        result.Should().BeEmpty();
    }

    [Fact]
    public void FilterSpecialChars_Accents_AreNormalized()
    {
        var result = "Ação é fácil".FilterSpecialChars();

        result.Should().Be("acao e facil");
    }

    [Fact]
    public void FilterSpecialChars_SpecialChars_AreReplacedBySpace()
    {
        var result = "Olá, Mundo!".FilterSpecialChars();

        result.Should().Be("ola  mundo ");
    }

    [Fact]
    public void FilterSpecialChars_LowercasesResult()
    {
        var result = "MASSA".FilterSpecialChars();

        result.Should().Be("massa");
    }

    // ------------------------------------------------------------------
    // RemoveTextConnectives
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void RemoveTextConnectives_NullOrEmpty_ReturnsEmpty(string? input)
    {
        var result = input.RemoveTextConnectives();

        result.Should().BeEmpty();
    }

    [Fact]
    public void RemoveTextConnectives_RemovesStopwords()
    {
        var result = "o homem foi a lua".RemoveTextConnectives();

        result.Should().Be("homem lua");
    }

    [Fact]
    public void RemoveTextConnectives_NoStopwords_KeepsWords()
    {
        var result = "apollo lunar landing".RemoveTextConnectives();

        result.Should().Be("apollo lunar landing");
    }

    // ------------------------------------------------------------------
    // HasNumber
    // ------------------------------------------------------------------

    [Fact]
    public void HasNumber_WithDigits_ReturnsTrue()
    {
        "abc123".HasNumber().Should().BeTrue();
    }

    [Fact]
    public void HasNumber_WithoutDigits_ReturnsFalse()
    {
        "abc".HasNumber().Should().BeFalse();
    }

    [Fact]
    public void HasNumber_EmptyString_ReturnsFalse()
    {
        string.Empty.HasNumber().Should().BeFalse();
    }

    // ------------------------------------------------------------------
    // GetCustomHashCode
    // ------------------------------------------------------------------

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void GetCustomHashCode_EmptyOrNull_ReturnsZero(string? input)
    {
        input.GetCustomHashCode().Should().Be(0u);
    }

    [Fact]
    public void GetCustomHashCode_SameValue_ReturnsSameHash()
    {
        var h1 = "rochas".GetCustomHashCode();
        var h2 = "rochas".GetCustomHashCode();

        h1.Should().Be(h2);
    }

    [Fact]
    public void GetCustomHashCode_DifferentValues_ReturnDifferentHashes()
    {
        var h1 = "rochas".GetCustomHashCode();
        var h2 = "rochasx".GetCustomHashCode();

        h1.Should().NotBe(h2);
    }

    [Fact]
    public void GetCustomHashCode_NonZero_ForRegularValue()
    {
        "rochas".GetCustomHashCode().Should().NotBe(0u);
    }
}
