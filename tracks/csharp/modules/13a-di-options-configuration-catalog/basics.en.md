---
title: "DI, Options and Configuration catalog: basics"
lang: en
track: csharp
kind: module
doc: basics
slug: 13a-di-options-configuration-catalog
part: 2
tags: [dependency-injection, service-lifetime, service-provider, configuration, configuration-providers, options-pattern]
versions: ".NET 11, C# 15; Microsoft.Extensions.* 11.0.1"
status: verified
updated: 2026-12-22
---

# DI, Options and Configuration catalog: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [13 · DI, configuration, logging](../13-di-config-logging/basics.en.md) — the idea of dependency injection, the host · **Time:** ~2 h

[Module 13](../13-di-config-logging/overview.en.md) introduces three mechanisms: DI, configuration and logging. This module collects **all** the tools of the first three: ways of registration, configuration sources, type binding and the Options interfaces. Logging is not part of this catalog. Subtleties and scenarios are in the [advanced level](advanced.en.md), internals and measurements in the [expert level](expert.en.md). The examples live in [code/Examples](code/Examples/Ex01_Registration.cs) and are checked by tests (`dotnet test` in `code/`).

Packages: `Microsoft.Extensions.Hosting` brings DI, configuration and Options; options validation attributes are a separate `Microsoft.Extensions.Options.DataAnnotations`; the INI, XML and "key per file" providers are separate packages too.

## Tools map

| Task | Tools |
|---|---|
| Register a service | `AddSingleton`, `AddScoped`, `AddTransient`, `TryAdd*`, `TryAddEnumerable`, `Replace`, `RemoveAll` |
| Distinguish implementations | keyed services: `AddKeyed*`, `[FromKeyedServices]`, `[ServiceKey]`, `KeyedService.AnyKey` |
| Resolve a service | constructor, `GetService`, `GetRequiredService`, `GetServices`, `GetKeyedService` |
| Manage lifetime | `CreateScope`, `CreateAsyncScope`, `IServiceScopeFactory` |
| Create an object outside the container | `ActivatorUtilities.CreateInstance`, `CreateFactory`, `GetServiceOrCreateInstance` |
| Read settings | `IConfiguration`, `GetSection`, `GetValue`, `Get<T>`, `Bind` |
| Settings sources | JSON, XML, INI, environment, command line, user secrets, memory, stream, key per file |
| Typed settings | `AddOptions<T>`, `Bind`, `BindConfiguration`, `Configure`, `PostConfigure` |
| Read settings in a class | `IOptions<T>`, `IOptionsSnapshot<T>`, `IOptionsMonitor<T>` |
| Validate settings | `ValidateDataAnnotations`, `Validate`, `IValidateOptions<T>`, `[OptionsValidator]`, `ValidateOnStart` |

## Registering services

The container is built from a list of registrations (`ServiceCollection`). Each one says, for a service type, what to create and how long to keep it.

```csharp
public interface IClock { DateTimeOffset Now { get; } }
public sealed class SystemClock : IClock { public DateTimeOffset Now => DateTimeOffset.UtcNow; }

public interface IStep { string Name { get; } }
public sealed class Validate : IStep { public string Name => "validate"; }
public sealed class Save : IStep { public string Name => "save"; }

public interface IReader { }
public interface IWriter { }
public sealed class FileStore : IReader, IWriter { }

public interface IRepository<T> { }
public sealed class Repository<T> : IRepository<T> { }
public sealed class AuditedRepository : IRepository<int> { }
```

```csharp
public static ServiceProvider BuildBasic()
{
    var services = new ServiceCollection();
    services.AddSingleton<IClock, SystemClock>();           // one instance per provider
    services.AddScoped<Validate>();                          // one instance per scope
    services.AddTransient<Save>();                           // new instance every time
    services.AddSingleton(TimeProvider.System);              // ready instance, not disposed by the container
    services.AddSingleton<IList<string>>(_ => new List<string>()); // factory
    return services.BuildServiceProvider();
}
```

| Form | What it does |
|---|---|
| `AddSingleton<TService, TImpl>()` | the container creates `TImpl` and disposes it |
| `AddSingleton<T>()` | service and implementation type are the same |
| `AddSingleton(instance)` | a ready object; the container does **not** dispose it |
| `AddSingleton<T>(sp => …)` | a factory: full control over creation |

### Lifetime

| Lifetime | Instance | Typical use |
|---|---|---|
| `Singleton` | one per provider | caches, `HttpClient` factories, `TimeProvider`, settings |
| `Scoped` | one per scope, in a web app per request | a database context, a unit of work |
| `Transient` | a new one on every resolution | lightweight stateless objects |

### Several registrations of one interface

Registrations accumulate: a single `GetService` gets the **last** one, and `GetServices` all of them in registration order.

```csharp
public static (string Single, string All) Multiple()
{
    var services = new ServiceCollection();
    services.AddTransient<IStep, Validate>();
    services.AddTransient<IStep, Save>();
    using var sp = services.BuildServiceProvider();

    var single = sp.GetRequiredService<IStep>().Name;                              // last wins
    var all = string.Join(",", sp.GetServices<IStep>().Select(s => s.Name));       // registration order
    return (single, all);
}
```

The result is `("save", "validate,save")`. A constructor parameter `IEnumerable<IStep>` receives all implementations — that is how handler chains and plugins are built.

### `TryAdd`, `Replace`, `RemoveAll`

```csharp
public static int TryAddCounts()
{
    var services = new ServiceCollection();
    services.TryAddSingleton<IStep, Validate>();   // added
    services.TryAddSingleton<IStep, Save>();       // ignored: IStep is already registered

    services.TryAddEnumerable(ServiceDescriptor.Singleton<IStep, Validate>()); // same pair: ignored
    services.TryAddEnumerable(ServiceDescriptor.Singleton<IStep, Save>());     // new implementation: added
    return services.Count;
}

public static string ReplaceAndRemove()
{
    var services = new ServiceCollection();
    services.AddSingleton<IStep, Validate>();
    services.Replace(ServiceDescriptor.Singleton<IStep, Save>());
    var name = services.BuildServiceProvider().GetRequiredService<IStep>().Name;
    services.RemoveAll<IStep>();
    return $"{name}, after RemoveAll: {services.Count}";
}
```

`TryAdd` adds a registration only if the interface has none yet: this is how a library sets a default without overriding the application. `TryAddEnumerable` compares the pair "interface + implementation": this is how chain elements are added without duplicates. For a factory without an implementation type `TryAddEnumerable` throws `ArgumentException`: the container cannot tell it from another one.

### Open generics

One `IRepository<>` registration covers every `IRepository<T>`:

```csharp
public static (string ForString, string ForInt, int AllForInt) OpenGeneric()
{
    var services = new ServiceCollection();
    services.AddSingleton(typeof(IRepository<>), typeof(Repository<>));
    services.AddSingleton<IRepository<int>, AuditedRepository>();   // closed registration
    using var sp = services.BuildServiceProvider();

    return (sp.GetRequiredService<IRepository<string>>().GetType().Name,
            sp.GetRequiredService<IRepository<int>>().GetType().Name,
            sp.GetServices<IRepository<int>>().Count());
}
```

The result is ``("Repository`1", "AuditedRepository", 2)``. The closed registration `IRepository<int>` wins for a single request, and `GetServices` returns both.

## Configuration

`IConfiguration` is a flat dictionary of strings with hierarchical keys: the delimiter is `:`, case does not matter. Sources are added in layers, and **the last one wins**.

```csharp
public static (string Host, string Port, string From) Layers()
{
    var json = """{ "Mail": { "Host": "from-json", "Port": 25 } }""";
    var config = new ConfigurationBuilder()
        .AddJsonStream(new MemoryStream(Encoding.UTF8.GetBytes(json)))
        .AddInMemoryCollection(new Dictionary<string, string?> { ["MAIL:HOST"] = "from-memory" }) // later wins, keys ignore case
        .AddCommandLine(["--Mail:From", "noreply@x.y"])
        .Build();
    return (config["mail:host"]!, config["Mail:Port"]!, config["Mail:From"]!);
}
```

The result is `("from-memory", "25", "noreply@x.y")`: the value from memory overrode JSON, although the key was written in capitals.

### Which sources exist

| Method | From | Notes |
|---|---|---|
| `AddJsonFile`, `AddJsonStream` | JSON | `optional`, `reloadOnChange`; arrays give keys `A:0`, `A:1` |
| `AddXmlFile`, `AddIniFile` | XML, INI | separate packages |
| `AddEnvironmentVariables(prefix)` | environment | `__` means `:`; the prefix is cut off |
| `AddCommandLine(args, mappings)` | arguments | `--k=v`, `/k v`, `k=v`; short keys `-v` need a mapping dictionary |
| `AddUserSecrets<T>()` | developer secrets | a file in the user profile, for development only |
| `AddKeyPerFile(dir)` | a file per key | the file name is the key; this is how Docker and Kubernetes secrets are mounted |
| `AddInMemoryCollection` | a dictionary | defaults and tests |
| `Add(source)` | your own source | a database, a settings service ([expert level](expert.en.md#a-custom-configuration-provider)) |

```csharp
public static (string? Ini, string? Xml, string? PerFile) Files(string directory)
{
    File.WriteAllText(Path.Combine(directory, "a.ini"), "[Mail]\nHost=ini\n");
    File.WriteAllText(Path.Combine(directory, "a.xml"), "<settings><Mail><Port>25</Port></Mail></settings>");
    var secrets = Directory.CreateDirectory(Path.Combine(directory, "secrets")).FullName;
    File.WriteAllText(Path.Combine(secrets, "Mail__Password"), "pw");                  // file name = key

    var config = new ConfigurationBuilder()
        .AddIniFile(Path.Combine(directory, "a.ini"))
        .AddXmlFile(Path.Combine(directory, "a.xml"))
        .AddKeyPerFile(secrets)
        .Build();
    return (config["Mail:Host"], config["Mail:Port"], config["Mail:Password"]);
}
```

```csharp
public static (string? Host, string? Port) EnvironmentVariables()
{
    Environment.SetEnvironmentVariable("EXCFG_Mail__Host", "env-host");
    Environment.SetEnvironmentVariable("EXCFG_Mail__Port", "587");
    var config = new ConfigurationBuilder().AddEnvironmentVariables("EXCFG_").Build();  // the prefix is removed
    return (config["Mail:Host"], config["Mail:Port"]);                                   // __ means ':'
}
```

Environment variables do not allow `:` in names on every system, so you write `Mail__Host`.

### Command line

```csharp
public static IReadOnlyList<string> CommandLine()
{
    var mappings = new Dictionary<string, string> { ["-v"] = "Verbose" };
    var config = new ConfigurationBuilder()
        .AddCommandLine(["--Mail:Host=a", "/Port", "25", "-v", "x", "Key=val"], mappings)
        .Build();
    return [.. config.AsEnumerable().Where(p => p.Value is not null).Select(p => $"{p.Key}={p.Value}").Order()];
}
```

The result is `["Key=val", "Mail:Host=a", "Port=25", "Verbose=x"]`.

### Reading values

```csharp
public static (int Port, int Fallback, string Error) GetValue()
{
    var config = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Port"] = "8080", ["Bad"] = "abc" })
        .Build();
    var error = "";
    try { config.GetValue<int>("Bad"); }
    catch (InvalidOperationException e) { error = e.Message; }
    return (config.GetValue<int>("Port"), config.GetValue("Missing", 42), error);
}

public static string UnknownKey()
{
    var config = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Count"] = "1", ["Delay"] = "00:00:01", ["Dealy"] = "2" })
        .Build();
    try { config.Get<Retry>(o => o.ErrorOnUnknownConfiguration = true); }
    catch (InvalidOperationException e) { return e.Message; }
    return "no error";
}
```

A missing key is not an error: `config["X"]` returns `null`, and `GetValue("Missing", 42)` the default. A value that does not fit the type throws `InvalidOperationException` with the key path.

### Binding to types

```csharp
public enum Mode { Fast, Safe }
public sealed record Retry(int Count, TimeSpan Delay);

public sealed class Server
{
    [ConfigurationKeyName("host-name")] public string Host { get; set; } = "";
    public Mode Mode { get; set; }
    public Retry? Retry { get; set; }
    public List<string> Tags { get; set; } = ["default"];
    public Dictionary<string, int> Limits { get; } = [];
}

public static Server Bind()
{
    var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["host-name"] = "api", ["Mode"] = "safe", ["Retry:Count"] = "3", ["Retry:Delay"] = "00:00:02",
        ["Tags:0"] = "a", ["Tags:1"] = "b", ["Limits:read"] = "100",
    }).Build();
    return config.Get<Server>()!;
}
```

Binding rules: property names are compared case-insensitively; `[ConfigurationKeyName]` sets another key name; enums are read by name case-insensitively; `TimeSpan`, `Uri`, `Guid` are parsed from strings; a dictionary is filled from child keys; a list is **appended to**, not replaced: `Tags` becomes `["default", "a", "b"]`.

## The Options pattern

A class needs not the whole settings dictionary but its own typed object:

```csharp
public sealed class MailOptions
{
    public const string Section = "Mail";
    public string Host { get; set; } = "";
    public int Port { get; set; } = 25;
}

public static (string Host, int Port) Bind()
{
    var config = new ConfigurationBuilder()
        .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "smtp", ["Mail:Port"] = "587" })
        .Build();
    var services = new ServiceCollection();
    services.AddSingleton<IConfiguration>(config);
    services.AddOptions<MailOptions>().BindConfiguration(MailOptions.Section);
    using var sp = services.BuildServiceProvider();
    var o = sp.GetRequiredService<IOptions<MailOptions>>().Value;
    return (o.Host, o.Port);
}
```

`BindConfiguration("Mail")` takes the section from the `IConfiguration` in the container; `Bind(section)` takes the section directly. A class receives settings through one of three interfaces:

| Interface | Lifetime | Sees changes | When |
|---|---|---|---|
| `IOptions<T>` | singleton | no | settings do not change after startup |
| `IOptionsSnapshot<T>` | scoped | in the next scope | a web request: a consistent value for the whole request |
| `IOptionsMonitor<T>` | singleton | yes, `CurrentValue` and `OnChange` | long-lived services, hot reload |

### Named options

One type can be configured several times under different names:

```csharp
public static (string Primary, string Backup, string Unknown) Named()
{
    var services = new ServiceCollection();
    services.Configure<MailOptions>("primary", o => o.Host = "smtp1");
    services.Configure<MailOptions>("backup", o => o.Host = "smtp2");
    using var sp = services.BuildServiceProvider();
    var monitor = sp.GetRequiredService<IOptionsMonitor<MailOptions>>();
    return (monitor.Get("primary").Host, monitor.Get("backup").Host, $"'{monitor.Get("typo").Host}'"); // no error
}
```

The result is `("smtp1", "smtp2", "''")`. Asking for a name nobody configured **does not throw** but returns an object with default values.

## Validating settings

A wrong value is better found at startup than on the first request:

```csharp
public static void ValidateAtStartup(IServiceCollection services) =>
    services.AddOptions<ClientOptions>().ValidateDataAnnotations().ValidateOnStart();
```

Without `ValidateOnStart` validation happens at the first access to `Value`. More on the ways to validate in the [advanced level](advanced.en.md#validating-options).

## What to choose

| Need | Take |
|---|---|
| a stateless service | `AddTransient`, or `AddSingleton` if it is thread-safe |
| one object per request | `AddScoped` |
| a library sets a default | `TryAdd*` |
| several implementations by name | keyed services ([advanced](advanced.en.md#keyed-services)) |
| a value from the container and a string from the caller | `ActivatorUtilities` |
| settings that do not change | `IOptions<T>` |
| settings changing on the fly | `IOptionsMonitor<T>` |
| secrets locally | user secrets, not `appsettings.json` |

## Beginner mistakes

- **Injecting `IConfiguration` into every class.** No types, no validation, you cannot see which settings a class needs. Use Options.
- **A scoped dependency in a singleton.** The service gets stuck for the whole application lifetime ([captive dependency](advanced.en.md#captive-dependency)).
- **`new` inside a class instead of a constructor parameter.** The dependency cannot be replaced in a test.
- **`GetService<T>()` from business code** (service locator): dependencies are not visible in the constructor.
- **Expecting `IOptions<T>` to update.** That is what `IOptionsSnapshot` and `IOptionsMonitor` are for.
- **A typo in a key.** The property silently keeps its default; enable `ErrorOnUnknownConfiguration` and validation.
- **Secrets in `appsettings.json` under git.**

## Related materials

- Prerequisites: [13 · DI, configuration, logging](../13-di-config-logging/basics.en.md)
- Next: [advanced level](advanced.en.md)
- Nearby: [ASP.NET Core 07 · Configuration and DI](../../../aspnet-core/modules/07-configuration-and-di/basics.en.md), [16 · Unit testing](../16-testing-unit/basics.en.md), [application-security 09 · Secrets and configuration](../../../application-security/modules/09-secrets-and-configuration/overview.en.md)
- Counterpart: [Angular 05 · Dependency injection](../../../angular/modules/05-dependency-injection/overview.en.md)

## Sources

- [Dependency injection in .NET](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)
- [Service registration methods](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection/service-registration)
- [Configuration in .NET](https://learn.microsoft.com/dotnet/core/extensions/configuration)
- [Configuration providers](https://learn.microsoft.com/dotnet/core/extensions/configuration-providers)
- [Options pattern in .NET](https://learn.microsoft.com/dotnet/core/extensions/options)
