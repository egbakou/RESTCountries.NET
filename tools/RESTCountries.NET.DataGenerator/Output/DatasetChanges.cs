using System.Text;
using System.Text.Json.Nodes;

using RESTCountries.NET.DataGenerator.Sources;

namespace RESTCountries.NET.DataGenerator.Output;

internal sealed record DatasetChanges(
    IReadOnlyList<CountryCode> Added,
    IReadOnlyList<CountryCode> Removed,
    IReadOnlyList<CountryChange> Changed)
{
    private const int LongestShownValue = 80;

    public bool IsEmpty
        => Added is [] && Removed is [] && Changed is [];

    public IReadOnlyList<CountryCode> CapitalChanges
    {
        get
        {
            return
            [
                .. Changed
                    .Where(change => change.Fields.Any(fieldChange => fieldChange.Name is "capital"))
                    .Select(change => change.Code),
            ];
        }
    }

    public static DatasetChanges Compare(string previousJson, string currentJson)
    {
        var previous = IndexByCode(previousJson);
        var current = IndexByCode(currentJson);

        return new(
            Added:
            [
                .. current.Keys
                    .Except(previous.Keys)
                    .Order(),
            ],
            Removed:
            [
                .. previous.Keys
                    .Except(current.Keys)
                    .Order(),
            ],
            Changed:
            [
                .. current.Keys
                    .Intersect(previous.Keys)
                    .Order()
                    .Select(code => new CountryChange(code, ChangedFields(previous[code], current[code])))
                    .Where(change => change.Fields is not []),
            ]);
    }

    public string ToMarkdown(string? since, string tzdbVersion)
    {
        var markdown = new StringBuilder()
            .AppendLine("## Country dataset update")
            .AppendLine()
            .AppendLine(since is null ? "Compared with data.json on disk." : $"Compared with data.json at `{since}`.")
            .AppendLine()
            .AppendLine("Sources:")
            .AppendLine()
            .AppendLine($"- [mledoze/countries]({MledozeSource.Url})")
            .AppendLine($"- IANA tz database {tzdbVersion}")
            .AppendLine($"- [Unicode CLDR week data]({CldrWeekSource.Url})")
            .AppendLine("- curated.json")
            .AppendLine();

        if (IsEmpty)
        {
            return markdown
                .AppendLine("No changes.")
                .ToString();
        }

        if (CapitalChanges is not [])
        {
            markdown
                .AppendLine($"**Review curated.json:** the capital changed for {string.Join(", ", CapitalChanges)}; check their `capitalInfo` coordinates.")
                .AppendLine();
        }

        if (Added is not [])
        {
            markdown
                .AppendLine($"**Added:** {string.Join(", ", Added)}")
                .AppendLine();
        }

        if (Removed is not [])
        {
            markdown
                .AppendLine($"**Removed:** {string.Join(", ", Removed)}")
                .AppendLine();
        }

        if (Changed is not [])
        {
            markdown
                .AppendLine($"**Changed ({Changed.Count}):**")
                .AppendLine();

            foreach (var (code, fields) in Changed)
            {
                markdown.AppendLine($"- **{code}:** {string.Join("; ", fields.Select(FormatChange))}");
            }
        }

        return markdown.ToString();
    }

    private static Dictionary<CountryCode, JsonObject> IndexByCode(string datasetJson)
    {
        var countries = JsonNode
            .Parse(datasetJson)
            ?.AsArray()
            ?? throw new InvalidDataException("data.json is not a JSON array.");

        return countries
            .OfType<JsonObject>()
            .ToDictionary(country => CountryCode.Parse(country["cca2"]?.GetValue<string>()));
    }

    private static string FormatChange(FieldChange change)
    {
        var (name, previous, current) = change;

        return previous.Length <= LongestShownValue && current.Length <= LongestShownValue
            ? $"{name} `{previous}` → `{current}`"
            : name;
    }

    private static FieldChange[] ChangedFields(JsonObject previous, JsonObject current)
    {
        return
        [
            .. previous
                .Select(property => property.Key)
                .Union(current.Select(property => property.Key))
                .Where(field => JsonNode.DeepEquals(previous[field], current[field]) is false)
                .Order(StringComparer.Ordinal)
                .Select(field => new FieldChange(field, FormatValue(previous[field]), FormatValue(current[field]))),
        ];
    }

    private static string FormatValue(JsonNode? value)
        => value?.ToJsonString(GeneratorJsonContext.Instance.Options) ?? "null";
}

internal sealed record CountryChange(CountryCode Code, IReadOnlyList<FieldChange> Fields);

internal sealed record FieldChange(string Name, string Previous, string Current);
