---
title: "DI, Options and Configuration catalog: expert"
lang: en
track: csharp
kind: module
doc: expert
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-provider, call-site, options-factory, configuration-providers, change-token, source-generator, interview-questions]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# DI, Options and Configuration catalog: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced level](advanced.en.md), [13 · DI, configuration, logging: expert](../13-di-config-logging/expert.en.md) · **Time:** ~4 h

How the container resolves services, how Options and configuration providers work, what source generators give; what it costs; an API reference; gotchas with verified output; code review; interview questions. The numbers were measured on .NET 11.0.1, x64, Windows 11, Release build.

## Under the hood

### Resolving a service

`ServiceCollection` is a list of `ServiceDescriptor`s. `BuildServiceProvider` builds a `ServiceProvider` in which the resolution engine `DynamicServiceProviderEngine` lives (verified by reflection).

```mermaid
flowchart LR
  R["GetService(type)"] --> A{"accessor cached?"}
  A -- no --> C["CallSiteFactory: CallSite tree"]
  C --> W["first call: walk the tree with reflection"]
  W --> J["after the second: compile to IL in the background"]
  A -- yes --> D["invoke the delegate"]
  J --> D
```

A `CallSite` is a creation plan: a constructor and the plans of its parameters, a factory, a constant or an enumerable. It is built once per service and cached. Verified by reflection: after the first resolution the cache holds a plan walker, after the second it is replaced with a compiled method. That is why the first resolution is noticeably more expensive than the following ones.

On .NET 11 the delegate in the accessor cache was inspected after each resolution: after the first it is a closure of `RealizeService` (the plan is walked with reflection), after the second it is a method built by `ILEmitResolverBuilder` (its target is `ILEmitResolverBuilderRuntimeContext`), and it stays so afterwards. The threshold is an implementation detail and may change between versions; where dynamic code generation is unavailable (Native AOT), the IL step cannot happen.

Dependencies are checked when the plan is built: a cycle `A → B → A` errors on the first resolution, and `ValidateOnBuild` builds all plans in advance. Factories `sp => …` cannot be checked: verified that `ValidateOnBuild` passes a factory registration in which a service is missing.

### Open generics and constraints

For an open registration `IRepo<>` with the constraint `where T : struct`:

| Request for `IRepo<string>` | Result (verified) |
|---|---|
| `GetServices` | the unfit registration is skipped |
| `GetService`, a single registration | `ArgumentException`: the constraint is violated |
| `GetService`, the last registration is unfit | the same exception, even if a fit one exists earlier |

### Options inside

```mermaid
flowchart LR
  F["OptionsFactory.Create(name)"] --> N["new T()"]
  N --> C["all IConfigureOptions in order"]
  C --> P["all IPostConfigureOptions"]
  P --> V["all IValidateOptions"]
  V --> M["IOptionsMonitorCache"]
```

- `IOptions<T>` is a singleton (`OptionsManager<T>`) with its own cache: the value is created once.
- `IOptionsSnapshot<T>` is scoped: **every scope anew** creates the object and runs the whole chain, including binding.
- `IOptionsMonitor<T>` is a singleton with a shared `IOptionsMonitorCache<T>`; it subscribes to `IOptionsChangeTokenSource<T>` and removes the needed name from the cache on a change.
- `IOptionsFactory<T>` creates a new object on every call; `Options.Create(value)` wraps a ready object — handy in tests.

Verified: `IOptionsMonitorCache<T>.TryRemove(name)` makes the monitor create the object again; a mutation of `IOptions<T>.Value` is visible to everyone because the object is one.

### A custom configuration provider

`ConfigurationBuilder` holds the sources; `Build` turns each into a provider and calls `Load`. The root looks for a key by walking the providers **from the end**. A provider is a `Data` dictionary and a `Load` method; a change is announced by calling `OnReload`:

```csharp
public sealed class Store
{
    private readonly Dictionary<string, string?> _values = new(StringComparer.OrdinalIgnoreCase);
    public event Action? Changed;
    public IReadOnlyDictionary<string, string?> Values => _values;
    public void Set(string key, string value) { _values[key] = value; Changed?.Invoke(); }
}

public sealed class StoreSource(Store store) : IConfigurationSource
{
    public IConfigurationProvider Build(IConfigurationBuilder builder) => new StoreProvider(store);
}

public sealed class StoreProvider : ConfigurationProvider
{
    private readonly Store _store;

    public StoreProvider(Store store)
    {
        _store = store;
        _store.Changed += () => { Load(); OnReload(); };   // OnReload fires the change token
    }

    public override void Load() => Data = new Dictionary<string, string?>(_store.Values, StringComparer.OrdinalIgnoreCase);
}
```

```csharp
public static (string? First, string? Second, int Changes) Watch()
{
    var store = new Store();
    store.Set("Feature:Color", "red");
    var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new StoreSource(store)).Build();

    var changes = 0;
    using var subscription = ChangeToken.OnChange(config.GetReloadToken, () => changes++);

    var first = config["Feature:Color"];
    store.Set("Feature:Color", "blue");
    return (first, config["Feature:Color"], changes);
}

public static (int AfterSet, int AfterReload) IndexerDoesNotNotify()
{
    var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
    var changes = 0;
    using var subscription = ChangeToken.OnChange(config.GetReloadToken, () => changes++);
    config["Key"] = "value";                 // writes to providers, raises nothing
    var afterSet = changes;
    config.Reload();
    return (afterSet, changes);
}
```

`ChangeToken.OnChange` subscribes to a token and re-registers after each firing; dispose the result to unsubscribe. Writing through the indexer changes the value in the providers but notifies nobody — verified.

`ConfigurationManager` (`builder.Configuration` in the host) is both `IConfiguration` and `IConfigurationBuilder`: sources can be changed after reading, and the change is reflected in the values at once.

### Default sources of the host

The order of sources of `Host.CreateApplicationBuilder` in the `Development` environment (obtained by enumerating `Sources`, later is stronger):

| Order | Source |
|---|---|
| 1 | in-memory values and `DOTNET_*` variables |
| 2 | command-line arguments (for host settings) |
| 3 | `appsettings.json` |
| 4 | `appsettings.Development.json` |
| 5 | `<application>.settings.json` and `<application>.settings.Development.json` (.NET 11) |
| 6 | user secrets (if the assembly has `UserSecretsId`) |
| 7 | environment variables without a prefix |
| 8 | command-line arguments |

The JSON files are `optional: true` and `reloadOnChange: true`.

Verified with `UserSecretsId` set: `secrets.json` (`optional: true`, `reloadOnChange: true`) comes right after the `<application>.settings.*` files and before environment variables without a prefix.

### Source generators

| Generator | How to enable | What it gives |
|---|---|---|
| configuration binding | `<EnableConfigurationBindingGenerator>true</EnableConfigurationBindingGenerator>` | `Get<T>`, `Bind`, `Configure` without reflection; needed for AOT |
| options validation | the `[OptionsValidator]` attribute on a class | `Validate` from attributes without reflection |

The binding generator intercepts calls at compile time: the code does not change, and the measurements (below) show a speed-up of 8–13 times.

### Cost

Measurements: hundreds of thousands to millions of iterations after warm-up; memory — `GC.GetTotalAllocatedBytes(precise: true)`. The numbers depend on the machine, look at the order of magnitude.

| Operation | Time | Allocated |
|---|---|---|
| `GetService` singleton | 61 ns | 0 |
| `GetService` scoped (inside a scope) | 167 ns | 0 |
| `GetService` transient / a graph of three | 105 / 142 ns | 24 / 88 B |
| `GetKeyedService` singleton | 56 ns | 0 |
| `IEnumerable<T>` of 10 singletons | 39 ns | 0 |
| `CreateScope` + `Dispose` | 235 ns | 128 B |
| the same + one scoped | 339 ns | 336 B |
| `ActivatorUtilities.CreateInstance` / `CreateFactory` | 896 / 245 ns | 88 B |
| `IOptions<T>.Value` / `IOptionsMonitor<T>.CurrentValue` | ~70 / ~100 ns | 0 |
| `IOptionsSnapshot<T>` (a new scope, 3 properties) | 28 µs | 3.3 KB |
| the same with the binding generator | 3.2 µs | 2.3 KB |
| `config["App:Port"]` / `GetValue<int>` | 45 / 340 ns | 0 / 64 B |
| `GetValue<int>` with the generator | 117 ns | 40 B |
| `Get<T>()` of three properties: without / with the generator | 23 / 1.8 µs | 2.2 / 1.2 KB |
| `BuildServiceProvider` for 20 registrations | 10 µs | 8 KB |

The main takeaway: resolving services is almost free, and **configuration binding** is what is expensive. `IOptionsSnapshot` binds anew in every scope, that is, on every request; if settings do not have to change on the fly, take `IOptions`, and if they must — `IOptionsMonitor`, or enable the generator.

## Reference

### `IServiceCollection`

| Method | Purpose |
|---|---|
| `AddSingleton` / `AddScoped` / `AddTransient` | registration by type, factory, instance (singleton only) |
| `AddKeyedSingleton` / `…Scoped` / `…Transient` | the same with a key |
| `TryAdd*`, `TryAddEnumerable`, `Replace`, `RemoveAll`, `RemoveAllKeyed` | managing the list |
| `AddHostedService<T>` | a background service |
| `AddOptions<T>(name)`, `AddOptionsWithValidateOnStart<T>` | `OptionsBuilder<T>` |
| `Configure<T>`, `ConfigureAll<T>`, `PostConfigure<T>` | configuring Options |
| `ConfigureHttpClientDefaults`, `AddHttpClient` | from the `Microsoft.Extensions.Http` package |

### `IServiceProvider` and helpers

| Method | If there is no service |
|---|---|
| `GetService<T>` | `null` |
| `GetRequiredService<T>` | `InvalidOperationException` |
| `GetServices<T>` | an empty sequence |
| `GetKeyedService<T>(key)` / `GetRequiredKeyedService<T>(key)` | `null` / the `No keyed service for type …` exception |
| `IServiceProviderIsService.IsService(type)` | `false`; `true` for `IServiceProvider`, `IServiceScopeFactory`, `IEnumerable<T>` |

### `ServiceProviderOptions`

| Property | Default | What it does |
|---|---|---|
| `ValidateScopes` | `false` (`true` in the host's `Development`) | forbids scoped from the root |
| `ValidateOnBuild` | `false` (`true` in the host's `Development`) | builds all plans when the provider is built |

### `BinderOptions`

| Property | Default | What it does |
|---|---|---|
| `ErrorOnUnknownConfiguration` | `false` | an error on an extra key |
| `BindNonPublicProperties` | `false` | bind properties with a non-public `set` |

### Exceptions

| Situation | Exception |
|---|---|
| an unresolvable dependency | `InvalidOperationException: Unable to resolve service for type …` |
| the same with `ValidateOnBuild` | `AggregateException` |
| scoped from a singleton with the checks | `InvalidOperationException: Cannot consume scoped service …` |
| a request after the provider is disposed | `ObjectDisposedException` |
| a value does not convert to the type | `InvalidOperationException: Failed to convert configuration value …` |
| not all `record` parameters are in the configuration | `InvalidOperationException: Cannot create instance of type …` |
| options validation failed | `OptionsValidationException` (`Failures`) |

## Gotchas

### Lists are appended, not replaced

```csharp
var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["Tags:0"] = "x", ["Tags:1"] = "y" }).Build();
var holder = new ListHolder(); config.Bind(holder);
Console.WriteLine(string.Join(",", holder.Tags));   // List<string> Tags = ["default"]
```

Output: `default,x,y`. The same for arrays and `IReadOnlyList<string>`. Set a default via `PostConfigure` or with an empty list.

### A `record` requires values for all parameters

`config.Get<Retry>()` for `record Retry(int Count, TimeSpan Delay)` without the `Delay` key throws `Cannot create instance of type 'Retry' because parameter 'Delay' has no matching config`. A class property would silently keep its default.

### `OnChange` may arrive twice

With `reloadOnChange: true` one file write in the measurement called `OnChange` twice. The handler must be idempotent or compare values ([exercise 6](exercises.en.md)).

### An invalid reload

If the updated file fails `Validate`, the monitor does not call `OnChange`, and the next `CurrentValue` throws `OptionsValidationException`. A broken JSON (`{ broken`) in the measurement gave `cfg["Port"] = null`, while the monitor kept the previous value `1`; after the file was fixed it got the new one. The application does not crash in either case.

### `GetDebugView` prints secrets

```csharp
Console.WriteLine(config.GetDebugView());                                                        // Password=s3cret
Console.WriteLine(config.GetDebugView(c => c.Key.Contains("Password") ? "***" : c.Value ?? "")); // Password=***
```

Never write `GetDebugView` to a log without masking.

### `AddKeyPerFile` keeps the newline

If a secret file ends with a newline, it ends up in the value: `'pw\n'`. Write the file without it or trim the value in `PostConfigure`.

### A forgotten `ValidateOnStart`

Without it validation runs at the first access to the settings — possibly in the middle of the night. Asynchronous validation without a host start does not run at all: `.Value` throws.

### A typo in the options name

`monitor.Get("primray")` returns an object with default values without an error.

## Code review checklist

1. No singleton receives a scoped service — neither through a constructor nor through a factory.
2. `GetService` is not called from business code; `BuildServiceProvider` is not called during registration.
3. Settings are read through Options with validation and `ValidateOnStart`; `IConfiguration` is not handed around classes.
4. The right interface is chosen: `IOptions`, `IOptionsSnapshot` or `IOptionsMonitor`; `OnChange` is idempotent and unsubscribes.
5. No secrets in repository files or logs.
6. `IDisposable` and `IAsyncDisposable` services are not resolved from the root as transient.
7. Background services create scopes and do not bring down the process over a one-off error.

### Review example

Task: a service sends a notification to an address from the configuration and writes an entry into an audit log (`AuditLog` is scoped).

```csharp
public class Notifier(IConfiguration config, IServiceProvider services)
{
    private readonly string? _url = config["Notify:Url"];

    public string Send(string message)
    {
        var log = services.GetRequiredService<AuditLog>();
        return $"POST {_url ?? "<null>"} '{message}', audit entries: {log.Add(message)}";
    }
}

// services.AddScoped<AuditLog>(); services.AddSingleton<Notifier>();
```

Reviewer's comments:

1. **The key is read directly.** A typo `Notify:Ulr` gives no error: the run sent `POST <null> 'one'`.
2. **Service locator.** The `AuditLog` dependency is not visible in the constructor.
3. **Scoped from a singleton.** `services` is the root provider, and `AuditLog` became eternal: in two different scopes the counter gave `1`, then `2`.
4. **No options validation** and no container checks (`ValidateScopes`).

Fixed code:

```csharp
public class NotifyOptions { public string Url { get; set; } = ""; }

public class FixedNotifier(IOptionsSnapshot<NotifyOptions> options, AuditLog log)
{
    public string Send(string message) => $"POST {options.Value.Url} '{message}', audit entries: {log.Add(message)}";
}

services.AddOptions<NotifyOptions>()
    .BindConfiguration("Notify", o => o.ErrorOnUnknownConfiguration = true)
    .Validate(o => Uri.IsWellFormedUriString(o.Url, UriKind.Absolute), "Notify:Url must be an absolute URL.")
    .ValidateOnStart();
services.AddScoped<AuditLog>();
services.AddScoped<FixedNotifier>();
```

Check: with the `Ulr` typo you get an `InvalidOperationException` about the unknown key `'Ulr'`; with the right key — `POST https://x.y 'msg1', audit entries: 1` and `… 'msg2', audit entries: 1`: every scope has its own log.

## Trade-offs and alternatives

| Choice | For | Against |
|---|---|---|
| The built-in container | standard, fast, works with all of .NET | no decorators, scanning, property injection |
| Autofac, Lamar | modules, decorators, property injection | a dependency and its own disposal model |
| Scrutor on top of the built-in one | `Scan` and `Decorate` | implicit registrations are harder to find |
| Pure DI (manual composition) | everything is visible to the compiler | a lot of code in the composition root |
| `IOptions` versus static settings | replaceable in tests, has validation | an extra wrapper for constants |
| `IOptionsSnapshot` versus `IOptionsMonitor` | a consistent value per request | binding on every request |
| Reflection versus generators | works without project settings | slower and not fit for AOT |

Other containers are plugged in through `IServiceProviderFactory<TBuilder>` (`ConfigureContainer`).

## Interview questions

<details>
<summary>1. How does `Scoped` differ from `Singleton` and `Transient`?</summary>

`Singleton` is one object per provider, `Scoped` one per scope (per request in a web app), `Transient` a new one on every resolution. Disposal: a singleton with the provider, the rest with the scope they were created in.

</details>

<details>
<summary>2. What is a captive dependency and how do you catch it?</summary>

A singleton takes a scoped service in its constructor and holds it for the whole application lifetime. `ValidateScopes` and `ValidateOnBuild` catch it (enabled by the host in `Development`); the fix is `IServiceScopeFactory`.

</details>

<details>
<summary>3. A singleton is registered with the factory `sp => new X(sp.GetRequiredService&lt;Db&gt;())`, `Db` is scoped. What happens? (trick question)</summary>

`sp` is the root provider, and `ValidateOnBuild` does not check factories. With `ValidateScopes` you get `Cannot resolve scoped service from root provider` at the first resolution; without the checks `Db` silently becomes eternal.

</details>

<details>
<summary>4. What does `GetService` return if an interface is registered twice?</summary>

The last registration. `GetServices` returns both in registration order.

</details>

<details>
<summary>5. How does `TryAdd` differ from `TryAddEnumerable`?</summary>

`TryAdd` does not add if the interface already has any registration. `TryAddEnumerable` compares the pair "interface + implementation type", so it adds a new implementation to the collection and does not duplicate an old one.

</details>

<details>
<summary>6. How do `IOptions`, `IOptionsSnapshot` and `IOptionsMonitor` differ?</summary>

`IOptions` is a singleton, the value is computed once. `IOptionsSnapshot` is scoped, computed anew in every scope. `IOptionsMonitor` is a singleton with change notifications and `CurrentValue`.

</details>

<details>
<summary>7. Why can't you inject `IOptionsSnapshot` into a singleton?</summary>

It is scoped: with the checks there is a `Cannot consume scoped service` error, without them one value for the whole application lifetime. A singleton takes `IOptionsMonitor`.

</details>

<details>
<summary>8. In what order are `Configure`, `PostConfigure` and validation applied?</summary>

First all `Configure`/`Bind` in registration order, then all `PostConfigure`, then `Validate`.

</details>

<details>
<summary>9. Who disposes services and in what order?</summary>

The container disposes what it created in reverse order of creation. A ready instance you passed is not disposed. It remembers transient `IDisposable`s until their scope is disposed.

</details>

<details>
<summary>10. How are configuration sources ordered and what wins?</summary>

The one added later wins. In the host: `appsettings.json` < `appsettings.{env}.json` < user secrets < environment variables < command line.

</details>

<details>
<summary>11. How to set a nested key with an environment variable?</summary>

`Mail__Host` instead of `Mail:Host`: a colon in variable names is not allowed everywhere. For an array — `Tags__0`.

</details>

<details>
<summary>12. What happens to the application if a `BackgroundService` throws an exception?</summary>

By default (`BackgroundServiceExceptionBehavior.StopHost`) the host stops. Handle errors inside the work loop.

</details>

<details>
<summary>13. How to make the application fail at startup if settings are wrong?</summary>

`AddOptions<T>().Bind(…).Validate(…).ValidateOnStart()`: validation runs in the host's `StartAsync`.

</details>

<details>
<summary>14. Which is faster and why: `IOptionsSnapshot` or `IOptions`?</summary>

`IOptions`: the value is cached once. `IOptionsSnapshot` binds the configuration anew in every scope — 28 µs versus tens of nanoseconds in the measurement (3.2 µs with the generator).

</details>

<details>
<summary>15. Does an `IDisposable` service need `using` if the container gave it? (trick question)</summary>

No: the container disposes it. `using` on a service from DI may dispose an object others use (for example, a singleton). The exception is objects from `ActivatorUtilities.CreateInstance` and `new`: the caller disposes them.

</details>

<details>
<summary>16. What are keyed services?</summary>

Several implementations of one interface under keys; they are requested with `GetRequiredKeyedService` or the `[FromKeyedServices]` attribute. A plain `GetService` does not see them.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a default registration in a library | `services.TryAddSingleton<IFoo, Foo>()` |
| all implementations | an `IEnumerable<IFoo>` parameter |
| a name instead of a type | `AddKeyedScoped<IFoo, Foo>("a")` |
| scoped inside a singleton | `IServiceScopeFactory.CreateAsyncScope()` |
| an argument from the caller + dependencies | `ActivatorUtilities.CreateFactory<T>([typeof(string)])` |
| settings validated at startup | `AddOptions<T>().BindConfiguration("X").ValidateDataAnnotations().ValidateOnStart()` |
| hot reload | `IOptionsMonitor<T>.CurrentValue` |
| catch a typo | `o.ErrorOnUnknownConfiguration = true` |
| no reflection | `EnableConfigurationBindingGenerator` + `[OptionsValidator]` |

## Related materials

- Back: [advanced level](advanced.en.md)
- Self-check: [quiz](quiz.en.md), [exercises](exercises.en.md)
- Nearby: [13 · DI, configuration, logging](../13-di-config-logging/expert.en.md), [20 · Reflection and source generators](../20-reflection-and-source-generators/overview.en.md), [19 · Performance](../19-performance/expert.en.md), [ASP.NET Core 07](../../../aspnet-core/modules/07-configuration-and-di/expert.en.md)

## Sources

- [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)
- [DynamicServiceProviderEngine, source code](https://source.dot.net/Microsoft.Extensions.DependencyInjection/ServiceLookup/DynamicServiceProviderEngine.cs.html)
- [Options pattern in .NET](https://learn.microsoft.com/dotnet/core/extensions/options)
- [Implement a custom configuration provider](https://learn.microsoft.com/dotnet/core/extensions/custom-configuration-provider)
- [Configuration source generator](https://learn.microsoft.com/dotnet/core/extensions/configuration-generator)
- [Compile-time options validation source generator](https://learn.microsoft.com/dotnet/core/extensions/options-validation-generator)
- [Detect changes with change tokens](https://learn.microsoft.com/dotnet/core/extensions/primitives#change-notifications)
