using System.Text.RegularExpressions;

using RESTCountries.NET.DataGenerator.Extensions;

namespace RESTCountries.NET.DataGenerator.Building;

internal static class DatasetValidator
{
    private const int MinimumCountryCount = 245;
    private const int MinimumTranslationCount = 25;
    private const int MaximumCapitalDistanceInKilometers = 1000;

    private static readonly FieldCoverage[] ExpectedCoverage =
    [
        new("currencies", 240, country => country.Currencies is { Count: > 0 }),
        new("languages", 240, country => country.Languages is { Count: > 0 }),
        new("capital", 240, country => country.Capital is [_, ..]),
        new("idd", 240, country => string.IsNullOrEmpty(country.Idd?.Root) is false),
        new("tld", 240, country => country.Tld is [_, ..]),
        new("area", 240, country => country.Area is not null),
        new("demonyms", 240, country => string.IsNullOrEmpty(country.Demonyms?.English?.M) is false),
        new("borders", 150, country => country.Borders is [_, ..]),
    ];

    public static void Validate(IReadOnlyList<Country> countries)
    {
        string[] problems = [.. FindProblems(countries)];

        if (problems is not [])
        {
            var separator = $"{Environment.NewLine}- ";
            throw new InvalidDataException($"Generated dataset is invalid:{separator}{string.Join(separator, problems)}");
        }
    }

    public static IEnumerable<string> FindProblems(IReadOnlyList<Country> countries)
    {
        if (countries.Count < MinimumCountryCount)
        {
            yield return $"Expected at least {MinimumCountryCount} countries, got {countries.Count}.";
        }

        foreach (var code in Duplicates(countries.Select(country => country.Cca2)))
        {
            yield return $"Duplicate cca2 '{code}'.";
        }

        foreach (var code in Duplicates(countries.Select(country => country.Cca3)))
        {
            yield return $"Duplicate cca3 '{code}'.";
        }

        foreach (var link in Duplicates(countries.SelectMany(MapLinks)))
        {
            yield return $"Map link '{link}' is used more than once.";
        }

        foreach (var (field, minimum, hasValue) in ExpectedCoverage)
        {
            var count = countries.Count(hasValue);
            if (count < minimum)
            {
                yield return $"Expected {field} for at least {minimum} countries, got {count}.";
            }
        }

        HashSet<string> alpha3Codes = [.. countries.Select(country => country.Cca3)];

        foreach (var country in countries)
        {
            if (CountryCode.TryParse(country.Cca2, out _) is false || IsAlpha3Code(country.Cca3) is false)
            {
                yield return $"{country.Label}: invalid cca2/cca3 '{country.Cca2}'/'{country.Cca3}'.";
            }

            if (string.IsNullOrWhiteSpace(country.Name?.Common) || string.IsNullOrWhiteSpace(country.Name?.Official))
            {
                yield return $"{country.Label}: missing common or official name.";
            }

            if (string.IsNullOrWhiteSpace(country.Region))
            {
                yield return $"{country.Label}: missing region.";
            }

            if (country.LatLng is not [_, _])
            {
                yield return $"{country.Label}: latlng must contain latitude and longitude.";
            }

            if (country.Timezones is null or [])
            {
                yield return $"{country.Label}: no time zones.";
            }

            if (country.Area is <= 0)
            {
                yield return $"{country.Label}: area must be positive.";
            }

            if (country.Translations is not { Count: >= MinimumTranslationCount })
            {
                yield return $"{country.Label}: expected at least {MinimumTranslationCount} translations, got {country.Translations?.Count ?? 0}.";
            }

            if (country.PostalCode?.Regex is { } postalCodeRegex && IsAnchoredRegex(postalCodeRegex) is false)
            {
                yield return $"{country.Label}: postal code regex '{postalCodeRegex}' must be valid, start with ^ and end with $.";
            }
            else if (country.PostalCode is { Format: { } formats, Regex: { } regex })
            {
                foreach (var format in PostalCodeFormat.FindRejectedFormats(formats, regex))
                {
                    yield return $"{country.Label}: postal code format '{format}' does not match its regex '{regex}'.";
                }
            }

            foreach (var link in MapLinks(country))
            {
                if (link.StartsWith("https://", StringComparison.Ordinal) is false)
                {
                    yield return $"{country.Label}: map link '{link}' must start with https://.";
                }
            }

            if (IsCapitalFarFromCountry(country))
            {
                yield return $"{country.Label}: the capital coordinates are too far from the country.";
            }

            foreach (var border in country.Borders ?? [])
            {
                if (alpha3Codes.Contains(border) is false)
                {
                    yield return $"{country.Label}: border '{border}' is not a known cca3 code.";
                }
            }
        }
    }

    private static IEnumerable<string> Duplicates(IEnumerable<string?> texts)
    {
        return texts
            .OfType<string>()
            .CountBy(text => text)
            .Where(textCount => textCount.Value > 1)
            .Select(textCount => textCount.Key);
    }

    private static string[] MapLinks(Country country)
        => country.Maps is { } maps ? [maps.GoogleMaps, maps.OpenStreetMaps] : [];

    private static bool IsCapitalFarFromCountry(Country country)
    {
        if (country is not { CapitalInformation.Latlng: [var capitalLatitude, var capitalLongitude], LatLng: [var latitude, var longitude], Area: > 0 and var area })
        {
            return false;
        }

        var countrySize = Math.Sqrt(area);
        var distance = GeoDistance.InKilometers(capitalLatitude, capitalLongitude, latitude, longitude);

        return distance > MaximumCapitalDistanceInKilometers + (1.5 * countrySize);
    }

    private static bool IsAnchoredRegex(string pattern)
    {
        try
        {
            _ = new Regex(pattern);

            return pattern.StartsWith('^') && pattern.EndsWith('$');
        }
        catch (RegexParseException)
        {
            return false;
        }
    }

    private static bool IsAlpha3Code(string? code)
        => code is { Length: 3 } && code.All(char.IsAsciiLetterUpper);
}

internal sealed record FieldCoverage(string Field, int Minimum, Func<Country, bool> HasValue);
