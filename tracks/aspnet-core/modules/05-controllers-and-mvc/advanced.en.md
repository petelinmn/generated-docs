---
title: "Controllers and MVC: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 05-controllers-and-mvc
part: 1
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Controllers and MVC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What [ApiController] does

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
var r = await http.PostAsJsonAsync("/users", new { name = "" });
Console.WriteLine($"{(int)r.StatusCode} {r.Content.Headers.ContentType?.MediaType}");
var problem = await r.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
Console.WriteLine(problem.GetProperty("errors"));
await app.StopAsync();

public record NewUser([System.ComponentModel.DataAnnotations.Required] string? Name);

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(NewUser user) => Ok(user);
}
```

```text
400 application/problem+json
{"Name":["The Name field is required."]}
```

Without a single check in the code the client got a `400` with [ProblemDetails](../06-binding-and-validation/overview.en.md). `[ApiController]` also requires attribute routes and infers `[FromBody]` for complex types.

## Action filters

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddControllers(options => options.Filters.Add<TraceFilter>());
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.MapControllers();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/hello"));
await app.StopAsync();

public class TraceFilter : Microsoft.AspNetCore.Mvc.Filters.IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context, Microsoft.AspNetCore.Mvc.Filters.ActionExecutionDelegate next)
    {
        Console.WriteLine($"before {context.ActionDescriptor.RouteValues["action"]}");
        await next();
        Console.WriteLine("after");
    }
}

[ApiController]
public class HelloController : ControllerBase
{
    [HttpGet("/hello")]
    public string Get() { Console.WriteLine("action"); return "hello"; }
}
```

```text
before Get
action
after
hello
```

A filter is attached globally, to a controller or to an action.

## Views

For HTML you register `AddControllersWithViews()`, and an action returns `View(model)`. The template is in `Views/<Controller>/<Action>.cshtml`:

```cshtml
@model IReadOnlyList<string>
<ul>
@foreach (var title in Model)
{
    <li>@title</li>
}
</ul>
```

Razor encodes the output of `@title`, which protects against [XSS](../../../application-security/modules/03-xss/overview.en.md). Forms with the `<form method="post">` tag get an antiforgery token; check it with the `[AutoValidateAntiforgeryToken]` attribute.

## Best practices

- Thin controllers.
- Request and response models separate from entities: this protects against [mass assignment](../../../application-security/overview.en.md).
- `CancellationToken` as an action parameter.

## Common mistakes

- ❌ A heavy controller with a dozen dependencies → ✅ split by feature.
- ❌ `async void` → ✅ `async Task<IActionResult>`.
- ❌ Returning a database entity → ✅ a DTO.

## Related materials

- [08 · Error handling](../08-error-handling/overview.en.md)

## Sources

- [ASP.NET Core: Filters](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/filters?view=aspnetcore-11.0)
- [ASP.NET Core: Views overview](https://learn.microsoft.com/en-us/aspnet/core/mvc/views/overview?view=aspnetcore-11.0)
