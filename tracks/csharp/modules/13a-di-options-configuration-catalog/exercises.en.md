---
title: "Exercises: DI, Options and Configuration catalog"
lang: en
track: csharp
kind: module
doc: exercises
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, keyed-services, configuration-providers, options-pattern, options-validation]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# Exercises: DI, Options and Configuration catalog

🌐 [Русский](exercises.ru.md) · **English**

> Solutions and tests: [Solutions.cs](code/Solutions/Solutions.cs), `dotnet test --filter "FullyQualifiedName~Solutions"`.

## 1. 🟢 A `Decorate` extension

**Task:** `services.Decorate<TService, TDecorator>()` replaces the last non-keyed registration of `TService` with a decorator that receives the previous implementation in its constructor. The lifetime is kept. If the service is not registered — `InvalidOperationException`. Two calls in a row nest the decorators.

<details><summary>Hint</summary>

Find the descriptor by index and replace it with a new `ServiceDescriptor` with a factory. Take the previous instance from `ImplementationInstance`, `ImplementationFactory`, or create it with `ActivatorUtilities.CreateInstance`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The test checks that `Decorate` twice gives `[[x]]` and the singleton stays one object.

</details>

## 2. 🟢 Register all implementations from an assembly

**Task:** `services.AddImplementationsOf<TService>(assembly, lifetime)` registers all non-abstract non-generic classes of the assembly that implement `TService`, in a deterministic order.

<details><summary>Hint</summary>

`assembly.GetTypes()` filtered by `IsClass && !IsAbstract && !IsGenericTypeDefinition && IsAssignableTo(typeof(TService))`, sorted by `FullName`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

</details>

## 3. 🟡 A payment router on keyed services

**Task:** `PaymentRouter.Charge(method, amount)` calls the `IPaymentProvider` implementation registered under the key `method`. An unknown key — `ArgumentException`.

<details><summary>Hint</summary>

`IServiceProvider.GetKeyedService<IPaymentProvider>(method)` returns `null` if there is no key.

</details>

<details><summary>Solution</summary>

```csharp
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
```

Here `IServiceProvider` is injected deliberately: the key is known only at runtime.

</details>

## 4. 🟡 A custom configuration provider

**Task:** `LinesSource(Func<string> read)` parses `key=value` lines (comments `#`, `__` as `:`). The `Refresh` method rereads the data and notifies subscribers. A bad line — `FormatException`, and the old values are kept.

<details><summary>Hint</summary>

Derive from `ConfigurationProvider`, build the new dictionary separately and assign `Data` only after a successful parse.

</details>

<details><summary>Solution</summary>

```csharp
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
```

</details>

## 5. 🟡 Cross-field validation

**Task:** `PoolValidator : IValidateOptions<PoolOptions>` returns **all** errors at once: `Min >= 0`, `Max >= 1`, `Min <= Max`, `Timeout > 0`.

<details><summary>Hint</summary>

`ValidateOptionsResultBuilder.AddError` and `Build`.

</details>

<details><summary>Solution</summary>

```csharp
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
```

</details>

## 6. 🔴 `OnChange` without repeats

**Task:** the extension `monitor.OnDistinctChange(key, handler)` calls `handler` only when the value `key(options)` has really changed (for the default name), and returns an `IDisposable` for unsubscribing.

<details><summary>Hint</summary>

Remember the key when subscribing and compare in the handler under a `Lock`: notifications can come from different threads.

</details>

<details><summary>Solution</summary>

```csharp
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
```

The test sets `1 → 2 → 2 → 3` and gets `[2, 3]`. The real cause of repeats is a file watcher that reports one write twice ([gotcha](expert.en.md#onchange-may-arrive-twice)).

</details>
