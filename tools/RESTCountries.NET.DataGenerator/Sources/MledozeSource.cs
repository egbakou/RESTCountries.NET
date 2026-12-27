using System.Text.Json;
using System.Text.Json.Nodes;

namespace RESTCountries.NET.DataGenerator.Sources;

internal sealed class MledozeSource(HttpClient httpClient)
{
    public const string Url = "https://raw.githubusercontent.com/mledoze/countries/master/countries.json";

    public async Task<List<Country>> LoadAsync(IReadOnlyDictionary<CountryCode, CuratedCountry> curated, CancellationToken cancellationToken)
    {
        await using var countriesStream = await httpClient.GetStreamAsync(Url, cancellationToken);
        var countriesJson = await JsonNode.ParseAsync(countriesStream, cancellationToken: cancellationToken)
            ?? throw new InvalidDataException("mledoze/countries returned an empty document.");

        return ParseCountries(countriesJson, curated);
    }

    public static List<Country> ParseCountries(JsonNode countriesJson, IReadOnlyDictionary<CountryCode, CuratedCountry> curated)
    {
        if (countriesJson is not JsonArray countries)
        {
            throw new InvalidDataException("mledoze/countries is not a JSON array.");
        }

        foreach (var country in countries)
        {
            if (country is not JsonObject countryJson)
            {
                throw new InvalidDataException("mledoze/countries contains an entry that is not a country.");
            }

            var code = CountryCode.Parse(countryJson["cca2"]?.ToString());
            if (curated.GetValueOrDefault(code)?.Corrections is { } corrections)
            {
                CountryCorrections.Apply(countryJson, corrections);
            }

            if (countryJson["name"] is not JsonObject nameJson)
            {
                throw new InvalidDataException($"mledoze/countries has no name for {code}.");
            }

            RenameNativeName(nameJson);
        }

        return countries.Deserialize(GeneratorJsonContext.Instance.ListCountry)
            ?? throw new InvalidDataException("mledoze/countries could not be read.");
    }

    public static void RenameNativeName(JsonObject nameJson)
    {
        if (nameJson.Remove("native", out var nativeNameJson))
        {
            nameJson["nativeName"] = nativeNameJson;
        }
    }
}
