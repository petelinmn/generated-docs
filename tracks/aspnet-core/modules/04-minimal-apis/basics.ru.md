---
title: "Minimal API: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal API: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [маршрутизация](../03-routing/basics.ru.md), JSON · **Время:** ~1,5 ч

## Зачем это нужно

Чтобы описать конечную точку API, нужны путь, входные данные и ответ. Minimal API позволяет записать всё это одним методом.

## Привязка параметров

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSingleton<Clock>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/items/{id}", (int id, string? q, int page, Clock clock) => $"id={id} q={q ?? "-"} page={page} {clock.Name}");
app.MapPost("/todos", (Todo todo) => todo with { Id = 7 });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/items/5?q=tea&page=2"));
Console.WriteLine((int)(await http.GetAsync("/items/5")).StatusCode);
var created = await http.PostAsJsonAsync("/todos", new { title = "Learn" });
Console.WriteLine(await created.Content.ReadAsStringAsync());
await app.StopAsync();

record Todo(string Title, int Id = 0);
class Clock { public string Name => "clock"; }
```

```text
id=5 q=tea page=2 clock
400
{"title":"Learn","id":7}
```

| Параметр | Откуда |
|---|---|
| имя есть в шаблоне | маршрут |
| простой тип | строка запроса |
| зарегистрированный сервис | контейнер |
| прочий объект | тело запроса |

`page` — не nullable, поэтому без него ответ `400`. `string?` необязателен.

## Ответы

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var names = new Dictionary<int, string> { [1] = "tea" };
app.MapGet("/names/{id}", (int id) => names.TryGetValue(id, out var n) ? Results.Ok(n) : Results.NotFound());
app.MapGet("/text", () => "plain");
app.MapGet("/object", () => new { Name = "tea", Price = 5 });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/names/1", "/names/2", "/text", "/object" })
{
    var r = await http.GetAsync(path);
    Console.WriteLine($"{(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType} {await r.Content.ReadAsStringAsync()}".TrimEnd());
}
await app.StopAsync();
```

```text
200 application/json "tea"
404
200 text/plain plain
200 application/json {"name":"tea","price":5}
```

Строка уходит как `text/plain`, объект — как JSON в camelCase.

## Ошибки новичка

- ❌ Возвращать `null` вместо `404` → ✅ `Results.NotFound()`.
- ❌ Читать тело вручную → ✅ параметр нужного типа.
- ❌ Вся логика в `Program.cs` → ✅ сервисы и группы.

## Связанные материалы

- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.ru.md)

## Источники

- [ASP.NET Core: Minimal APIs quick reference](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-11.0)
- [ASP.NET Core: Parameter binding](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding?view=aspnetcore-11.0)
