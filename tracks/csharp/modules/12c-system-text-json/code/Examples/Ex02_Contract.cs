// Example: a strict input contract - required members, no unknown members, no nulls where not allowed.
// Module: csharp/12c-system-text-json (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Contract"
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Examples;

#region contract
public sealed class CreateUser
{
    public required string Name { get; init; }

    [JsonPropertyName("e_mail")]
    public required string Email { get; init; }

    public int? Age { get; init; }
}

public static class Strict
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        NumberHandling = JsonNumberHandling.Strict,
    };

    public static CreateUser Read(string json) =>
        JsonSerializer.Deserialize<CreateUser>(json, Options) ?? throw new JsonException("Body is null");
}
#endregion
