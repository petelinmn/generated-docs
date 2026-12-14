---
title: "Performance and Native AOT: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 17-performance-and-aot
part: 3
tags: [aspnet-core, performance, native-aot, rate-limiting, response-compression]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Performance and Native AOT: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Request timeouts

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddRequestTimeouts();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseRequestTimeouts();

app.MapGet("/slow", async (CancellationToken ct) => { await Task.Delay(5000, ct); return "done"; })
    .WithRequestTimeout(TimeSpan.FromMilliseconds(100));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/slow")).StatusCode);
await app.StopAsync();
```

```text
504
```

The timeout works only because the handler passed the token to the operation. Under a debugger the timeout middleware does not act.

## Rate limiting

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddFixedWindowLimiter("small", w => { w.PermitLimit = 2; w.Window = TimeSpan.FromMinutes(1); });
});
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseRateLimiter();

app.MapGet("/", () => "ok").RequireRateLimiting("small");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
for (var i = 0; i < 3; i++) Console.WriteLine((int)(await http.GetAsync("/")).StatusCode);
await app.StopAsync();
```

```text
200
200
429
```

This limit is shared by all clients. A separate limit per client is made with a partitioned limiter (`AddPolicy`); with several instances of the application each has its own counters.

## JSON generation

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJson.Default));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/todo", () => new Todo(1, "learn"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/todo"));
await app.StopAsync();

record Todo(int Id, string Title);

[JsonSerializable(typeof(Todo))]
partial class AppJson : JsonSerializerContext;
```

```text
{"id":1,"title":"learn"}
```

## Best practices

- Asynchrony all the way and a `CancellationToken`.
- Pagination and projections instead of whole entities.
- `IAsyncEnumerable<T>` and streams for large responses.

## Common mistakes

- ❌ Leaving the rate limiter rejection code `503` when the client needs `429`.
- ❌ Logging every request body.

## Related materials

- [Recipe: rate limiting](../../../csharp/recipes/rate-limiting/basics.en.md)

## Sources

- [ASP.NET Core: Request timeouts](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts?view=aspnetcore-11.0)
- [ASP.NET Core: Rate limiting middleware](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-11.0)
