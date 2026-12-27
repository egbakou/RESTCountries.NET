using BenchmarkDotNet.Attributes;

using RESTCountries.NET.Models;
using RESTCountries.NET.Services;

namespace RESTCountries.NET.Benchmark;

[MemoryDiagnoser]
public class RestCountriesServiceBenchmark
{
    [Benchmark]
    public List<Country> GetAllCountries()
        => [.. RestCountriesService.GetAllCountries()];

    [Benchmark]
    public Country? GetCountryByCode()
        => RestCountriesService.GetCountryByCode("zw");

    [Benchmark]
    public Country? GetCountryByFullName()
        => RestCountriesService.GetCountryByFullName("République française");

    [Benchmark]
    public List<Country> GetCountriesByNameContains()
        => [.. RestCountriesService.GetCountriesByNameContains("land")];

    [Benchmark]
    public List<Country> GetCountriesByCurrency()
        => [.. RestCountriesService.GetCountriesByCurrency("EUR")];

    [Benchmark]
    public List<Country> GetCountriesByLanguage()
        => [.. RestCountriesService.GetCountriesByLanguage("french")];

    [Benchmark]
    public List<string> GetAllCountriesNames()
        => [.. RestCountriesService.GetAllCountriesNames()];

    [Benchmark]
    public List<string> GetAllCountriesNamesInFrench()
        => [.. RestCountriesService.GetAllCountriesNames(TranslationLanguage.French)];
}
