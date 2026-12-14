---
title: "Hosting and application startup"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 01-hosting
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, hosting, configuration, environments, graceful-shutdown]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Hosting and application startup

🌐 [Русский](overview.ru.md) · **English**

## In short

An ASP.NET Core application is an ordinary console program. `WebApplication.CreateBuilder` assembles a host: configuration, logging, the dependency container and the Kestrel server. `Build` creates the application to which middleware and endpoints are added, and `Run` starts the server and waits for shutdown.

## Key ideas

- Services are registered before `Build`, the pipeline is set up after it.
- The environment (`Development`, `Production`) changes behaviour and the set of settings.
- Configuration is built from layers; a later layer wins.
- Addresses come from settings, not from code.
- On shutdown the application finishes the current requests.

## Minimal example

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "Hello");
app.Run();
```

## When to apply it and when not

- ✅ `CreateBuilder` for ordinary applications and APIs.
- ✅ `CreateSlimBuilder` when size and Native AOT matter.
- ❌ The old `IWebHostBuilder` and the `Startup` class are not needed in new projects.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | WebApplication, environments, addresses |
| [2. Advanced theory](advanced.en.md) | configuration order, lifetime, graceful shutdown |
| [3. Expert theory](expert.en.md) | builder variants, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 01-hosting level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 01-hosting level 6` |

## Related materials

- Prerequisites: [DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
- A short take on web APIs: [Minimal API in the C# track](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- Next step: [02 · The middleware pipeline](../02-middleware/overview.en.md)
