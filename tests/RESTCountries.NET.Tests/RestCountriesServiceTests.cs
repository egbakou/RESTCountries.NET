using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using RESTCountries.NET.Models;
using RESTCountries.NET.Services;

using Shouldly;

using Xunit;

namespace RESTCountries.NET.Tests;

public class RestCountriesServiceTests
{
    [Fact]
    public void GetAllCountries_Should_Return_List()
    {
        var result = RestCountriesService.GetAllCountries().ToList();
        result.ShouldNotBeEmpty();
        result.Count.ShouldBeGreaterThan(100);

        result[0].Name.Common.ShouldBe("Afghanistan");
    }

    [Fact]
    public void GetCountriesByNameContains_Should_Return_Corrected_Countries()
    {
        var result = RestCountriesService.GetCountriesByNameContains("a").ToList();
        result.ShouldNotBeEmpty();
        result.ShouldContain(c => c.Name.Common.Equals("France"));
        result.ShouldContain(c => c.Name.Common.Equals("Spain"));
        result.ShouldContain(c => c.Name.Common.Equals("Italy"));
        result.ShouldContain(c => c.Name.Common.Equals("Germany"));

        result = [.. RestCountriesService.GetCountriesByNameContains("kkkkk")];
        result.ShouldBeEmpty();
    }

    [Fact]
    public void GetCountryByFullName_Should_Return_The_Right_Result()
    {
        var togo = RestCountriesService.GetCountryByFullName("Togo");
        togo.ShouldNotBeNull();
        togo.Name.Common.ShouldBe("Togo");

        var france = RestCountriesService.GetCountryByFullName("république française");
        france.ShouldNotBeNull();
        france.Name.Common.ShouldBe("France");

        var nullResult = RestCountriesService.GetCountryByFullName("France1");
        nullResult.ShouldBeNull();
    }

    [Fact]
    public void GetCountryByCode_Should_Return_One_Country_Or_Null()
    {
        var result = RestCountriesService.GetCountryByCode("TGO");
        result.ShouldNotBeNull();
        result.Name.Common.ShouldBe("Togo");

        result = RestCountriesService.GetCountryByCode("us");
        result.ShouldNotBeNull();
        result.Name.Common.ShouldBe("United States");

        result = RestCountriesService.GetCountryByCode("yy");
        result.ShouldBeNull();
    }

    [Theory]
    [InlineData("₨")]
    [InlineData("")]
    public void GetCountryByCode_Should_Return_Null_For_Look_Alike_Or_Empty_Codes(string code)
    {
        RestCountriesService.GetCountryByCode(code).ShouldBeNull();
    }

    [Fact]
    public void GetAllCountries_Should_Return_A_Read_Only_Collection()
    {
        RestCountriesService
            .GetAllCountries()
            .ShouldBeAssignableTo<ICollection<Country>>()
            .IsReadOnly
            .ShouldBeTrue();
    }

    [Fact]
    public void GetCountriesByCurrency_Should_Return_Right_Result()
    {
        var result = RestCountriesService.GetCountriesByCurrency("EUR").ToList();
        result.ShouldNotBeEmpty();
        result.ShouldContain(c => c.Name.Common.Equals("France"));
        result.ShouldContain(c => c.Name.Common.Equals("Spain"));
        result.ShouldContain(c => c.Name.Common.Equals("Italy"));
        result.ShouldContain(c => c.Name.Common.Equals("Germany"));
        result.ShouldContain(c => c.Name.Common.Equals("Croatia"));

        result = [.. RestCountriesService.GetCountriesByCurrency("kkkkk")];
        result.ShouldBeEmpty();

        var bosnia = RestCountriesService.GetCountriesByCurrency("BAM").ToList();
        bosnia.ShouldNotBeEmpty();
        bosnia.ShouldContain(c => c.Cca2.Equals("BA"));

        var sudan = RestCountriesService.GetCountriesByCurrency("SDG").ToList();
        sudan.ShouldNotBeEmpty();
        sudan.ShouldContain(c => c.Cca2.Equals("SD"));
    }

    [Fact]
    public void GetCountriesByLanguage_Should_Return_Right_Result()
    {
        var result = RestCountriesService.GetCountriesByLanguage("french").ToList();
        result.ShouldNotBeEmpty();
        result.ShouldContain(c => c.Name.Common.Equals("France"));
        result.ShouldContain(c => c.Name.Common.Equals("Belgium"));
        result.ShouldContain(c => c.Name.Common.Equals("Benin"));
        result.ShouldContain(c => c.Name.Common.Equals("Switzerland"));
        result.ShouldContain(c => c.Name.Common.Equals("Canada"));

        result = [.. RestCountriesService.GetCountriesByLanguage("kkkkk")];
        result.ShouldBeEmpty();
    }

    [Fact]
    public void GetAllCountriesNames_Should_Return_Right_Result()
    {
        var result = RestCountriesService.GetAllCountriesNames().ToList();
        result.ShouldNotBeEmpty();
        result.ShouldContain("Afghanistan");
        result.ShouldContain("Zimbabwe");

        result = [.. RestCountriesService.GetAllCountriesNames(TranslationLanguage.French)];
        result.ShouldNotBeEmpty();
        result.ShouldContain("Bénin");
        result.ShouldContain("Corée du Sud");
        result.ShouldContain("Pologne");
        result.ShouldContain("République centrafricaine");
        result.ShouldContain("Congo (Rép. dém.)");
        result.ShouldContain("États-Unis");

        result = [.. RestCountriesService.GetAllCountriesNames(TranslationLanguage.German)];
        result.ShouldNotBeEmpty();
        result.ShouldContain("Frankreich");

        result = [.. RestCountriesService.GetAllCountriesNames("unknow language")];
        result.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(TranslationLanguage.Arabic)]
    [InlineData(TranslationLanguage.Breton)]
    [InlineData(TranslationLanguage.Czech)]
    [InlineData(TranslationLanguage.Welsh)]
    [InlineData(TranslationLanguage.German)]
    [InlineData(TranslationLanguage.Estonian)]
    [InlineData(TranslationLanguage.Finnish)]
    [InlineData(TranslationLanguage.French)]
    [InlineData(TranslationLanguage.Croatian)]
    [InlineData(TranslationLanguage.Hungarian)]
    [InlineData(TranslationLanguage.Indonesian)]
    [InlineData(TranslationLanguage.Italian)]
    [InlineData(TranslationLanguage.Japanese)]
    [InlineData(TranslationLanguage.Korean)]
    [InlineData(TranslationLanguage.Dutch)]
    [InlineData(TranslationLanguage.Persian)]
    [InlineData(TranslationLanguage.Polish)]
    [InlineData(TranslationLanguage.Portuguese)]
    [InlineData(TranslationLanguage.Russian)]
    [InlineData(TranslationLanguage.Slovak)]
    [InlineData(TranslationLanguage.Spanish)]
    [InlineData(TranslationLanguage.Serbian)]
    [InlineData(TranslationLanguage.Swedish)]
    [InlineData(TranslationLanguage.Turkish)]
    [InlineData(TranslationLanguage.Urdu)]
    [InlineData(TranslationLanguage.Chinese)]
    public void GetAllCountriesNames_Should_Return_Names_For_Every_Translation_Language(string language)
    {
        var countryCount = RestCountriesService.GetAllCountries().Count();

        RestCountriesService.GetAllCountriesNames(language).Count().ShouldBeGreaterThanOrEqualTo(countryCount - 1);
    }

    [Fact]
    public void GetAllCountriesNames_Should_Follow_The_Sort_Order_Of_Cultures_Sharing_A_Name()
    {
        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            foreach (var cultureName in new[] { "zh-CN", "zh-CN_stroke" })
            {
                var culture = new CultureInfo(cultureName);
                CultureInfo.CurrentCulture = culture;

                string[] names = [.. RestCountriesService.GetAllCountriesNames(TranslationLanguage.Chinese)];

                names.ShouldBe(names.OrderBy(name => name, StringComparer.Create(culture, ignoreCase: false)));
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    [Fact]
    public void TranslationLanguage_Should_Have_A_Constant_For_Every_Language_In_The_Data()
    {
        string[] constants =
        [
            .. typeof(TranslationLanguage)
                .GetFields()
                .Select(field => field.GetValue(null))
                .OfType<string>(),
        ];

        string[] languages =
        [
            .. RestCountriesService
                .GetAllCountries()
                .SelectMany(country => country.Translations.Keys)
                .Distinct(),
        ];

        languages.ShouldAllBe(language => constants.Contains(language));
    }

    [Fact]
    public void GetCountryByCode_Should_Expose_Flags_And_Postal_Code()
    {
        var france = RestCountriesService.GetCountryByCode("FR");

        france.ShouldNotBeNull();
        france.Flag.Png.ShouldBe("https://flagcdn.com/w320/fr.png");
        france.PostalCode.ShouldNotBeNull().Format.ShouldBe("#####");
    }

    [Theory]
    [InlineData("AI", "AI-2640")]
    [InlineData("AS", "96799")]
    [InlineData("BM", "HM 12", "HM12", "HM GX")]
    [InlineData("BR", "40301-110", "40301110")]
    [InlineData("CA", "K1A 0B1", "K1A0B1")]
    [InlineData("GB", "SW1A 1AA", "M2 5BQ", "GIR 0AA")]
    [InlineData("GG", "GY1 1AA")]
    [InlineData("GR", "105 57", "10557")]
    [InlineData("HN", "11101", "CM1102")]
    [InlineData("IE", "D02 X285", "D6W F8HK", "A65F4E2")]
    [InlineData("IM", "IM2 1AA", "IM99 1PS")]
    [InlineData("JE", "JE2 3AB")]
    [InlineData("JP", "154-0023", "1540023")]
    [InlineData("LB", "1107", "1107 2180", "11072180")]
    [InlineData("MD", "MD-2012", "2012")]
    [InlineData("MH", "96960", "96970-1234")]
    [InlineData("NI", "12005")]
    [InlineData("PL", "00-950", "00950")]
    [InlineData("PT", "2725-079", "2725079")]
    [InlineData("SE", "114 55", "11455", "SE-114 55")]
    [InlineData("SH", "STHL 1ZZ", "STHL1ZZ", "ASCN 1ZZ", "TDCU 1ZZ")]
    [InlineData("SO", "JH 09010", "JH  09010", "JH09010")]
    [InlineData("WS", "WS1190")]
    public void PostalCode_Regex_Should_Match_Real_Postal_Codes(string countryCode, params string[] postalCodes)
    {
        var country = RestCountriesService.GetCountryByCode(countryCode).ShouldNotBeNull();
        var regex = country.PostalCode?.Regex ?? string.Empty;

        foreach (var postalCode in postalCodes)
        {
            postalCode.ShouldMatch(regex);
            $"{postalCode}_".ShouldNotMatch(regex);
            $"_{postalCode}".ShouldNotMatch(regex);
        }
    }

    [Theory]
    [InlineData("AD", "AD", "500")]
    [InlineData("AX", "FI", "22100")]
    [InlineData("AZ", "AZ ", "1000")]
    [InlineData("BB", "BB", "11000")]
    [InlineData("CU", "CP ", "10400")]
    [InlineData("FI", "FI", "00100")]
    [InlineData("FO", "FO", "100")]
    [InlineData("HR", "HR", "10000")]
    [InlineData("HT", "HT", "6110")]
    [InlineData("LT", "LT-", "01100")]
    [InlineData("LV", "LV-", "1050")]
    [InlineData("SI", "SI", "1000")]
    [InlineData("SV", "CP ", "1101")]
    public void PostalCode_Regex_Should_Accept_The_Prefix_At_Most_Once(string countryCode, string prefix, string digits)
    {
        var country = RestCountriesService.GetCountryByCode(countryCode).ShouldNotBeNull();
        var regex = country.PostalCode?.Regex ?? string.Empty;

        digits.ShouldMatch(regex);
        (prefix + digits).ShouldMatch(regex);
        (prefix + prefix + digits).ShouldNotMatch(regex);
    }

    [Theory]
    [InlineData("AE")]
    [InlineData("HK")]
    [InlineData("KP")]
    [InlineData("MO")]
    [InlineData("PA")]
    [InlineData("TD")]
    public void PostalCode_Should_Be_Empty_For_Countries_Without_Postal_Codes(string countryCode)
    {
        var country = RestCountriesService.GetCountryByCode(countryCode).ShouldNotBeNull();
        var postalCode = country.PostalCode.ShouldNotBeNull();

        postalCode.Format.ShouldBeNull();
        postalCode.Regex.ShouldBeNull();
    }

    [Theory]
    [InlineData("EH", 27.14, -13.19)]
    [InlineData("GD", 12.05, -61.75)]
    [InlineData("TF", -49.35, 70.22)]
    [InlineData("WF", -13.28, -176.17)]
    public void CapitalInfo_Should_Locate_The_Capital(string countryCode, double latitude, double longitude)
    {
        var country = RestCountriesService.GetCountryByCode(countryCode).ShouldNotBeNull();

        country.CapitalInformation.Latlng.ShouldBe([latitude, longitude]);
    }

    [Theory]
    [InlineData("DE", "D")]
    [InlineData("GB", "UK")]
    [InlineData("ME", "MNE")]
    [InlineData("XK", "RKS")]
    public void Car_Should_Contain_The_Current_Vehicle_Sign(string countryCode, string sign)
    {
        var country = RestCountriesService.GetCountryByCode(countryCode).ShouldNotBeNull();

        country.Car.ShouldNotBeNull().Signs.ShouldBe([sign]);
    }

    [Fact]
    public void Maps_Should_Be_Https_Links_Unique_To_Each_Country()
    {
        string[] links = [.. RestCountriesService.GetAllCountries().SelectMany(country => new[] { country.Maps.GoogleMaps, country.Maps.OpenStreetMaps })];

        links.ShouldAllBe(link => link.StartsWith("https://"));
        links.ShouldBeUnique();
    }

    [Theory]
    [InlineData("German", "AT")]
    [InlineData("Catalan", "ES")]
    [InlineData("glg", "ES")]
    [InlineData("Romanian", "MD")]
    public void GetCountriesByLanguage_Should_Include_Corrected_Countries(string language, string countryCode)
    {
        RestCountriesService.GetCountriesByLanguage(language).ShouldContain(country => country.Cca2 == countryCode);
    }
}