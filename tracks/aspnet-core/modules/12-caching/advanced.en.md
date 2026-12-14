---
title: "Caching: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Caching: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## HybridCache

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.Extensions.Caching.Hybrid@11.0.0
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddHybridCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var builds = 0;
app.MapGet("/user/{id}", async (int id, HybridCache cache, CancellationToken ct) =>
    await cache.GetOrCreateAsync($"user:{id}", async token =>
    {
        await Task.Delay(200, token);
        return $"user {id} build {Interlocked.Increment(ref builds)}";
    }, tags: ["users"], cancellationToken: ct));
app.MapDelete("/cache/users", async (HybridCache cache) => await cache.RemoveByTagAsync("users"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var answers = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => http.GetStringAsync("/user/1")));
Console.WriteLine($"{answers.Distinct().Count()} distinct: {answers[0]}");
await http.DeleteAsync("/cache/users");
Console.WriteLine(await http.GetStringAsync("/user/1"));
await app.StopAsync();
```

```text
1 distinct: user 1 build 1
user 1 build 2
```

Twenty simultaneous requests caused one build: this is stampede protection. If an `IDistributedCache` is registered (for example [Redis](../../../redis/overview.en.md)), it becomes the second level.

## Output cache invalidation

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.OutputCaching;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOutputCache();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseOutputCache();

var title = "old";
app.MapGet("/title", () => title).CacheOutput(p => p.Tag("titles"));
app.MapPut("/title/{value}", async (string value, IOutputCacheStore store, CancellationToken ct) =>
{
    title = value;
    await store.EvictByTagAsync("titles", ct);
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/title"));
await http.PutAsync("/title/new", null);
Console.WriteLine(await http.GetStringAsync("/title"));
await app.StopAsync();
```

```text
old
new
```

## Client and proxy caches

`Cache-Control` controls other people's caches, `ETag` and `If-None-Match` let you answer `304` without a body:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/logo", () => Results.Bytes("logo-bytes"u8.ToArray(), "text/plain", entityTag: new Microsoft.Net.Http.Headers.EntityTagHeaderValue("\"v1\"")));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var first = await http.GetAsync("/logo");
Console.WriteLine($"{(int)first.StatusCode} {first.Headers.ETag}");
var request = new HttpRequestMessage(HttpMethod.Get, "/logo");
request.Headers.IfNoneMatch.Add(first.Headers.ETag!);
Console.WriteLine((int)(await http.SendAsync(request)).StatusCode);
await app.StopAsync();
```

```text
200 "v1"
304
```

## Best practices

- A lifetime plus invalidation on an event.
- Limit the size (`SizeLimit`) and measure the hit rate.
- For personal data use `Cache-Control: private` or `no-store`.

## Common mistakes

- ❌ A local cache with several instances without accounting for divergence.
- ❌ A key from unchecked input without a limit: memory grows.

## Related materials

- [Redis patterns](../../../redis/overview.en.md)

## Sources

- [ASP.NET Core: HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid?view=aspnetcore-11.0)
- [ASP.NET Core: Response caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/response?view=aspnetcore-11.0)
