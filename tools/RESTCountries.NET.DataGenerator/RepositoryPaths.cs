namespace RESTCountries.NET.DataGenerator;

internal sealed record RepositoryPaths(string Root)
{
    public const string DatasetPath = "src/RESTCountries.NET/Data/data.json";

    public const string DatasetPathBeforeVersion37 = "src/RESTCountries.NET/Services/data.json";

    private const string CuratedPath = "tools/RESTCountries.NET.DataGenerator/curated.json";

    public string Dataset
        => Path.Combine(Root, DatasetPath);

    public string Curated
        => Path.Combine(Root, CuratedPath);

    public static RepositoryPaths Locate()
    {
        for (var directory = new DirectoryInfo(Environment.CurrentDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, DatasetPath)))
            {
                return new(directory.FullName);
            }
        }

        throw new DirectoryNotFoundException($"Run the generator from inside the repository: '{DatasetPath}' was not found.");
    }
}
