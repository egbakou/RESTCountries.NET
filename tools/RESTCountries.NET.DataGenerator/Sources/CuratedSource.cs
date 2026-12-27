using System.Collections.Frozen;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RESTCountries.NET.DataGenerator.Sources;

internal static class CuratedSource
{
    public static async Task<IReadOnlyDictionary<CountryCode, CuratedCountry>> LoadAsync(string path, CancellationToken cancellationToken)
    {
        await using var curatedStream = File.OpenRead(path);
        var curatedByCountry =
            await JsonSerializer.DeserializeAsync(curatedStream, GeneratorJsonContext.Strict.DictionaryCountryCodeCuratedCountry, cancellationToken)
            ?? throw new InvalidDataException($"'{path}' is empty.");

        return curatedByCountry.ToFrozenDictionary();
    }
}

internal sealed record CuratedCountry
{
    public required string Fifa { get; init; }

    public required Car Car { get; init; }

    public required string[] Continents { get; init; }

    public required CapitalInformation CapitalInfo { get; init; }

    public required PostalCode PostalCode { get; init; }

    public required Maps Maps { get; init; }

    public Dictionary<string, Translation> Translations { get; init; } = [];

    public string[]? Timezones { get; init; }

    public JsonObject? Corrections { get; init; }
}
