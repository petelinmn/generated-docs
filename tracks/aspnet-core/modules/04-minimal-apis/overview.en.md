---
title: "Minimal APIs"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 04-minimal-apis
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, minimal-api, parameter-binding, endpoint-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Minimal APIs

🌐 [Русский](overview.ru.md) · **English**

## In short

Minimal APIs are endpoints written as lambdas or methods. Handler parameters are filled from the route, the query string, the body and the dependency container, and the return value becomes the response. This is the primary recommended way to write new HTTP APIs.

## Key ideas

- The source of a parameter is inferred from its type and name, and an attribute can state it.
- An object without an attribute is read from the JSON body.
- `Results` and `TypedResults` set the status code and body.
- Endpoint filters see the handler arguments.
- Endpoints are grouped into extension methods by feature.

## Minimal example

```csharp
app.MapPost("/todos", (Todo todo) => TypedResults.Created($"/todos/{todo.Id}", todo));
```

## When to use it and when not

- ✅ New HTTP APIs, microservices, Native AOT.
- ❌ If you need views or already have a large controller application, stay with MVC.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | handlers, parameter binding, results |
| [2. Advanced theory](advanced.en.md) | endpoint filters, TypedResults, code organisation |
| [3. Expert theory](expert.en.md) | binding rules, what is new in .NET 11, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 04-minimal-apis level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 04-minimal-apis level 6` |

## Related materials

- Prerequisites: [03 · Routing](../03-routing/overview.en.md)
- In short: [Minimal API in the C# track](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md)
- Recipe: [pagination and filtering](../../../csharp/recipes/pagination-filtering/overview.en.md)
- Next step: [05 · Controllers and MVC](../05-controllers-and-mvc/overview.en.md)
