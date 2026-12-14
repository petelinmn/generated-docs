---
title: "Маршрутизация: продвинутая теория"
lang: ru
track: aspnet-core
kind: module
doc: advanced
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Маршрутизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ограничения

| Ограничение | Что принимает |
|---|---|
| `int`, `long`, `guid`, `bool`, `datetime`, `decimal` | значение типа |
| `alpha` | только буквы |
| `minlength(n)`, `maxlength(n)`, `length(n)` | длину |
| `min(n)`, `max(n)`, `range(a,b)` | число в пределах |
| `regex(...)` | совпадение с выражением |

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/items/{id:int:min(1)}", (int id) => $"by number {id}");
app.MapGet("/items/{slug:alpha}", (string slug) => $"by name {slug}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/items/5", "/items/abc", "/items/0", "/items/a1" })
{
    var response = await http.GetAsync(path);
    Console.WriteLine($"{path} -> {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}".TrimEnd());
}
await app.StopAsync();
```

```text
/items/5 -> 200 by number 5
/items/abc -> 200 by name abc
/items/0 -> 404
/items/a1 -> 404
```

Несовпадение с ограничением означает «этот маршрут не подходит», поэтому ответ `404`, а не `400`.

## Неоднозначность

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

#pragma warning disable ASP0022 // the analyzer already reports the conflict at build time
app.MapGet("/a/{x}", (string x) => x);
app.MapGet("/a/{y}", (string y) => y);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var response = await http.GetAsync("/a/1");
Console.WriteLine((int)response.StatusCode);
await app.StopAsync();
```

```text
500
```

Приложение запускается, а запрос получает `500` с `AmbiguousMatchException`. Анализатор `ASP0022` предупреждает о конфликте ещё при сборке; в примере предупреждение отключено.

## Генерация ссылок

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/orders/{id:int}", (int id) => $"order {id}").WithName("GetOrder");
app.MapGet("/links", (LinkGenerator links, HttpContext context) => string.Join("\n",
    links.GetPathByName("GetOrder", new { id = 42 }),
    links.GetPathByName("GetOrder", new { id = 42, tab = "items" }),
    links.GetPathByName("Unknown", new { id = 1 }) ?? "null"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/links"));
await app.StopAsync();
```

```text
/orders/42
/orders/42?tab=items
null
```

Лишние значения попадают в строку запроса. `GetUriByName` строит абсолютный адрес и берёт хост из запроса; для писем и внешних ссылок задавай хост из конфигурации.

## Лучшие практики

- Параметры пути — для идентификаторов, строка запроса — для фильтров.
- Имена конечных точек — константы.
- `RouteOptions.LowercaseUrls` для единообразия ссылок.

## Частые ошибки

- ❌ Ограничение как проверка ввода → ✅ валидация с `400`.
- ❌ Полагаться на порядок регистрации → ✅ приоритет определяется шаблонами.
- ❌ Доверять `Host` при генерации ссылок в письмах → ✅ `AllowedHosts` и настройка адреса.

## Связанные материалы

- [06 · Привязка и валидация](../06-binding-and-validation/overview.ru.md)

## Источники

- [ASP.NET Core: Route constraints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#route-constraints)
- [ASP.NET Core: LinkGenerator](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#url-generation-concepts)
