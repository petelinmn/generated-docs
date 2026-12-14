---
title: "Routing"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 03-routing
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, routing, endpoints, link-generation]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Routing

🌐 [Русский](overview.ru.md) · **English**

## In short

Routing matches the method and path of a request to an endpoint. A template such as `/users/{id:int}` defines both the shape of the address and the parameters. When several templates fit, the more specific one wins.

## Key ideas

- An endpoint is a method, a template and a handler.
- A literal segment beats a parameter.
- Constraints take part in choosing the route, not in validating data.
- Groups set a common prefix and common settings.
- Links are built by endpoint name, not by concatenating strings.

## Minimal example

```csharp
app.MapGet("/users/{id:int}", (int id) => $"user {id}");
```

## When to apply it and when not

- ✅ Every web application needs routing.
- ❌ Do not check business rules with route constraints: you get `404` instead of a clear error.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | route templates, parameters, groups |
| [2. Advanced theory](advanced.en.md) | constraints, precedence, link generation |
| [3. Expert theory](expert.en.md) | how an endpoint is chosen, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 03-routing level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 03-routing level 6` |

## Related materials

- Prerequisites: [02 · The middleware pipeline](../02-middleware/overview.en.md)
- Designing addresses: [REST](../../../software-design/modules/15-rest-architecture/overview.en.md)
- Next step: [04 · Minimal APIs](../04-minimal-apis/overview.en.md)
