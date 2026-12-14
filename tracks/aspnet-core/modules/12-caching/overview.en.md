---
title: "Caching"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 12-caching
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, caching, output-caching, hybrid-cache, http-caching]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Caching

🌐 [Русский](overview.ru.md) · **English**

## In short

A cache keeps a ready result so as not to compute it again. ASP.NET Core has a data cache (`IMemoryCache`, `IDistributedCache`, `HybridCache`), a server-side response cache (output caching) and control of client and proxy caches through HTTP headers.

## Key ideas

- The main difficulty is not putting in but removing in time.
- Every entry needs a lifetime and a limit on volume.
- `HybridCache` combines memory and a distributed cache and protects against a stampede.
- Output caching caches a whole response.
- Personal data is not cached under a shared key.

## Minimal example

```csharp
builder.Services.AddOutputCache();
app.UseOutputCache();
app.MapGet("/report", BuildReport).CacheOutput(p => p.Expire(TimeSpan.FromMinutes(5)));
```

## When to use it and when not

- ✅ Expensive and frequently read data that may be slightly stale.
- ❌ If the data must be exact at every moment or is rarely requested.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | IMemoryCache, output caching |
| [2. Advanced theory](advanced.en.md) | HybridCache, tags and invalidation, HTTP caching |
| [3. Expert theory](expert.en.md) | stampede, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 12-caching level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 12-caching level 6` |

## Related materials

- Prerequisites: [04 · Minimal APIs](../04-minimal-apis/overview.en.md)
- Recipe: [caching](../../../csharp/recipes/caching/overview.en.md)
- Distributed cache: [Redis](../../../redis/overview.en.md)
- Next step: [13 · HTTP clients](../13-http-clients/overview.en.md)
