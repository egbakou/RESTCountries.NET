using System;
using System.IO;
using System.Text.Json.Nodes;

using RESTCountries.NET.DataGenerator.Sources;

using Shouldly;

using Xunit;

namespace RESTCountries.NET.Tests.DataGenerator.Sources;

public class CountryCorrectionsTests
{
    private const string Austria = """{"cca2":"AT","name":{"common":"Austria","native":{"bar":{"official":"Republik Österreich","common":"Österreich"}}},"area":-1,"languages":{"bar":"Austro-Bavarian German"},"translations":{"fra":{"common":"Autriche"},"tur":{"common":"avusturya"}}}""";

    [Theory]
    [InlineData("""{"area":83871}""", "area", "83871")]
    [InlineData("""{"languages":{"bar":null,"deu":"German"}}""", "languages", """{"deu":"German"}""")]
    [InlineData("""{"translations":{"tur":{"common":"Avusturya"}}}""", "translations", """{"fra":{"common":"Autriche"},"tur":{"common":"Avusturya"}}""")]
    public void Apply_Merges_Corrections_Into_The_Country(string corrections, string field, string expected)
    {
        var country = ParseObject(Austria);

        CountryCorrections.Apply(country, ParseObject(corrections));

        JsonNode.DeepEquals(country[field], JsonNode.Parse(expected)).ShouldBeTrue();
    }

    [Fact]
    public void Apply_Removes_Fields_Corrected_To_Null()
    {
        var country = ParseObject(Austria);

        CountryCorrections.Apply(country, ParseObject("""{"area":null}"""));

        country.ContainsKey("area").ShouldBeFalse();
    }

    [Fact]
    public void Apply_Rejects_Corrections_Upstream_No_Longer_Needs()
    {
        Should
            .Throw<InvalidDataException>(() => CountryCorrections.Apply(ParseObject(Austria), ParseObject("""{"area":-1}""")))
            .Message
            .ShouldContain("Remove it from curated.json");
    }

    [Theory]
    [InlineData("""{"translations":{"tur":{"comon":"Avusturya"}}}""", "comon")]
    [InlineData("""{"name":{"native":{"bar":{"offical":"Republik Österreich"}}}}""", "offical")]
    [InlineData("""{"name":{"nativeName":{"bar":{"official":"Republik Österreich"}}}}""", "nativeName")]
    public void Apply_Rejects_Nested_Fields_The_Generator_Would_Ignore(string corrections, string expected)
    {
        Should
            .Throw<InvalidDataException>(() => CountryCorrections.Apply(ParseObject(Austria), ParseObject(corrections)))
            .Message
            .ShouldContain(expected);
    }

    [Fact]
    public void Apply_Accepts_Native_Name_Corrections()
    {
        var country = ParseObject(Austria);

        CountryCorrections.Apply(country, ParseObject("""{"name":{"native":{"deu":{"official":"Republik Österreich","common":"Österreich"}}}}"""));

        country["name"]?["native"]?["deu"]?["common"]?.ToString().ShouldBe("Österreich");
    }

    [Fact]
    public void Apply_Rejects_Unknown_Fields()
    {
        Should
            .Throw<InvalidDataException>(() => CountryCorrections.Apply(ParseObject(Austria), ParseObject("""{"aera":1}""")))
            .Message
            .ShouldContain("'aera' of AT");
    }

    private static JsonObject ParseObject(string document)
        => JsonNode.Parse(document) as JsonObject ?? throw new InvalidOperationException();
}
