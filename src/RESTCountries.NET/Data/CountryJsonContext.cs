using System.Text.Json.Serialization;

using RESTCountries.NET.Models;

namespace RESTCountries.NET.Data;

[JsonSerializable(typeof(Country[]))]
internal sealed partial class CountryJsonContext : JsonSerializerContext;
