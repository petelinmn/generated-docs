// Example: callbacks, contract modifiers, converter factories and per-member settings.
// Module: csharp/12c-system-text-json (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Other"
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Examples;

#region callbacks
public sealed class Range : IJsonOnDeserialized
{
    public int From { get; set; }
    public int To { get; set; }

    public void OnDeserialized()
    {
        if (From > To) throw new JsonException("From must not exceed To");
    }
}
#endregion

#region modifier
public sealed record Account(string Login, string Password);

public static class Contracts
{
    // Removes a property from the contract without touching the type.
    public static readonly JsonSerializerOptions HidePasswords = new()
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers =
            {
                static info =>
                {
                    for (var i = info.Properties.Count - 1; i >= 0; i--)
                        if (info.Properties[i].Name == "Password") info.Properties.RemoveAt(i);
                },
            },
        },
    };
}
#endregion

#region factory
public readonly record struct Id<T>(int Value);

// One factory serves Id<User>, Id<Order> and every other closed type.
public sealed class IdConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type type) =>
        type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Id<>);

    public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(typeof(IdConverter<>).MakeGenericType(type.GenericTypeArguments))!;

    private sealed class IdConverter<T> : JsonConverter<Id<T>>
    {
        public override Id<T> Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) =>
            new(reader.GetInt32());

        public override void Write(Utf8JsonWriter writer, Id<T> value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(value.Value);
    }
}
#endregion

#region members
public sealed class Settings
{
    [JsonRequired]
    public string Name { get; set; } = "";

    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
    public int Port { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Retries { get; set; }

    // Filled in place instead of being replaced, so a getter-only list works.
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public List<string> Tags { get; } = ["default"];
}

public sealed class Temperature
{
    [JsonConstructor]
    public Temperature(double celsius) => Celsius = celsius;

    public Temperature() { }

    public double Celsius { get; }
}
#endregion

#region preserve
public sealed class Employee
{
    public string Name { get; set; } = "";
    public Employee? Manager { get; set; }
}

public static class References
{
    // Writes $id and $ref, so identity and cycles survive a round trip.
    public static readonly JsonSerializerOptions Preserve = new() { ReferenceHandler = ReferenceHandler.Preserve };
}
#endregion
