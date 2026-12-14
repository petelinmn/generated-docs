---
title: "Routing: advanced"
lang: en
track: aspnet-core
kind: module
doc: advanced
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Routing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Constraints

| Constraint | What it accepts |
|---|---|
| `int`, `long`, `guid`, `bool`, `datetime`, `decimal` | a value of the type |
| `alpha` | letters only |
| `minlength(n)`, `maxlength(n)`, `length(n)` | a length |
| `min(n)`, `max(n)`, `range(a,b)` | a number within limits |
| `regex(...)` | a match of the expression |

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/items/{id:int:min(1)}", (int id) => $"by number {id}");
app.MapGet("/items/{slug:alpha}", (string slug) => $"by name {slug}");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/items/5", "/items/abc", "/items/0", "/items/a1" })
{
    var response = await http.GetAsync(path);
    Console.WriteLine($"{path} -> {(int)response.StatusCode} {await response.Content.ReadAsStringAsync()}".TrimEnd());
}
await app.StopAsync();
```

```text
/items/5 -> 200 by number 5
/items/abc -> 200 by name abc
/items/0 -> 404
/items/a1 -> 404
```

Failing a constraint means "this route does not fit", so the answer is `404`, not `400`.

## Ambiguity

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

#pragma warning disable ASP0022 // the analyzer already reports the conflict at build time
app.MapGet("/a/{x}", (string x) => x);
app.MapGet("/a/{y}", (string y) => y);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var response = await http.GetAsync("/a/1");
Console.WriteLine((int)response.StatusCode);
await app.StopAsync();
```

```text
500
```

The application starts, and the request gets `500` with `AmbiguousMatchException`. The `ASP0022` analyzer warns about the conflict already at build time; the warning is disabled in the example.

## Link generation

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/orders/{id:int}", (int id) => $"order {id}").WithName("GetOrder");
app.MapGet("/links", (LinkGenerator links, HttpContext context) => string.Join("\n",
    links.GetPathByName("GetOrder", new { id = 42 }),
    links.GetPathByName("GetOrder", new { id = 42, tab = "items" }),
    links.GetPathByName("Unknown", new { id = 1 }) ?? "null"));

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/links"));
await app.StopAsync();
```

```text
/orders/42
/orders/42?tab=items
null
```

Extra values go into the query string. `GetUriByName` builds an absolute address and takes the host from the request; for emails and external links take the host from configuration.

## Best practices

- Path parameters for identifiers, the query string for filters.
- Endpoint names as constants.
- `RouteOptions.LowercaseUrls` for uniform links.

## Common mistakes

- ❌ A constraint as input validation → ✅ validation with `400`.
- ❌ Relying on registration order → ✅ precedence comes from the templates.
- ❌ Trusting `Host` when generating links for emails → ✅ `AllowedHosts` and a configured address.

## Related materials

- [06 · Binding and validation](../06-binding-and-validation/overview.en.md)

## Sources

- [ASP.NET Core: Route constraints](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#route-constraints)
- [ASP.NET Core: LinkGenerator](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#url-generation-concepts)
