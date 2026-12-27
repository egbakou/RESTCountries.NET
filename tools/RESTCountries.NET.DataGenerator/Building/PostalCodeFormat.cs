using System.Text.RegularExpressions;

namespace RESTCountries.NET.DataGenerator.Building;

internal static class PostalCodeFormat
{
    private const string Digits = "0123456789";

    public static IEnumerable<string> FindRejectedFormats(string formats, string regex)
    {
        return formats
            .Split('|')
            .Where(format => Digits.Any(digit => Regex.IsMatch(CreateSample(format, digit), regex)) is false);
    }

    private static string CreateSample(string format, char digit)
    {
        return format
            .Replace('#', digit)
            .Replace('@', 'A');
    }
}
