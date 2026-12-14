---
title: "Exercises: Error handling"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Error handling

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 A conflict without an exception

**Task:** a repeated `PUT /names/{name}` answers `409`.

**Expected result:**

```text
201
409
```

<details><summary>Hint</summary>

`ConcurrentDictionary.TryAdd`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

var names = new System.Collections.Concurrent.ConcurrentDictionary<string, bool>();
app.MapPut("/names/{name}", (string name) => names.TryAdd(name, true) ? Results.Created($"/names/{name}", null) : Results.Conflict());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.PutAsync("/names/tea", null)).StatusCode);
Console.WriteLine((int)(await http.PutAsync("/names/tea", null)).StatusCode);
await app.StopAsync();
```

</details>

## 2. 🟡 A common identifier

**Task:** add the extension `service` with the value `shop` to every error response.

**Expected result:**

```text
500 shop
404 shop
```

<details><summary>Hint</summary>

`CustomizeProblemDetails`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = c => c.ProblemDetails.Extensions["service"] = "shop");
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/fail", string () => throw new InvalidOperationException());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/fail", "/missing" })
{
    var problem = await (await http.GetAsync(path)).Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
    Console.WriteLine($"{problem.GetProperty("status")} {problem.GetProperty("service")}");
}
await app.StopAsync();
```

</details>

## 3. 🟡 Mapping exceptions

**Task:** `KeyNotFoundException` gives `404`, `ArgumentException` `400`, everything else `500`.

**Expected result:**

```text
missing 404
bad 400
boom 500
```

<details><summary>Hint</summary>

The `StatusCodeSelector` property in `ExceptionHandlerOptions`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = e => e switch { KeyNotFoundException => 404, ArgumentException => 400, _ => 500 },
});

app.MapGet("/{kind}", string (string kind) => throw (kind switch
{
    "missing" => new KeyNotFoundException(),
    "bad" => new ArgumentException("bad"),
    _ => new InvalidOperationException(),
}));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var kind in new[] { "missing", "bad", "boom" })
    Console.WriteLine($"{kind} {(int)(await http.GetAsync("/" + kind)).StatusCode}");
await app.StopAsync();
```

`ArgumentException` can also be an internal program error, so in a real application your own exception types are more reliable.

</details>
