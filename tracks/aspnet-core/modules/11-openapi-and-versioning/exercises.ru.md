---
title: "Упражнения: OpenAPI и версионированию"
lang: ru
track: aspnet-core
kind: module
doc: exercises
slug: 11-openapi-and-versioning
part: 2
tags: [aspnet-core, openapi, api-versioning, rest]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: OpenAPI и версионированию

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Теги

**Задача:** выведи теги всех операций группы `/books`.

**Ожидаемый результат:**

```text
GET /books Books
POST /books Books
```

<details><summary>Подсказка</summary>

`WithTags` на группе.

</details>

<details><summary>Решение</summary>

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

var books = app.MapGroup("/books").WithTags("Books");
books.MapGet("/", () => "all");
books.MapPost("/", () => "new");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var doc = await http.GetFromJsonAsync<JsonElement>("/openapi/v1.json");
foreach (var path in doc.GetProperty("paths").EnumerateObject())
    foreach (var op in path.Value.EnumerateObject())
        Console.WriteLine($"{op.Name.ToUpper()} {path.Name} {op.Value.GetProperty("tags")[0]}");
await app.StopAsync();
```

</details>

## 2. 🟡 Два документа

**Задача:** отдельные документы `v1` и `v2` со своими путями.

**Ожидаемый результат:**

```text
v1: /v1/ping
v2: /v2/ping
```

<details><summary>Подсказка</summary>

`AddOpenApi("v2")` и `WithGroupName`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@11.0.1
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddOpenApi("v1");
builder.Services.AddOpenApi("v2");
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapOpenApi();

app.MapGet("/v1/ping", () => "1").WithGroupName("v1");
app.MapGet("/v2/ping", () => "2").WithGroupName("v2");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var name in new[] { "v1", "v2" })
{
    var doc = await http.GetFromJsonAsync<JsonElement>($"/openapi/{name}.json");
    Console.WriteLine($"{name}: {string.Join(",", doc.GetProperty("paths").EnumerateObject().Select(p => p.Name))}");
}
await app.StopAsync();
```

</details>

## 3. 🟡 Версия заголовком

**Задача:** `X-Api-Version: 2` выбирает новый формат ответа, без заголовка — старый.

**Ожидаемый результат:**

```text
{"price":5}
{"amount":5,"currency":"EUR"}
```

<details><summary>Подсказка</summary>

Параметр с `[FromHeader(Name = "X-Api-Version")]`.

</details>

<details><summary>Решение</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package Microsoft.AspNetCore.OpenApi@11.0.1
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/price", ([FromHeader(Name = "X-Api-Version")] string? version) =>
    version == "2" ? Results.Ok(new { Amount = 5, Currency = "EUR" }) : Results.Ok(new { Price = 5 }));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/price"));
http.DefaultRequestHeaders.Add("X-Api-Version", "2");
Console.WriteLine(await http.GetStringAsync("/price"));
await app.StopAsync();
```

Если ответы кэшируются, укажи `Vary: X-Api-Version`.

</details>
