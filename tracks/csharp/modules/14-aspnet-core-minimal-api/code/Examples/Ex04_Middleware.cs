// Example: middleware wraps the rest of the pipeline
// Module: csharp/14-aspnet-core-minimal-api (basics)
// Tests: dotnet test --filter "FullyQualifiedName~MiddlewareTests"
namespace Examples;

public static class TracingMiddleware
{
    public static void UseTracing(this IApplicationBuilder app, List<string> log) =>
        app.Use(async (ctx, next) =>
        {
            log.Add($"before {ctx.Request.Path}");
            await next(ctx);                               // the rest of the pipeline and the endpoint
            log.Add($"after {ctx.Response.StatusCode}");
        });
}
