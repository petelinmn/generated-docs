---
title: "Exercises: OpenAPI and versioning"
lang: en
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

# Exercises: OpenAPI and versioning

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 Tags

**Task:** print the tags of all operations of the `/books` group.

**Expected result:**

```text
GET /books Books
POST /books Books
```

<details><summary>Hint</summary>

`WithTags` on the group.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Two documents

**Task:** separate documents `v1` and `v2` with their own paths.

**Expected result:**

```text
v1: /v1/ping
v2: /v2/ping
```

<details><summary>Hint</summary>

`AddOpenApi("v2")` and `WithGroupName`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 A version in a header

**Task:** `X-Api-Version: 2` selects the new response format, without the header the old one.

**Expected result:**

```text
{"price":5}
{"amount":5,"currency":"EUR"}
```

<details><summary>Hint</summary>

A parameter with `[FromHeader(Name = "X-Api-Version")]`.

</details>

<details><summary>Solution</summary>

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

If the responses are cached, specify `Vary: X-Api-Version`.

</details>
