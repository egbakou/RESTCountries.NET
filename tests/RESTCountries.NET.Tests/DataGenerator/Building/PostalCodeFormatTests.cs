using RESTCountries.NET.DataGenerator.Building;

using Shouldly;

using Xunit;

namespace RESTCountries.NET.Tests.DataGenerator.Building;

public class PostalCodeFormatTests
{
    [Theory]
    [InlineData("#####", "^\\d{5}$")]
    [InlineData("LT-#####", "^(?:LT-?)?(\\d{5})$")]
    [InlineData("@@ ##|@@ @@", "^([A-Z]{2} ?(?:\\d{2}|[A-Z]{2}))$")]
    [InlineData("00###-####", "^00[679]\\d{2}(?:-\\d{4})?$")]
    public void FindRejectedFormats_Accepts_Formats_Matching_The_Regex(string formats, string regex)
        => PostalCodeFormat.FindRejectedFormats(formats, regex).ShouldBeEmpty();

    [Theory]
    [InlineData("LT-#####", "^(?:LT)*(\\d{5})$", "LT-#####")]
    [InlineData("#### ####|####", "^(\\d{4}(\\d{4})?)$", "#### ####")]
    public void FindRejectedFormats_Returns_Formats_The_Regex_Rejects(string formats, string regex, string rejectedFormat)
        => PostalCodeFormat.FindRejectedFormats(formats, regex).ShouldBe([rejectedFormat]);
}
