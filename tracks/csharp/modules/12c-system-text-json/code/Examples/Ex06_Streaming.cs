// Example: reading a huge JSON array item by item, and inspecting unknown JSON.
// Module: csharp/12c-system-text-json (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Streaming"
using System.Text.Json;

namespace Examples;

#region streaming
public static class Streaming
{
    public static async Task<long> SumAsync(Stream utf8Json, CancellationToken token = default)
    {
        long sum = 0;
        await foreach (var number in JsonSerializer.DeserializeAsyncEnumerable<long>(utf8Json, cancellationToken: token))
            sum += number;
        return sum;
    }

    public static string? FindType(string json)
    {
        // JsonDocument rents pooled memory, so it must be disposed.
        using var document = JsonDocument.Parse(json);
        return document.RootElement.TryGetProperty("type", out var type) ? type.GetString() : null;
    }
}
#endregion
