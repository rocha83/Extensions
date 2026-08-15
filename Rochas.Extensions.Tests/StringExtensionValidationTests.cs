using FluentAssertions;
using Rochas.Extensions;

namespace Rochas.Extensions.Tests;

public class StringExtensionValidationTests
{
    // ------------------------------------------------------------------
    // IsCPFOrCNPJ
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IsCPFOrCNPJ_Empty_ReturnsFalse(string? input)
    {
        input.IsCPFOrCNPJ().Should().BeFalse();
    }

    [Fact]
    public void IsCPFOrCNPJ_ValidCpf_ReturnsTrue()
    {
        "529.982.247-25".IsCPFOrCNPJ().Should().BeTrue();
    }

    [Fact]
    public void IsCPFOrCNPJ_InvalidCpf_ReturnsFalse()
    {
        "111.111.111-11".IsCPFOrCNPJ().Should().BeFalse();
    }

    [Fact]
    public void IsCPFOrCNPJ_ValidCnpj_ReturnsTrue()
    {
        "11.222.333/0001-81".IsCPFOrCNPJ().Should().BeTrue();
    }

    [Fact]
    public void IsCPFOrCNPJ_InvalidCnpj_ReturnsFalse()
    {
        "00.000.000/0000-00".IsCPFOrCNPJ().Should().BeFalse();
    }

    [Fact]
    public void IsCPFOrCNPJ_UnformattedValidCpf_ReturnsTrue()
    {
        "52998224725".IsCPFOrCNPJ().Should().BeTrue();
    }

    [Fact]
    public void IsCPFOrCNPJ_TooShort_ReturnsFalse()
    {
        "12345".IsCPFOrCNPJ().Should().BeFalse();
    }

    // ------------------------------------------------------------------
    // Zip / UnZip
    // ------------------------------------------------------------------

    [Fact]
    public void Zip_ValidText_ReturnsNonEmptyBase64()
    {
        var result = "texto para compressão".Zip();

        result.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Zip_UnZip_RoundTripsToOriginal()
    {
        var original = "Rochas Extensions data compression test 1234567890";

        var zipped = original.Zip();
        var unzipped = zipped.UnZip();

        unzipped.Should().Be(original);
    }

    [Fact]
    public void Zip_EmptyString_RoundTripsToEmpty()
    {
        var zipped = string.Empty.Zip();
        var unzipped = zipped.UnZip();

        unzipped.Should().BeEmpty();
    }

    [Fact]
    public void Zip_AccentedText_UsesAsciiEncoding()
    {
        var original = "Ação";

        var unzipped = original.Zip().UnZip();

        unzipped.Should().Be("A??o");
    }
}
