---
title: "Minimal APIs: basics"
lang: en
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

# Minimal APIs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [routing](../03-routing/basics.en.md), JSON · **Time:** ~1.5 h

## Why you need this

To describe an API endpoint you need a path, the input and the response. Minimal APIs let you write all of it as one method.

## Parameter binding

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

| Parameter | Comes from |
|---|---|
| name is in the template | route |
| simple type | query string |
| registered service | container |
| any other object | request body |

`page` is not nullable, so without it the response is `400`. `string?` is optional.

## Responses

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

A string is sent as `text/plain`, an object as camelCase JSON.

## Beginner mistakes

- ❌ Returning `null` instead of `404` → ✅ `Results.NotFound()`.
- ❌ Reading the body by hand → ✅ a parameter of the needed type.
- ❌ All the logic in `Program.cs` → ✅ services and groups.

## Related materials

- [System.Text.Json](../../../csharp/modules/12c-system-text-json/overview.en.md)

## Sources

- [ASP.NET Core: Minimal APIs quick reference](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-11.0)
- [ASP.NET Core: Parameter binding](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding?view=aspnetcore-11.0)
