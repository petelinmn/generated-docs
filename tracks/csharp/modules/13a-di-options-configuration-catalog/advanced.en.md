---
title: "DI, Options and Configuration catalog: advanced"
lang: en
track: csharp
kind: module
doc: advanced
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-lifetime, keyed-services, disposal, options-pattern, options-validation, configuration, generic-host, background-service]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# DI, Options and Configuration catalog: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md), [13 · DI, configuration, logging: advanced](../13-di-config-logging/advanced.en.md) · **Time:** ~3 h

This level covers what production code gets wrong: constructor selection, captive dependencies and disposal, keyed services, decorators and factories, the order of Options configuration, every way to validate, async validation, reload, host startup and background services. The examples are in [code/Examples](code/Examples/Ex02_Resolution.cs).

## How the container creates objects

The container picks the constructor with the most parameters it can resolve. An optional parameter not registered in the container gets its default value:

```csharp
public sealed class Dependency;
public sealed class TwoConstructors
{
    public string Used { get; }
    public TwoConstructors() => Used = "()";
    public TwoConstructors(Dependency d) => Used = "(Dependency)";
}

public sealed class Optional(Dependency? dependency = null, int retries = 3)
{
    public string Description { get; } = $"dependency={(dependency is null ? "null" : "resolved")}, retries={retries}";
}

public static (string Constructor, string Optional) Select()
{
    var services = new ServiceCollection();
    services.AddSingleton<Dependency>().AddTransient<TwoConstructors>();
    using var sp = services.BuildServiceProvider();
    var ctor = sp.GetRequiredService<TwoConstructors>().Used;         // the longest satisfiable

    using var empty = new ServiceCollection().AddTransient<Optional>().BuildServiceProvider();
    var optional = empty.GetRequiredService<Optional>().Description;  // default values are used
    return (ctor, optional);
}
```

The result is `("(Dependency)", "dependency=null, retries=3")`. If two constructors fit but neither contains all parameters of the other, there is an ambiguity error (verified in [module 13](../13-di-config-logging/expert.en.md#how-the-container-is-built)). The container does not build `Func<T>` and `Lazy<T>` by itself: asking for `Func<IClock>` is an ordinary "unable to resolve".

### `ActivatorUtilities`

Needed when some arguments come from the container and some from the caller:

```csharp
public sealed class Job(Dependency dependency, string name)
{
    public string Name { get; } = name;
    public Dependency Dependency { get; } = dependency;
}

public static (string FromCreateInstance, string FromFactory) Activate()
{
    using var sp = new ServiceCollection().AddSingleton<Dependency>().BuildServiceProvider();

    // Constructor arguments are matched by type; the rest comes from the container.
    var once = ActivatorUtilities.CreateInstance<Job>(sp, "import");

    // Compile once, create many times.
    ObjectFactory<Job> factory = ActivatorUtilities.CreateFactory<Job>([typeof(string)]);
    var again = factory(sp, ["export"]);
    return (once.Name, again.Name);
}
```

`CreateInstance` looks for a constructor every time. `CreateFactory` compiles a delegate once: 245 ns versus 896 ns in the measurement ([expert level](expert.en.md#cost)). Neither registers the object in the container, so disposing it is your job.

### Check without creating

```csharp
public static (bool Registered, bool Unregistered, bool Provider) IsService()
{
    using var sp = new ServiceCollection().AddSingleton<Dependency>().BuildServiceProvider();
    var check = sp.GetRequiredService<IServiceProviderIsService>();   // does not create anything
    return (check.IsService(typeof(Dependency)),
            check.IsService(typeof(Job)),
            check.IsService(typeof(IServiceProvider)));
}
```

## Lifetimes in practice

### A scope outside a web request

A singleton (a background service, a cache) cannot hold a scoped service. It creates a scope for each unit of work:

```csharp
public sealed class UnitOfWork
{
    public Guid Id { get; } = Guid.NewGuid();
}

// A singleton must not depend on a scoped service; it creates a scope per unit of work.
public sealed class Worker(IServiceScopeFactory scopes)
{
    public async Task<Guid> RunOnceAsync()
    {
        await using var scope = scopes.CreateAsyncScope();
        return scope.ServiceProvider.GetRequiredService<UnitOfWork>().Id;
    }
}
```

### Captive dependency

If a singleton takes a scoped service in its constructor, that service lives as long as the singleton: it is "captured". The `ValidateScopes` and `ValidateOnBuild` checks catch this when the provider is built:

```csharp
public sealed class Cache(UnitOfWork work)
{
    public UnitOfWork Work { get; } = work;
}

public static string CaptiveError()
{
    var services = new ServiceCollection();
    services.AddScoped<UnitOfWork>().AddSingleton<Cache>();
    try
    {
        using var sp = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
        return "built";
    }
    catch (AggregateException e) { return e.InnerExceptions[0].InnerException!.Message; }
}
```

The message is `Cannot consume scoped service 'Examples.Scopes+UnitOfWork' from singleton 'Examples.Scopes+Cache'.` A factory `sp => …` of a singleton registration receives the **root** provider: with `ValidateScopes` resolving a scoped service inside it throws `Cannot resolve scoped service … from root provider`, and without the checks it silently creates an "eternal" instance.

The host enables both checks only in the `Development` environment:

```csharp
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
```

`Build("Development")` fails on an unresolvable service, `Build("Production")` builds successfully and fails only at the first access.

### Disposal

The container disposes what it created, in **reverse** order of creation, so dependents are disposed before their dependencies:

```csharp
public sealed class Log { public List<string> Entries { get; } = []; }
public sealed class Connection(Log log) : IDisposable { public void Dispose() => log.Entries.Add("Connection"); }
public sealed class Transaction(Log log, Connection connection) : IDisposable
{
    public Connection Connection { get; } = connection;
    public void Dispose() => log.Entries.Add("Transaction");
}

public static IReadOnlyList<string> DisposalOrder()
{
    var services = new ServiceCollection();
    var log = new Log();
    services.AddSingleton(log).AddScoped<Connection>().AddScoped<Transaction>();
    using var sp = services.BuildServiceProvider();
    using (var scope = sp.CreateScope()) scope.ServiceProvider.GetRequiredService<Transaction>();
    return log.Entries;                                   // dependents are disposed first
}
```

The result is `[Transaction, Connection]`.

```csharp
public sealed class AsyncOnly : IAsyncDisposable { public ValueTask DisposeAsync() => default; }

public static async Task<string> AsyncDisposalAsync()
{
    var services = new ServiceCollection().AddScoped<AsyncOnly>();
    await using var sp = services.BuildServiceProvider();
    await using (var good = sp.CreateAsyncScope()) good.ServiceProvider.GetRequiredService<AsyncOnly>();

    try
    {
        using var bad = sp.CreateScope();                  // synchronous Dispose
        bad.ServiceProvider.GetRequiredService<AsyncOnly>();
    }
    catch (InvalidOperationException e) { return e.Message; }
    return "no error";
}
```

A service that only has `IAsyncDisposable` in a synchronous scope gives `InvalidOperationException`: `'AsyncOnly' type only implements IAsyncDisposable. Use DisposeAsync to dispose the container.` Use `CreateAsyncScope` and `await using`. If a type implements both interfaces, `DisposeAsync` calls `DisposeAsync` and a synchronous `Dispose` calls `Dispose`.

The container remembers transient `IDisposable` objects until the end of their scope. From the root provider this is a leak: they are released only together with the application.

## Keyed services

A key tells apart implementations of one interface; without a key, keyed registrations are invisible:

```csharp
public interface IStorage { string Name { get; } }
public sealed class MemoryStorage : IStorage { public string Name => "memory"; }
public sealed class DiskStorage : IStorage { public string Name => "disk"; }

public sealed class Uploader([FromKeyedServices("disk")] IStorage storage)
{
    public string Target => storage.Name;
}

public static (string Injected, string Resolved, bool PlainIsMissing) Basic()
{
    var services = new ServiceCollection();
    services.AddKeyedSingleton<IStorage, MemoryStorage>("memory");
    services.AddKeyedSingleton<IStorage, DiskStorage>("disk");
    services.AddTransient<Uploader>();
    using var sp = services.BuildServiceProvider();

    return (sp.GetRequiredService<Uploader>().Target,
            sp.GetRequiredKeyedService<IStorage>("memory").Name,
            sp.GetService<IStorage>() is null);       // keyed registrations are invisible without a key
}
```

The result is `("disk", "memory", true)`. `KeyedService.AnyKey` is a registration for any key: every key gets its own singleton, and the key itself can be taken in a constructor via `[ServiceKey]`:

```csharp
public sealed class Tenant([ServiceKey] string key) { public string Key => key; }

public static (string First, string Second, bool SameInstance) AnyKey()
{
    var services = new ServiceCollection().AddKeyedSingleton<Tenant>(KeyedService.AnyKey);
    using var sp = services.BuildServiceProvider();
    var eu = sp.GetRequiredKeyedService<Tenant>("eu");
    var us = sp.GetRequiredKeyedService<Tenant>("us");
    return (eu.Key, us.Key, ReferenceEquals(eu, sp.GetRequiredKeyedService<Tenant>("eu")));
}
```

`[FromKeyedServices]` without an argument takes the key of the service being created:

```csharp
public sealed class Settings;
public sealed class Handler([FromKeyedServices] Settings settings) { public Settings Settings => settings; }

public static bool InheritKey()
{
    var services = new ServiceCollection();
    services.AddKeyedSingleton<Settings>("a").AddKeyedSingleton<Settings>("b");
    services.AddKeyedSingleton<Handler>("a").AddKeyedSingleton<Handler>("b");
    using var sp = services.BuildServiceProvider();
    // [FromKeyedServices] without an argument takes the key of the service being created.
    return ReferenceEquals(sp.GetRequiredKeyedService<Handler>("b").Settings,
                           sp.GetRequiredKeyedService<Settings>("b"));
}
```

`[FromKeyedServices(null)]` asks for the ordinary, non-keyed service. The attribute modes are `ServiceKeyLookupMode`: `ExplicitKey`, `InheritKey`, `NullKey`.

## Decorators, factories, deferred creation

### Decorator

The built-in container does not support decorators, but they are easy to assemble with a factory:

```csharp
public interface IGreeter { string Greet(string name); }
public sealed class Greeter : IGreeter { public string Greet(string name) => $"Hello, {name}"; }
public sealed class Exclaim(IGreeter inner) : IGreeter { public string Greet(string name) => inner.Greet(name) + "!"; }

public static string Decorator()
{
    var services = new ServiceCollection();
    services.AddTransient<Greeter>();
    services.AddTransient<IGreeter>(p => ActivatorUtilities.CreateInstance<Exclaim>(p, p.GetRequiredService<Greeter>()));
    using var sp = services.BuildServiceProvider();
    return sp.GetRequiredService<IGreeter>().Greet("Ann");
}
```

A ready `Decorate<TService, TDecorator>` extension is exercise 1. The Scrutor library does the same and scans assemblies.

### A factory instead of `Func<T>`

```csharp
public sealed class Report(string format, TimeProvider time)
{
    public string Title => $"{format} report, {time.GetUtcNow().Year}";
}

public sealed class ReportFactory(IServiceProvider services)
{
    public Report Create(string format) => ActivatorUtilities.CreateInstance<Report>(services, format);
}

public static string Factory()
{
    var services = new ServiceCollection();
    services.AddSingleton(TimeProvider.System).AddTransient<ReportFactory>();
    using var sp = services.BuildServiceProvider();
    return sp.GetRequiredService<ReportFactory>().Create("pdf").Title;
}
```

### Deferred creation

```csharp
public sealed class Heavy
{
    public static int Created;
    public Heavy() => Interlocked.Increment(ref Created);
}

public static (int Before, int After) LazyDependency()
{
    Heavy.Created = 0;
    var services = new ServiceCollection();
    services.AddSingleton<Heavy>();
    services.AddSingleton(p => new Lazy<Heavy>(p.GetRequiredService<Heavy>));   // Lazy<T> is not built in
    using var sp = services.BuildServiceProvider();
    var lazy = sp.GetRequiredService<Lazy<Heavy>>();
    var before = Heavy.Created;
    _ = lazy.Value;
    return (before, Heavy.Created);
}
```

The result is `(0, 1)`: the heavy object is created only at the first `lazy.Value`. A frequent need for `Lazy<T>` is a sign that a class does too much.

## Options: configuration order

The Options factory applies all `Configure`, `ConfigureAll` and `Bind` **in registration order**, then all `PostConfigure`, then validation:

```csharp
public static (string Default, string Named) ApplyOrder()
{
    var calls = new List<string>();
    var services = new ServiceCollection();
    services.PostConfigure<MailOptions>(_ => calls.Add("post"));     // runs last although registered first
    services.Configure<MailOptions>(_ => calls.Add("first"));
    services.ConfigureAll<MailOptions>(_ => calls.Add("all"));
    services.Configure<MailOptions>("backup", _ => calls.Add("backup"));
    services.Configure<MailOptions>(_ => calls.Add("second"));
    using var sp = services.BuildServiceProvider();

    _ = sp.GetRequiredService<IOptions<MailOptions>>().Value;
    var def = string.Join(",", calls);
    calls.Clear();
    _ = sp.GetRequiredService<IOptionsMonitor<MailOptions>>().Get("backup");
    return (def, string.Join(",", calls));
}
```

The result is `("first,all,second,post", "all,backup")`. A `PostConfigure` registered first still runs last; `ConfigureAll` affects every name. Libraries use `PostConfigure` to fill the values the application did not set.

## Validating options

There are four ways, and they can be combined:

| Way | When | Note |
|---|---|---|
| `ValidateDataAnnotations()` | simple rules on properties | runtime reflection |
| `Validate(o => …, "message")` | one condition | up to five container dependencies in the lambda |
| `IValidateOptions<T>` | complex, cross-field rules | a class with dependency injection, easy to test |
| `[OptionsValidator]` | the same as annotations, without reflection | a source generator, fits AOT |

```csharp
public sealed class Endpoint
{
    [Required] public string? Url { get; set; }
}

public sealed class ClientOptions
{
    [Required] public string? Name { get; set; }
    [Range(1, 10)] public int Retries { get; set; }
    [ValidateObjectMembers] public Endpoint Primary { get; set; } = new();
    [ValidateEnumeratedItems] public List<Endpoint> Fallbacks { get; } = [];
}
```

`[Required]` on `Primary` does not check the fields inside. Nested objects and collection elements are checked only with `[ValidateObjectMembers]` and `[ValidateEnumeratedItems]`: in a trial run without them an object with an empty `Name` inside passed validation.

```csharp
public static IReadOnlyList<string> DataAnnotations() => Failures(s => s.AddOptions<ClientOptions>()
    .Configure(o => o.Retries = 100)
    .ValidateDataAnnotations()
    .Validate(o => o.Fallbacks.Count > 0, "At least one fallback is required."));
```

All errors are collected at once in `OptionsValidationException.Failures`.

```csharp
[OptionsValidator]                                  // the body is generated at compile time
public sealed partial class ClientOptionsValidator : IValidateOptions<ClientOptions>;

public static IReadOnlyList<string> Generated() => Failures(s =>
{
    s.AddSingleton<IValidateOptions<ClientOptions>, ClientOptionsValidator>();
    s.Configure<ClientOptions>(o => o.Fallbacks.Add(new Endpoint()));
});
```

The generator creates the `Validate` implementation from the attributes. You register the class as `IValidateOptions<T>`.

```csharp
public sealed class RetryValidator : IValidateOptions<ClientOptions>
{
    public ValidateOptionsResult Validate(string? name, ClientOptions o)
    {
        var result = new ValidateOptionsResultBuilder();
        if (o.Retries > 0 && o.Primary.Url is null) result.AddError("Retries require a primary URL.");
        return result.Build();
    }
}

public static IReadOnlyList<string> Custom() => Failures(s =>
{
    s.AddSingleton<IValidateOptions<ClientOptions>, RetryValidator>();
    s.Configure<ClientOptions>(o => o.Retries = 2);
});
```

### Asynchronous validation (.NET 11)

In .NET 11 validation can be asynchronous: `Validate(async (o, ct) => …)` and the `IAsyncValidateOptions<T>` interface.

```csharp
public static void ValidateAsync(IServiceCollection services, Func<string, CancellationToken, Task<bool>> ping) =>
    services.AddOptions<ClientOptions>()
        .Configure(o => o.Primary.Url = "https://x.y")
        .Validate(async (o, ct) => await ping(o.Primary.Url!, ct), "Primary URL is unreachable.")
        .ValidateOnStart();                          // async validators run only at host startup
```

Asynchronous validators run **only at host startup**. Accessing `IOptions<T>.Value` before that, as well as `IOptionsSnapshot` and the recreation of `IOptionsMonitor` after a settings change, is synchronous and throws `OptionsValidationException` with an explanation. So asynchronous validation is used together with `ValidateOnStart`, and for settings changing on the fly only synchronous validation. The `IStartupValidator` interface is obsolete (`SYSLIB0066`) in favor of `IAsyncStartupValidator`.

## Reloading settings

```csharp
public static (int Options, int Snapshot, int Monitor) Reload()
{
    var store = new CustomProvider.Store();
    store.Set("Port", "1");
    var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
    var services = new ServiceCollection().Configure<MailOptions>(config);
    using var sp = services.BuildServiceProvider();

    var options = sp.GetRequiredService<IOptions<MailOptions>>();
    var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();
    _ = options.Value;
    _ = monitor.CurrentValue;

    store.Set("Port", "2");
    using var scope = sp.CreateScope();
    return (options.Value.Port,
            scope.ServiceProvider.GetRequiredService<IOptionsSnapshot<MailOptions>>().Value.Port,
            monitor.CurrentValue.Port);
}
```

The result is `(1, 2, 2)`: `IOptions` stayed the same forever, `IOptionsSnapshot` saw the change in a new scope, `IOptionsMonitor` right away.

```csharp
public static int OnChange()
{
    var store = new CustomProvider.Store();
    var config = ((IConfigurationBuilder)new ConfigurationBuilder()).Add(new CustomProvider.StoreSource(store)).Build();
    using var sp = new ServiceCollection().Configure<MailOptions>(config).BuildServiceProvider();
    var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();

    var seen = 0;
    using var subscription = monitor.OnChange((o, name) => seen = o.Port);   // dispose to unsubscribe
    store.Set("Port", "9");
    return seen;
}
```

Three subtleties, verified by running ([details](expert.en.md#gotchas)):

1. Writing a file once can raise `OnChange` **twice**.
2. If the new value fails validation, `OnChange` is not called, and accessing `CurrentValue` throws.
3. A broken JSON does not crash the application: the configuration becomes empty, and the monitor keeps the previous object.

## Host and background services

The call order of `IHostedLifecycleService` is `Starting`, `Start`, `Started`; stopping goes in reverse registration order:

```csharp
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
```

The result is `1.Starting 2.Starting 1.Start 2.Start 1.Started 2.Started 2.Stopping 1.Stopping 2.Stop 1.Stop 2.Stopped 1.Stopped`.

| `HostOptions` | Default (.NET 11) |
|---|---|
| `ShutdownTimeout` | 30 seconds |
| `StartupTimeout` | infinite |
| `ServicesStartConcurrently` / `ServicesStopConcurrently` | `false` |
| `BackgroundServiceExceptionBehavior` | `StopHost` |

An exception from a `BackgroundService` stops the whole application:

```csharp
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
```

Since .NET 10 the whole `ExecuteAsync` runs on a background thread: synchronous code before the first `await` no longer delays the startup of other services. If work must finish before startup, put it in `StartAsync` or `StartingAsync`.

## Best practices

- Settings through Options with validation and `ValidateOnStart`; `IConfiguration` directly only in the composition root.
- Enable `ValidateScopes` and `ValidateOnBuild` in tests and wherever startup time allows.
- A singleton that needs a scoped service receives `IServiceScopeFactory`, not the service.
- A singleton factory must not resolve scoped services from `sp`.
- A library registers with `TryAdd*` and offers an `AddXxx` extension method.
- Secrets come from the environment, user secrets or a secret store, not from files in the repository.
- Do not call `BuildServiceProvider()` during registration: you get a second, independent container.

## Common mistakes

| Mistake | Consequence | Fix |
|---|---|---|
| scoped in a singleton constructor | one instance for the whole application | `IServiceScopeFactory` |
| a transient `IDisposable` from the root | a leak until the application exits | a scope, or `using` on an object from `ActivatorUtilities` |
| `IOptions<T>` for changing settings | a stale value | `IOptionsMonitor<T>` |
| `[Required]` on a nested object without `[ValidateObjectMembers]` | inner fields are not checked | add the attribute |
| asynchronous validation without `ValidateOnStart` | `OptionsValidationException` on `.Value` | `ValidateOnStart()` |
| `config["Key"] = …` expecting `OnChange` | no notification arrives | `Reload()` or a provider |
| `AddSingleton(new Service())` with `IDisposable` | it is not disposed | register by type or dispose it yourself |

## Related materials

- Back: [basics](basics.en.md)
- Next: [expert level](expert.en.md)
- Nearby: [13 · DI, configuration, logging](../13-di-config-logging/advanced.en.md), [ASP.NET Core 14 · Background services](../../../aspnet-core/modules/14-background-services/overview.en.md), [21 · Architecture](../21-architecture/overview.en.md)

## Sources

- [Dependency injection guidelines](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/guidelines)
- [Keyed services](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/service-registration)
- [Options pattern: validation](https://learn.microsoft.com/dotnet/core/extensions/options)
- [Compile-time options validation source generator](https://learn.microsoft.com/dotnet/core/extensions/options-validation-generator)
- [Generic Host](https://learn.microsoft.com/dotnet/core/extensions/generic-host)
- [BackgroundService runs ExecuteAsync on a background thread (.NET 10)](https://learn.microsoft.com/dotnet/core/compatibility/extensions/10.0/backgroundservice-executeasync-task)
