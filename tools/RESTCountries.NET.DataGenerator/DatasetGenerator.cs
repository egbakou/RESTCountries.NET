using RESTCountries.NET.DataGenerator.Building;
using RESTCountries.NET.DataGenerator.Output;
using RESTCountries.NET.DataGenerator.Sources;

namespace RESTCountries.NET.DataGenerator;

internal sealed class DatasetGenerator(HttpClient httpClient, RepositoryPaths paths)
{
    public async Task<string> RunAsync(string? since, CancellationToken cancellationToken)
    {
        var sources = await LoadSourcesAsync(cancellationToken);

        var countries = DatasetBuilder.Build(sources);
        DatasetValidator.Validate(countries);

        var previous = await File.ReadAllTextAsync(paths.Dataset, cancellationToken);
        var baseline = since is null
            ? previous
            : await GitHistory.ReadFirstFileAsync(paths.Root, since, [RepositoryPaths.DatasetPath, RepositoryPaths.DatasetPathBeforeVersion37], cancellationToken);

        var current = DatasetJson.Serialize(countries);
        if (current.Equals(previous, StringComparison.Ordinal) is false)
        {
            await ReplaceDatasetAsync(current, cancellationToken);
        }

        return DatasetChanges
            .Compare(baseline, current)
            .ToMarkdown(since, TimeZoneSource.Version);
    }

    private async Task ReplaceDatasetAsync(string datasetJson, CancellationToken cancellationToken)
    {
        var temporaryPath = $"{paths.Dataset}.tmp";
        try
        {
            await File.WriteAllTextAsync(temporaryPath, datasetJson, cancellationToken);
            File.Move(temporaryPath, paths.Dataset, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private async Task<SourceData> LoadSourcesAsync(CancellationToken cancellationToken)
    {
        var curated = await CuratedSource.LoadAsync(paths.Curated, cancellationToken);
        var countries = new MledozeSource(httpClient).LoadAsync(curated, cancellationToken);
        var weekStarts = new CldrWeekSource(httpClient).LoadAsync(cancellationToken);

        await Task.WhenAll(countries, weekStarts);

        return new SourceData(
            Countries: await countries,
            TimeZones: TimeZoneSource.ByCountry(NodaTime.SystemClock.Instance.GetCurrentInstant()),
            WeekStarts: await weekStarts,
            Curated: curated);
    }
}
