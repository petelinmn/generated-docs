---
title: "Error handling: expert"
lang: en
track: aspnet-core
kind: module
doc: expert
slug: 08-error-handling
part: 2
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Error handling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

`UseExceptionHandler` calls the rest of the pipeline inside `try`. On an exception, if the response has not started yet, it clears the response, sets `500` and calls the `IExceptionHandler` handlers, then `IProblemDetailsService`.

```mermaid
flowchart TD
    E[Exception] --> S{Response started?}
    S -->|yes| R[Rethrow, connection is aborted]
    S -->|no| H[IExceptionHandler chain] --> P[ProblemDetails]
```

## Reference

| Means | Catches |
|---|---|
| `UseExceptionHandler` | exceptions further down the pipeline |
| `UseStatusCodePages` | 4xx/5xx responses without a body |
| developer exception page | the same as the first, only in Development, with the stack |
| MVC exception filter | only inside MVC |
| `IExceptionHandler` | called from `UseExceptionHandler` |

## Gotchas

### An error after the response has started

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddProblemDetails();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/stream", async context =>
{
    await context.Response.WriteAsync("part1;");
    await context.Response.Body.FlushAsync();
    throw new InvalidOperationException("late");
});

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
using var r = await http.GetAsync("/stream", HttpCompletionOption.ResponseHeadersRead);
Console.WriteLine((int)r.StatusCode);
try { Console.WriteLine(await r.Content.ReadAsStringAsync()); }
catch (HttpRequestException) { Console.WriteLine("connection aborted"); }
await app.StopAsync();
```

```text
200
connection aborted
```

The status `200` has already gone. The server can only break off the response, and the client must notice that the body is incomplete.

### A handled exception does not reach the log

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Logging.AddProvider(new ErrorPrinter());
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<Swallow>();
var app = builder.Build();
app.Urls.Add("http://127.0.0.1:0");
app.UseExceptionHandler();

app.MapGet("/fail", string () => throw new InvalidOperationException());

await app.StartAsync();
var http = new HttpClient { BaseAddress = new Uri(app.Urls.First()) };
Console.WriteLine((int)(await http.GetAsync("/fail")).StatusCode);
Console.WriteLine($"errors logged: {ErrorPrinter.Count}");
await app.StopAsync();

class Swallow : Microsoft.AspNetCore.Diagnostics.IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        context.Response.StatusCode = 418;
        return ValueTask.FromResult(true);
    }
}

class ErrorPrinter : ILoggerProvider, ILogger
{
    public static int Count;
    public ILogger CreateLogger(string categoryName) => this;
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Error;
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (IsEnabled(logLevel)) Interlocked.Increment(ref Count);
    }
    public void Dispose() { }
}
```

```text
418
errors logged: 0
```

Since .NET 10 the middleware does not write diagnostics for exceptions handled by an `IExceptionHandler`. If you need a record, write it in the handler itself.

## Trade-offs and alternatives

- Exceptions versus a result type: a result is more explicit and cheaper for expected outcomes, exceptions need no check at every level.
- One common handler is simpler, several `IExceptionHandler` separate responsibility.
- A detailed response is convenient for the client but discloses how the server is built.

## Interview questions

**1. Where do you put `UseExceptionHandler`?**

<details><summary>Answer</summary>

At the start of the pipeline.

</details>

**2. What is ProblemDetails?**

<details><summary>Answer</summary>

A standard format for describing an error.

</details>

**3. What is `IExceptionHandler` for?**

<details><summary>Answer</summary>

To translate known exceptions into responses outside the endpoint code.

</details>

**4. What happens to an exception after the headers are sent?**

<details><summary>Answer</summary>

The status cannot be changed, the response is broken off.

</details>

**5. What does `UseStatusCodePages` do?**

<details><summary>Answer</summary>

Adds a body to empty responses with an error status.

</details>

**6. 400, 401, 403, 404, 409: when?**

<details><summary>Answer</summary>

Invalid request, not identified, no rights, no resource, state conflict.

</details>

**7. Why must the exception text not be returned?**

<details><summary>Answer</summary>

It discloses internal data.

</details>

**8. Is cancellation of a request by the client an error?**

<details><summary>Answer</summary>

No, it is a normal outcome.

</details>

**9. How do you connect a response to a log record?**

<details><summary>Answer</summary>

With a trace identifier.

</details>

**10. Does the middleware log a handled exception in .NET 11?**

<details><summary>Answer</summary>

Not by default.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| a safe `500` | `AddProblemDetails` + `UseExceptionHandler` |
| your own status for an exception | `IExceptionHandler` |
| a body for `404` | `UseStatusCodePages` |
| an error from an endpoint | `TypedResults.Problem` |

## Related materials

- [05 · Controllers and MVC](../05-controllers-and-mvc/overview.en.md)

## Sources

- [ASP.NET Core: Handle errors](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-11.0)
- [.NET 10 breaking change: exception diagnostics](https://learn.microsoft.com/en-us/dotnet/core/compatibility/aspnet-core/10/exception-handler-diagnostics-suppressed)
