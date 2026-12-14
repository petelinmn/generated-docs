---
title: "Обработка ошибок: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Обработка ошибок: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [конвейер middleware](../02-middleware/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Без обработки исключений клиент получает пустой `500`, а в Development — страницу со стеком. В проде нужен единый безопасный ответ.

## Обработчик исключений

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/fail", string () => throw new InvalidOperationException("secret connection string"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/fail");
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine($"{(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType}");
Console.WriteLine(problem.GetProperty("title"));
Console.WriteLine(problem.ToString().Contains("secret"));
await app.StopAsync();
```

```text
500 application/problem+json
Internal Server Error
False
```

Клиент видит общий заголовок без текста исключения.

## Пустые ответы с кодом ошибки

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseStatusCodePages();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.GetAsync("/missing");
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine($"{(int)r.StatusCode} {problem.GetProperty("title")}");
await app.StopAsync();
```

```text
404 Not Found
```

## Ожидаемые исходы

«Не найдено» или «уже существует» верни явно: `Results.NotFound()`, `Results.Conflict()`. Исключения оставь для неожиданного.

## Ошибки новичка

- ❌ `catch (Exception e) { return Results.Ok(e.Message); }` → ✅ правильный код и нейтральный текст.
- ❌ Стек в ответе прода → ✅ в лог.
- ❌ `catch` без логирования → ✅ пусть исключение дойдёт до обработчика.

## Связанные материалы

- [Логи и ошибки](../../../application-security/modules/13-logging-and-errors/basics.ru.md)

## Источники

- [ASP.NET Core: Handle errors](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0)
- [ASP.NET Core: Handle errors in APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-11.0)
