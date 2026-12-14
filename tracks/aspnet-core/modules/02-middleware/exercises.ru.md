---
title: "Упражнения: конвейер middleware"
lang: ru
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

# Упражнения: конвейер middleware

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Время запроса

**Задача:** добавь заголовок `X-Elapsed`, равный `measured`, если время удалось измерить до отправки ответа.

**Ожидаемый результат:**

```text
measured
```

<details><summary>Подсказка</summary>

`context.Response.OnStarting`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Обслуживание

**Задача:** пока включён режим обслуживания, всё отвечает `503` с заголовком `Retry-After: 60`, кроме `/health`.

**Ожидаемый результат:**

```text
503 60
healthy
```

<details><summary>Подсказка</summary>

Проверь путь через `StartsWithSegments`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Один идентификатор

**Задача:** если запрос пришёл с `X-Correlation-Id`, верни тот же, иначе `generated`; положи значение в `HttpContext.Items`.

**Ожидаемый результат:**

```text
generated
abc
```

<details><summary>Подсказка</summary>

`TryGetValue` у заголовков.

</details>

<details><summary>Решение</summary>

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

Длину чужого значения стоит ограничить: оно попадёт в логи.

</details>

## 4. 🔴 Фабрика звеньев

**Задача:** напиши метод расширения `UseHeader(name, value)` и примени его дважды.

**Ожидаемый результат:**

```text
12
```

<details><summary>Подсказка</summary>

Расширение `IApplicationBuilder`, возвращающее `app.Use(...)`.

</details>

<details><summary>Решение</summary>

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
