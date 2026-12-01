// Example: a custom converter for a value object.
// Module: csharp/12c-system-text-json (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Converter"
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

#region converter
[JsonConverter(typeof(MoneyConverter))]
public readonly record struct Money(decimal Amount, string Currency);

public sealed class MoneyConverter : JsonConverter<Money>
{
    public override Money Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.TokenType == JsonTokenType.String ? reader.GetString()! : throw new JsonException();
        var parts = text.Split(' ');
        return parts.Length == 2 && decimal.TryParse(parts[0], NumberStyles.Number, CultureInfo.InvariantCulture, out var amount)
            ? new Money(amount, parts[1])
            : throw new JsonException($"Not money: {text}");
    }

    public override void Write(Utf8JsonWriter writer, Money value, JsonSerializerOptions options) =>
        writer.WriteStringValue(string.Create(CultureInfo.InvariantCulture, $"{value.Amount} {value.Currency}"));
}
#endregion
