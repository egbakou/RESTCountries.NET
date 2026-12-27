namespace RESTCountries.NET.DataGenerator.Extensions;

internal static class CountryExtensions
{
    extension(Country country)
    {
        public CountryCode Code
            => CountryCode.Parse(country.Cca2);

        public string Label
            => $"{country.Cca2} ({country.Name?.Common})";

        public InvalidDataException Problem(string description)
            => new($"{country.Label} {description}.");
    }
}
