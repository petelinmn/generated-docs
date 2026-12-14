---
title: "Controllers and MVC"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 05-controllers-and-mvc
part: 1
levels: [1, 2, 3, 4]
tags: [aspnet-core, mvc, controllers, action-filters]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Controllers and MVC

🌐 [Русский](overview.ru.md) · **English**

## In short

A controller is a class whose methods (actions) handle requests. MVC adds model binding and validation, filters and Razor views. This approach is older than Minimal APIs and is common in existing applications.

## Key ideas

- `AddControllers` + `MapControllers` for an API, `AddControllersWithViews` with HTML.
- `[ApiController]` turns on API conveniences: an automatic `400`, source inference.
- An action returns `ActionResult<T>`.
- Filters wrap an action at different stages.
- A controller is created anew for every request.

## Minimal example

```csharp
[ApiController]
[Route("todos")]
public class TodosController : ControllerBase
{
    [HttpGet("{id:int}")]
    public ActionResult<string> Get(int id) => id == 1 ? "learn" : NotFound();
}
```

## When to use it and when not

- ✅ Applications with views, large APIs with shared filters and conventions, maintaining existing code.
- ❌ A small new API or Native AOT: MVC does not support AOT, use [Minimal APIs](../04-minimal-apis/overview.en.md).

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | controllers, actions, route attributes |
| [2. Advanced theory](advanced.en.md) | ApiController, filters, views |
| [3. Expert theory](expert.en.md) | the filter pipeline, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 05-controllers-and-mvc level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 05-controllers-and-mvc level 6` |

## Related materials

- Prerequisites: [03 · Routing](../03-routing/overview.en.md), [04 · Minimal APIs](../04-minimal-apis/overview.en.md)
- Patterns: [software design](../../../software-design/overview.en.md)
- Next step: [06 · Binding and validation](../06-binding-and-validation/overview.en.md)
