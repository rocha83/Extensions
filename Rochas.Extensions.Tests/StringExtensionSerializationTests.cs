using System.Text;
using FluentAssertions;
using Rochas.Extensions;

namespace Rochas.Extensions.Tests;

public class StringExtensionSerializationTests
{
    // ------------------------------------------------------------------
    // FromJson
    // ------------------------------------------------------------------

    [Fact]
    public void FromJson_ValidJsonObject_ReturnsObject()
    {
        var json = "{\"Name\":\"Teste\",\"Value\":42}";

        var result = json.FromJson();

        result.Should().NotBeNull();
    }

    [Fact]
    public void FromJson_Generic_DeserializesPayload()
    {
        var json = "{\"Name\":\"Teste\",\"Value\":42}";

        var result = json.FromJson<TestPayload>();

        result.Should().NotBeNull();
        result.Name.Should().Be("Teste");
        result.Value.Should().Be(42);
    }

    // ------------------------------------------------------------------
    // FromXML
    // ------------------------------------------------------------------

    [Fact]
    public void FromXML_ValidXml_RootElement_DeserializesPayload()
    {
        var xml = "<?xml version=\"1.0\"?><payload><Name>Teste</Name><Value>7</Value></payload>";

        var result = xml.FromXML<TestPayload>("payload");

        result.Should().NotBeNull();
        result.Name.Should().Be("Teste");
        result.Value.Should().Be(7);
    }

    // ------------------------------------------------------------------
    // FromBase64String / ToByteArray
    // ------------------------------------------------------------------

    [Fact]
    public void FromBase64String_ValidInput_ReturnsBytes()
    {
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("Hello"));

        var result = base64.FromBase64String();

        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
    }

    [Fact]
    public void FromBase64String_RoundTrip_MatchesOriginal()
    {
        var original = "Rochas Extensions 123!";
        var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(original));

        var decoded = base64.FromBase64String().ToNewString();

        decoded.Should().Be(original);
    }

    [Fact]
    public void ToByteArray_ValidText_ReturnsBytes()
    {
        var result = "Hello".ToByteArray();

        result.Should().NotBeNull();
        result.Should().HaveCount(5);
    }

    // ------------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------------

    public class TestPayload
    {
        public string Name { get; set; } = string.Empty;
        public int Value { get; set; }
    }
}
