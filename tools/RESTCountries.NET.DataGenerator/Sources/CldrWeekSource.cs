using System.Collections.Frozen;
using System.Text.Json;

namespace RESTCountries.NET.DataGenerator.Sources;

internal sealed class CldrWeekSource(HttpClient httpClient)
{
    public const string Url = "https://raw.githubusercontent.com/unicode-org/cldr-json/main/cldr-json/cldr-core/supplemental/weekData.json";

    private const string WorldCode = "001";

    public async Task<WeekStarts> LoadAsync(CancellationToken cancellationToken)
    {
        var weekDataJson = await httpClient.GetStringAsync(Url, cancellationToken);

        return ParseWeekStarts(weekDataJson);
    }

    public static WeekStarts ParseWeekStarts(string weekDataJson)
    {
        var weekData = JsonSerializer.Deserialize(weekDataJson, GeneratorJsonContext.Instance.CldrWeekDocument);
        var firstDayByTerritory = weekData?.Supplemental?.WeekData?.FirstDay
            ?? throw new InvalidDataException("CLDR weekData.json has no supplemental.weekData.firstDay section.");

        var worldFirstDay = DayName(firstDayByTerritory.GetValueOrDefault(WorldCode)
            ?? throw new InvalidDataException("CLDR weekData.json has no world default first day."));

        Dictionary<CountryCode, string> firstDayByCountry = [];
        foreach (var (territory, firstDay) in firstDayByTerritory)
        {
            if (CountryCode.TryParse(territory, out var code))
            {
                firstDayByCountry[code] = DayName(firstDay);
            }
        }

        return new WeekStarts(firstDayByCountry.ToFrozenDictionary(), worldFirstDay);
    }

    private static string DayName(string day)
    {
        return day switch
        {
            "mon" => "monday",
            "tue" => "tuesday",
            "wed" => "wednesday",
            "thu" => "thursday",
            "fri" => "friday",
            "sat" => "saturday",
            "sun" => "sunday",
            _ => throw new InvalidDataException($"Unknown CLDR day '{day}'."),
        };
    }
}

internal sealed record WeekStarts(IReadOnlyDictionary<CountryCode, string> ByCountry, string Default)
{
    public string For(CountryCode code)
        => ByCountry.GetValueOrDefault(code, Default);
}

internal sealed record CldrWeekDocument(CldrSupplemental? Supplemental);

internal sealed record CldrSupplemental(CldrWeekData? WeekData);

internal sealed record CldrWeekData(Dictionary<string, string>? FirstDay);
