---
title: "Exercises: the middleware pipeline"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: the middleware pipeline

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Request timing

**Task:** add an `X-Elapsed` header equal to `measured` if the time could be measured before the response is sent.

**Expected result:**

```text
measured
```

<details><summary>Hint</summary>

`context.Response.OnStarting`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    var watch = System.Diagnostics.Stopwatch.StartNew();
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Elapsed"] = watch.ElapsedTicks > 0 ? "measured" : "zero";
        return Task.CompletedTask;
    });
    await next(context);
});
app.MapGet("/", () => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var response = await http.GetAsync("/");
Console.WriteLine(response.Headers.GetValues("X-Elapsed").First());
await app.StopAsync();
```

</details>

## 2. 🟡 Maintenance

**Task:** while maintenance mode is on, everything answers `503` with `Retry-After: 60`, except `/health`.

**Expected result:**

```text
503 60
healthy
```

<details><summary>Hint</summary>

Check the path with `StartsWithSegments`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    if (!context.Request.Path.StartsWithSegments("/health"))
    {
        context.Response.StatusCode = 503;
        context.Response.Headers.RetryAfter = "60";
        return;
    }
    await next(context);
});
app.MapGet("/", () => "home");
app.MapGet("/health", () => "healthy");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var down = await http.GetAsync("/");
Console.WriteLine($"{(int)down.StatusCode} {down.Headers.RetryAfter}");
Console.WriteLine(await http.GetStringAsync("/health"));
await app.StopAsync();
```

</details>

## 3. 🟡 One identifier

**Task:** if the request came with `X-Correlation-Id`, return the same, otherwise `generated`; put the value into `HttpContext.Items`.

**Expected result:**

```text
generated
abc
```

<details><summary>Hint</summary>

`TryGetValue` on the headers.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    var id = context.Request.Headers.TryGetValue("X-Correlation-Id", out var given) && given.ToString().Length is > 0 and <= 64
        ? given.ToString() : "generated";
    context.Items["correlation"] = id;
    context.Response.Headers["X-Correlation-Id"] = id;
    await next(context);
});
app.MapGet("/", (HttpContext c) => (string)c.Items["correlation"]!);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
http.DefaultRequestHeaders.Add("X-Correlation-Id", "abc");
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

The length of a foreign value is worth limiting: it ends up in logs.

</details>

## 4. 🔴 A link factory

**Task:** write a `UseHeader(name, value)` extension method and apply it twice.

**Expected result:**

```text
12
```

<details><summary>Hint</summary>

An extension of `IApplicationBuilder` returning `app.Use(...)`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.UseHeader("X-One", "1").UseHeader("X-Two", "2");
app.MapGet("/", () => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var response = await http.GetAsync("/");
Console.WriteLine(response.Headers.GetValues("X-One").First() + response.Headers.GetValues("X-Two").First());
await app.StopAsync();

static class HeaderExtensions
{
    public static IApplicationBuilder UseHeader(this IApplicationBuilder app, string name, string value) =>
        app.Use(async (context, next) =>
        {
            context.Response.Headers[name] = value;
            await next(context);
        });
}
```

</details>
