---
title: "Configuration, DI and options on the web"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 07-configuration-and-di
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, dependency-injection, configuration, options-pattern]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Configuration, DI and options on the web

🌐 [Русский](overview.ru.md) · **English**

## In short

ASP.NET Core is built around the dependency container and configuration. The web adds the main concept to them, a scope per request: a scoped service is one per request and is disposed after it. The basics of DI and configuration are described in the [C# track](../../../csharp/modules/13-di-config-logging/overview.en.md); here is what matters in a web application.

## Key ideas

- Every request gets its own scope: `HttpContext.RequestServices`.
- A singleton must not hold a scoped service.
- Settings are read through typed options.
- `ValidateOnStart` brings the application down at startup, not on the first request.
- A scope outside a request is created explicitly.

## Minimal example

```csharp
builder.Services.AddScoped<OrderService>();
builder.Services.AddOptions<ShopOptions>().BindConfiguration("Shop").ValidateDataAnnotations().ValidateOnStart();
```

## When to use it and when not

- ✅ Scoped for everything that lives within a request (for example `DbContext`).
- ❌ Do not take services through `RequestServices.GetService` where you can receive them as a parameter.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | request scope, lifetimes, reading settings |
| [2. Advanced theory](advanced.en.md) | validated options, keyed services, factories |
| [3. Expert theory](expert.en.md) | captive dependency, settings reload, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 07-configuration-and-di level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 07-configuration-and-di level 6` |

## Related materials

- Prerequisites: [DI, configuration and logging in C#](../../../csharp/modules/13-di-config-logging/overview.en.md), [01 · Hosting](../01-hosting/overview.en.md)
- Patterns: [software design](../../../software-design/overview.en.md)
- Next step: [08 · Error handling](../08-error-handling/overview.en.md)
- C#: [DI, Options and Configuration catalog](../../../csharp/modules/13a-di-options-configuration-catalog/overview.en.md)
