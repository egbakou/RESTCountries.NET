using System;
using System.Collections.Generic;
using System.Linq;

using RESTCountries.NET.Data;
using RESTCountries.NET.Extensions;
using RESTCountries.NET.Models;

namespace RESTCountries.NET.Services;

/// <summary>
/// Defines a <see cref="RestCountriesService" />.
/// <para>Get information about countries.</para>
/// </summary>
public static class RestCountriesService
{
    internal const StringComparison SearchComparison = StringComparison.InvariantCultureIgnoreCase;

    /// <summary>
    /// Get all countries.
    /// </summary>
    /// <returns>All countries.</returns>
    public static IEnumerable<Country> GetAllCountries()
        => SortedCountryCache.GetCountries();

    /// <summary>
    /// Search by country name. It can be the native name or partial name.
    /// If partial name, this method could return a list of Countries.
    /// </summary>
    /// <param name="name">Native name or partial name.</param>
    /// <returns>A list of countries or a List of one element.</returns>
    public static IEnumerable<Country> GetCountriesByNameContains(string name)
        => SortedCountryCache.GetCountries()
            .Where(country => country.Name.Common.Contains(name, SearchComparison));

    /// <summary>
    /// Search by country full name.
    /// </summary>
    /// <param name="fullName">Full name of the country.</param>
    /// <returns>The country which full name is provided.</returns>
    public static Country? GetCountryByFullName(string fullName)
        => CountryData.TryFindByFullName(fullName, out var country)
            ? country
            : null;

    /// <summary>
    /// Search by Alpha 2 code or Alpha 3 code.
    /// Eg. "FR or FRA" for France. The case is not important.
    /// </summary>
    /// <param name="countryCode">Alpha 2 or Alpha 3 code.</param>
    /// <returns>The country which code is provided.</returns>
    public static Country? GetCountryByCode(string countryCode)
        => CountryData.TryFindByCode(countryCode, out var country)
            ? country
            : null;

    /// <summary>
    /// Search by currency code, name or currency symbol.
    /// Eg. "EUR" or "€" or "EURO" for Euro.
    /// Note: Note all countries have a currency property in the data source.
    /// </summary>
    /// <param name="currency">The currency of the desired countries.</param>
    /// <returns>Countries using the corresponding currency.</returns>
    public static IEnumerable<Country> GetCountriesByCurrency(string currency)
        => SortedCountryCache.GetCountries()
            .Where(country => country.UsesCurrency(currency));

    /// <summary>
    /// Search by language spoken the language name or code can be used.
    /// Eg. "FRA" or "French" for France.
    /// Note: Not all countries have a language property in the data source.
    /// </summary>
    /// <param name="language">The language name or code.</param>
    /// <returns>Countries that speak the provided language.</returns>
    public static IEnumerable<Country> GetCountriesByLanguage(string language)
        => SortedCountryCache.GetCountries()
            .Where(country => country.SpeaksLanguage(language));

    /// <summary>
    /// Get the name of all countries.
    /// You can decide to get the official name or the common name. By default, common names are returned.
    /// You can also choose the language of the name.
    /// Use the <see cref="TranslationLanguage"/> to specify the language.
    /// Example: <c>var countries = RestCountriesService.GetAllCountriesNames(TranslationLanguage.French);</c>
    /// </summary>
    /// <param name="translationLanguage">The language.</param>
    /// <param name="useCommonName">Use the common name or the official name.</param>
    /// <returns>Enumerable of country names.</returns>
    public static IEnumerable<string> GetAllCountriesNames(
        string translationLanguage = TranslationLanguage.English,
        bool useCommonName = true)
    {
        var language = string.IsNullOrWhiteSpace(translationLanguage) || translationLanguage.Equals(TranslationLanguage.English, SearchComparison)
            ? TranslationLanguage.English
            : translationLanguage;

        if (language is not TranslationLanguage.English && CountryData.HasTranslationsIn(language) is false)
        {
            return [];
        }

        return SortedCountryCache.GetNames(language, useCommonName);
    }
}
