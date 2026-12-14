---
title: "Controllers and MVC: basics"
lang: en
track: aspnet-core
kind: module
doc: basics
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Controllers and MVC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [routing](../03-routing/basics.en.md), C# inheritance and attributes · **Time:** ~1.5 h

## Why you need this

When there are many endpoints they are grouped into classes: shared dependencies come into the constructor, shared rules are set by attributes.

## The first controller

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers();
builder.Services.AddSingleton<TodoStore>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/todos"));
Console.WriteLine(await http.GetStringAsync("/todos/1"));
Console.WriteLine((int)(await http.GetAsync("/todos/9")).StatusCode);
await app.StopAsync();

public class TodoStore { public Dictionary<int, string> Items { get; } = new() { [1] = "learn" }; }

[ApiController]
[Route("[controller]")]
public class TodosController(TodoStore store) : ControllerBase
{
    [HttpGet]
    public IEnumerable<string> List() => store.Items.Values;

    [HttpGet("{id:int}")]
    public ActionResult<string> Get(int id) => store.Items.TryGetValue(id, out var title) ? title : NotFound();
}
```

```text
["learn"]
learn
404
```

`[controller]` is replaced by the class name without the `Controller` suffix. The class must be public, otherwise it will not be found.

## Results

| `ControllerBase` method | Status |
|---|---|
| `Ok(value)` | 200 |
| `CreatedAtAction(...)` | 201 + `Location` |
| `NoContent()` | 204 |
| `BadRequest()` | 400 |
| `NotFound()` | 404 |

`ActionResult<T>` lets you return either a value or an error status, and the type `T` is visible in the API description.

## Beginner mistakes

- ❌ Forgetting `MapControllers()` → every path is `404`.
- ❌ Keeping state in controller fields → ✅ a service.
- ❌ Business logic in an action → ✅ a separate class.

## Related materials

- [Dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [ASP.NET Core: Create web APIs](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-11.0)
- [ASP.NET Core: Controller action return types](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types?view=aspnetcore-11.0)
