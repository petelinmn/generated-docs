---
title: "Caching: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 12-caching
part: 2
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Caching: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The output caching middleware builds a key from the request and the `VaryBy` rules and looks for an entry in `IOutputCacheStore`; on a miss it buffers the response and stores it. Simultaneous requests for one key by default wait for the first.

```mermaid
flowchart LR
    R[Request] --> K[Key] --> S{In store?}
    S -->|yes| C[Cached response]
    S -->|no| L[Lock per key] --> H[Handler] --> W[Store and send]
```

## Reference

| Means | Where it lives | Shared between instances |
|---|---|---|
| `IMemoryCache` | process memory | no |
| `IDistributedCache` | external store, `byte[]` | yes |
| `HybridCache` | both levels | the second level |
| output cache | memory or Redis | depends on the store |
| HTTP cache | client, proxy, CDN | — |

.NET 11 added `IOutputCachePolicyProvider` for choosing policies in code and the `CacheView` component in Blazor.

## Gotchas

### Authenticated requests are not cached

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
app.MapGet("/data", () => $"{Interlocked.Increment(ref builds)}").CacheOutput();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/data"));
Console.WriteLine(await http.GetStringAsync("/data"));
http.DefaultRequestHeaders.Authorization = new("Bearer", "x");
Console.WriteLine(await http.GetStringAsync("/data"));
Console.WriteLine(await http.GetStringAsync("/data"));
await app.StopAsync();
```

```text
1
1
2
3
```

This protects against leaking other people's data. Override it with your own policy only when the response is the same for everyone.

### GetOrCreate in IMemoryCache does not protect against a stampede

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var cache = new MemoryCache(new MemoryCacheOptions());
var builds = 0;
var gate = new TaskCompletionSource();
var calls = Enumerable.Range(0, 5).Select(_ => cache.GetOrCreateAsync("k", async _ =>
{
    Interlocked.Increment(ref builds);
    await gate.Task;
    return 1;
})).ToArray();
gate.SetResult();
await Task.WhenAll(calls);
Console.WriteLine($"builds={builds}");
```

```text
builds=5
```

All five calls did not find the value and built it. `HybridCache` builds once in such a situation.

## Trade-offs and alternatives

- Process memory is the fastest but each instance has its own.
- A distributed cache is shared, but it is a network and serialization.
- A CDN takes the most load off the server, and invalidation there is the slowest.

## Interview questions

**1. The kinds of cache in ASP.NET Core?**

<details><summary>Answer</summary>

Data in memory and distributed, hybrid, output, HTTP.

</details>

**2. What is a cache stampede?**

<details><summary>Answer</summary>

Many requests build one missing value at the same time.

</details>

**3. Output and response caching, the difference?**

<details><summary>Answer</summary>

The first is controlled by the server, the second follows HTTP headers.

</details>

**4. Why tags?**

<details><summary>Answer</summary>

To remove a group of entries at once.

</details>

**5. What is an `ETag`?**

<details><summary>Answer</summary>

A resource version mark for conditional requests.

</details>

**6. `no-cache` and `no-store`?**

<details><summary>Answer</summary>

The first means revalidate before use, the second do not store.

</details>

**7. What must be part of a key?**

<details><summary>Answer</summary>

Everything that affects the result.

</details>

**8. Why is an unlimited cache dangerous?**

<details><summary>Answer</summary>

It grows until memory is exhausted.

</details>

**9. How do you keep the caches of several instances consistent?**

<details><summary>Answer</summary>

A shared cache, a short lifetime or broadcasting invalidation.

</details>

**10. Why must an object from the cache not be changed?**

<details><summary>Answer</summary>

`IMemoryCache` stores a reference, everyone will see the changes.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| data, one instance | `IMemoryCache` |
| data, several instances | `HybridCache` |
| a whole response | `CacheOutput` |
| saving traffic | `ETag`, `Cache-Control` |

## Related materials

- [17 · Performance](../17-performance-and-aot/overview.en.md)

## Sources

- [ASP.NET Core: In-memory caching](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/memory?view=aspnetcore-11.0)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
