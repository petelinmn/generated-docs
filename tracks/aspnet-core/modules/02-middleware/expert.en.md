---
title: "The middleware pipeline: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 02-middleware
part: 1
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# The middleware pipeline: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The pipeline is a single `RequestDelegate` built from `Func<RequestDelegate, RequestDelegate>` functions. `Build` wraps them from the end, so the first registered link ends up outermost.

```mermaid
flowchart LR
    Rq[Request] --> E[Exception handler] --> H[HSTS and redirect] --> Rt[Routing] --> Co[CORS] --> An[Authentication] --> Az[Authorization] --> Ep[Endpoint]
```

## Reference

### Recommended order

| No. | Component | Why here |
|---|---|---|
| 1 | `UseExceptionHandler` | catches errors of everything after it |
| 2 | `UseHsts`, `UseHttpsRedirection` | before processing over HTTP |
| 3 | `UseStaticFiles` or `MapStaticAssets` | static files without extra work |
| 4 | `UseRouting` | selects the endpoint |
| 5 | `UseCors` | before authentication so that preflight passes |
| 6 | `UseAuthentication` | who the user is |
| 7 | `UseAuthorization` | whether they may |
| 8 | endpoints | execution |

`WebApplication` adds routing, authentication and authorization itself when their services are registered, so explicit calls are needed mostly to order them relative to other links.

### New in .NET 11

Response compression and request decompression support Zstandard by default; compression always adds `Vary: Accept-Encoding`; the `ConcurrencyLimiter` middleware has been removed in favour of the rate limiter.

## Gotchas

### A terminal Run stops everything after it

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Run(context => context.Response.WriteAsync("run"));
app.MapGet("/", () => "endpoint");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine(await http.GetStringAsync("/"));
await app.StopAsync();
```

```text
run
```

Although `MapGet` would match the path, routing only selects the endpoint, which executes at the end of the pipeline, and `Run` does not let the request get there.

### Middleware knows the selected endpoint

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");

app.Use(async (context, next) =>
{
    Console.WriteLine(context.GetEndpoint()?.DisplayName ?? "no endpoint");
    await next(context);
});
app.MapGet("/a", () => "a");

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
await http.GetAsync("/a");
await http.GetAsync("/missing");
await app.StopAsync();
```

```text
HTTP: GET /a
no endpoint
```

`GetEndpoint` returns a value only after routing; in `WebApplication` routing is added before your links.

## Trade-offs and alternatives

- Middleware sees all requests; a filter sees only chosen endpoints and their arguments.
- Conditional registration (`UseWhen`) is simpler than checks inside a link.
- Many small links are readable, but each adds a little work per request.

## Interview questions

**1. What is middleware?**

<details><summary>Answer</summary>

A pipeline component that processes the request and response and decides whether to call the next one.

</details>

**2. Why does order matter?**

<details><summary>Answer</summary>

Links run in registration order: authorization before authentication does not know the user.

</details>

**3. How does `Use` differ from `Run`?**

<details><summary>Answer</summary>

`Run` is terminal: there is no next link.

</details>

**4. How do you get a scoped service in middleware?**

<details><summary>Answer</summary>

As an `InvokeAsync` parameter or through `IMiddleware`.

</details>

**5. How many times is a conventional class created?**

<details><summary>Answer</summary>

Once, when the pipeline is built.

</details>

**6. What is a short-circuit?**

<details><summary>Answer</summary>

Responding without calling the remaining links.

</details>

**7. How does `UseWhen` differ from `MapWhen`?**

<details><summary>Answer</summary>

After `UseWhen` the request returns to the main pipeline.

</details>

**8. What happens when headers are changed after the response has started?**

<details><summary>Answer</summary>

`InvalidOperationException`.

</details>

**9. Where does the exception handler go?**

<details><summary>Answer</summary>

First.

</details>

**10. How do you pass data between links?**

<details><summary>Answer</summary>

Through `HttpContext.Items` or a scoped service.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| an action around the request | `Use` |
| a separate branch | `Map`, `MapWhen` |
| a conditional link | `UseWhen` |
| a header before sending | `Response.OnStarting` |

## Related materials

- [10 · Authorization](../10-authorization/overview.en.md)
- [04 · Minimal APIs: filters](../04-minimal-apis/overview.en.md)

## Sources

- [ASP.NET Core: Middleware order](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-11.0#middleware-order)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11?view=aspnetcore-11.0)
