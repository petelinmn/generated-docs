---
title: "OpenAPI и версионирование: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI и версионирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ответы и преобразователи

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@11.0.1
using System.Text.Json;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer((document, context, ct) =>
{
    document.Info.Title = "Shop API";
    return Task.CompletedTask;
}));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapOpenApi();

app.MapGet("/todos/{id:int}", Results<Ok<string>, NotFound> (int id) => id == 1 ? TypedResults.Ok("learn") : TypedResults.NotFound());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
Console.WriteLine(doc.GetProperty("info").GetProperty("title"));
var responses = doc.GetProperty("paths").GetProperty("/todos/{id}").GetProperty("get").GetProperty("responses");
Console.WriteLine(string.Join(",", responses.EnumerateObject().Select(p => p.Name)));
await app.StopAsync();
```

```text
Shop API
200,404
```

Преобразователи бывают для документа, операции и схемы: ими добавляют схему безопасности, общие ответы, примеры.

## Версии API

Простой способ без пакетов — группы маршрутов:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var v1 = app.MapGroup("/v1");
var v2 = app.MapGroup("/v2");
v1.MapGet("/user", () => new { Name = "Ann Lee" });
v2.MapGet("/user", () => new { FirstName = "Ann", LastName = "Lee" });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/v1/user"));
Console.WriteLine(await http.GetStringAsync("/v2/user"));
await app.StopAsync();
```

```text
{"name":"Ann Lee"}
{"firstName":"Ann","lastName":"Lee"}
```

Пакеты `Asp.Versioning.*` добавляют выбор версии заголовком или строкой запроса, объявление устаревших версий и отдельные документы на версию.

## Что ломает клиентов

| Безопасно | Ломает |
|---|---|
| новое необязательное поле в ответе | удаление или переименование поля |
| новая конечная точка | новое обязательное поле в запросе |
| новый необязательный параметр | смена типа или смысла |

## Лучшие практики

- Документ собирать в CI и сравнивать с предыдущим.
- Отдельные контракты для версий, общая бизнес-логика.
- Объявлять срок вывода старой версии.

## Частые ошибки

- ❌ Копировать всё приложение ради новой версии.
- ❌ Новое значение enum без проверки, как его примут клиенты.

## Связанные материалы

- [13 · HTTP-клиенты](../13-http-clients/overview.ru.md)

## Источники

- [ASP.NET Core: Customize OpenAPI documents](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi?view=aspnetcore-11.0)
- [dotnet/aspnet-api-versioning](https://github.com/dotnet/aspnet-api-versioning)
