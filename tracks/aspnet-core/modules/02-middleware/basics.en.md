---
title: "The middleware pipeline: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# The middleware pipeline: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [hosting](../01-hosting/basics.en.md) · **Time:** ~1 h

## Why it matters

Every request has to be logged, its user checked, its errors handled. Repeating this in every handler is not an option, so such steps move into the pipeline.

## Execution order

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    Console.WriteLine("A before");
    await next(context);
    Console.WriteLine("A after");
});
app.Use(async (context, next) =>
{
    Console.WriteLine("B before");
    await next(context);
    Console.WriteLine("B after");
});
app.MapGet("/", () => { Console.WriteLine("endpoint"); return "ok"; });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetStringAsync("/");
await app.StopAsync();
```

```text
A before
B before
endpoint
B after
A after
```

## Short-circuiting

If `next` is not called, the request goes no further:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    if (!context.Request.Headers.ContainsKey("X-Key"))
    {
        context.Response.StatusCode = 401;
        return;
    }
    await next(context);
});
app.MapGet("/", () => "secret");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/")).StatusCode);
http.DefaultRequestHeaders.Add("X-Key", "1");
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
401
secret
```

## Use, Run, Map

| Method | What it does |
|---|---|
| `Use` | a link that calls the next one |
| `Run` | a terminal link, nothing after it |
| `Map` | a branch for a path |
| `MapGet` and others | routing endpoints |

## Beginner mistakes

- ❌ An error handler at the end of the pipeline → ✅ at the beginning: it catches only what comes after it.
- ❌ Forgetting `await next(context)` → ✅ always await the next link.
- ❌ Using `app.Run(...)` as the endpoint for `/` → ✅ `app.MapGet`.

## Related materials

- [Minimal API in the C# track](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)

## Sources

- [ASP.NET Core: Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-11.0)
