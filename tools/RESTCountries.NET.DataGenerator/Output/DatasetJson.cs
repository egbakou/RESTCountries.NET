using System.Text.Json;

namespace RESTCountries.NET.DataGenerator.Output;

internal static class DatasetJson
{
    public static string Serialize(IReadOnlyList<Country> countries)
        => JsonSerializer.Serialize(countries, GeneratorJsonContext.Instance.IReadOnlyListCountry);
}