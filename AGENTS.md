# RESTCountries.NET

Offline .NET library with data about every country, published to NuGet. A generator in `tools/` builds the embedded
data from maintained open sources. `CONTRIBUTING.md` explains where each field comes from and how to fix it.

## Commands

Run from the repository root with the .NET 11 SDK.

```shell
dotnet build RESTCountries.NET.slnx --configuration Release
dotnet test RESTCountries.NET.slnx --configuration Release
dotnet run --project tools/RESTCountries.NET.DataGenerator                                         # regenerate data.json
dotnet run --project tools/RESTCountries.NET.DataGenerator -- --since v3.7.0 --summary changes.md  # also list the changes since a release
dotnet run -c Release --project tests/RESTCountries.NET.Benchmark -- --inProcess --filter "*"
```

- The build treats warnings as errors and checks part of the code style, so build before you finish.
- The generator needs network access. Do not commit the summary file.
- The benchmarks need `--inProcess` until a stable BenchmarkDotNet release recognises .NET 11.

## Country data

- `src/RESTCountries.NET/Data/data.json` is generated, so a manual edit is lost at the next run. Change the generator
  or `curated.json` instead.
- Report wrong upstream facts upstream (mledoze, CLDR...), so that everyone gets the fix. If a wrong mledoze fact would
  reach a release, also add it to that country's `corrections` in `curated.json`.
- Use `curated.json` only for facts that no maintained source provides, because nothing updates it.
- Check every value you add to `curated.json` against an outside source: UPU or Google libaddressinput for postal codes,
  GeoNames for capital coordinates, Wikidata for car signs and driving side, FIFA for country codes. Open map links to
  confirm they show the right country.
- Do not fill missing facts from an older `data.json`: that is how wrong values got into `curated.json` before.
- When a value turns out wrong, check that field for every country. The same mistake is often in several of them.
- A data review checks that the values are true, not only that the code works.
- Check review comments against a source before applying them, because reviewers can be wrong too.
- Do not use the hosted REST Countries API as a source: its terms forbid storing or redistributing the data.
- A new source also needs an entry in `README.md`, `nuget.md`, `CONTRIBUTING.md` and `THIRD-PARTY-NOTICES.md`.

## Library

- Keep `netstandard2.1` and the v3 public API, because existing apps depend on them. New properties are fine; renames
  and removals are breaking changes.
- The `net10.0` target has the same public API. It is marked AOT compatible, so the build fails on code that would break
  in trimmed or Native AOT apps.
- All callers share data that is loaded once, so return read-only collections and never the internal arrays.
- Public parameters stay non-nullable (`string`, not `string?`) and get no null checks: a nullable type would tell
  callers that `null` is allowed.
- Name searches use `InvariantCultureIgnoreCase`, codes `OrdinalIgnoreCase`, and sorting the current culture. A change
  here silently alters the results that apps get.
- `RestCountriesService` holds only the public API. Internal helpers go in `Data/`, extension members in `Extensions/`.
- Run the benchmarks before and after a change that can affect loading, lookup or sorting speed.

## Code style

The build does not check these:

- Do not use `!`, neither for negation nor as the null-forgiving operator, because it is easy to miss when reading.
  Write `is false`, `is not`, `?? throw ...` or a pattern.
- Use `=>` bodies only for members of up to 3 lines, with `=>` on its own line. Longer members use `{ }` and `return`.
- Put a blank line before `return`, unless it is the first statement of its block.
- With two or more chained calls, put each call on its own line, starting with `.`.
- Write `var httpClient = new HttpClient();`, not `HttpClient httpClient = new();`.
- Store an awaited result in a named variable before passing it on.
- Deconstruct in a single declaration: `foreach (var (language, translation) in translations)`.
- Names say what they hold or produce: `httpClient`, `countriesJson`, `ParseWeekStarts`, not `http`, `json` or `Parse`.
- Country lookups in the generator use `CountryCode` keys, not strings, so that an invalid code cannot get in.
- One main type per file, named after the file. Small helper records go after it.
- Internal lookups that may find nothing use the Try pattern (`TryFindByCode`). The public API keeps its nullable `Get`
  methods.
- No comments or XML docs in the generator and tests: use better names. Comment only a reason the code cannot show. The
  library keeps its XML docs, because they are the IntelliSense that NuGet users see.
- Keep it simple: no premature optimisation, unnecessary configuration or generic frameworks.
- Tests use Shouldly and inline sample data, never the network.

## Working together

- A question is not a change request. Check the official docs first, answer with a recommendation, and change code only
  when asked.

## Releases

1. Run the generator, review the summary (especially the **Review curated.json** lines) and commit `data.json`.
2. Set `<Version>` in `src/RESTCountries.NET/RESTCountries.NET.csproj` to the version of the release tag. `cd.yml`
   publishes the version from the tag, so the two must match.
3. Publish the GitHub release. As a pre-release, it only checks the NuGet login; as a full release, it publishes to
   NuGet, where a version can never be replaced.
