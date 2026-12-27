using RESTCountries.NET.DataGenerator.Extensions;
using RESTCountries.NET.DataGenerator.Sources;

namespace RESTCountries.NET.DataGenerator.Building;

internal static class DatasetBuilder
{
    private const int RegionalIndicatorA = 0x1F1E6;

    public static IReadOnlyList<Country> Build(SourceData sources)
    {
        HashSet<CountryCode> unusedCuratedEntries = [.. sources.Curated.Keys];

        foreach (var country in sources.Countries)
        {
            Complete(country, sources);
            unusedCuratedEntries.Remove(country.Code);
        }

        if (unusedCuratedEntries.Count > 0)
        {
            throw new InvalidDataException(
                $"curated.json has entries for countries upstream no longer lists: {string.Join(", ", unusedCuratedEntries.Order())}. Remove them.");
        }

        return [.. sources.Countries.OrderBy(country => country.Code)];
    }

    public static string FlagEmoji(CountryCode code)
        => string.Concat(code.Value.Select(letter => char.ConvertFromUtf32(RegionalIndicatorA + letter - 'A')));

    private static void Complete(Country country, SourceData sources)
    {
        var code = country.Code;
        var lowerCode = code.Value.ToLowerInvariant();
        var curated = sources.Curated.GetValueOrDefault(code)
            ?? throw country.Problem("has no entry in curated.json");

        country.UnicodeFlag = FlagEmoji(code);
        country.Flag = new()
        {
            Png = $"https://flagcdn.com/w320/{lowerCode}.png",
            Svg = $"https://flagcdn.com/{lowerCode}.svg",
        };
        country.Timezones = sources.TimeZones.GetValueOrDefault(code)
            ?? curated.Timezones
            ?? throw country.Problem("has no tz database zone; add \"timezones\" to its curated.json entry");
        country.PostalCode = curated.PostalCode;
        country.Fifa = curated.Fifa;
        country.Car = curated.Car;
        country.Continents = curated.Continents;
        country.StartOfWeek = sources.WeekStarts.For(code);
        country.CapitalInformation = curated.CapitalInfo;
        country.Maps = curated.Maps;

        country.Translations ??= [];
        foreach (var (language, translation) in curated.Translations)
        {
            country.Translations.TryAdd(language, translation);
        }
    }
}
