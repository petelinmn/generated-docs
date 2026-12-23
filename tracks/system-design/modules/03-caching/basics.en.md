---
title: "Caching: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 03-caching
part: 1
tags: [caching, cache-aside, ttl, hybridcache, stampede, invalidation]
versions: ".NET 11, C# 15, Microsoft.Extensions.Caching.Hybrid 11.0.1 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Caching: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Scaling and load balancing](../02-scalability-and-load-balancing/basics.en.md), async/await, DI in .NET · **Time:** ~2 h

## What this module is about

After [module 02](../02-scalability-and-load-balancing/basics.en.md) the messenger's application instances can be added without limit, but they all go to one database, which scales worse. A significant part of the requests are identical: the profile of a popular user, the chat list, a reference table. Reading them from the database every time is wasteful. The solution is a **cache**: a fast temporary store of recently read data.

The module answers these questions:

1. **Where caches exist** and how their levels differ.
2. **How an application works with a cache**: the cache-aside pattern, entry lifetime, invalidation.
3. **What goes wrong**: stale data and the flood of requests when the cache is empty (cache stampede), and how to limit them with `HybridCache`.

After the module you will be able to implement caching of a price or profile with a lifetime and a reset after a write, explain where a stale value comes from, and protect against a flood of identical requests. The next step is [data storage](../04-data-storage/basics.en.md): what stands behind a cache and how to choose a storage.

## What a cache is and where it exists

An analogy: a cook keeps the most frequent ingredients on the work table and takes the rest from the pantry. The table is small but quicker to reach; the pantry is roomy but farther. If 99% of requests are served by the cache, then at 10,000 requests per second only 100 reach the database. But the reverse is true too: when the cache fails or is cleared, the database suddenly receives all 10,000, and the system may not hold.

| Where | What it caches | Who controls it |
|---|---|---|
| Browser | HTTP responses | `Cache-Control` headers |
| CDN and proxies | static content and public responses | headers and CDN settings |
| Application memory (L1) | objects | application code |
| Distributed cache (L2), for example [Redis](../../../redis/overview.en.md) | serialised values | application code |
| Database | data and index pages | the DBMS |

L1 is the fastest, but every instance has its own: with several instances the same object is cached several times and may differ among them. L2 is shared by all, but farther: reaching it takes a network request.

```mermaid
flowchart LR
    C[Request] --> A[Application]
    A -->|1. is it there?| K[(Cache)]
    K -->|hit: value| A
    K -.->|miss| A
    A -->|2. read| D[(Database)]
    A -->|3. put into the cache with TTL| K
```

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project and add the packages:

```bash
dotnet new console -o caching
cd caching
dotnet add package Microsoft.Extensions.Caching.Hybrid
dotnet add package Microsoft.Extensions.DependencyInjection
```

Place the files `Ex01_CacheAside.cs` and `Ex04_HybridCache.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts.

## Cache-aside

In the **cache-aside** pattern the application itself manages the cache: on a read it first looks into the cache; on a **miss** (no entry) it reads from the database and puts the result into the cache; on a **hit** the database is not touched. After a write the application removes the entry from the cache so that the next read takes the fresh value.

**TTL** (time to live) is the period after which an entry is considered absent. Time comes from `TimeProvider`: this way the program (and tests) can "move the clock" instead of waiting minutes.

The file `Ex01_CacheAside.cs`:

```csharp
// Example: cache-aside with TTL, and invalidation after a write.
// Module: system-design/03-caching (basics)
// Tests: dotnet test --filter "FullyQualifiedName~CacheAside"
using System.Collections.Concurrent;

namespace CachingDesign.Examples;

public sealed class TtlCache<TKey, TValue>(TimeProvider clock) where TKey : notnull
{
    private readonly ConcurrentDictionary<TKey, (TValue Value, DateTimeOffset ExpiresAt)> _entries = new();

    public bool TryGet(TKey key, out TValue value)
    {
        if (_entries.TryGetValue(key, out var e) && clock.GetUtcNow() < e.ExpiresAt)
        {
            value = e.Value;
            return true;
        }
        value = default!;
        return false;
    }

    public void Set(TKey key, TValue value, TimeSpan ttl) => _entries[key] = (value, clock.GetUtcNow() + ttl);

    public void Remove(TKey key) => _entries.TryRemove(key, out _);
}

public sealed class ProductStore
{
    private readonly ConcurrentDictionary<int, decimal> _prices = new();
    public int Reads { get; private set; }

    public decimal Read(int id) { Reads++; return _prices.GetValueOrDefault(id); }
    public void Write(int id, decimal price) => _prices[id] = price;
}

public sealed class PriceService(ProductStore store, TtlCache<int, decimal> cache)
{
    private static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    public decimal GetPrice(int id)
    {
        if (cache.TryGet(id, out decimal cached)) return cached;
        decimal price = store.Read(id);
        cache.Set(id, price, Ttl);
        return price;
    }

    public void SetPrice(int id, decimal price)
    {
        store.Write(id, price);
        cache.Remove(id); // delete, do not update: concurrent writers could leave the older value
    }
}
```

- `TtlCache` is a thread-safe dictionary in which every entry stores its expiry time.
- `ProductStore` stands in for the database and counts accesses to it (`Reads`).
- `PriceService` implements cache-aside: `GetPrice` reads through the cache, `SetPrice` writes to the database and **removes** the entry rather than updating it: with two simultaneous writes an update could leave an older value in the cache.

The start of `Program.cs`:

```csharp
using CachingDesign.Examples;
using Microsoft.Extensions.DependencyInjection;

// A clock that tests (and this demo) can move forward.
var clock = new ManualClock();
var store = new ProductStore();
var service = new PriceService(store, new TtlCache<int, decimal>(clock));

// 1. Cache-aside: the first read goes to the store, the second is a hit.
store.Write(1, 100m);
Console.WriteLine($"read 1: {service.GetPrice(1)}, store reads = {store.Reads}");
Console.WriteLine($"read 2: {service.GetPrice(1)}, store reads = {store.Reads}");

// 2. A write through the service invalidates the cache.
service.SetPrice(1, 120m);
Console.WriteLine($"after SetPrice: {service.GetPrice(1)}, store reads = {store.Reads}");

// 3. A write that bypasses the service leaves a stale value until the TTL expires.
store.Write(1, 150m);
Console.WriteLine($"after a direct write: {service.GetPrice(1)} (stale)");
clock.Advance(TimeSpan.FromMinutes(5));
Console.WriteLine($"after the TTL: {service.GetPrice(1)}, store reads = {store.Reads}");
```

Add a clock controlled by the program at the end of the file:

```csharp
sealed class ManualClock : TimeProvider
{
    private DateTimeOffset _now = DateTimeOffset.UnixEpoch;
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan by) => _now += by;
}
```

```text
read 1: 100, store reads = 1
read 2: 100, store reads = 1
after SetPrice: 120, store reads = 2
after a direct write: 120 (stale)
after the TTL: 150, store reads = 3
```

Walk-through:

- The first read is a miss: `store reads = 1`. The second is a hit: the number of database accesses did not grow although a request was made.
- `SetPrice(1, 120m)` wrote to the database and removed the entry from the cache; the next read is a miss again (`store reads = 2`) and returned 120.
- A direct write to the database bypassing the service (`store.Write(1, 150m)`) went unnoticed by the cache: it keeps returning the **stale** value 120. This happens when the database is changed by another service, a script or an administrator.
- Only after the TTL expired (five minutes) did the entry disappear, and the read gave the current 150. TTL is insurance against a missed invalidation: it limits how long a value can be stale.

Hence the rule for choosing TTL: the more costly a stale value is (a product price), the shorter the period; the more rarely data changes (a country reference), the longer it can be. Cache invalidation, removing entries when data changes, is hard because you have to know *who else* can change the data.

## Cache stampede

What happens when a popular entry is absent (the TTL expired or the cache was restarted) and there are many requests? If each of them sees a miss, **all** go to the database for the same thing at once. That is a cache stampede: the database receives hundreds of identical heavy queries instead of one.

`HybridCache` from the `Microsoft.Extensions.Caching.Hybrid` package protects against this: it combines L1 (process memory) and an optional L2 (a distributed cache), performs cache-aside in one call and **merges concurrent misses** of one key into a single load. It can also drop entries by **tag**: keys can be labelled and all entries with a label removed at once.

The file `Ex04_HybridCache.cs`:

```csharp
// Example: HybridCache coalesces concurrent misses and invalidates by tag.
// Module: system-design/03-caching (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Hybrid"
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace CachingDesign.Examples;

public static class HybridCacheFactory
{
    public static ServiceProvider Build()
    {
        var services = new ServiceCollection();
        services.AddHybridCache(o => o.DefaultEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = TimeSpan.FromMinutes(5),           // overall (L2) lifetime
            LocalCacheExpiration = TimeSpan.FromMinutes(1), // in-process (L1) lifetime
        });
        return services.BuildServiceProvider();
    }
}

public sealed class CatalogService(HybridCache cache)
{
    private int _loads;
    public int Loads => _loads;

    public ValueTask<string> GetNameAsync(int id, Task gate, CancellationToken ct = default) =>
        cache.GetOrCreateAsync(
            $"product:{id}",
            async _ =>
            {
                Interlocked.Increment(ref _loads);
                await gate; // stands in for a slow database query
                return $"Product {id}";
            },
            tags: ["products"],
            cancellationToken: ct);

    public ValueTask InvalidateAllAsync(CancellationToken ct = default) => cache.RemoveByTagAsync("products", ct);
}
```

`Expiration` sets the overall entry lifetime (in L2), `LocalCacheExpiration` the lifetime in L1; it is shorter in L1 so that instances pick up changes sooner. The lambda in `GetOrCreateAsync` is called only on a miss; `await gate` stands in for a slow database query. The continuation of `Program.cs`:

```csharp
// 4. A stampede: ten concurrent misses of one key all go to the slow store.
var cache = new TtlCache<int, string>(clock);
int loads = 0;
async Task<string> NaiveGet(int id)
{
    if (cache.TryGet(id, out var hit)) return hit;
    Interlocked.Increment(ref loads);
    await Task.Delay(100); // a slow database query
    cache.Set(id, $"Product {id}", TimeSpan.FromMinutes(5));
    return $"Product {id}";
}
await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => NaiveGet(7)));
Console.WriteLine($"naive cache-aside, 10 concurrent callers: {loads} loads");

// 5. HybridCache loads once for the same ten callers.
using var provider = HybridCacheFactory.Build();
var catalog = new CatalogService(provider.GetRequiredService<Microsoft.Extensions.Caching.Hybrid.HybridCache>());
var gate = Task.Delay(100);
await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => catalog.GetNameAsync(7, gate).AsTask()));
Console.WriteLine($"HybridCache, 10 concurrent callers: {catalog.Loads} load");
await catalog.InvalidateAllAsync();
await catalog.GetNameAsync(7, Task.CompletedTask);
Console.WriteLine($"after RemoveByTag: {catalog.Loads} loads");
```

```text
naive cache-aside, 10 concurrent callers: 10 loads
HybridCache, 10 concurrent callers: 1 load
after RemoveByTag: 2 loads
```

Walk-through:

- The plain cache-aside implementation made **ten** accesses to the "database" for ten simultaneous requests of one key: before the first request put the value into the cache, the others had already got a miss.
- `HybridCache` loaded the value **once** for the same ten calls: the other nine waited for the result of the first.
- `RemoveByTagAsync("products")` invalidated all entries with that tag, and the next call triggered a load again (`2 loads`). This is how a whole group of data is reset after a mass change.

Merging misses works within one process. In a cluster of many instances each may load the value independently, so against a stampede after a restart of the whole cache people also use TTL jitter and warming, covered in the [advanced theory](advanced.en.md#cache-stampede).

## When to use

| Situation | Is a cache suitable |
|---|---|
| Data is read often and changes rarely (profiles, reference tables, catalogue) | yes, TTL from minutes to hours |
| The result is expensive to compute (an aggregate, a report) | yes, with explicit invalidation |
| Data must be strictly current (an account balance at debit time) | no: read from the source, and use a cache only for display |
| Unique requests without repeats | no: there will always be misses, the cache only adds work |
| Entries of hundreds of megabytes | careful: it evicts everything else, object storage and a CDN are better |

| Option | Speed | Shared between instances | When to take it |
|---|---|---|---|
| L1: application memory (`IMemoryCache`) | fastest | no | small data, divergence between instances is acceptable |
| L2: [Redis](../../../redis/overview.en.md) | a network request | yes | shared data, sessions, counters |
| `HybridCache` (L1 + L2) | fast for hot keys | yes (via L2) | a universal choice in .NET, protection against stampede needed |
| HTTP cache and CDN | never reaches the server | yes | public responses and static content ([advanced theory](advanced.en.md#http-caching)) |
| The database's own query cache | depends on the DBMS | yes | does not replace an application cache |

How to cache specifically in ASP.NET Core is in the [recipe](../../../csharp/recipes/caching/overview.en.md).

## Try it yourself

<details>
<summary>1. Change the TTL in <code>PriceService</code> to 10 seconds and move the clock by 11 seconds instead of 5 minutes. What changes in the output?</summary>

The last line still shows 150 and `store reads = 3`: the entry expired after 10 seconds. The stale value 120 now lives for 10 seconds instead of 5 minutes: a short TTL reduces staleness time but increases the number of database accesses.

</details>

<details>
<summary>2. In <code>SetPrice</code>, replace the removal with <code>cache.Set(id, price, Ttl)</code>. What problem does this create with two simultaneous writes?</summary>

Two writers may write values A and B to the database and to the cache in the opposite order: the database holds B, and the cache A, and the mismatch lasts until the TTL ends. Removing the entry is safer: the next read takes the current value from the database itself.

</details>

<details>
<summary>3. Why did <code>HybridCache</code> call the load once in the stampede example while plain cache-aside called it ten times?</summary>

The plain version checks the cache and then goes to the database: time passes between these steps, and all ten calls manage to see an empty cache. `HybridCache` keeps a list of loads "in flight" per key and attaches new callers to the load that is already running.

</details>

## Beginner mistakes

- ❌ A cache without TTL → ✅ always limit the lifetime: it insures against a missed invalidation.
- ❌ A key without part of the input (language, user, API version) → ✅ everything that affects the result goes into the key, otherwise one user gets another's data.
- ❌ Invalidating the cache first and then writing to the database → ✅ write first, remove after: otherwise a parallel read puts the old value into the cache.
- ❌ Treating the cache as a store → ✅ the system must survive its clearing, and data must live in the source.
- ❌ Caching data that must be strictly current → ✅ read from the source.
- ❌ Not counting the hit ratio → ✅ measure it: a cache with a low hit ratio only adds latency.

## Summary

- A cache keeps recently read data faster than the source; it exists in the browser, CDN, application memory (L1), as a distributed one (L2) and in the database itself.
- In cache-aside the application reads through the cache, on a miss takes from the source and puts with a TTL, and after a write removes the entry.
- TTL limits staleness time: the cache returns an old value if data is changed bypassing the service.
- A stampede arises when many calls get a miss at once; `HybridCache` merges them into one load and can drop entries by tag.
- A cache does not suit strictly current data or requests without repeats.

**Next:** a cache takes part of the reads off the storage, but writing and storing remain with it. Which storages exist and how to choose a suitable one is in [module 04 · Data storage](../04-data-storage/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — write strategies, eviction, protection against stampede
- Before: [02 · Scaling and load balancing](../02-scalability-and-load-balancing/basics.en.md)
- Next module: [04 · Data storage](../04-data-storage/basics.en.md)
- Analogue: [Redis](../../../redis/overview.en.md), [Caching recipe in ASP.NET Core](../../../csharp/recipes/caching/overview.en.md)

## Sources

- [HybridCache in ASP.NET Core](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid)
- [Cache-Aside pattern](https://learn.microsoft.com/azure/architecture/patterns/cache-aside)
