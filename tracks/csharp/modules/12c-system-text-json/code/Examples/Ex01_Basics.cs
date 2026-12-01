// Example: one shared options instance for serialization and deserialization.
// Module: csharp/12c-system-text-json (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Basics"
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

#region basics
public sealed record Order(int Id, string Customer, OrderStatus Status);

public enum OrderStatus { New, Paid }

public static class Json
{
    // Options cache type metadata: create once and reuse.
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public static string Write(Order order) => JsonSerializer.Serialize(order, Options);

    public static Order? Read(string json) => JsonSerializer.Deserialize<Order>(json, Options);
}
#endregion
