# Code review

## Focus on
- Bugs, wrong country data, breaking changes to the public API, and missing tests for new behaviour.

## Do not comment on
- Code style: the build enforces it with zero warnings.
- Missing null checks on non-nullable public parameters: this is intentional.
- Returned `Country` objects being editable: this is part of the v3 API.

## Data
- `src/RESTCountries.NET/Data/data.json` is generated. Comment on the generator or `curated.json` instead.
- Capitals follow mledoze/countries. Wrong upstream facts are reported there.
