// Example: a first application: routes and route parameters
// Module: csharp/14-aspnet-core-minimal-api (basics)
// Tests: dotnet test --filter "FullyQualifiedName~HelloTests"
namespace Examples;

public static class HelloEndpoints
{
    public static void MapHello(this IEndpointRouteBuilder app)
    {
        app.MapGet("/", () => "hello");                                   // GET /  → text
        app.MapGet("/hello/{name}", (string name) => $"hello {name}");    // route parameter
        app.MapGet("/items/{id:int}", (int id) => $"item {id}");          // the constraint rejects non-numbers
    }
}
