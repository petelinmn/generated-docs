---
title: "OpenAPI и версионирование: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI и версионирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Minimal API](../04-minimal-apis/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Потребителю API нужно знать, что отправлять и что придёт. Описание, построенное из кода, не расходится с ним.

## Документ из кода

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@11.0.1
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOpenApi();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapOpenApi();

app.MapGet("/todos/{id:int}", (int id) => new Todo(id, "learn")).WithName("GetTodo").WithSummary("Returns one todo").WithTags("Todos");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
Console.WriteLine(doc.GetProperty("openapi"));
var operation = doc.GetProperty("paths").GetProperty("/todos/{id}").GetProperty("get");
Console.WriteLine(operation.GetProperty("operationId"));
Console.WriteLine(operation.GetProperty("summary"));
Console.WriteLine(string.Join(",", doc.GetProperty("components").GetProperty("schemas").EnumerateObject().Select(p => p.Name)));
await app.StopAsync();

record Todo(int Id, string Title);
```

```text
3.2.0
GetTodo
Returns one todo
Todo
```

Пакет `Microsoft.AspNetCore.OpenApi` выдаёт только JSON (или YAML). Просмотрщики вроде Scalar или Swagger UI подключают отдельными пакетами.

## Ошибки новичка

- ❌ Открыть `/openapi` всем в проде без решения об этом.
- ❌ Возвращать `object` или нетипизированный `Results` → пустое описание.

## Связанные материалы

- [TypedResults](../04-minimal-apis/advanced.ru.md)

## Источники

- [ASP.NET Core: OpenAPI support](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-11.0)
- [ASP.NET Core: Include OpenAPI metadata](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/include-metadata?view=aspnetcore-11.0)
