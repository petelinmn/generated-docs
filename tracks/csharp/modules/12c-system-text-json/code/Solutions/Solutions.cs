// Solutions to the exercises.
// Module: csharp/12c-system-text-json (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Solutions;

#region redact
// Exercise 1: hide values of sensitive properties at any depth.
public static class Redactor
{
    public static string Redact(string json, params string[] names)
    {
        var root = JsonNode.Parse(json);
        Walk(root, names);
        return root?.ToJsonString() ?? "null";
    }

    private static void Walk(JsonNode? node, string[] names)
    {
        if (node is JsonObject obj)
            foreach (var (name, child) in obj.ToList())
            {
                if (names.Contains(name, StringComparer.OrdinalIgnoreCase)) obj[name] = "***";
                else Walk(child, names);
            }
        else if (node is JsonArray array)
            foreach (var child in array) Walk(child, names);
    }
}
#endregion

#region extra
// Exercise 2: keep properties the model does not know about.
public sealed class Envelope
{
    public string Type { get; set; } = "";

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }
}
#endregion

#region unix
// Exercise 3: a converter between DateTimeOffset and Unix seconds.
public sealed class UnixSecondsConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        DateTimeOffset.FromUnixTimeSeconds(reader.GetInt64());

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(value.ToUnixTimeSeconds());
}
#endregion
