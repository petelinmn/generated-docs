---
title: "OpenAPI и версионирование: экспертная теория"
lang: ru
track: aspnet-core
kind: module
doc: expert
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# OpenAPI и версионирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Документ строится при запросе из `ApiExplorer`: описания конечных точек, метаданные и схемы типов через `System.Text.Json`. Поэтому настройки JSON (имена, перечисления) отражаются в схемах. Документ можно генерировать и при сборке пакетом `Microsoft.Extensions.ApiDescription.Server`.

```mermaid
flowchart LR
    E[Endpoints + metadata] --> X[ApiExplorer] --> S[JSON schemas] --> T[Transformers] --> D[Document]
```

## Справочник

| Метод или атрибут | Что задаёт |
|---|---|
| `WithName` / `[EndpointName]` | `operationId` |
| `WithSummary`, `WithDescription` | тексты |
| `WithTags` | группировку |
| `Produces<T>`, `ProducesProblem` | ответы |
| `ExcludeFromDescription` | скрыть |
| `WithGroupName` | в какой документ |

### Что нового в .NET 11

- Версия документа по умолчанию 3.2; вернуть 3.1 — `options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1`.
- Метод HTTP QUERY, потоки `SseItem<T>`, union-типы (`anyOf`), файлы как `string`/`binary`.
- `[Obsolete]` отмечает операцию как `deprecated`.

## Подвохи

### Устаревшая операция и скрытая операция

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

app.MapGet("/old", [Obsolete] () => "old");
app.MapGet("/hidden", () => "hidden").ExcludeFromDescription();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
var paths = doc.GetProperty("paths");
Console.WriteLine(string.Join(",", paths.EnumerateObject().Select(p => p.Name)));
Console.WriteLine(paths.GetProperty("/old").GetProperty("get").TryGetProperty("deprecated", out var d) && d.GetBoolean());
Console.WriteLine(await http.GetStringAsync("/hidden"));
await app.StopAsync();
```

```text
/old
True
hidden
```

Скрытая из описания конечная точка продолжает работать: это не защита.

## Компромиссы и альтернативы

- Code-first быстр, contract-first (сначала документ) лучше для согласования между командами.
- Версия в пути наглядна и кэшируется, в заголовке — не меняет адреса.
- gRPC и GraphQL решают эволюцию контракта иначе.

## Вопросы с собеседований

**1. Что такое OpenAPI?**

<details><summary>Ответ</summary>

Машиночитаемое описание HTTP API.

</details>

**2. OpenAPI и Swagger UI — одно и то же?**

<details><summary>Ответ</summary>

Нет: первое — формат, второе — просмотрщик.

</details>

**3. Какие изменения ломают контракт?**

<details><summary>Ответ</summary>

Удаление, переименование, новые обязательные входные данные, смена типа.

</details>

**4. Способы указать версию?**

<details><summary>Ответ</summary>

Путь, строка запроса, заголовок, media type.

</details>

**5. Как улучшить описание ответов?**

<details><summary>Ответ</summary>

`TypedResults` или `Produces`.

</details>

**6. Защищает ли `ExcludeFromDescription`?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Что такое преобразователь документа?**

<details><summary>Ответ</summary>

Код, меняющий сгенерированный документ.

</details>

**8. Как ловить несовместимые изменения?**

<details><summary>Ответ</summary>

Сравнивать документы в CI, контрактные тесты.

</details>

**9. Какая версия OpenAPI по умолчанию в .NET 11?**

<details><summary>Ответ</summary>

3.2.

</details>

**10. Как получить документ при сборке?**

<details><summary>Ответ</summary>

Пакет `Microsoft.Extensions.ApiDescription.Server`.

</details>

## Шпаргалка

| Задача | Решение |
|---|---|
| включить | `AddOpenApi` + `MapOpenApi` |
| несколько документов | `AddOpenApi("v2")` + `WithGroupName("v2")` |
| глобальная правка | преобразователь |
| версии | группы или `Asp.Versioning` |

## Связанные материалы

- [05 · Контроллеры и MVC](../05-controllers-and-mvc/overview.ru.md)

## Источники

- [OpenAPI Specification](https://spec.openapis.org/oas/latest.html)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
