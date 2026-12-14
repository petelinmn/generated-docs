---
title: "The middleware pipeline"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 02-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, middleware, pipeline]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# The middleware pipeline

🌐 [Русский](overview.ru.md) · **English**

## In short

Middleware is a link every request passes through. It can do something before the next link, after it, or not call it at all. The links form a pipeline: logging, error handling, authentication, endpoints.

## Key ideas

- Registration order is execution order.
- The request travels forward through the pipeline, the response travels back.
- By not calling `next`, middleware short-circuits the pipeline.
- Once the response has started, headers cannot be changed.
- A middleware class is created once for the whole application.

## Minimal example

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("before");
    await next(context);
    Console.WriteLine("after");
});
```

## When to apply it and when not

- ✅ For tasks common to all requests: errors, logs, headers, compression.
- ❌ For the logic of one endpoint a filter or the handler itself is better.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | what middleware is, order, Use and Run |
| [2. Advanced theory](advanced.en.md) | custom middleware classes, branching, a started response |
| [3. Expert theory](expert.en.md) | order of built-in components, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 02-middleware level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 02-middleware level 6` |

## Related materials

- Prerequisites: [01 · Hosting and application startup](../01-hosting/overview.en.md)
- Security: [cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- Next step: [03 · Routing](../03-routing/overview.en.md)
