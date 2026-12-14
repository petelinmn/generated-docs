---
title: "Exercises: Binding and validation"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 06-binding-and-validation
part: 1
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Binding and validation

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 A query string parameter

**Task:** `GET /items?size=…` accepts only 1–50.

**Expected result:**

```text
size=10
400
```

<details><summary>Hint</summary>

`[Range]` right on the parameter.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/items", ([Range(1, 50)] int size) => $"size={size}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/items?size=10"));
Console.WriteLine((int)(await http.GetAsync("/items?size=500")).StatusCode);
await app.StopAsync();
```

</details>

## 2. 🟡 Your own attribute

**Task:** the `[NotPast]` attribute rejects a year below 2026.

**Expected result:**

```text
200
400
```

<details><summary>Hint</summary>

Derive from `ValidationAttribute` and override `IsValid`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/plans", (Plan p) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var year in new[] { 2030, 2000 })
    Console.WriteLine((int)(await http.PostAsJsonAsync("/plans", new { year })).StatusCode);
await app.StopAsync();

public record Plan([NotPast] int Year);

public class NotPastAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is int year && year >= 2026;
}
```

The boundary is a constant so that the example is deterministic; in an application the year is taken from `TimeProvider`.

</details>

## 3. 🟡 A nested object

**Task:** check the address fields inside an order and the size of the item list.

**Expected result:**

```text
Address.City: The City field is required.
Items: The field Items must be a string or array type with a minimum length of '1'.
```

<details><summary>Hint</summary>

Attributes of nested types are checked recursively; for a list use `[MinLength(1)]`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddValidation();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/orders", (Order o) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/orders", new { address = new { city = "" }, items = Array.Empty<string>() });
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
foreach (var error in problem.GetProperty("errors").EnumerateObject().OrderBy(e => e.Name))
    Console.WriteLine($"{error.Name}: {error.Value[0]}");
await app.StopAsync();

public record Address([Required] string City);
public record Order(Address Address, [MinLength(1), MaxLength(100)] string[] Items);
```

</details>
