using System.Collections.Frozen;
using System.Globalization;

using NodaTime;
using NodaTime.TimeZones;

namespace RESTCountries.NET.DataGenerator.Sources;

internal static class TimeZoneSource
{
    private static readonly TzdbDateTimeZoneSource Tzdb = TzdbDateTimeZoneSource.Default;
    private static readonly Duration OneYear = Duration.FromDays(366);

    public static string Version
        => Tzdb.TzdbVersion;

    public static IReadOnlyDictionary<CountryCode, string[]> ByCountry(Instant instant)
    {
        var zoneLocations = Tzdb.ZoneLocations
            ?? throw new InvalidDataException("The bundled tz database has no zone.tab locations.");

        return zoneLocations
            .GroupBy(location => CountryCode.Parse(location.CountryCode))
            .ToFrozenDictionary(
                countryLocations => countryLocations.Key,
                countryLocations => FormatStandardOffsets(countryLocations, instant));
    }

    public static string FormatOffset(Offset offset)
        => offset == Offset.Zero ? "UTC" : $"UTC{offset.ToString("+HH:mm", CultureInfo.InvariantCulture)}";

    private static string[] FormatStandardOffsets(IEnumerable<TzdbZoneLocation> locations, Instant instant)
    {
        return
        [
            .. locations
                .Select(location => StandardOffset(location.ZoneId, instant))
                .Distinct()
                .Order()
                .Select(FormatOffset),
        ];
    }

    private static Offset StandardOffset(string zoneId, Instant instant)
    {
        var zone = Tzdb.ForId(zoneId);
        var standardOffset = zone.GetZoneInterval(instant).StandardOffset;

        // The tz database models Irish winter time as negative daylight saving, so its standard offset is the summer one.
        return zone
            .GetZoneIntervals(instant, instant + OneYear)
            .Where(interval => interval.StandardOffset == standardOffset)
            .Min(interval => Offset.Min(standardOffset, interval.WallOffset));
    }
}
