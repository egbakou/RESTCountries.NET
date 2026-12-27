using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Sources;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Sources;

public class CuratedSourceTests
{
    [Fact]
    public async Task LoadAsync_Reads_Entries_By_Country()
    {
        var curated = await LoadAsync("latlng");

        curated[France].CapitalInfo.Latlng.ShouldBe([48.87, 2.33]);
    }

    [Fact]
    public async Task LoadAsync_Rejects_Typos_In_Nested_Fields()
    {
        var exception = await Should.ThrowAsync<JsonException>(() => LoadAsync("latlngg"));

        exception.Message.ShouldContain("latlngg");
    }

    private static async Task<IReadOnlyDictionary<CountryCode, CuratedCountry>> LoadAsync(string coordinatesField)
    {
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(path, $$"""
                {
                  "FR": {
                    "fifa": "FRA",
                    "car": { "signs": ["F"], "side": "right" },
                    "continents": ["Europe"],
                    "capitalInfo": { "{{coordinatesField}}": [48.87, 2.33] },
                    "postalCode": { "format": "#####", "regex": "^(\\d{5})$" },
                    "maps": { "googleMaps": "", "openStreetMaps": "" }
                  }
                }
                """);

            return await CuratedSource.LoadAsync(path, CancellationToken.None);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
