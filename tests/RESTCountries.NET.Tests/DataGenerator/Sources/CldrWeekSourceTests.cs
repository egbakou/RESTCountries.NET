using System.IO;

using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Sources;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Sources;

public class CldrWeekSourceTests
{
    [Fact]
    public void ParseWeekStarts_Maps_Territories_And_Keeps_The_World_Default()
    {
        const string weekDataJson = """
            { "supplemental": { "weekData": { "firstDay": {
                "001": "mon", "JP": "sun", "AE": "mon", "MV": "fri", "GB-alt-variant": "sun"
            } } } }
            """;

        var weekStarts = CldrWeekSource.ParseWeekStarts(weekDataJson);

        weekStarts.For(CountryCode.Parse("JP")).ShouldBe("sunday");
        weekStarts.For(CountryCode.Parse("MV")).ShouldBe("friday");
        weekStarts.For(France).ShouldBe("monday");
        weekStarts.ByCountry.Count.ShouldBe(3);
    }

    [Theory]
    [InlineData("""{ "supplemental": {} }""")]
    [InlineData("""{ "supplemental": { "weekData": { "firstDay": { "FR": "mon" } } } }""")]
    [InlineData("""{ "supplemental": { "weekData": { "firstDay": { "001": "monday" } } } }""")]
    public void ParseWeekStarts_Rejects_Unexpected_Documents(string weekDataJson)
    {
        Should.Throw<InvalidDataException>(() => CldrWeekSource.ParseWeekStarts(weekDataJson));
    }
}
