---
title: "02 · A correlation middleware"
lang: en
track: aspnet-core
kind: code-review
doc: task
slug: 02-correlation-middleware
part: 2
tags: [code-review]
versions: ".NET 11, xUnit v3"
status: draft
updated: 2026-12-16
---


# 02 · A correlation middleware 🟡

🌐 [Русский](02-correlation-middleware.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A middleware sits first in the pipeline. Requirements:

- Every response, including error responses and responses after the body has started, carries an `X-Correlation-Id` header.
- The id is taken from the request if it is 1–64 characters of `A-Za-z0-9-`; otherwise a new `Guid` is created.
- An unhandled exception gives `500` with a `problem+json` body and no details; the exception is logged.
- The client aborting the request (`RequestAborted`) is not an error: no `500` and no error entry in the log.

## Code

`CorrelationMiddleware.cs`:

```csharp
namespace Review.Correlation;

public sealed class CorrelationMiddleware(RequestDelegate next, ILogger<CorrelationMiddleware> logger)
{
    public const string Header = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var id = context.Request.Headers[Header].FirstOrDefault() ?? Guid.NewGuid().ToString();

        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError("Request {Id} failed: {Message}", id, ex.Message);
            context.Response.StatusCode = StatusCodes.Status200OK;
            await context.Response.WriteAsync(ex.ToString());
        }

        context.Response.Headers[Header] = id;
    }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**6 problems:** 3 blockers, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 9 · important · the incoming id is not validated**

The value comes from the client and lands in the log and in the response. A client can send kilobytes or control characters. Check the format and the length and create your own id on a mismatch.

**PR comment:** "Check the format and the length"

</details>

<details><summary>Problem 2</summary>

**Line 15 · important · the client aborting is treated as an error**

When the connection drops, `OperationCanceledException` is routine. It must not give `500` or an Error log entry, or the log fills up and alerts fire for nothing. Handle it separately with `when (context.RequestAborted.IsCancellationRequested)`.

**PR comment:** "A separate branch for cancellation"

</details>

<details><summary>Problem 3</summary>

**Line 17 · minor · the exception does not reach the log**

Only `ex.Message` is logged: the stack and inner exceptions are lost. Pass the exception as the first argument: `LogError(ex, ...)`.

**PR comment:** "nit: `LogError(ex, ...)`"

</details>

<details><summary>Problem 4</summary>

**Line 18 · blocker · an error turns into `200`**

Monitoring, the load balancer and the client treat the response as successful. It must be `500` with `application/problem+json`.

**PR comment:** "Blocker: an error must be `500`"

</details>

<details><summary>Problem 5</summary>

**Line 19 · blocker · the exception stack goes to the client**

`ex.ToString()` contains internal names, paths and sometimes connection strings. The client gets a generic message, the details go to the log only.

**PR comment:** "Blocker: leaking internal data"

</details>

<details><summary>Problem 6</summary>

**Line 22 · blocker · the header is set after `next`**

When `next` has written the body the headers are already sent, and writing to `Headers` throws `InvalidOperationException` ("response has already started"). The middleware breaks every response with a body, not only the failing ones. Add the header before calling `next` through `Response.OnStarting`, a callback that runs just before the headers are sent.

**PR comment:** "Blocker: breaks every response, use `OnStarting`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** A constant for the header name is good: tests and other components share it and typos are impossible.

</details>

<details><summary>Comments that do not count</summary>

The id should also go into `Activity` or a logging scope (`logger.BeginScope`) so it appears in every entry of the request.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/CorrelationMiddleware.cs](code/Fixed/CorrelationMiddleware.cs), [code/Tests/CorrelationMiddlewareTests.cs](code/Tests/CorrelationMiddlewareTests.cs).

```bash
cd tracks/aspnet-core/code-review/code
dotnet test --filter "FullyQualifiedName~CorrelationMiddlewareTests"
```

</details>

<details><summary>Related materials</summary>

- [The middleware pipeline](../modules/02-middleware/overview.en.md)
- [Error handling](../modules/08-error-handling/overview.en.md)
- [Deployment and observability](../modules/19-deployment-and-observability/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Write custom ASP.NET Core middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write)
- [HttpResponse.OnStarting](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpresponse.onstarting)
- [Handle errors in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling)

</details>
