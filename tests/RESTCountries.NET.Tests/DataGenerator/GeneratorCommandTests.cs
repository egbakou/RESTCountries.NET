using System.IO;

using RESTCountries.NET.DataGenerator;

using Shouldly;

using Xunit;

namespace RESTCountries.NET.Tests.DataGenerator;

public class GeneratorCommandTests
{
    [Fact]
    public void Parse_Reads_Options_In_Any_Order()
    {
        var result = GeneratorCommand
            .Create()
            .Parse(["--summary", "changes.md", "--since", "v3.6.1"]);

        result.Errors.ShouldBeEmpty();
        result.GetValue<string>(GeneratorCommand.SinceOption).ShouldBe("v3.6.1");
        result.GetValue<FileInfo>(GeneratorCommand.SummaryOption).ShouldNotBeNull().Name.ShouldBe("changes.md");
    }

    [Fact]
    public void Parse_Allows_No_Options()
    {
        GeneratorCommand.Create().Parse([]).Errors.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("--summary")]
    [InlineData("--oops", "value")]
    [InlineData("--since", "v1", "--since", "v2")]
    public void Parse_Rejects_Invalid_Arguments(params string[] args)
    {
        GeneratorCommand.Create().Parse(args).Errors.ShouldNotBeEmpty();
    }
}
