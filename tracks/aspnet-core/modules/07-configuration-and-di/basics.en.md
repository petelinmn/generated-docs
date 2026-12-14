---
title: "Configuration, DI and options on the web: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Configuration, DI and options on the web: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DI in C#](../../../csharp/modules/13-di-config-logging/basics.en.md) · **Time:** ~1 h

## Why you need this

A server processes many requests at the same time. You need to understand which objects they share and which are their own.

## Lifetime within a request

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<Single>();
builder.Services.AddScoped<PerRequest>();
builder.Services.AddTransient<EveryTime>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Single s1, PerRequest p1, PerRequest p2, EveryTime t1, EveryTime t2) =>
    $"single={s1.Id} scoped={p1.Id},{p2.Id} transient={t1.Id},{t2.Id}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

static class Ids { private static int next; public static int Next() => Interlocked.Increment(ref next); }
class Single { public int Id { get; } = Ids.Next(); }
class PerRequest { public int Id { get; } = Ids.Next(); }
class EveryTime { public int Id { get; } = Ids.Next(); }
```

```text
single=1 scoped=2,2 transient=3,4
single=1 scoped=5,5 transient=6,7
```

A singleton is one per application, scoped is one per request, transient is new every time it is resolved.

## Settings

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Shop:Name"] = "Books", ["Shop:PageSize"] = "20" });
builder.Services.Configure<ShopOptions>(builder.Configuration.GetSection("Shop"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Microsoft.Extensions.Options.IOptions<ShopOptions> options) => $"{options.Value.Name} {options.Value.PageSize}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class ShopOptions { public string Name { get; set; } = ""; public int PageSize { get; set; } = 10; }
```

```text
Books 20
```

Values are taken from `appsettings.json`, environment variables (`Shop__Name`) and arguments; a later source overrides an earlier one. Secrets are not put into the repository.

## Beginner mistakes

- ❌ A mutable field in a singleton without synchronisation.
- ❌ `builder.Configuration["..."]` all over the code → ✅ options.
- ❌ `BuildServiceProvider()` during registration → ✅ a factory or `IConfigureOptions`.

## Related materials

- [Hosting and configuration](../01-hosting/basics.en.md)

## Sources

- [ASP.NET Core: Dependency injection](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-11.0)
- [ASP.NET Core: Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-11.0)
