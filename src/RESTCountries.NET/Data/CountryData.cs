using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.Json;

using RESTCountries.NET.Models;

namespace RESTCountries.NET.Data;

internal static class CountryData
{
    private const string DataSourcePath = "RESTCountries.NET.Data.data.json";

    private static readonly Dictionary<string, Country> CountriesByCode;
    private static readonly Lazy<Dictionary<string, Country>> CountriesByFullName = new(() => IndexByFullName(Countries));
    private static readonly HashSet<string> TranslationLanguages;

    static CountryData()
    {
        Countries = LoadCountries();
        CountriesByCode = IndexByCode(Countries);
        TranslationLanguages = [.. Countries.SelectMany(country => country.Translations.Keys)];
    }

    public static Country[] Countries { get; }

    public static bool TryFindByCode(string countryCode, [NotNullWhen(true)] out Country? country)
        => CountriesByCode.TryGetValue(countryCode, out country);

    public static bool TryFindByFullName(string fullName, [NotNullWhen(true)] out Country? country)
        => CountriesByFullName.Value.TryGetValue(fullName, out country);

    public static bool HasTranslationsIn(string language)
        => TranslationLanguages.Contains(language);

    private static Country[] LoadCountries()
    {
        using var stream = typeof(CountryData).Assembly.GetManifestResourceStream(DataSourcePath)
            ?? throw new InvalidOperationException($"The embedded resource '{DataSourcePath}' is missing.");

        return JsonSerializer.Deserialize(stream, CountryJsonContext.Default.CountryArray)
            ?? throw new InvalidOperationException($"The embedded resource '{DataSourcePath}' is empty.");
    }

    private static Dictionary<string, Country> IndexByCode(Country[] countries)
    {
        var index = new Dictionary<string, Country>(StringComparer.OrdinalIgnoreCase);
        foreach (var country in countries)
        {
            index.TryAdd(country.Cca2, country);
            index.TryAdd(country.Cca3, country);
        }

        return index;
    }

    private static Dictionary<string, Country> IndexByFullName(Country[] countries)
    {
        var index = new Dictionary<string, Country>(StringComparer.InvariantCultureIgnoreCase);
        foreach (var country in countries)
        {
            AddName(index, country.Name.Official, country);
            AddName(index, country.Name.Common, country);
            foreach (var (_, nativeName) in country.Name.NativeName ?? [])
            {
                AddName(index, nativeName.Common, country);
                AddName(index, nativeName.Official, country);
            }
        }

        return index;
    }

    private static void AddName(Dictionary<string, Country> index, string? name, Country country)
    {
        if (name is not null)
        {
            index.TryAdd(name, country);
        }
    }
}
