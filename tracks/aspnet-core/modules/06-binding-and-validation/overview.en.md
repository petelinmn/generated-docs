---
title: "Binding and validation"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 06-binding-and-validation
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, model-binding, validation, problem-details]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Binding and validation

🌐 [Русский](overview.ru.md) · **English**

## In short

Binding turns parts of a request into C# objects, validation checks that the values are acceptable. Since .NET 10 Minimal APIs can check parameters themselves after `AddValidation()`; MVC has long done it through `ModelState`.

## Key ideas

- Binding answers "what was sent", validation answers "can it be accepted".
- Rules are set by DataAnnotations attributes or by code.
- Errors are returned in the ProblemDetails format with status `400`.
- A check on the client does not replace a check on the server.
- A request model contains only the fields the client is allowed to change.

## Minimal example

```csharp
builder.Services.AddValidation();
app.MapPost("/users", (NewUser user) => TypedResults.Ok(user));

public record NewUser([Required] string Name, [Range(1, 150)] int Age);
```

## When to use it and when not

- ✅ Format, ranges, required fields: declarative validation.
- ❌ Business rules that depend on the system state are checked in the application layer.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | data sources, DataAnnotations |
| [2. Advanced theory](advanced.en.md) | ProblemDetails, custom and asynchronous checks |
| [3. Expert theory](expert.en.md) | how validation works, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 06-binding-and-validation level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 06-binding-and-validation level 6` |

## Related materials

- Prerequisites: [04 · Minimal APIs](../04-minimal-apis/overview.en.md), [05 · Controllers and MVC](../05-controllers-and-mvc/overview.en.md)
- Library: [FluentValidation](../../../csharp/libraries/fluentvalidation/overview.en.md)
- Next step: [07 · Configuration, DI and options](../07-configuration-and-di/overview.en.md)
