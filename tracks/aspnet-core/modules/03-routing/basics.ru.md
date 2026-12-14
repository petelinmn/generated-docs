---
title: "Маршрутизация: базовая теория"
lang: ru
track: aspnet-core
kind: module
doc: basics
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Маршрутизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** HTTP, [middleware](../02-middleware/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Сервер получает метод и путь. Нужно решить, какой код их обработает, и достать из пути значения.

## Шаблоны

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/users", () => "list");
app.MapGet("/users/{id}", (string id) => $"user {id}");
app.MapGet("/users/me", () => "me");
app.MapGet("/posts/{year}/{month?}", (int year, int? month) => $"{year}-{month?.ToString() ?? "all"}");
app.MapGet("/files/{**path}", (string path) => $"file {path}");
app.MapPost("/users", () => Results.StatusCode(201));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/users", "/users/7", "/users/me", "/posts/2026", "/posts/2026/12", "/files/a/b.txt" })
    Console.WriteLine($"{path} -> {await http.GetStringAsync(path)}");
Console.WriteLine((int)(await http.DeleteAsync("/users")).StatusCode);
Console.WriteLine((int)(await http.GetAsync("/nope")).StatusCode);
await app.StopAsync();
```

```text
/users -> list
/users/7 -> user 7
/users/me -> me
/posts/2026 -> 2026-all
/posts/2026/12 -> 2026-12
/files/a/b.txt -> file a/b.txt
405
404
```

- `{id}` — параметр, `{month?}` — необязательный, `{**path}` — весь остаток с косыми чертами.
- `/users/me` выигрывает у `/users/{id}`: литерал конкретнее.
- Путь есть, а метода нет — `405`; нет пути — `404`.

## Группы

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var api = app.MapGroup("/api/v1");
var orders = api.MapGroup("/orders");
orders.MapGet("/", () => "all orders");
orders.MapGet("/{id:int}", (int id) => $"order {id}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/api/v1/orders"));
Console.WriteLine(await http.GetStringAsync("/api/v1/orders/5"));
await app.StopAsync();
```

```text
all orders
order 5
```

На группу вешают общие требования: авторизацию, фильтры, метаданные.

## Ошибки новичка

- ❌ Глаголы в адресе (`/getUser`) → ✅ метод HTTP и существительное.
- ❌ Склеивать адреса строками → ✅ генерация ссылок.
- ❌ Два одинаковых шаблона → ✅ один; иначе ошибка при запросе.

## Связанные материалы

- [REST и проектирование ресурсов](../../../software-design/modules/15-rest-architecture/overview.ru.md)

## Источники

- [ASP.NET Core: Routing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0)
