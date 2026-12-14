---
title: "Error handling"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 08-error-handling
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, error-handling, problem-details, exception-handler]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Error handling

🌐 [Русский](overview.ru.md) · **English**

## In short

An error in a web application must turn into a predictable response: the right status, a clear body and a log record. Internal details are not given to the client. There is exception handling middleware, status code pages and the ProblemDetails service for this.

## Key ideas

- Expected outcomes (not found, conflict) are a result, not an exception.
- Unforeseen exceptions are caught by one handler at the start of the pipeline.
- `IExceptionHandler` translates known exceptions into statuses.
- The error format is ProblemDetails.
- After the response has started the status can no longer be changed.

## Minimal example

```csharp
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
```

## When to use it and when not

- ✅ One handler for the whole application.
- ❌ Do not wrap every handler in a `try/catch` that turns everything into `200` with the error text.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | exceptions, status codes, ProblemDetails |
| [2. Advanced theory](advanced.en.md) | IExceptionHandler, request cancellation, logging |
| [3. Expert theory](expert.en.md) | what happens after the response has started, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 08-error-handling level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 08-error-handling level 6` |

## Related materials

- Prerequisites: [02 · Middleware](../02-middleware/overview.en.md), [exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)
- Security: [logs and errors](../../../application-security/modules/13-logging-and-errors/overview.en.md)
- Next step: [09 · Authentication](../09-authentication/overview.en.md)
