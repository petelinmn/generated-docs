// Example: the generic host with a background service
// Module: csharp/13-di-config-logging (basics)
// Tests: dotnet test --filter "FullyQualifiedName~HostTests"
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Examples;

public class Worker(IClock clock, IHostApplicationLifetime lifetime, List<DateTime> ticks) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();
        ticks.Add(clock.Now);
        lifetime.StopApplication();                       // the sample does one tick and stops the host
    }
}

public static class HostDemo
{
    public static async Task<int> RunOnceAsync(CancellationToken ct)
    {
        var ticks = new List<DateTime>();
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton<IClock, SystemClock>();      // register services
        builder.Services.AddSingleton(ticks);
        builder.Services.AddHostedService<Worker>();               // a background service
        using var host = builder.Build();
        await host.RunAsync(ct);                                   // returns when the application is stopped
        return ticks.Count;
    }
}
