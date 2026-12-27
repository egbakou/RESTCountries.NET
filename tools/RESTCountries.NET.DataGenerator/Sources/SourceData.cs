namespace RESTCountries.NET.DataGenerator.Sources;

internal sealed record SourceData(
    IReadOnlyList<Country> Countries,
    IReadOnlyDictionary<CountryCode, string[]> TimeZones,
    WeekStarts WeekStarts,
    IReadOnlyDictionary<CountryCode, CuratedCountry> Curated);
