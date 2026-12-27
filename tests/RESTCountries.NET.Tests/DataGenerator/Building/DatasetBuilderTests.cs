using System.Collections.Generic;
using System.IO;

using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Building;
using RESTCountries.NET.DataGenerator.Sources;
using RESTCountries.NET.Models;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Building;

public class DatasetBuilderTests
{
    [Theory]
    [InlineData("FR", "🇫🇷")]
    [InlineData("BQ", "🇧🇶")]
    public void FlagEmoji_Uses_Regional_Indicators(string code, string expected)
    {
        DatasetBuilder.FlagEmoji(CountryCode.Parse(code)).ShouldBe(expected);
    }

    [Fact]
    public void Build_Completes_Countries_From_Every_Source()
    {
        var sources = CreateSources(CreateCountry("FR", "FRA"));

        var france = DatasetBuilder.Build(sources).ShouldHaveSingleItem();

        france.UnicodeFlag.ShouldBe("🇫🇷");
        france.Flag.Svg.ShouldBe("https://flagcdn.com/fr.svg");
        france.Timezones.ShouldBe(["UTC+01:00"]);
        france.PostalCode.ShouldNotBeNull().Format.ShouldBe("#####");
        france.Fifa.ShouldBe("FRA");
        france.StartOfWeek.ShouldBe("monday");
        france.Translations.Keys.ShouldBe(["fra", "cym"], ignoreOrder: true);
    }

    [Fact]
    public void Build_Keeps_Upstream_Translations_Over_Curated_Data()
    {
        var france = CreateCountry("FR", "FRA");
        france.Translations["cym"] = new Translation { Common = "Upstream", Official = "Upstream" };

        DatasetBuilder
            .Build(CreateSources(france))
            .ShouldHaveSingleItem()
            .Translations["cym"]
            .Common
            .ShouldBe("Upstream");
    }

    [Fact]
    public void Build_Falls_Back_To_Curated_Data_For_Uncovered_Territories()
    {
        var sources = CreateSources(CreateCountry("FR", "FRA")) with
        {
            TimeZones = new Dictionary<CountryCode, string[]>(),
        };

        var france = DatasetBuilder.Build(sources).ShouldHaveSingleItem();

        france.Timezones.ShouldBe(["UTC+01:00 (curated)"]);
    }

    [Fact]
    public void Build_Requires_A_Curated_Entry_For_Every_Country()
    {
        var sources = CreateSources(CreateCountry("FR", "FRA"), CreateCountry("BE", "BEL"));

        Should.Throw<InvalidDataException>(() => DatasetBuilder.Build(sources)).Message.ShouldContain("BE");
    }

    [Fact]
    public void Build_Rejects_Curated_Entries_For_Unknown_Countries()
    {
        var sources = CreateSources(CreateCountry("FR", "FRA"));
        sources = sources with
        {
            Curated = new Dictionary<CountryCode, CuratedCountry>(sources.Curated) { [Belgium] = sources.Curated[France] },
        };

        Should.Throw<InvalidDataException>(() => DatasetBuilder.Build(sources)).Message.ShouldContain("BE");
    }
}
