---
title: "Performance and Native AOT: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Performance and Native AOT: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** `async`/`await` · **Time:** ~1 h

## Why you need this

A slow service means hardware costs and users who have left. But without measurements it is easy to optimise the wrong thing.

## What to measure

Requests per second, latency by percentiles (p50, p99), the error rate, memory and GC pauses. Tools: `dotnet-counters` for metrics, `dotnet-trace` for a profile, BenchmarkDotNet for single methods, load generators for the whole service.

## Response compression

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddResponseCompression();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseResponseCompression();

app.MapGet("/text", () => new string('a', 10_000));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var encoding in new[] { "zstd", "br", "gzip", "identity" })
{
    var request = new HttpRequestMessage(HttpMethod.Get, "/text");
    request.Headers.AcceptEncoding.ParseAdd(encoding);
    var response = await http.SendAsync(request);
    var bytes = (await response.Content.ReadAsByteArrayAsync()).Length;
    Console.WriteLine($"{encoding}: {response.Content.Headers.ContentEncoding.FirstOrDefault() ?? "none"} smaller={bytes < 10_000} vary={response.Headers.Vary}");
}
await app.StopAsync();
```

```text
zstd: zstd smaller=True vary=Accept-Encoding
br: br smaller=True vary=Accept-Encoding
gzip: gzip smaller=True vary=Accept-Encoding
identity: none smaller=False vary=Accept-Encoding
```

In .NET 11 Zstandard is enabled by default together with Brotli and gzip. Over HTTPS compression in the middleware is off by default (`EnableForHttps`), because compressing secrets together with user input enables attacks such as BREACH. Often a proxy does the compression.

## Beginner mistakes

- ❌ `.Result`, `.Wait()` → thread pool starvation.
- ❌ Reading a large file whole into a `byte[]`.
- ❌ A thousand rows from the database without pagination.

## Related materials

- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [ASP.NET Core: Performance best practices](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices?view=aspnetcore-11.0)
- [ASP.NET Core: Response compression](https://learn.microsoft.com/en-us/aspnet/core/performance/response-compression?view=aspnetcore-11.0)
