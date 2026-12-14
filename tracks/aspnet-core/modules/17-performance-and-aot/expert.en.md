---
title: "Performance and Native AOT: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Performance and Native AOT: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

An ordinary application is compiled by the JIT while running and uses reflection. Native AOT compiles everything ahead of time and trims unused code: what is reached by reflection may disappear. That is why source generators replace it in Minimal API binding and in JSON.

```mermaid
flowchart LR
    S[C# code] --> G[Source generators] --> IL[IL] --> T[Trimming] --> N[Native binary]
```

## Reference

| Feature in Native AOT | Support |
|---|---|
| Minimal APIs, gRPC, JWT | yes |
| MVC, Razor Pages, Blazor Server | no |
| SignalR | partial |
| dynamic assembly loading, `Reflection.Emit` | no |

The template: `dotnet new webapiaot`. `WebApplication.CreateSlimBuilder` includes fewer features: for example no HTTPS and HTTP/3 in Kestrel by default. Publishing: `dotnet publish -c Release` with `PublishAot=true`; the platform C++ tools are required.

## Gotchas

### The default rejection is 503

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddRateLimiter(o => o.AddConcurrencyLimiter("one", c => { c.PermitLimit = 1; c.QueueLimit = 0; }));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseRateLimiter();

var release = new TaskCompletionSource();
var entered = new TaskCompletionSource();
app.MapGet("/", async () => { entered.TrySetResult(); await release.Task; return "ok"; }).RequireRateLimiting("one");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var first = http.GetAsync("/");
await entered.Task;
Console.WriteLine((int)(await http.GetAsync("/")).StatusCode);
release.SetResult();
Console.WriteLine((int)(await first).StatusCode);
await app.StopAsync();
```

```text
503
200
```

### Blocking versus await

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Diagnostics;

ThreadPool.SetMinThreads(2, 2);
ThreadPool.GetMaxThreads(out _, out var io);
ThreadPool.SetMaxThreads(Math.Max(2, Environment.ProcessorCount), io);

var count = Environment.ProcessorCount * 4;
var watch = Stopwatch.StartNew();
await Task.WhenAll(Enumerable.Range(0, count).Select(_ => Task.Run(async () => await Task.Delay(200))));
Console.WriteLine($"await: under 1s = {watch.ElapsedMilliseconds < 1000}");

watch.Restart();
await Task.WhenAll(Enumerable.Range(0, count).Select(_ => Task.Run(() => Thread.Sleep(200))));
Console.WriteLine($"blocking: slower = {watch.ElapsedMilliseconds >= 600}");
```

```text
await: under 1s = True
blocking: slower = True
```

A pending `await` occupies no thread, a blocking call does; with a limited pool the work queues up.

## Trade-offs and alternatives

- AOT: fast startup and little memory against restrictions and a long build.
- ReadyToRun is a middle option without the AOT restrictions.
- Horizontal scaling is often cheaper than micro-optimisations.

## Interview questions

**1. What is thread pool starvation?**

<details><summary>Answer</summary>

All pool threads are blocked and new requests wait.

</details>

**2. Why percentiles and not the average?**

<details><summary>Answer</summary>

The average hides slow requests.

</details>

**3. Why is compression over HTTPS off?**

<details><summary>Answer</summary>

Compression attacks (CRIME, BREACH).

</details>

**4. Rate limiting algorithms?**

<details><summary>Answer</summary>

Fixed window, sliding window, token bucket, concurrency.

</details>

**5. What does Native AOT give?**

<details><summary>Answer</summary>

Fast startup, less memory, one native file.

</details>

**6. What does not work in it?**

<details><summary>Answer</summary>

MVC, free reflection, code generation at run time.

</details>

**7. Why a source generator for JSON?**

<details><summary>Answer</summary>

Serialization without reflection.

</details>

**8. What is the default rate limiter status?**

<details><summary>Answer</summary>

`503`.

</details>

**9. How do you find the cause of memory growth?**

<details><summary>Answer</summary>

GC metrics, a dump (`dotnet-dump`), an allocation profile.

</details>

**10. What is usually the bottleneck?**

<details><summary>Answer</summary>

The database and external calls, not the framework.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| compression | `AddResponseCompression` or a proxy |
| hanging requests | `AddRequestTimeouts` |
| protection from a flood | `AddRateLimiter` |
| fast startup | Native AOT |

## Related materials

- [19 · Observability](../19-deployment-and-observability/overview.en.md)

## Sources

- [ASP.NET Core: Native AOT](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/native-aot?view=aspnetcore-11.0)
- [.NET: Diagnostic tools](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/)
