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
        RestCountriesService.GetAllCountriesNames(language).ShouldNotBeEmpty();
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
}