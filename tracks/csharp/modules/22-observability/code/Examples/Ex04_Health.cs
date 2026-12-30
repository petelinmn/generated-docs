// Example: liveness and readiness endpoints
// Module: csharp/22-observability (basics)
// Tests: dotnet test --filter "FullyQualifiedName~HealthTests"
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Examples;

public sealed class DatabaseState { public bool IsUp { get; set; } = true; }

public static class Health
{
    public static void AddShopHealth(this IServiceCollection services, DatabaseState db) =>
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy("ok"), tags: ["live"])
            .AddCheck("db", () => db.IsUp ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy("db down"),
                tags: ["ready"]);

    public static void MapShopHealth(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = r => r.Tags.Contains("live") });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = r => r.Tags.Contains("ready") });
    }
}
