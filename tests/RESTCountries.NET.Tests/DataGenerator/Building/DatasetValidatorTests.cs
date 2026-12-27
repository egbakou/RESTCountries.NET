using RESTCountries.NET.DataGenerator.Building;
using RESTCountries.NET.Models;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Building;

public class DatasetValidatorTests
{
    [Fact]
    public void FindProblems_Reports_Concrete_Errors()
    {
        var france = CreateCountry("FR", "FRA");
        france.Borders = ["XXX"];
        france.Timezones = [];

        string[] problems = [.. DatasetValidator.FindProblems([france, CreateCountry("FR", "FRX")])];

        problems.ShouldContain(problem => problem.Contains("at least"));
        problems.ShouldContain("Duplicate cca2 'FR'.");
        problems.ShouldContain(problem => problem.Contains("border 'XXX'"));
        problems.ShouldContain(problem => problem.Contains("no time zones"));
        problems.ShouldContain(problem => problem.Contains("translations, got 1"));
    }

    [Fact]
    public void FindProblems_Reports_Missing_Country_Codes()
    {
        DatasetValidator
            .FindProblems([new Country(), new Country()])
            .ShouldContain(problem => problem.Contains("invalid cca2/cca3"), 2);
    }

    [Theory]
    [InlineData("currencies")]
    [InlineData("languages")]
    [InlineData("capital")]
    [InlineData("idd")]
    public void FindProblems_Reports_Fields_Missing_From_Most_Countries(string field)
    {
        DatasetValidator
            .FindProblems([CreateCountry("FR", "FRA")])
            .ShouldContain(problem => problem.StartsWith($"Expected {field} for at least"));
    }

    [Fact]
    public void FindProblems_Reports_Negative_Areas()
    {
        var france = CreateCountry("FR", "FRA");
        france.Area = -1;

        DatasetValidator.FindProblems([france]).ShouldContain("FR (FR): area must be positive.");
    }

    [Fact]
    public void FindProblems_Reports_Postal_Code_Formats_Their_Regex_Rejects()
    {
        var greece = CreateCountry("GR", "GRC");
        greece.PostalCode = new PostalCode { Format = "### ##", Regex = "^(\\d{5})$" };

        DatasetValidator
            .FindProblems([greece])
            .ShouldContain("GR (GR): postal code format '### ##' does not match its regex '^(\\d{5})$'.");
    }

    [Fact]
    public void FindProblems_Reports_Map_Links_Without_Https()
    {
        var finland = CreateCountry("FI", "FIN");
        finland.Maps = new Maps { GoogleMaps = "https://goo.gl/maps/finland", OpenStreetMaps = "openstreetmap.org/relation/54224" };

        DatasetValidator
            .FindProblems([finland])
            .ShouldContain("FI (FI): map link 'openstreetmap.org/relation/54224' must start with https://.");
    }

    [Fact]
    public void FindProblems_Reports_Map_Links_Used_More_Than_Once()
    {
        var hungary = CreateCountry("HU", "HUN");
        var indonesia = CreateCountry("ID", "IDN");
        hungary.Maps = new Maps { GoogleMaps = "https://goo.gl/maps/hungary", OpenStreetMaps = "https://www.openstreetmap.org/relation/21335" };
        indonesia.Maps = new Maps { GoogleMaps = "https://goo.gl/maps/indonesia", OpenStreetMaps = "https://www.openstreetmap.org/relation/21335" };

        DatasetValidator
            .FindProblems([hungary, indonesia])
            .ShouldContain("Map link 'https://www.openstreetmap.org/relation/21335' is used more than once.");
    }

    [Theory]
    [InlineData(32.38, -64.68, 1)]
    [InlineData(12.05, -61.75, 0)]
    public void FindProblems_Reports_Capitals_Far_From_Their_Country(double latitude, double longitude, int expectedCount)
    {
        var grenada = CreateCountry("GD", "GRD");
        grenada.LatLng = [12.12, -61.67];
        grenada.Area = 344;
        grenada.CapitalInformation = new CapitalInformation { Latlng = [latitude, longitude] };

        DatasetValidator
            .FindProblems([grenada])
            .ShouldContain(problem => problem.Contains("capital coordinates"), expectedCount);
    }

    [Theory]
    [InlineData("^(\\d{5})$", true)]
    [InlineData("^(\\d{5})$ ", false)]
    [InlineData("^\\d{5}", false)]
    [InlineData("96799", false)]
    [InlineData("^(\\d{5}$", false)]
    public void FindProblems_Requires_Valid_And_Anchored_Postal_Code_Regexes(string regex, bool isValid)
    {
        var france = CreateCountry("FR", "FRA");
        france.PostalCode = new PostalCode { Format = "#####", Regex = regex };

        DatasetValidator
            .FindProblems([france])
            .ShouldContain(problem => problem.Contains("postal code regex"), isValid ? 0 : 1);
    }
}
