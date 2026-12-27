using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

using RESTCountries.NET.Models;
using RESTCountries.NET.Services;

namespace RESTCountries.NET.Extensions;

internal static class CountryExtensions
{
    extension(Country country)
    {
        public bool UsesCurrency(string currency)
        {
            foreach (var (code, details) in country.Currencies ?? [])
            {
                if (code.Equals(currency, RestCountriesService.SearchComparison)
                    || details.Name?.Equals(currency, RestCountriesService.SearchComparison) is true
                    || details.Symbol?.Equals(currency, RestCountriesService.SearchComparison) is true)
                {
                    return true;
                }
            }

            return false;
        }

        public bool SpeaksLanguage(string language)
        {
            foreach (var (code, name) in country.Languages ?? [])
            {
                if (code.Equals(language, RestCountriesService.SearchComparison)
                    || name.Equals(language, RestCountriesService.SearchComparison))
                {
                    return true;
                }
            }

            return false;
        }

        public bool TryGetName(string language, bool useCommonName, [NotNullWhen(true)] out string? name)
        {
            var translation = language is TranslationLanguage.English
                ? country.Name
                : country.Translations.GetValueOrDefault(language);

            name = useCommonName
                ? translation?.Common
                : translation?.Official;

            return name is not null;
        }
    }
}
