---
title: "Конвейер middleware: базовая теория"
lang: ru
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

# Конвейер middleware: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [хостинг](../01-hosting/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Каждый запрос нужно залогировать, проверить пользователя, обработать ошибку. Повторять это в каждом обработчике нельзя, поэтому такие шаги выносят в конвейер.

## Порядок выполнения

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

## Замыкание конвейера

Если не вызвать `next`, дальше запрос не пойдёт:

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

| Метод | Что делает |
|---|---|
| `Use` | звено с вызовом следующего |
| `Run` | конечное звено, дальше ничего |
| `Map` | ветка для пути |
| `MapGet` и другие | конечные точки маршрутизации |

## Ошибки новичка

- ❌ Обработчик ошибок в конце конвейера → ✅ в начале: ловит только то, что после него.
- ❌ Забыть `await next(context)` → ✅ всегда ждать следующее звено.
- ❌ Использовать `app.Run(...)` как конечную точку для `/` → ✅ `app.MapGet`.

## Связанные материалы

- [Minimal API в треке C#](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [ASP.NET Core: Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-11.0)
