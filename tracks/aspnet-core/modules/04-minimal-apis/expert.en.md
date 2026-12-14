---
title: "Minimal APIs: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 04-minimal-apis
part: 1
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal APIs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

At startup `RequestDelegateFactory` (or the source generator under Native AOT) builds, once per handler, a delegate that takes the arguments from the request and writes the result. Signature errors, such as two body parameters, are detected when the endpoint is built.

```mermaid
flowchart LR
    R[Request] --> B[Bind arguments] --> F1[Filter] --> F2[Filter] --> H[Handler] --> W[Write result]
```

## Reference

### Source attributes

| Attribute | Comes from |
|---|---|
| `[FromRoute]`, `[FromQuery]`, `[FromHeader]` | route, query string, header |
| `[FromBody]`, `[FromForm]` | JSON body, form fields |
| `[FromServices]`, `[FromKeyedServices("k")]` | container |
| `[AsParameters]` | properties of a structure |

`HttpContext`, `HttpRequest`, `HttpResponse`, `ClaimsPrincipal`, `CancellationToken`, `Stream`, `PipeReader` and `IFormFile` bind without attributes.

### What is new in .NET 11

- Filters run even when parameter binding failed.
- C# union types are supported in JSON bodies (not in route, query string or forms).
- The `[ShortCircuit]` attribute, asynchronous validation.

## Gotchas

### Two parameters from the body

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/two", (A a, B b) => "ok");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
var r = await http.PostAsJsonAsync("/two", new { });
Console.WriteLine((int)r.StatusCode);
await app.StopAsync();

record A(int X);
record B(int Y);
```

```text
500
```

The application starts and the endpoint answers `500`: the body can be read only once.

### Invalid JSON and wrong type

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapPost("/n", (N n) => n.Value);

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
foreach (var (body, type) in new[] { ("{\"value\":1}", "application/json"), ("{\"value\":\"x\"}", "application/json"), ("{", "application/json"), ("value=1", "text/plain") })
    Console.WriteLine($"{body} {type} -> {(int)(await http.PostAsync("/n", new StringContent(body, System.Text.Encoding.UTF8, type))).StatusCode}");
await app.StopAsync();

record N(int Value);
```

```text
{"value":1} application/json -> 200
{"value":"x"} application/json -> 400
{ application/json -> 400
value=1 text/plain -> 415
```

Parsing errors give `400`, an unsuitable `Content-Type` gives `415`.

### A filter when binding fails

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.MapGet("/n/{n}", (int n) => "ok")
    .AddEndpointFilter(async (context, next) =>
    {
        Console.WriteLine($"filter: status={context.HttpContext.Response.StatusCode} n={context.GetArgument<int>(0)}");
        return await next(context);
    });

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/n/abc")).StatusCode);
await app.StopAsync();
```

```text
filter: status=400 n=0
400
```

Since .NET 11 a filter is called on a binding error too: the status is already `400`, and the argument holds the default value. Do not assume that the arguments in a filter are always real.

## Trade-offs and alternatives

- Less ceremony and AOT compatibility, but you invent the code organisation conventions yourself.
- Filters are simpler than MVC filters but poorer: there are no separate resource and exception stages.
- Controllers are more convenient when you need views or existing MVC extensions.

## Interview questions

**1. How is the source of a parameter determined?**

<details><summary>Answer</summary>

By attribute, special type, name in the template, presence in the container, otherwise the body.

</details>

**2. Why is `TypedResults` better than `Results`?**

<details><summary>Answer</summary>

The concrete type is visible to tests and to the API description.

</details>

**3. What is an endpoint filter?**

<details><summary>Answer</summary>

A wrapper around the handler with access to its arguments and result.

</details>

**4. Filter or middleware?**

<details><summary>Answer</summary>

A filter when you need the arguments of a particular endpoint.

</details>

**5. How many parameters can be read from the body?**

<details><summary>Answer</summary>

One.

</details>

**6. What does a missing required parameter give?**

<details><summary>Answer</summary>

`400`.

</details>

**7. What is `[AsParameters]` for?**

<details><summary>Answer</summary>

To collect a long parameter list into a type.

</details>

**8. How do you test a handler?**

<details><summary>Answer</summary>

Call the method directly and check the result type, or use `WebApplicationFactory`.

</details>

**9. Why a `CancellationToken`?**

<details><summary>Answer</summary>

To stop working when the client cancelled the request.

</details>

**10. What happens to the signature under Native AOT?**

<details><summary>Answer</summary>

The binding code is generated at compile time.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| `201` with a location | `TypedResults.Created` |
| several possible responses | `Results<T1, T2>` |
| a shared check | a filter on a group |
| many parameters | `[AsParameters]` |

## Related materials

- [11 · OpenAPI and versioning](../11-openapi-and-versioning/overview.en.md)
- [17 · Performance and Native AOT](../17-performance-and-aot/overview.en.md)

## Sources

- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
- [ASP.NET Core: Request Delegate Generator](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/aot/request-delegate-generator/rdg?view=aspnetcore-11.0)
