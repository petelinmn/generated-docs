---
title: "Упражнения: Minimal API"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: Minimal API

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Приветствие

**Задача:** `GET /hello/{name}?excited=true` отвечает `Hello, Ann!` или `Hello, Ann.`.

**Ожидаемый результат:**

```text
Hello, Ann!
Hello, Ann.
```

<details><summary>Подсказка</summary>

`bool excited = false` — необязательный параметр; лямбды поддерживают значения по умолчанию.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/hello/{name}", (string name, bool excited = false) => $"Hello, {name}{(excited ? "!" : ".")}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/hello/Ann?excited=true"));
Console.WriteLine(await http.GetStringAsync("/hello/Ann"));
await app.StopAsync();
```

</details>

## 2. 🟡 CRUD в памяти

**Задача:** `POST /items` добавляет запись и отвечает `201`, `GET /items/{id}` возвращает её или `404`, `DELETE` отвечает `204`.

**Ожидаемый результат:**

```text
201 /items/1
{"name":"tea"}
204
404
```

<details><summary>Подсказка</summary>

`ConcurrentDictionary`, `TypedResults.Created`, `NoContent`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var items = new System.Collections.Concurrent.ConcurrentDictionary<int, string>();
var next = 0;
app.MapPost("/items", (Item item) =>
{
    var id = Interlocked.Increment(ref next);
    items[id] = item.Name;
    return TypedResults.Created($"/items/{id}", item);
});
app.MapGet("/items/{id}", (int id) => items.TryGetValue(id, out var name) ? Results.Ok(new Item(name)) : Results.NotFound());
app.MapDelete("/items/{id}", (int id) => items.TryRemove(id, out _) ? Results.NoContent() : Results.NotFound());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var created = await http.PostAsJsonAsync("/items", new Item("tea"));
Console.WriteLine($"{(int)created.StatusCode} {created.Headers.Location}");
Console.WriteLine(await http.GetStringAsync("/items/1"));
Console.WriteLine((int)(await http.DeleteAsync("/items/1")).StatusCode);
Console.WriteLine((int)(await http.GetAsync("/items/1")).StatusCode);
await app.StopAsync();

record Item(string Name);
```

Словарь и счётчик потокобезопасны: запросы выполняются параллельно.

</details>

## 3. 🟡 Фильтр ключа

**Задача:** фильтр на группе `/admin` требует заголовок `X-Key: 42`.

**Ожидаемый результат:**

```text
401
stats
```

<details><summary>Подсказка</summary>

`context.HttpContext.Request.Headers`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var admin = app.MapGroup("/admin").AddEndpointFilter(async (context, next) =>
    context.HttpContext.Request.Headers["X-Key"] == "42" ? await next(context) : Results.Unauthorized());
admin.MapGet("/stats", () => "stats");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/admin/stats")).StatusCode);
http.DefaultRequestHeaders.Add("X-Key", "42");
Console.WriteLine(await http.GetStringAsync("/admin/stats"));
await app.StopAsync();
```

Это упражнение на фильтры; настоящую защиту делают аутентификацией и авторизацией.

</details>

## 4. 🔴 Параметр-тип

**Задача:** принимай диапазон `?range=3-7` собственным типом; неверная строка даёт `400`.

**Ожидаемый результат:**

```text
25
400
```

<details><summary>Подсказка</summary>

`public static bool TryParse(string value, out Range result)`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/sum", (Span range) => Enumerable.Range(range.From, range.To - range.From + 1).Sum());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/sum?range=3-7"));
Console.WriteLine((int)(await http.GetAsync("/sum?range=oops")).StatusCode);
await app.StopAsync();

record Span(int From, int To)
{
    public static bool TryParse(string value, out Span? result)
    {
        var parts = value.Split('-');
        result = parts.Length == 2 && int.TryParse(parts[0], out var a) && int.TryParse(parts[1], out var b) && a <= b && b - a < 1000
            ? new Span(a, b) : null;
        return result is not null;
    }
}
```

Ограничение размера диапазона защищает от запроса на миллиарды чисел.

</details>
