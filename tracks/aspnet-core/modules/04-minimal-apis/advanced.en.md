---
title: "Minimal APIs: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal APIs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## TypedResults

`TypedResults` returns concrete types. That can be checked by a test without a server and is described in OpenAPI:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
using Microsoft.AspNetCore.Http.HttpResults;

Console.WriteLine(Find(1).Result.GetType().Name);
Console.WriteLine(Find(2).Result.GetType().Name);
Console.WriteLine(((Ok<string>)Find(1).Result).Value);

static Results<Ok<string>, NotFound> Find(int id) => id == 1 ? TypedResults.Ok("tea") : TypedResults.NotFound();
```

```text
Ok`1
NotFound
tea
```

## Endpoint filters

A filter wraps the handler and sees the arguments that are already bound:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/square/{n}", (int n) => n * n)
    .AddEndpointFilter(async (context, next) =>
    {
        var n = context.GetArgument<int>(0);
        if (n < 0) return Results.BadRequest("n must be non-negative");
        Console.WriteLine($"before: {n}");
        var result = await next(context);
        Console.WriteLine($"after: {result}");
        return result;
    });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/square/4"));
var bad = await http.GetAsync("/square/-1");
Console.WriteLine($"{(int)bad.StatusCode} {await bad.Content.ReadAsStringAsync()}");
await app.StopAsync();
```

```text
before: 4
after: 16
16
400 "n must be non-negative"
```

A filter can be attached to a group or written as an `IEndpointFilter` class.

## Organising the code

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGroup("/todos").MapTodos();

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/todos"));
await app.StopAsync();

static class TodoEndpoints
{
    public static RouteGroupBuilder MapTodos(this RouteGroupBuilder group)
    {
        group.MapGet("/", GetAll);
        return group;
    }

    static string[] GetAll() => ["learn", "practice"];
}
```

```text
["learn","practice"]
```

A handler method, unlike a lambda, is easy to call from a test.

## Your own parameter type

A type with `static bool TryParse(string, out T)` binds from a string, and one with `static ValueTask<T?> BindAsync(HttpContext)` binds from the request in any way. `[AsParameters]` collects several parameters into one structure.

## Best practices

- A thin handler: parse, call a service, return the result.
- Separate request and response types, not database entities.
- Accept a `CancellationToken` and pass it on.

## Common mistakes

- ❌ Two parameters from the body → ✅ one object.
- ❌ `Results` where a type is needed for OpenAPI → ✅ `TypedResults`.
- ❌ Capturing a scoped service from `app.Services` in a lambda → ✅ a handler parameter.

## Related materials

- [06 · Binding and validation](../06-binding-and-validation/overview.en.md)

## Sources

- [ASP.NET Core: Filters in Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/min-api-filters?view=aspnetcore-11.0)
- [ASP.NET Core: Create responses](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-11.0)
