using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Nodes;

using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Sources;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Sources;

public class MledozeSourceTests
{
    private static readonly Dictionary<CountryCode, CuratedCountry> NoCuratedData = [];

    [Fact]
    public void ParseCountries_Maps_Native_Names_To_The_Library_Model()
    {
        var countriesJson = JsonNode.Parse("""
            [{
              "name": { "common": "France", "official": "French Republic",
                        "native": { "fra": { "common": "France", "official": "République française" } } },
              "cca2": "FR", "cca3": "FRA", "unRegionalGroup": "Western European and Others Group"
            }]
            """) ?? throw new InvalidOperationException();

        var country = MledozeSource.ParseCountries(countriesJson, NoCuratedData).ShouldHaveSingleItem();

        country.Cca3.ShouldBe("FRA");
        country.Name.NativeName.ShouldNotBeNull()["fra"].Official.ShouldBe("République française");
    }

    [Fact]
    public void ParseCountries_Applies_Corrections_With_Upstream_Field_Names()
    {
        var countriesJson = JsonNode.Parse("""
            [{
              "name": { "common": "France", "official": "French Republic",
                        "native": { "fra": { "common": "france", "official": "République française" } } },
              "cca2": "FR", "cca3": "FRA"
            }]
            """) ?? throw new InvalidOperationException();
        var corrections = JsonNode.Parse("""{ "name": { "native": { "fra": { "common": "France" } } } }""")?.AsObject();
        var curated = new Dictionary<CountryCode, CuratedCountry>
        {
            [France] = CreateSources().Curated[France] with { Corrections = corrections },
        };

        var country = MledozeSource.ParseCountries(countriesJson, curated).ShouldHaveSingleItem();

        var nativeName = country.Name.NativeName.ShouldNotBeNull()["fra"];
        nativeName.Common.ShouldBe("France");
        nativeName.Official.ShouldBe("République française");
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""[{"cca2":"FR"}]""")]
    [InlineData("""[{"cca2":"FR","name":"France"}]""")]
    public void ParseCountries_Rejects_Unexpected_Documents(string document)
    {
        var countriesJson = JsonNode.Parse(document) ?? throw new InvalidOperationException();

        Should.Throw<InvalidDataException>(() => MledozeSource.ParseCountries(countriesJson, NoCuratedData));
    }
}
