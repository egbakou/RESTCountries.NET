using System.CommandLine;
using System.Text.Json;

namespace RESTCountries.NET.DataGenerator;

internal static class GeneratorCommand
{
    public const string SinceOption = "--since";
    public const string SummaryOption = "--summary";

    public static RootCommand Create()
    {
        var since = new Option<string>(SinceOption)
        {
            Description = "Compare with data.json at this git tag, branch or commit instead of the file on disk.",
            HelpName = "git-ref",
        };
        var summary = new Option<FileInfo>(SummaryOption)
        {
            Description = "Also write the Markdown summary to this file.",
            HelpName = "file.md",
        };

        var command = new RootCommand("Regenerates src/RESTCountries.NET/Data/data.json from its sources and prints a Markdown summary of the changes.")
        {
            HelpName = "dotnet run --project tools/RESTCountries.NET.DataGenerator --",
            Options = { since, summary },
        };
        command.SetAction((parseResult, cancellationToken) => RunAsync(
            parseResult.GetValue(since),
            parseResult.GetValue(summary),
            cancellationToken));

        return command;
    }

    private static async Task<int> RunAsync(string? since, FileInfo? summaryFile, CancellationToken cancellationToken)
    {
        using var httpClient = new HttpClient();

        try
        {
            var generator = new DatasetGenerator(httpClient, RepositoryPaths.Locate());
            var summary = await generator.RunAsync(since, cancellationToken);

            Console.WriteLine(summary);
            if (summaryFile is not null)
            {
                await File.WriteAllTextAsync(summaryFile.FullName, summary, cancellationToken);
            }

            return 0;
        }
        catch (Exception exception) when (exception is InvalidDataException or JsonException or HttpRequestException or IOException)
        {
            await Console.Error.WriteLineAsync(exception.Message);

            return 1;
        }
    }
}
