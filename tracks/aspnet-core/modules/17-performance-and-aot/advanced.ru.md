---
title: "Производительность и Native AOT: продвинутая теория"
lang: ru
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

# Производительность и Native AOT: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Таймауты запросов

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

Таймаут срабатывает только потому, что обработчик передал токен в операцию. Под отладчиком middleware таймаутов не действует.

## Ограничение частоты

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

Этот лимит общий для всех клиентов. Отдельный лимит на клиента делают через partitioned limiter (`AddPolicy`); при нескольких копиях приложения счётчики у каждой свои.

## Генерация JSON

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

## Лучшие практики

- Асинхронность до конца и `CancellationToken`.
- Пагинация и проекции вместо целых сущностей.
- `IAsyncEnumerable<T>` и потоки для больших ответов.

## Частые ошибки

- ❌ Оставить код отказа `503` у rate limiter, когда клиенту нужен `429`.
- ❌ Логировать каждое тело запроса.

## Связанные материалы

- [Рецепт: rate limiting](../../../csharp/recipes/rate-limiting/basics.ru.md)

## Источники

- [ASP.NET Core: Request timeouts](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts?view=aspnetcore-11.0)
- [ASP.NET Core: Rate limiting middleware](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-11.0)
