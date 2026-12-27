using RESTCountries.NET.DataGenerator.Building;

using Shouldly;

using Xunit;

namespace RESTCountries.NET.Tests.DataGenerator.Building;

public class GeoDistanceTests
{
    [Theory]
    [InlineData(48.87, 2.33, 48.87, 2.33, 0)]
    [InlineData(48.8566, 2.3522, 51.5074, -0.1278, 344)]
    [InlineData(-17.5, 179.5, -17.5, -179.5, 106)]
    public void InKilometers_Measures_The_Shortest_Path(double fromLatitude, double fromLongitude, double toLatitude, double toLongitude, double expected)
        => GeoDistance.InKilometers(fromLatitude, fromLongitude, toLatitude, toLongitude).ShouldBe(expected, 1);
}
