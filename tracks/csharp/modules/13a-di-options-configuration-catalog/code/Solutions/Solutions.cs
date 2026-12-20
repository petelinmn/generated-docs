// Solutions for the exercises.
// Module: csharp/13a-di-options-configuration-catalog
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Solutions;

#region decorate
public static class DecorateExtensions
{
    public static IServiceCollection Decorate<TService, TDecorator>(this IServiceCollection services)
        where TService : class
        where TDecorator : class, TService
    {
        var index = services.ToList().FindLastIndex(d => d.ServiceType == typeof(TService) && !d.IsKeyedService);
        if (index < 0) throw new InvalidOperationException($"{typeof(TService).Name} is not registered.");
        var inner = services[index];

        services[index] = new ServiceDescriptor(typeof(TService), provider =>
        {
            var instance = inner.ImplementationInstance
                ?? inner.ImplementationFactory?.Invoke(provider)
                ?? ActivatorUtilities.CreateInstance(provider, inner.ImplementationType!);
            return ActivatorUtilities.CreateInstance<TDecorator>(provider, instance);
        }, inner.Lifetime);
        return services;
    }
}
#endregion

#region scan
public static class ScanExtensions
{
    public static IServiceCollection AddImplementationsOf<TService>(this IServiceCollection services,
        Assembly assembly, ServiceLifetime lifetime = ServiceLifetime.Transient)
    {
        var types = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false } && t.IsAssignableTo(typeof(TService)))
            .OrderBy(t => t.FullName, StringComparer.Ordinal);      // deterministic order

        foreach (var type in types)
            services.Add(new ServiceDescriptor(typeof(TService), type, lifetime));
        return services;
    }
}
#endregion

#region router
public interface IPaymentProvider { string Charge(decimal amount); }

public sealed class CardPayments : IPaymentProvider { public string Charge(decimal amount) => $"card:{amount}"; }
public sealed class CashPayments : IPaymentProvider { public string Charge(decimal amount) => $"cash:{amount}"; }

public sealed class PaymentRouter(IServiceProvider services)
{
    public string Charge(string method, decimal amount)
    {
        var provider = services.GetKeyedService<IPaymentProvider>(method)
            ?? throw new ArgumentException($"Unknown payment method '{method}'.", nameof(method));
        return provider.Charge(amount);
    }

    public static IServiceCollection Register(IServiceCollection services) => services
        .AddKeyedSingleton<IPaymentProvider, CardPayments>("card")
        .AddKeyedSingleton<IPaymentProvider, CashPayments>("cash")
        .AddSingleton<PaymentRouter>();
}
#endregion

#region lines-provider
public sealed class LinesSource(Func<string> read) : IConfigurationSource
{
    public LinesProvider? Provider { get; private set; }
    public IConfigurationProvider Build(IConfigurationBuilder builder) => Provider = new LinesProvider(read);
}

public sealed class LinesProvider(Func<string> read) : ConfigurationProvider
{
    public override void Load()
    {
        var data = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in read().Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.StartsWith('#')) continue;
            var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
            if (parts.Length != 2) throw new FormatException($"Bad line: {line}");
            data[parts[0].Replace("__", ConfigurationPath.KeyDelimiter)] = parts[1];
        }
        Data = data;                     // swap the whole dictionary only after a successful parse
    }

    public void Refresh() { Load(); OnReload(); }
}
#endregion

#region cross-field
public sealed class PoolOptions
{
    public int Min { get; set; }
    public int Max { get; set; } = 10;
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);
}

public sealed class PoolValidator : IValidateOptions<PoolOptions>
{
    public ValidateOptionsResult Validate(string? name, PoolOptions o)
    {
        var errors = new ValidateOptionsResultBuilder();
        if (o.Min < 0) errors.AddError("Min must not be negative.");
        if (o.Max < 1) errors.AddError("Max must be positive.");
        if (o.Min > o.Max) errors.AddError($"Min ({o.Min}) must not exceed Max ({o.Max}).");
        if (o.Timeout <= TimeSpan.Zero) errors.AddError("Timeout must be positive.");
        return errors.Build();
    }
}
#endregion

#region distinct-change
public static class MonitorExtensions
{
    // File watchers may report one edit several times; report only real value changes.
    public static IDisposable OnDistinctChange<TOptions, TKey>(this IOptionsMonitor<TOptions> monitor,
        Func<TOptions, TKey> key, Action<TOptions> changed)
    {
        var gate = new Lock();
        var last = key(monitor.CurrentValue);
        return monitor.OnChange((value, name) =>
        {
            if (name != Options.DefaultName) return;
            var next = key(value);
            lock (gate)
            {
                if (EqualityComparer<TKey>.Default.Equals(last, next)) return;
                last = next;
            }
            changed(value);
        })!;
    }
}
#endregion
