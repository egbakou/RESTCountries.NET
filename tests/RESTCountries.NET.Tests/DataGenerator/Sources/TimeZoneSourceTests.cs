using NodaTime;

using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Sources;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Sources;

public class TimeZoneSourceTests
{
    [Theory]
    [InlineData(0, 0, "UTC")]
    [InlineData(5, 30, "UTC+05:30")]
    [InlineData(-3, 0, "UTC-03:00")]
    public void FormatOffset_Matches_Dataset_Format(int hours, int minutes, string expected)
    {
        var offset = Offset.FromHoursAndMinutes(hours, hours < 0 ? -minutes : minutes);

        TimeZoneSource.FormatOffset(offset).ShouldBe(expected);
    }

    [Fact]
    public void ByCountry_Uses_Standard_Offsets()
    {
        var duringDaylightSavingTime = Instant.FromUtc(2026, 7, 15, 12, 0);

        var timeZones = TimeZoneSource.ByCountry(duringDaylightSavingTime);

        timeZones[France].ShouldBe(["UTC+01:00"]);
        timeZones[CountryCode.Parse("IN")].ShouldBe(["UTC+05:30"]);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(7)]
    public void ByCountry_Uses_The_Winter_Offset_For_Ireland(int month)
    {
        var timeZones = TimeZoneSource.ByCountry(Instant.FromUtc(2026, month, 15, 12, 0));

        timeZones[CountryCode.Parse("IE")].ShouldBe(["UTC"]);
        timeZones[CountryCode.Parse("GB")].ShouldBe(["UTC"]);
    }
}
