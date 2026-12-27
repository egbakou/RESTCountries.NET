using RESTCountries.NET.DataGenerator;
using RESTCountries.NET.DataGenerator.Output;

using Shouldly;

using Xunit;

using static RESTCountries.NET.Tests.DataGenerator.GeneratorTestData;

namespace RESTCountries.NET.Tests.DataGenerator.Output;

public class DatasetChangesTests
{
    [Fact]
    public void Compare_Lists_Added_Removed_And_Changed_Fields()
    {
        const string previous = """[{"cca2":"BE","area":1},{"cca2":"FR","area":1,"landlocked":false}]""";
        const string current = """[{"cca2":"FR","area":2,"landlocked":false},{"cca2":"DE","area":3}]""";

        var changes = DatasetChanges.Compare(previous, current);

        changes.Added.ShouldBe([CountryCode.Parse("DE")]);
        changes.Removed.ShouldBe([Belgium]);
        var change = changes.Changed.ShouldHaveSingleItem();
        change.Code.ShouldBe(France);
        change.Fields.ShouldBe([new FieldChange("area", "1", "2")]);
        changes.ToMarkdown(since: null, "2026e").ShouldContain("- **FR:** area `1` → `2`");
    }

    [Fact]
    public void ToMarkdown_Shows_Only_The_Name_Of_Fields_With_Long_Values()
    {
        var longValue = new string('a', 100);

        DatasetChanges
            .Compare("""[{"cca2":"FR","status":"short"}]""", $$"""[{"cca2":"FR","status":"{{longValue}}"}]""")
            .ToMarkdown(since: null, "2026e")
            .ShouldContain($"- **FR:** status{System.Environment.NewLine}");
    }

    [Fact]
    public void Compare_Asks_To_Review_Curated_Capital_Coordinates_When_A_Capital_Changes()
    {
        const string previous = """[{"cca2":"GQ","capital":["Malabo"]},{"cca2":"FR","capital":["Paris"]}]""";
        const string current = """[{"cca2":"GQ","capital":["Ciudad de la Paz"]},{"cca2":"FR","capital":["Paris"]}]""";

        var changes = DatasetChanges.Compare(previous, current);

        changes.CapitalChanges.ShouldBe([CountryCode.Parse("GQ")]);
        changes.ToMarkdown(since: null, "2026e").ShouldContain("**Review curated.json:** the capital changed for GQ");
    }

    [Fact]
    public void Compare_Reports_No_Changes_For_Identical_Datasets()
    {
        const string dataset = """[{"cca2":"FR","area":1}]""";

        var changes = DatasetChanges.Compare(dataset, dataset);

        changes.IsEmpty.ShouldBeTrue();
        changes.ToMarkdown(since: null, "2026e").ShouldContain("No changes.");
        changes.ToMarkdown(since: "v3.6.1", "2026e").ShouldContain("Compared with data.json at `v3.6.1`.");
    }
}
