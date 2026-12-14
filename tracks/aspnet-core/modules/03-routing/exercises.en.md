---
title: "Exercises: routing"
lang: en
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

# Exercises: routing

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Books

**Task:** `GET /books/{id}` accepts only positive numbers, `GET /books/{isbn}` a string of exactly 13 characters.

**Expected result:**

```text
id 3
isbn 9783161484100
404
```

<details><summary>Hint</summary>

The constraints `int:min(1)` and `length(13)`; `long` is not needed.

</details>

<details><summary>Solution</summary>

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

A thirteen-digit ISBN does not fit into `int`, so the first route does not take it.

</details>

## 2. 🟡 A link to the created resource

**Task:** `POST /notes` answers `201` with a `Location` header built from the endpoint name.

**Expected result:**

```text
201
/notes/7
note 7
```

<details><summary>Hint</summary>

`Results.CreatedAtRoute`.

</details>

<details><summary>Solution</summary>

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

If the resource address changes, the link changes with it.

</details>

## 3. 🟡 A list of routes

**Task:** print all registered templates.

**Expected result:**

```text
/api/a
/api/b/{id}
```

<details><summary>Hint</summary>

`EndpointDataSource` and `RouteEndpoint.RoutePattern.RawText`.

</details>

<details><summary>Solution</summary>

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

This is a handy way to check in a test that no endpoint was left without authorization.

</details>

## 4. 🔴 A custom constraint

**Task:** an `even` constraint lets through only even numbers.

**Expected result:**

```text
even 4
404
```

<details><summary>Hint</summary>

`IRouteConstraint` and `RouteOptions.ConstraintMap`.

</details>

<details><summary>Solution</summary>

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

A constraint is part of route selection, so an odd number gives `404`.

</details>
