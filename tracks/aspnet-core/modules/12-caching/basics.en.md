---
title: "Caching: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DI](../07-configuration-and-di/basics.en.md) · **Time:** ~1 h

## Why you need this

The same report should not be built for each of a thousand requests.

## IMemoryCache

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddMemoryCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var builds = 0;
app.MapGet("/price/{id}", async (string id, IMemoryCache cache) => await cache.GetOrCreateAsync($"price:{id}", entry =>
{
    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
    return Task.FromResult($"{id} build {++builds}");
}));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var id in new[] { "tea", "tea", "coffee" }) Console.WriteLine(await http.GetStringAsync($"/price/{id}"));
await app.StopAsync();
```

```text
tea build 1
tea build 1
coffee build 2
```

The second request for `tea` did not build the value again. The key must include everything the result depends on.

## Output caching

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOutputCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseOutputCache();

var builds = 0;
app.MapGet("/report", () => $"report {Interlocked.Increment(ref builds)}").CacheOutput(p => p.Expire(TimeSpan.FromMinutes(5)));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/report?x=1"));
Console.WriteLine(await http.GetStringAsync("/report?x=1"));
Console.WriteLine(await http.GetStringAsync("/report?x=2"));
await app.StopAsync();
```

```text
report 1
report 1
report 2
```

The server stores the whole response; by default different query strings are different entries. By default only `200` responses to `GET` and `HEAD` without authentication and without `Set-Cookie` are cached.

## Beginner mistakes

- ❌ A cache without a lifetime.
- ❌ A key without the user or language identifier although the response depends on them.
- ❌ Changing an object taken from `IMemoryCache`: everyone will see it.

## Related materials

- [Recipe: caching](../../../csharp/recipes/caching/basics.en.md)

## Sources

- [ASP.NET Core: Caching overview](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/overview?view=aspnetcore-11.0)
- [ASP.NET Core: Output caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output?view=aspnetcore-11.0)
