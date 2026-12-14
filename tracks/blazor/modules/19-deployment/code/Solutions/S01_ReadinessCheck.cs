// Solution: exercise 1 - a readiness check that can be switched off before a shutdown.
// Module: blazor/19-deployment (exercises)
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Solutions;

public sealed class S01_ReadinessCheck : IHealthCheck
{
    private volatile bool draining;

    public void StartDraining() => draining = true;

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default) =>
        Task.FromResult(draining
            ? HealthCheckResult.Unhealthy("draining")
            : HealthCheckResult.Healthy());
}
