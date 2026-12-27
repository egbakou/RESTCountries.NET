using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

using RESTCountries.NET.DataGenerator.Sources;

namespace RESTCountries.NET.DataGenerator;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(List<Country>))]
[JsonSerializable(typeof(IReadOnlyList<Country>))]
[JsonSerializable(typeof(Dictionary<CountryCode, CuratedCountry>))]
[JsonSerializable(typeof(CldrWeekDocument))]
internal sealed partial class GeneratorJsonContext : JsonSerializerContext
{
    public static GeneratorJsonContext Instance { get; } = new(new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    });

    public static GeneratorJsonContext Strict { get; } = new(new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    });
}
