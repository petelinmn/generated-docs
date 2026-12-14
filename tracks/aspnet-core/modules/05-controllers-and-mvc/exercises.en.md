---
title: "Exercises: Controllers and MVC"
lang: en
track: aspnet-core
kind: module
doc: exercises
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Controllers and MVC

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. The solutions are under spoilers.

## 1. 🟢 Creating a resource

**Task:** `POST /books` answers `201` with a `Location` that leads to `GET /books/{id}`.

**Expected result:**

```text
201 /books/1
```

<details><summary>Hint</summary>

`CreatedAtAction(nameof(Get), new { id }, value)`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/books", new { title = "Dune" });
Console.WriteLine($"{(int)r.StatusCode} {r.Headers.Location?.AbsolutePath}");
await app.StopAsync();

public record Book(string Title);

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    [HttpGet("{id:int}")]
    public ActionResult<Book> Get(int id) => new Book("Dune");

    [HttpPost]
    public ActionResult<Book> Create(Book book) => CreatedAtAction(nameof(Get), new { id = 1 }, book);
}
```

</details>

## 2. 🟡 A key filter

**Task:** the `[ApiKey]` filter attribute lets a request in only with the header `X-Key: 42`.

**Expected result:**

```text
401
stats
```

<details><summary>Hint</summary>

Derive from `ActionFilterAttribute` and set `context.Result`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/stats")).StatusCode);
http.DefaultRequestHeaders.Add("X-Key", "42");
Console.WriteLine(await http.GetStringAsync("/stats"));
await app.StopAsync();

public class ApiKeyAttribute : Microsoft.AspNetCore.Mvc.Filters.ActionFilterAttribute
{
    public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
    {
        if (context.HttpContext.Request.Headers["X-Key"] != "42") context.Result = new UnauthorizedResult();
    }
}

[ApiController]
public class StatsController : ControllerBase
{
    [ApiKey]
    [HttpGet("/stats")]
    public string Get() => "stats";
}
```

In a real application access is checked with authentication and authorization.

</details>

## 3. 🟡 Your own model check

**Task:** a period with `From > To` must give `400` with a message.

**Expected result:**

```text
400 {"From":["From must not exceed To"]}
```

<details><summary>Hint</summary>

Implement `IValidatableObject`.

</details>

<details><summary>Solution</summary>

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/periods", new { from = 5, to = 1 });
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine($"{(int)r.StatusCode} {problem.GetProperty("errors")}");
await app.StopAsync();

public record Period(int From, int To) : System.ComponentModel.DataAnnotations.IValidatableObject
{
    public IEnumerable<System.ComponentModel.DataAnnotations.ValidationResult> Validate(System.ComponentModel.DataAnnotations.ValidationContext context)
    {
        if (From > To) yield return new System.ComponentModel.DataAnnotations.ValidationResult("From must not exceed To", [nameof(From)]);
    }
}

[ApiController]
public class PeriodsController : ControllerBase
{
    [HttpPost("/periods")]
    public IActionResult Create(Period period) => Ok(period);
}
```

</details>
