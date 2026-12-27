using System.Collections.Generic;

using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Sources;
using RESTCountries.NET.Models;

namespace RESTCountries.NET.Tests.DataGenerator;

internal static class GeneratorTestData
{
    public static readonly CountryCode France = CountryCode.Parse("FR");
    public static readonly CountryCode Belgium = CountryCode.Parse("BE");

    public static Country CreateCountry(string cca2, string cca3)
    {
        return new Country
        {
            Name = new CountryName { Common = cca2, Official = cca2 },
            Cca2 = cca2,
            Cca3 = cca3,
            Region = "Europe",
            LatLng = [46, 2],
            Borders = [],
            Timezones = ["UTC+01:00"],
            Translations = new Dictionary<string, Translation>
            {
                ["fra"] = new Translation { Common = cca2, Official = cca2 },
            },
        };
    }

    public static SourceData CreateSources(params Country[] countries)
    {
        var franceCurated = new CuratedCountry
        {
            Fifa = "FRA",
            Car = new Car { Signs = ["F"], Side = "right" },
            Continents = ["Europe"],
            CapitalInfo = new CapitalInformation { Latlng = [48.87, 2.33] },
            PostalCode = new PostalCode { Format = "#####", Regex = "^(\\d{5})$" },
            Maps = new Maps { GoogleMaps = string.Empty, OpenStreetMaps = string.Empty },
            Translations = new Dictionary<string, Translation>
            {
                ["cym"] = new Translation { Common = "Ffrainc", Official = "Gweriniaeth Ffrainc" },
            },
            Timezones = ["UTC+01:00 (curated)"],
        };

        return new SourceData(
            Countries: countries,
            TimeZones: new Dictionary<CountryCode, string[]> { [France] = ["UTC+01:00"], [Belgium] = ["UTC+01:00"] },
            WeekStarts: new WeekStarts(new Dictionary<CountryCode, string> { [France] = "monday" }, Default: "sunday"),
            Curated: new Dictionary<CountryCode, CuratedCountry> { [France] = franceCurated });
    }
}
