// Example: query string parameters with defaults
// Module: csharp/14-aspnet-core-minimal-api (basics)
// Tests: dotnet test --filter "FullyQualifiedName~SearchTests"
namespace Examples;

public static class SearchEndpoints
{
    public static void MapSearch(this IEndpointRouteBuilder app) =>
        app.MapGet("/search", (string? q, int page = 1) => $"q={q ?? "-"} page={page}");
}
