// Example: source-generated metadata, usable with trimming and Native AOT.
// Module: csharp/12c-system-text-json (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Generated"
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

#region sourcegen
public sealed record Point(int X, int Y);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Point))]
public sealed partial class AppJsonContext : JsonSerializerContext;

public static class Generated
{
    public static string Write(Point point) => JsonSerializer.Serialize(point, AppJsonContext.Default.Point);
}
#endregion
