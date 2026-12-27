using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

using RESTCountries.NET.Extensions;
using RESTCountries.NET.Models;

namespace RESTCountries.NET.Data;

internal static class SortedCountryCache
{
    private static readonly ConcurrentDictionary<string, ReadOnlyCollection<Country>> CountriesByCulture = new();
    private static readonly ConcurrentDictionary<(string Language, bool UseCommonName, string Culture), ReadOnlyCollection<string>> NamesByCulture = new();

    public static ReadOnlyCollection<Country> GetCountries()
    {
        var culture = CultureInfo.CurrentCulture;

        return CountriesByCulture.GetOrAdd(culture.CompareInfo.Name, static (_, culture) => SortCountries(culture), culture);
    }

    public static ReadOnlyCollection<string> GetNames(string language, bool useCommonName)
    {
        var culture = CultureInfo.CurrentCulture;

        return NamesByCulture.GetOrAdd(
            (language, useCommonName, culture.CompareInfo.Name),
            static (key, culture) => SortNames(key.Language, key.UseCommonName, culture),
            culture);
    }

    private static ReadOnlyCollection<Country> SortCountries(CultureInfo culture)
    {
        var countries = CountryData.Countries
            .OrderBy(country => country.Name.Common, StringComparer.Create(culture, ignoreCase: false))
            .ToArray();

        return Array.AsReadOnly(countries);
    }

    private static ReadOnlyCollection<string> SortNames(string language, bool useCommonName, CultureInfo culture)
    {
        List<string> names = [];
        foreach (var country in CountryData.Countries)
        {
            if (country.TryGetName(language, useCommonName, out var name))
            {
                names.Add(name);
            }
        }

        var sortedNames = names
            .OrderBy(name => name, StringComparer.Create(culture, ignoreCase: false))
            .ToArray();

        return Array.AsReadOnly(sortedNames);
    }
}
