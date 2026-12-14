---
title: "Minimal API: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal API: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## TypedResults

`TypedResults` возвращает конкретные типы. Это проверяется тестом без сервера и описывается в OpenAPI:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Http.HttpResults;

Console.WriteLine(Find(1).Result.GetType().Name);
Console.WriteLine(Find(2).Result.GetType().Name);
Console.WriteLine(((Ok<string>)Find(1).Result).Value);

static Results<Ok<string>, NotFound> Find(int id) => id == 1 ? TypedResults.Ok("tea") : TypedResults.NotFound();
```

```text
Ok`1
NotFound
tea
```

## Фильтры конечных точек

Фильтр оборачивает обработчик и видит уже привязанные аргументы:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/square/{n}", (int n) => n * n)
    .AddEndpointFilter(async (context, next) =>
    {
        var n = context.GetArgument<int>(0);
        if (n < 0) return Results.BadRequest("n must be non-negative");
        Console.WriteLine($"before: {n}");
        var result = await next(context);
        Console.WriteLine($"after: {result}");
        return result;
    });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/square/4"));
var bad = await http.GetAsync("/square/-1");
Console.WriteLine($"{(int)bad.StatusCode} {await bad.Content.ReadAsStringAsync()}");
await app.StopAsync();
```

```text
before: 4
after: 16
16
400 "n must be non-negative"
```

Фильтр можно повесить на группу или оформить классом `IEndpointFilter`.

## Организация кода

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGroup("/todos").MapTodos();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/todos"));
await app.StopAsync();

static class TodoEndpoints
{
    public static RouteGroupBuilder MapTodos(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetAll);
        return group;
    }

    static string[] GetAll() => ["learn", "practice"];
}
```

```text
["learn","practice"]
```

Обработчик-метод, в отличие от лямбды, легко вызвать из теста.

## Свой тип параметра

Тип с `static bool TryParse(string, out T)` привязывается из строки, а с `static ValueTask<T?> BindAsync(HttpContext)` — как угодно из запроса. `[AsParameters]` собирает несколько параметров в одну структуру.

## Лучшие практики

- Обработчик тонкий: разобрать, вызвать сервис, вернуть результат.
- Отдельные типы запроса и ответа, а не сущности базы.
- Принимай `CancellationToken` и передавай дальше.

## Частые ошибки

- ❌ Два параметра из тела → ✅ один объект.
- ❌ `Results` там, где нужен тип для OpenAPI → ✅ `TypedResults`.
- ❌ Захватывать scoped-сервис в лямбду из `app.Services` → ✅ параметр обработчика.

## Связанные материалы

- [06 · Привязка и валидация](../06-binding-and-validation/overview.ru.md)

## Источники

- [ASP.NET Core: Filters in Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/min-api-filters?view=aspnetcore-11.0)
- [ASP.NET Core: Create responses](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-11.0)
