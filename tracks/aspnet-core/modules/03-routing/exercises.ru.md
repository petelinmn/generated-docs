---
title: "Упражнения: маршрутизация"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: маршрутизация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Книги

**Задача:** `GET /books/{id}` принимает только положительные числа, `GET /books/{isbn}` — строку ровно из 13 символов.

**Ожидаемый результат:**

```text
id 3
isbn 9783161484100
404
```

<details><summary>Подсказка</summary>

Ограничения `int:min(1)` и `length(13)`; `long` не нужен.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/books/{id:int:min(1)}", (int id) => $"id {id}");
app.MapGet("/books/{isbn:length(13)}", (string isbn) => $"isbn {isbn}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/books/3", "/books/9783161484100", "/books/0" })
{
    var r = await http.GetAsync(path);
    Console.WriteLine(r.IsSuccessStatusCode ? await r.Content.ReadAsStringAsync() : $"{(int)r.StatusCode}");
}
await app.StopAsync();
```

Тринадцатизначный ISBN не помещается в `int`, поэтому первый маршрут его не берёт.

</details>

## 2. 🟡 Ссылка на созданный ресурс

**Задача:** `POST /notes` отвечает `201` с заголовком `Location`, построенным по имени конечной точки.

**Ожидаемый результат:**

```text
201
/notes/7
note 7
```

<details><summary>Подсказка</summary>

`Results.CreatedAtRoute`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/notes/{id:int}", (int id) => $"note {id}").WithName("GetNote");
app.MapPost("/notes", () => Results.CreatedAtRoute("GetNote", new { id = 7 }));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var response = await http.PostAsync("/notes", null);
Console.WriteLine((int)response.StatusCode);
Console.WriteLine(response.Headers.Location!.AbsolutePath);
Console.WriteLine(await http.GetStringAsync(response.Headers.Location));
await app.StopAsync();
```

Если адрес ресурса изменится, ссылка изменится вместе с ним.

</details>

## 3. 🟡 Список маршрутов

**Задача:** выведи все зарегистрированные шаблоны.

**Ожидаемый результат:**

```text
/api/a
/api/b/{id}
```

<details><summary>Подсказка</summary>

`EndpointDataSource` и `RouteEndpoint.RoutePattern.RawText`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var api = app.MapGroup("/api");
api.MapGet("/a", () => 1);
api.MapPost("/b/{id}", (int id) => id);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var e in app.Services.GetRequiredService<EndpointDataSource>().Endpoints.OfType<RouteEndpoint>())
    Console.WriteLine(e.RoutePattern.RawText);
await app.StopAsync();
```

Так удобно проверить в тесте, что ни одна конечная точка не осталась без авторизации.

</details>

## 4. 🔴 Своё ограничение

**Задача:** ограничение `even` пропускает только чётные числа.

**Ожидаемый результат:**

```text
even 4
404
```

<details><summary>Подсказка</summary>

`IRouteConstraint` и `RouteOptions.ConstraintMap`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.Configure<RouteOptions>(o => o.ConstraintMap["even"] = typeof(EvenConstraint));
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/n/{v:even}", (int v) => $"even {v}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/n/4"));
Console.WriteLine((int)(await http.GetAsync("/n/5")).StatusCode);
await app.StopAsync();

class EvenConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection) =>
        int.TryParse(values[routeKey]?.ToString(), out var n) && n % 2 == 0;
}
```

Ограничение — часть выбора маршрута, поэтому нечётное число даёт `404`.

</details>
