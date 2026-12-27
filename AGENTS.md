# RESTCountries.NET

Offline .NET library with information about every country. The data is embedded in the package
(`src/RESTCountries.NET/Data/data.json`) and queried through the static `RestCountriesService`.
A generator in `tools/` rebuilds that file from maintained open sources.

## Layout

| Path | What it is |
| --- | --- |
| `src/RESTCountries.NET` | The library. Targets **netstandard2.1** and **net10.0**. Published to NuGet. |
| `src/RESTCountries.NET/Data/data.json` | Embedded dataset. **Generated: never edit by hand.** |
| `tools/RESTCountries.NET.DataGenerator` | .NET 11 console app that regenerates `data.json`. |
| `tools/RESTCountries.NET.DataGenerator/curated.json` | Hand-maintained facts no source provides. |
| `tests/RESTCountries.NET.Tests` | xUnit + Shouldly tests for the library and the generator (.NET 11). |
| `tests/RESTCountries.NET.Benchmark` | BenchmarkDotNet benchmarks. |

## Commands

Run from the repository root with the .NET 11 SDK (pinned in `global.json`; CI reads it too).

```shell
dotnet build RESTCountries.NET.slnx --configuration Release
dotnet test RESTCountries.NET.slnx --configuration Release
dotnet run --project tools/RESTCountries.NET.DataGenerator                                       # regenerate data.json
dotnet run --project tools/RESTCountries.NET.DataGenerator -- --since v3.6.1 --summary changes.md  # summary since a release
dotnet run --project tools/RESTCountries.NET.DataGenerator -- --help                             # options
dotnet run -c Release --project tests/RESTCountries.NET.Benchmark -- --inProcess --filter "*"      # benchmarks
```

`--inProcess` is needed until a stable BenchmarkDotNet release recognises .NET 11.

The generator needs network access. It writes `data.json` only when the result is valid and different,
and prints a Markdown summary of the changes, compared with `data.json` on disk or, with `--since`, with
`data.json` at a git tag, branch or commit. Do not commit the summary file.

## Data pipeline

| Data | Source | Class |
| --- | --- | --- |
| Identity, names, translations, currencies, languages, geography | [mledoze/countries](https://github.com/mledoze/countries) (ODbL-1.0) | `Sources/MledozeSource` |
| Time zones (standard UTC offsets) | IANA tz database bundled with the NodaTime package | `Sources/TimeZoneSource` |
| Start of week | Unicode CLDR (Unicode-3.0) | `Sources/CldrWeekSource` |
| FIFA, car, continents, capital coordinates, postal codes, maps, Welsh/Indonesian translations | `curated.json` | `Sources/CuratedSource` |

Flow: `DatasetGenerator` loads all sources in parallel → `Building/DatasetBuilder` completes each
mledoze country → `Building/DatasetValidator` checks it → `Output/DatasetJson` writes it →
`Output/DatasetChanges` produces the summary.

Rules:

- Fix wrong upstream facts upstream (mledoze, CLDR...), not in the generator. When a wrong mledoze fact would reach
  a release, also add it to the `corrections` of that country in `curated.json`: they are merged into the mledoze
  entry (`null` removes a key). The generator stops when a correction is no longer needed.
- `curated.json` is never updated by a source. It is filled by hand; upstream values win when a source
  starts providing a field (for example translations). Its `timezones` fallback is
  only used for territories the tz database does not cover.
- Prefer an authoritative maintained source over curated data when one exists.
- Never use previous `data.json` values to fill missing facts.
- Never copy a value into `curated.json` without checking it against an outside source: UPU or Google
  libaddressinput for postal codes, GeoNames for capital coordinates, Wikidata for car signs and driving side,
  FIFA for country codes. Open map links to confirm they show the right country.
- When a value turns out wrong, check that field for every country, not only the reported one.
- A data review checks that the values are true, not only that the code works.
- Check review comments against a source before applying them; reviewers can be wrong too.
- A new source is one class in `Sources/` returning data keyed by `CountryCode`, plus an entry in
  `SourceData`, the docs table above, `README.md`, `nuget.md`, `CONTRIBUTING.md` and
  `THIRD-PARTY-NOTICES.md`.
- Do not use the hosted REST Countries API as a source: its terms forbid storing or redistributing the data.

## Library rules

- Keep **netstandard2.1** and the v3 public API. Model changes must be additive (new properties are
  fine; renames and removals are breaking).
- The **net10.0** target has the same public API and is marked AOT compatible (`IsAotCompatible`), so the build
  fails on code that would break in trimmed or Native AOT apps.
- Property JSON names match `data.json` through `[JsonPropertyName]`.
- The generator serializes the library's own `Country` model, so the output always matches it.
- `RestCountriesService` holds only the public API. Internal helpers live in `Data/`: `CountryData` loads
  `data.json` once with source-generated JSON (`Data/CountryJsonContext`) and indexes codes and names in
  dictionaries; `SortedCountryCache` caches sorted results per culture sort order. Keep public results
  identical: sorting uses the current culture, name searches `InvariantCultureIgnoreCase`, codes
  `OrdinalIgnoreCase`. Return read-only collections; never expose the shared arrays.
- Public parameters keep their non-nullable types (`string`, not `string?`); do not add null checks
  for them.
- When a change can affect loading, lookup or sorting speed, run the benchmark project before and after.

## Code style

The build uses Roslynator with `TreatWarningsAsErrors`; it must build with **zero warnings**.

- Never use `!`, neither for negation nor as the null-forgiving operator. Write `is false`, `is not`,
  `is not true`, `?? throw ...` or a pattern instead.
- Expression bodies (`=>`) only for short members, up to 3 lines; anything longer (switch
  expressions, LINQ pipelines, object initializers) uses a `{ }` body with `return`. Expression
  bodies always start on a new line:

  ```csharp
  public static string Version
      => Tzdb.TzdbVersion;
  ```

- A blank line before `return`, unless it is the first statement of its block.
- Store an awaited result in a named variable before passing it on
  (`var weekDataJson = await ...;` then `return ParseWeekStarts(weekDataJson);`).
- Deconstruct in a single declaration: `foreach (var (language, translation) in translations)`.
- An empty type body ends with `;`: `internal sealed partial class CountryJsonContext : JsonSerializerContext;`.

- Chained calls go one per line, each starting with `.`, as soon as there are two or more calls
  (a call followed by a Shouldly assertion can stay on one line in tests):

  ```csharp
  return DatasetChanges
      .Compare(baseline, current)
      .ToMarkdown(since, TimeZoneSource.Version);
  ```

- Local variables use `var`, with the type on the right: `var httpClient = new HttpClient();`, not
  `HttpClient httpClient = new();`. Write the type only where C# needs it, such as a collection
  expression (`HashSet<CountryCode> codes = [];`). The build enforces it (IDE0007) except for
  `T x = new()`, which no analyzer reports.
- Collection expressions over factory calls: `return [];`, `= [];`, `[.. items]` instead of `Array.Empty<T>()`,
  `new List<T>()` or `.ToList()`. The build enforces it (IDE0028, IDE0300-IDE0305). `var x = query.ToList();`
  stays: a collection expression cannot initialise a `var`.
- Descriptive names: `httpClient`, `cancellationToken`, `curated`; no abbreviations like `http` or `ct`,
  and no generic names like `root`, `json`, `entries` or `values`: say what it holds (`countriesJson`,
  `responseJson`, `valuesByCountry`). Methods say what they produce: `ParseCountries`,
  `ParseWeekStarts`, `FormatOffset`, not `Parse` or `Format`.
- Typed keys over strings: country lookups use `CountryCode`, years are `int`.
- Internal lookups that may find nothing use the Try pattern instead of returning `null`:
  `bool TryFindByCode(string countryCode, [NotNullWhen(true)] out Country? country)`, keeping the verb
  (`FindX` becomes `TryFindX`, `GetX` becomes `TryGetX`). The public API keeps its nullable `Get` methods.
- Keep it simple: no premature optimisation (no `stackalloc` or span tricks for small files), no
  unnecessary configuration (the default `HttpClient` is enough), no generic frameworks.
- Namespaces: file-scoped everywhere, the netstandard2.1 library included (repository `.editorconfig`).
  Library and tests use explicit usings.
- Generator: modern C# / .NET 11 — implicit usings, primary constructors,
  records, collection expressions, pattern matching, source-generated `System.Text.Json`
  (`GeneratorJsonContext`), `FrozenDictionary`, async I/O with cancellation. Command-line options use
  System.CommandLine (`GeneratorCommand`); external tools run through the .NET 11
  `Process.RunAndCaptureTextAsync` API (`GitHistory`).
- Code speaks for itself: no comments or XML docs in the generator and tests. Use names instead;
  comment only a non-obvious reason the code cannot express (for example why something is not disposed).
  The library keeps its XML docs: they are the NuGet IntelliSense.
- One main type per file, named after the file; small helper records go after it.
- Extension members (`extension(...)` blocks) live in an `Extensions/` folder and namespace, never in `Services/` or next to their callers.
- Tests: one test class per class under test (generator tests mirror its folders in
  `tests/RESTCountries.NET.Tests/DataGenerator/`, shared fixtures in `GeneratorTestData`),
  `Method_Should_Expected` or `Method_Behaviour` names, Shouldly assertions,
  parsers tested with inline sample payloads (no network in tests).
- Benchmarks: instance `[Benchmark]` methods in a public, non-static, non-sealed class (BenchmarkDotNet
  derives from it). CA1822 is turned off for the benchmark project only.

## Answering questions

- A question is not a change request. Check the recommended practice first (Microsoft/.NET docs,
  the library's own docs and samples), answer with what the sources say and a recommendation, and
  change code only when asked.

## CI and releases

- `ci.yml`: one .NET 11 job that builds the solution and runs all tests.
- `cd.yml`: on a GitHub release, tests, packs and publishes to NuGet.
- There is no scheduled data workflow. Before a release: run the generator, review the summary
  (especially **Review curated.json** lines), commit `data.json`, then bump `<Version>` in
  `src/RESTCountries.NET/RESTCountries.NET.csproj`. The published version comes from the release tag
  (`cd.yml` passes it to `dotnet pack`), so the two must match.
