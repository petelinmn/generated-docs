// Example: host startup order and background services.
// Module: csharp/13a-di-options-configuration-catalog (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Hosting"
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Examples;

public static class Hosting
{
    #region lifecycle
    public sealed class Trace { public List<string> Events { get; } = []; }

    public class Probe(Trace trace, string name) : IHostedLifecycleService
    {
        private Task Add(string step) { trace.Events.Add($"{name}.{step}"); return Task.CompletedTask; }
        public Task StartingAsync(CancellationToken ct) => Add("Starting");
        public Task StartAsync(CancellationToken ct) => Add("Start");
        public Task StartedAsync(CancellationToken ct) => Add("Started");
        public Task StoppingAsync(CancellationToken ct) => Add("Stopping");
        public Task StopAsync(CancellationToken ct) => Add("Stop");
        public Task StoppedAsync(CancellationToken ct) => Add("Stopped");
    }

    public sealed class First(Trace trace) : Probe(trace, "1");
    public sealed class Second(Trace trace) : Probe(trace, "2");

    public static async Task<IReadOnlyList<string>> LifecycleAsync()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton<Trace>().AddHostedService<First>().AddHostedService<Second>();
        using var host = builder.Build();
        await host.StartAsync();
        await host.StopAsync();
        return host.Services.GetRequiredService<Trace>().Events;
    }
    #endregion

    #region environment
    public interface IMissing;
    public sealed class NeedsMissing(IMissing missing) { public IMissing Missing => missing; }

    public static string Build(string environment)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { EnvironmentName = environment });
        builder.Logging.ClearProviders();
        builder.Services.AddSingleton<NeedsMissing>();
        try { using var host = builder.Build(); return "built"; }
        catch (AggregateException) { return "failed"; }
    }
    #endregion

    #region failure
    public sealed class Failing : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(20, stoppingToken);
            throw new InvalidOperationException("worker failed");
        }
    }

    public static async Task<bool> StopsOnFailureAsync()
    {
        var builder = Host.CreateApplicationBuilder();
        builder.Logging.ClearProviders();
        builder.Services.AddHostedService<Failing>();
        using var host = builder.Build();
        var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
        var stopping = new TaskCompletionSource();
        using var registration = lifetime.ApplicationStopping.Register(stopping.SetResult);
        await host.StartAsync();
        await stopping.Task.WaitAsync(TimeSpan.FromSeconds(10));
        return true;
    }
    #endregion
}
