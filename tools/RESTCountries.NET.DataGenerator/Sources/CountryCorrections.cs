using System.Text.Json;
using System.Text.Json.Nodes;

namespace RESTCountries.NET.DataGenerator.Sources;

internal static class CountryCorrections
{
    public static void Apply(JsonObject countryJson, JsonObject corrections)
    {
        foreach (var (field, correction) in corrections)
        {
            if (countryJson.TryGetPropertyValue(field, out var upstream) is false)
            {
                throw new InvalidDataException($"curated.json corrects '{field}' of {countryJson["cca2"]}, but mledoze/countries has no such field.");
            }

            var corrected = Merge(upstream, correction);
            if (JsonNode.DeepEquals(upstream, corrected))
            {
                throw new InvalidDataException($"The correction of '{field}' for {countryJson["cca2"]} changes nothing: mledoze/countries is fixed. Remove it from curated.json.");
            }

            if (corrected is null)
            {
                countryJson.Remove(field);
            }
            else
            {
                countryJson[field] = corrected;
            }
        }

        RejectIgnoredCorrections(corrections, countryJson["cca2"]);
    }

    private static void RejectIgnoredCorrections(JsonObject corrections, JsonNode? countryCode)
    {
        var correctedFields = new JsonObject();
        foreach (var (field, correction) in corrections)
        {
            if (correction is not null)
            {
                correctedFields[field] = correction.DeepClone();
            }
        }

        if (correctedFields["name"] is JsonObject nameJson)
        {
            if (nameJson.ContainsKey("nativeName"))
            {
                throw new InvalidDataException($"The corrections of {countryCode} use 'nativeName', but mledoze/countries calls it 'native'.");
            }

            MledozeSource.RenameNativeName(nameJson);
        }

        try
        {
            _ = correctedFields.Deserialize(GeneratorJsonContext.Strict.Country);
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException($"The corrections of {countryCode} are invalid: {exception.Message}", exception);
        }
    }

    private static JsonNode? Merge(JsonNode? upstream, JsonNode? correction)
    {
        if (upstream is not JsonObject || correction is not JsonObject correctedMembers)
        {
            return correction?.DeepClone();
        }

        var merged = upstream.DeepClone().AsObject();
        foreach (var (name, value) in correctedMembers)
        {
            if (value is null)
            {
                merged.Remove(name);
            }
            else
            {
                merged[name] = Merge(merged[name], value);
            }
        }

        return merged;
    }
}
