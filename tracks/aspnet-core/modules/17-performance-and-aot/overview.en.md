---
title: "Performance and Native AOT"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 17-performance-and-aot
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Performance and Native AOT

🌐 [Русский](overview.ru.md) · **English**

## In short

The performance of a web application is latency, throughput and memory under load. ASP.NET Core is fast out of the box; losses usually arise in your own code: blocking, needless allocations, database queries.

## Key ideas

- Measure first, then change.
- Do not block pool threads.
- Pass large data as a stream rather than whole in memory.
- Protect yourself from overload with timeouts and rate limiting.
- Native AOT speeds up startup and reduces memory at the price of restrictions.

## Minimal example

```csharp
builder.Services.AddResponseCompression();
app.UseResponseCompression();
```

## When to use it and when not

- ✅ Optimisations where measurements showed a problem.
- ❌ Do not complicate code for microseconds on an endpoint that waits hundreds of milliseconds for a database.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | asynchrony, compression, what to measure |
| [2. Advanced theory](advanced.en.md) | timeouts, rate limiting, JSON generation |
| [3. Expert theory](expert.en.md) | Native AOT, default value gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 17-performance-and-aot level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 17-performance-and-aot level 6` |

## Related materials

- Prerequisites: [04 · Minimal APIs](../04-minimal-apis/overview.en.md), [12 · Caching](../12-caching/overview.en.md)
- Recipe: [rate limiting](../../../csharp/recipes/rate-limiting/overview.en.md)
- In C#: [memory and GC in C#](../../../csharp/modules/12-memory-and-gc/overview.en.md), [performance](../../../csharp/modules/19-performance/overview.en.md)
- Next step: [18 · SignalR and gRPC](../18-realtime-and-grpc/overview.en.md)
