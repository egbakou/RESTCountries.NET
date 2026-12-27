using RESTCountries.NET.DataGenerator;

using Shouldly;

using Xunit;

namespace RESTCountries.NET.Tests.DataGenerator;

public class CountryCodeTests
{
    [Theory]
    [InlineData("FR", true)]
    [InlineData("fr", false)]
    [InlineData("FRA", false)]
    [InlineData("1W", false)]
    [InlineData(null, false)]
    public void TryParse_Accepts_Only_Upper_Case_Alpha2_Codes(string? value, bool expected)
    {
        CountryCode.TryParse(value, out _).ShouldBe(expected);
    }
}
