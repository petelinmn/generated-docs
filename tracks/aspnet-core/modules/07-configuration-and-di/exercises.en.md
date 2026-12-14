---
title: "Exercises: Configuration, DI and options"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 07-configuration-and-di
part: 1
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Configuration, DI and options

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 A counter per request and per application

**Task:** show that the shared counter grows between requests while the request counter is always 1.

**Expected result:**

```text
total=1 local=1
total=2 local=1
```

<details><summary>Hint</summary>

Register one class twice through two different types.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<Total>();
builder.Services.AddScoped<Local>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Total total, Local local) => $"total={total.Add()} local={local.Add()}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
for (var i = 0; i < 2; i++) Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class Counter { private int value; public int Add() => Interlocked.Increment(ref value); }
class Total : Counter;
class Local : Counter;
```

</details>

## 2. 🟡 A decorator

**Task:** wrap a price service in a caching decorator with the built-in container.

**Expected result:**

```text
load tea
3
3
```

<details><summary>Hint</summary>

Register the concrete class, and the interface with a factory.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<SlowPrices>();
builder.Services.AddSingleton<IPrices>(sp => new CachedPrices(sp.GetRequiredService<SlowPrices>()));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/price/{id}", (string id, IPrices prices) => prices.Get(id));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/price/tea"));
Console.WriteLine(await http.GetStringAsync("/price/tea"));
await app.StopAsync();

interface IPrices { int Get(string id); }
class SlowPrices : IPrices { public int Get(string id) { Console.WriteLine($"load {id}"); return id.Length; } }
class CachedPrices(IPrices inner) : IPrices
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> cache = new();
    public int Get(string id) => cache.GetOrAdd(id, inner.Get);
}
```

This is a teaching cache without a size limit; a real cache is covered in [module 12](../12-caching/overview.en.md).

</details>

## 3. 🟡 Settings that change at run time

**Task:** change a configuration value while running and show the difference between `IOptions` and `IOptionsMonitor`.

**Expected result:**

```text
options=old monitor=old
options=old monitor=new
```

<details><summary>Hint</summary>

Assign `app.Configuration["Feature:Name"]` and call `((IConfigurationRoot)app.Configuration).Reload()`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?> { ["Feature:Name"] = "old" });
builder.Services.Configure<Feature>(builder.Configuration.GetSection("Feature"));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/", (Microsoft.Extensions.Options.IOptions<Feature> once, Microsoft.Extensions.Options.IOptionsMonitor<Feature> live) =>
    $"options={once.Value.Name} monitor={live.CurrentValue.Name}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
app.Configuration["Feature:Name"] = "new";
((IConfigurationRoot)app.Configuration).Reload();
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();

class Feature { public string Name { get; set; } = ""; }
```

</details>
