using System.Text.Json;
using System.Text.Json.Serialization;

namespace RESTCountries.NET.DataGenerator;

[JsonConverter(typeof(Converter))]
internal readonly record struct CountryCode : IComparable<CountryCode>
{
    private CountryCode(string value)
        => Value = value;

    public string Value { get; }

    public static CountryCode Parse(string? value)
        => TryParse(value, out var code)
            ? code
            : throw new InvalidDataException($"'{value}' is not an ISO 3166-1 alpha-2 code.");

    public static bool TryParse(string? value, out CountryCode code)
    {
        if (value is [var first, var second] && char.IsAsciiLetterUpper(first) && char.IsAsciiLetterUpper(second))
        {
            code = new CountryCode(value);

            return true;
        }

        code = default;

        return false;
    }

    public int CompareTo(CountryCode other)
        => string.CompareOrdinal(Value, other.Value);

    public override string ToString()
        => Value;

    internal sealed class Converter : JsonConverter<CountryCode>
    {
        public override CountryCode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => Parse(reader.GetString());

        public override void Write(Utf8JsonWriter writer, CountryCode value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.Value);

        public override CountryCode ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => Parse(reader.GetString());

        public override void WriteAsPropertyName(Utf8JsonWriter writer, CountryCode value, JsonSerializerOptions options)
            => writer.WritePropertyName(value.Value);
    }
}
