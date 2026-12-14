---
title: "Routing: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 03-routing
part: 1
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Routing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

At start-up all templates are compiled into a state machine (a segment tree), so lookup does not depend on registration order and hardly grows with the number of routes. Candidates are compared by precedence: a literal above a constrained parameter, that above a plain parameter, that above a catch-all.

```mermaid
flowchart LR
    P[Path] --> M[Match segments] --> C[Constraints] --> Mt[HTTP method] --> Pr[Precedence] --> E[Endpoint]
```

## Reference

### Segment precedence

| Kind | Example | Precedence |
|---|---|---|
| literal | `users` | highest |
| constrained parameter | `{id:int}` | higher |
| parameter | `{id}` | lower |
| catch-all | `{**rest}` | lowest |

### Metadata and methods

`WithName`, `WithTags`, `RequireAuthorization`, `AllowAnonymous`, `RequireHost`, `RequireCors`, `ShortCircuit`, `DisableAntiforgery`, `ExcludeFromDescription`.

`ShortCircuit()` executes the endpoint right after routing, skipping the remaining middleware; .NET 11 also has the `[ShortCircuit]` attribute.

## Gotchas

### Case and a trailing slash

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/Reports/Daily", () => "report");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var path in new[] { "/reports/daily", "/REPORTS/DAILY/", "/Reports/Daily?x=1" })
    Console.WriteLine($"{path} -> {await http.GetStringAsync(path)}");
await app.StopAsync();
```

```text
/reports/daily -> report
/REPORTS/DAILY/ -> report
/Reports/Daily?x=1 -> report
```

Matching ignores case and tolerates a trailing slash. An access rule on a proxy based on the path string may not take this into account.

### An encoded slash

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/u/{name}", (string name) => name);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/u/a%20b"));
Console.WriteLine(await http.GetStringAsync("/u/a%2Fb"));
await app.StopAsync();
```

```text
a b
a%2Fb
```

`%20` is decoded while `%2F` stays as is: one segment must not turn into two.

## Trade-offs and alternatives

- Groups and route attributes solve the same task; it is better not to mix them in one application.
- `ShortCircuit` saves work but also skips the protection that sits in the pipeline.
- A version in the path is simple for clients and caches; a version in a header does not change resource addresses.

## Interview questions

**1. How is an endpoint chosen?**

<details><summary>Answer</summary>

By matching segments and constraints, the method and template precedence.

</details>

**2. Does the order of `MapGet` matter?**

<details><summary>Answer</summary>

No, precedence comes from the templates.

</details>

**3. What does failing a constraint return?**

<details><summary>Answer</summary>

`404`, unless another route fits.

</details>

**4. When is it `405`?**

<details><summary>Answer</summary>

The path matched but the method is not registered.

</details>

**5. What is a catch-all?**

<details><summary>Answer</summary>

A parameter that takes the rest of the path.

</details>

**6. How does `UseRouting` differ from endpoint execution?**

<details><summary>Answer</summary>

The first only selects the endpoint; it executes at the end of the pipeline, and CORS and authorization work in between.

</details>

**7. How do you build a link?**

<details><summary>Answer</summary>

With `LinkGenerator` by endpoint name.

</details>

**8. What is `MapGroup`?**

<details><summary>Answer</summary>

A common prefix and conventions for a set of endpoints.

</details>

**9. Why is `RequireHost` without `AllowedHosts` risky?**

<details><summary>Answer</summary>

The client sets the `Host` header; it has to be restricted.

</details>

**10. Is routing case-sensitive?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| optional parameter | `{p?}` |
| rest of the path | `{**rest}` |
| common prefix | `MapGroup` |
| link | `LinkGenerator.GetPathByName` |

## Related materials

- [11 · OpenAPI and versioning](../11-openapi-and-versioning/overview.en.md)
- [10 · Authorization](../10-authorization/overview.en.md)

## Sources

- [ASP.NET Core: Route template precedence](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#route-template-precedence)
- [ASP.NET Core: Short-circuit routing](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-11.0#short-circuit-middleware-after-routing)
